const language = document.querySelector('#language');
const text = document.querySelector('#text');
const status = document.querySelector('#status');
const listen = document.querySelector('#listen');
const stopListen = document.querySelector('#stopListen');
const speak = document.querySelector('#speak');
const stopSpeech = document.querySelector('#stopSpeech');
const Recognition = window.SpeechRecognition || window.webkitSpeechRecognition;
let listening = false;
let speechVersion = 0;

if (Recognition) {
    const recognition = new Recognition();
    recognition.continuous = true;
    recognition.onstart = () => { status.textContent = 'Dinleniyor…'; };
    recognition.onresult = event => {
        for (let index = event.resultIndex; index < event.results.length; index++) {
            const result = event.results[index];
            if (result.isFinal) text.value = [text.value.trim(), result[0].transcript.trim()]
                .filter(Boolean).join(' ').slice(0, text.maxLength);
        }
    };
    recognition.onerror = event => { status.textContent = `Tanıma hatası (${event.error}).`; };
    recognition.onend = () => {
        listening = false;
        listen.disabled = false;
        stopListen.disabled = true;
        if (status.textContent === 'Dinleniyor…') status.textContent = 'Dinleme tamamlandı.';
    };
    listen.onclick = () => {
        speechVersion++;
        window.speechSynthesis?.cancel();
        recognition.lang = language.value;
        try {
            recognition.start();
            listening = true;
            listen.disabled = true;
            stopListen.disabled = false;
        } catch {
            status.textContent = 'Dinleme başlatılamadı.';
        }
    };
    stopListen.onclick = () => recognition.stop();
} else {
    listen.disabled = true;
    status.textContent = 'Bu tarayıcı konuşma tanımayı desteklemiyor.';
}
if (!window.speechSynthesis) {
    speak.disabled = true;
    stopSpeech.disabled = true;
}
speak.onclick = async () => {
    if (listening) {
        status.textContent = 'Seslendirmek için dinlemeyi durdurun.';
        return;
    }
    if (!text.value.trim()) {
        status.textContent = 'Seslendirmek için metin girin.';
        return;
    }
    const version = ++speechVersion;
    try {
        const response = await fetch('/speech', {
            method: 'POST',
            headers: {'Content-Type': 'application/json'},
            body: JSON.stringify({text: text.value, language: language.value})
        });
        if (!response.ok) throw new Error();
        const checked = await response.json();
        if (version !== speechVersion) return;
        speechSynthesis.cancel();
        const utterance = new SpeechSynthesisUtterance(checked.text);
        utterance.lang = checked.language;
        utterance.onstart = () => {
            if (version === speechVersion) status.textContent = 'Seslendiriliyor…';
        };
        utterance.onend = () => {
            if (version === speechVersion) status.textContent = 'Seslendirme tamamlandı.';
        };
        utterance.onerror = event => {
            if (version === speechVersion) status.textContent = `Seslendirme hatası (${event.error}).`;
        };
        speechSynthesis.speak(utterance);
    } catch {
        if (version === speechVersion) status.textContent = 'Metin seslendirme için hazırlanamadı.';
    }
};
stopSpeech.onclick = () => {
    speechVersion++;
    speechSynthesis.cancel();
    status.textContent = 'Seslendirme durduruldu.';
};
