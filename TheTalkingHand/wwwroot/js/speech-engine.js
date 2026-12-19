/**
 * SpeechEngine: Wraps the browser Web Speech API (SpeechSynthesis)
 * for natural client-side text-to-speech playback.
 */
class SpeechEngine {
    constructor() {
        this.isSupported = 'speechSynthesis' in window;
    }

    speak(text, onStart, onEnd, onError) {
        if (!this.isSupported) {
            if (onError) onError('Text-to-speech is not supported in this browser.');
            return;
        }

        if (!text || text.trim() === '' || text === '—') {
            return;
        }

        window.speechSynthesis.cancel();

        const utterance = new SpeechSynthesisUtterance(text);
        utterance.lang = 'en-US';
        utterance.rate = 0.98;
        utterance.pitch = 1.0;

        utterance.onstart = () => { if (onStart) onStart(); };
        utterance.onend = () => { if (onEnd) onEnd(); };
        utterance.onerror = (event) => {
            if (onError) onError(`Speech synthesis error: ${event.error}`);
        };

        window.speechSynthesis.speak(utterance);
    }

    stop() {
        if (this.isSupported) {
            window.speechSynthesis.cancel();
        }
    }
}