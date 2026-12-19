/**
 * GestureClassifier: Loads a TensorFlow.js gesture classification model
 * trained on normalized 21-point MediaPipe hand landmarks (63 features: x, y, z).
 * Never fabricates predictions if the model file is missing or confidence is below threshold.
 */
class GestureClassifier {
    constructor(modelUrl, classLabels, confidenceThreshold = 0.82) {
        this.modelUrl = modelUrl;
        this.classLabels = classLabels; // Ordered array matching model output indices
        this.confidenceThreshold = confidenceThreshold;
        this.model = null;
        this.isReady = false;
        this.loadError = null;
    }

    async loadModel() {
        if (typeof tf === 'undefined') {
            this.loadError = 'TensorFlow.js library failed to load.';
            throw new Error(this.loadError);
        }

        try {
            // Verify model.json exists before loading
            const probe = await fetch(this.modelUrl, { method: 'HEAD' });
            if (!probe.ok) {
                throw new Error(
                    `Trained gesture model not found at ${this.modelUrl}. Place exported TensorFlow.js model.json and weight shards in wwwroot/models/gesture_model/.`
                );
            }

            this.model = await tf.loadLayersModel(this.modelUrl);

            // Warm up model tensor execution
            const dummyInput = tf.zeros([1, 63]);
            const warmup = this.model.predict(dummyInput);
            warmup.dispose();
            dummyInput.dispose();

            this.isReady = true;
            this.loadError = null;
        } catch (err) {
            this.isReady = false;
            this.loadError = err.message || 'Recognition model failed to load.';
            throw err;
        }
    }

    /**
     * Normalizes 21 landmarks relative to the wrist (index 0) and scales by max distance
     * so hand position and distance from the camera do not skew classification.
     */
    normalizeLandmarks(landmarks) {
        const wrist = landmarks[0];
        const relativeCoords = [];
        let maxAbsValue = 0;

        for (let i = 0; i < landmarks.length; i++) {
            const dx = landmarks[i].x - wrist.x;
            const dy = landmarks[i].y - wrist.y;
            const dz = (landmarks[i].z || 0) - (wrist.z || 0);

            relativeCoords.push(dx, dy, dz);
            maxAbsValue = Math.max(maxAbsValue, Math.abs(dx), Math.abs(dy), Math.abs(dz));
        }

        const scale = maxAbsValue > 0 ? maxAbsValue : 1;
        return relativeCoords.map((val) => val / scale);
    }

    /**
     * Evaluates normalized landmarks and returns { status, gestureName, confidence }.
     */
    predict(landmarks) {
        if (!this.isReady || !this.model) {
            return { status: 'MODEL_UNAVAILABLE', gestureName: null, confidence: 0 };
        }

        const features = this.normalizeLandmarks(landmarks);

        const predictionData = tf.tidy(() => {
            const inputTensor = tf.tensor2d([features], [1, 63]);
            const outputTensor = this.model.predict(inputTensor);
            return outputTensor.dataSync();
        });

        let bestIndex = 0;
        let bestConfidence = predictionData[0];

        for (let i = 1; i < predictionData.length; i++) {
            if (predictionData[i] > bestConfidence) {
                bestConfidence = predictionData[i];
                bestIndex = i;
            }
        }

        if (bestConfidence < this.confidenceThreshold) {
            return {
                status: 'UNCERTAIN',
                gestureName: null,
                confidence: bestConfidence
            };
        }

        const matchedLabel = this.classLabels[bestIndex] || null;
        if (!matchedLabel) {
            return {
                status: 'UNSUPPORTED',
                gestureName: null,
                confidence: bestConfidence
            };
        }

        return {
            status: 'RECOGNIZED',
            gestureName: matchedLabel,
            confidence: bestConfidence
        };
    }
}