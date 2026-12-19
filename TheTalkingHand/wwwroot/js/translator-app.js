document.addEventListener('DOMContentLoaded', async () => {
    const config = window.TALKING_HAND_CONFIG;
    const orderedLabels = Object.keys(config.gestureCatalog);

    // DOM Elements
    const videoEl = document.getElementById('webcamVideo');
    const canvasEl = document.getElementById('landmarkCanvas');
    const cameraOverlay = document.getElementById('cameraOverlay');
    const modelLoaderSpinner = document.getElementById('modelLoaderSpinner');
    const cameraReadyIcon = document.getElementById('cameraReadyIcon');
    const overlayTitle = document.getElementById('overlayTitle');
    const overlaySubtitle = document.getElementById('overlaySubtitle');

    const btnStartCamera = document.getElementById('btnStartCamera');
    const btnStopCamera = document.getElementById('btnStopCamera');
    const btnSpeakText = document.getElementById('btnSpeakText');
    const btnCopyText = document.getElementById('btnCopyText');
    const btnClearOutput = document.getElementById('btnClearOutput');

    const modelStatusDot = document.getElementById('modelStatusDot');
    const modelStatusText = document.getElementById('modelStatusText');
    const handStatusDot = document.getElementById('handStatusDot');
    const handStatusText = document.getElementById('handStatusText');
    const recognitionStateLabel = document.getElementById('recognitionStateLabel');

    const recognizedGestureCode = document.getElementById('recognizedGestureCode');
    const translatedTextOutput = document.getElementById('translatedTextOutput');
    const confidenceBadge = document.getElementById('confidenceBadge');
    const gestureHintText = document.getElementById('gestureHintText');

    const historyList = document.getElementById('recognitionHistoryList');
    const historyCountLabel = document.getElementById('historyCountLabel');
    const emptyHistoryPlaceholder = document.getElementById('emptyHistoryPlaceholder');

    const alertBox = document.getElementById('systemAlertBox');
    const alertTitle = document.getElementById('systemAlertTitle');
    const alertMessage = document.getElementById('systemAlertMessage');

    // State tracking for temporal smoothing
    let candidateGesture = null;
    let consecutiveMatchCount = 0;
    let lastConfirmedGesture = null;
    let sessionHistory = [];

    const speechEngine = new SpeechEngine();
    const classifier = new GestureClassifier(
        config.modelUrl,
        orderedLabels,
        config.confidenceThreshold
    );

    function showAlert(title, message) {
        alertTitle.textContent = title;
        alertMessage.textContent = message;
        alertBox.classList.remove('d-none');
    }

    function hideAlert() {
        alertBox.classList.add('d-none');
    }

    function updateModelStatus(state, text) {
        modelStatusDot.className = `status-dot ${state}`;
        modelStatusText.textContent = text;
    }

    function updateHandStatus(state, text) {
        handStatusDot.className = `status-dot ${state}`;
        handStatusText.textContent = text;
    }

    const tracker = new HandTracker(videoEl, canvasEl, {
        onHandDetected: (landmarks) => {
            updateHandStatus('active', 'Hand Detected (21 Landmarks)');

            if (!classifier.isReady) {
                recognitionStateLabel.textContent = 'Hand tracked · Classifier model missing';
                return;
            }

            const result = classifier.predict(landmarks);

            if (result.status === 'RECOGNIZED') {
                if (result.gestureName === candidateGesture) {
                    consecutiveMatchCount++;
                } else {
                    candidateGesture = result.gestureName;
                    consecutiveMatchCount = 1;
                }

                recognitionStateLabel.textContent = `Evaluating (${consecutiveMatchCount}/${config.stabilityFramesRequired})`;

                if (consecutiveMatchCount >= config.stabilityFramesRequired) {
                    confirmRecognizedGesture(result.gestureName, result.confidence);
                }
            } else {
                candidateGesture = null;
                consecutiveMatchCount = 0;
                recognitionStateLabel.textContent =
                    result.status === 'UNCERTAIN' ? 'Uncertain Gesture' : 'Unsupported Gesture';
            }
        },
        onNoHandDetected: () => {
            candidateGesture = null;
            consecutiveMatchCount = 0;
            updateHandStatus('warning', 'No Hand Detected');
            recognitionStateLabel.textContent = 'Scanning frame...';
        }
    });

    function confirmRecognizedGesture(gestureName, confidence) {
        const entry = config.gestureCatalog[gestureName];
        if (!entry) return;

        const pct = Math.round(confidence * 100);
        recognizedGestureCode.textContent = `GESTURE: ${gestureName}`;
        translatedTextOutput.textContent = entry.meaning;
        confidenceBadge.textContent = `Confidence: ${pct}%`;
        gestureHintText.textContent = entry.description;
        recognitionStateLabel.textContent = 'Gesture Confirmed';

        btnSpeakText.disabled = false;
        btnCopyText.disabled = false;
        btnClearOutput.disabled = false;

        // Avoid duplicate consecutive logs while holding the same sign
        if (lastConfirmedGesture !== gestureName) {
            lastConfirmedGesture = gestureName;
            appendSessionHistory(entry.meaning, pct);
            persistTranslationLog(entry.id, entry.meaning, confidence);
        }
    }

    function appendSessionHistory(meaning, confidencePct) {
        if (emptyHistoryPlaceholder) {
            emptyHistoryPlaceholder.remove();
        }

        const timestamp = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', second: '2-digit' });
        sessionHistory.unshift({ meaning, confidencePct, timestamp });
        historyCountLabel.textContent = `${sessionHistory.length} item${sessionHistory.length === 1 ? '' : 's'}`;

        const li = document.createElement('li');
        li.className = 'd-flex justify-content-between align-items-center p-2 rounded-2';
        li.style.backgroundColor = '#11131B';
        li.style.border = '1px solid var(--border-muted)';
        li.innerHTML = `
            <div>
                <span class="text-white fw-medium small">${meaning}</span>
                <span class="text-teal ms-2" style="font-size: 0.75rem;">${confidencePct}%</span>
            </div>
            <span class="text-muted-custom" style="font-size: 0.72rem;">${timestamp}</span>
        `;
        historyList.prepend(li);
    }

    async function persistTranslationLog(gestureClassId, recognizedText, confidenceScore) {
        try {
            const tokenInput = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]');
            await fetch(config.saveHistoryUrl, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': tokenInput ? tokenInput.value : ''
                },
                body: JSON.stringify({
                    gestureClassId,
                    recognizedText,
                    confidenceScore
                })
            });
        } catch (err) {
            // Non-blocking background audit log
            console.warn('Could not log translation to database:', err);
        }
    }

    // Initialize MediaPipe + TensorFlow.js on page load
    try {
        await tracker.initializeMediaPipe();

        try {
            await classifier.loadModel();
            updateModelStatus('active', 'Model Ready');
        } catch (modelErr) {
            updateModelStatus('error', 'Model File Missing');
            showAlert('Recognition Model Not Loaded', modelErr.message);
        }

        modelLoaderSpinner.classList.add('d-none');
        cameraReadyIcon.classList.remove('d-none');
        overlayTitle.textContent = 'Camera Ready';
        overlaySubtitle.textContent = 'Click "Start Camera" below to begin real-time hand detection.';
        btnStartCamera.disabled = false;
    } catch (initErr) {
        modelLoaderSpinner.classList.add('d-none');
        updateModelStatus('error', 'Initialization Failed');
        showAlert('Pipeline Initialization Error', initErr.message);
    }

    // Button Event Listeners
    btnStartCamera.addEventListener('click', async () => {
        hideAlert();
        btnStartCamera.disabled = true;
        updateHandStatus('warning', 'Requesting Camera...');

        try {
            await tracker.startCamera();
            cameraOverlay.classList.add('d-none');
            btnStopCamera.disabled = false;
            updateHandStatus('active', 'Camera Active');
        } catch (camErr) {
            btnStartCamera.disabled = false;
            updateHandStatus('error', 'Camera Blocked');
            showAlert('Camera Access Issue', camErr.message);
        }
    });

    btnStopCamera.addEventListener('click', () => {
        tracker.stopCamera();
        speechEngine.stop();
        cameraOverlay.classList.remove('d-none');
        btnStartCamera.disabled = false;
        btnStopCamera.disabled = true;
        lastConfirmedGesture = null;
        updateHandStatus('', 'Camera Stopped');
        recognitionStateLabel.textContent = 'Standby';
    });

    btnSpeakText.addEventListener('click', () => {
        const text = translatedTextOutput.textContent;
        speechEngine.speak(
            text,
            () => { btnSpeakText.innerHTML = '<i class="bi bi-soundwave me-1"></i>Speaking...'; },
            () => { btnSpeakText.innerHTML = '<i class="bi bi-volume-up-fill me-1"></i>Speak Text'; },
            (errMsg) => {
                btnSpeakText.innerHTML = '<i class="bi bi-volume-up-fill me-1"></i>Speak Text';
                showAlert('Speech Output Error', errMsg);
            }
        );
    });

    btnCopyText.addEventListener('click', async () => {
        const text = translatedTextOutput.textContent;
        if (!text || text === '—') return;

        await navigator.clipboard.writeText(text);
        const originalHtml = btnCopyText.innerHTML;
        btnCopyText.innerHTML = '<i class="bi bi-check2 me-1"></i>Copied';
        setTimeout(() => { btnCopyText.innerHTML = originalHtml; }, 1500);
    });

    btnClearOutput.addEventListener('click', () => {
        speechEngine.stop();
        lastConfirmedGesture = null;
        candidateGesture = null;
        consecutiveMatchCount = 0;
        recognizedGestureCode.textContent = 'Waiting for confident gesture...';
        translatedTextOutput.textContent = '—';
        confidenceBadge.textContent = 'No Active Match';
        gestureHintText.textContent = 'Hold a supported gesture steady inside the camera frame.';
        btnSpeakText.disabled = true;
        btnCopyText.disabled = true;
        btnClearOutput.disabled = true;
    });
});