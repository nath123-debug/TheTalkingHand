/**
 * HandTracker: Manages WebRTC camera permissions, video stream lifecycle,
 * and MediaPipe Hands 21-point 3D landmark extraction.
 * Does NOT perform sign language translation.
 */
class HandTracker {
    constructor(videoElement, canvasElement, callbacks) {
        this.video = videoElement;
        this.canvas = canvasElement;
        this.ctx = canvasElement.getContext('2d');
        this.callbacks = callbacks;

        this.stream = null;
        this.hands = null;
        this.isRunning = false;
        this.animationFrameId = null;
    }

    async initializeMediaPipe() {
        if (typeof Hands === 'undefined') {
            throw new Error('MediaPipe Hands library failed to load from CDN.');
        }

        this.hands = new Hands({
            locateFile: (file) => `https://cdn.jsdelivr.net/npm/@mediapipe/hands/${file}`
        });

        this.hands.setOptions({
            maxNumHands: 1,
            modelComplexity: 1,
            minDetectionConfidence: 0.7,
            minTrackingConfidence: 0.65
        });

        this.hands.onResults((results) => this.handleDetectionResults(results));
    }

    async startCamera() {
        if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
            throw { code: 'UNAVAILABLE', message: 'Camera API is not supported in this browser or requires HTTPS.' };
        }

        try {
            this.stream = await navigator.mediaDevices.getUserMedia({
                video: {
                    width: { ideal: 1280 },
                    height: { ideal: 720 },
                    facingMode: 'user'
                },
                audio: false
            });
        } catch (err) {
            if (err.name === 'NotAllowedError' || err.name === 'PermissionDeniedError') {
                throw { code: 'PERMISSION_DENIED', message: 'Camera permission was denied. Please allow camera access in your browser settings.' };
            }
            if (err.name === 'NotFoundError' || err.name === 'DevicesNotFoundError') {
                throw { code: 'UNAVAILABLE', message: 'No webcam device was found on this system.' };
            }
            throw { code: 'CAMERA_ERROR', message: `Unable to access camera: ${err.message}` };
        }

        this.video.srcObject = this.stream;
        await new Promise((resolve) => {
            this.video.onloadedmetadata = () => {
                this.canvas.width = this.video.videoWidth;
                this.canvas.height = this.video.videoHeight;
                resolve();
            };
        });

        await this.video.play();
        this.isRunning = true;
        this.processFrameLoop();
    }

    async processFrameLoop() {
        if (!this.isRunning) return;

        if (this.video.readyState >= 2 && this.hands) {
            try {
                await this.hands.send({ image: this.video });
            } catch (err) {
                console.error('Frame processing error:', err);
            }
        }

        this.animationFrameId = requestAnimationFrame(() => this.processFrameLoop());
    }

    handleDetectionResults(results) {
        this.ctx.save();
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

        const landmarksList = results.multiHandLandmarks;

        if (landmarksList && landmarksList.length > 0) {
            const landmarks = landmarksList[0];

            // Draw skeletal connections and 21 landmark points in brand teal
            if (typeof drawConnectors !== 'undefined' && typeof HAND_CONNECTIONS !== 'undefined') {
                drawConnectors(this.ctx, landmarks, HAND_CONNECTIONS, {
                    color: '#00D6B5',
                    lineWidth: 3
                });
            }
            if (typeof drawLandmarks !== 'undefined') {
                drawLandmarks(this.ctx, landmarks, {
                    color: '#F1F0F5',
                    fillColor: '#063D38',
                    lineWidth: 1.5,
                    radius: 4
                });
            }

            if (this.callbacks.onHandDetected) {
                this.callbacks.onHandDetected(landmarks);
            }
        } else {
            if (this.callbacks.onNoHandDetected) {
                this.callbacks.onNoHandDetected();
            }
        }

        this.ctx.restore();
    }

    stopCamera() {
        this.isRunning = false;
        if (this.animationFrameId) {
            cancelAnimationFrame(this.animationFrameId);
            this.animationFrameId = null;
        }
        if (this.stream) {
            this.stream.getTracks().forEach((track) => track.stop());
            this.stream = null;
        }
        this.video.srcObject = null;
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
    }
}