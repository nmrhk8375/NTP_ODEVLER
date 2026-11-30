const photo = document.querySelector('#photo');
const name = document.querySelector('#name');
const preview = document.querySelector('#preview');
const status = document.querySelector('#status');
const enroll = document.querySelector('#enroll');
const save = enroll.querySelector('button');
const predict = document.querySelector('#predict');
let previewUrl;

photo.onchange = () => {
    if (previewUrl) URL.revokeObjectURL(previewUrl);
    const file = photo.files[0];
    preview.hidden = !file;
    if (file) {
        previewUrl = URL.createObjectURL(file);
        preview.src = previewUrl;
    } else {
        preview.removeAttribute('src');
    }
    status.textContent = file ? 'Fotoğraf seçildi.' : 'Hazır.';
};
async function submit(operation) {
    const file = photo.files[0];
    if (!file || file.size > 4 * 1024 * 1024) {
        status.textContent = 'En fazla 4 MB boyutunda bir fotoğraf seçin.';
        return;
    }
    const payload = new FormData();
    payload.set('photo', file);
    if (operation === 'enroll') payload.set('name', name.value.trim());
    photo.disabled = save.disabled = predict.disabled = true;
    status.textContent = 'Fotoğraf işleniyor…';
    try {
        const response = await fetch('/' + operation, {method: 'POST', body: payload});
        const result = await response.json();
        status.textContent = result.message;
    } catch {
        status.textContent = 'Fotoğraf işlenemedi.';
    } finally {
        photo.disabled = save.disabled = predict.disabled = false;
    }
}
enroll.onsubmit = event => { event.preventDefault(); submit('enroll'); };
predict.onclick = () => submit('predict');
