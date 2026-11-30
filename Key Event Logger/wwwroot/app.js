const record = document.querySelector('#record');
const pad = document.querySelector('#pad');
const table = document.querySelector('#events');
const status = document.querySelector('#status');
let recording = false;
let generation = 0;
let queue = Promise.resolve();
let pending = 0;

record.onclick = () => {
    recording = !recording;
    record.textContent = recording ? 'Duraklat' : 'Kaydı başlat';
    status.textContent = recording ? 'Kayıt etkin.' : 'Kayıt duraklatıldı.';
    if (recording) pad.focus();
};
document.querySelector('#clear').onclick = () => {
    generation++;
    table.replaceChildren();
};
function capture(event) {
    if (!recording || !event.code || event.code === 'Tab' || pending >= 100) return;
    event.preventDefault();
    const batch = generation;
    const payload = {kind: event.type, code: event.code, repeat: event.repeat};
    pending++;
    queue = queue.then(async () => {
        if (batch !== generation) return;
        const response = await fetch('/event', {
            method: 'POST', headers: {'Content-Type': 'application/json'}, body: JSON.stringify(payload)
        });
        if (!response.ok) throw new Error();
        const key = await response.json();
        if (batch !== generation) return;
        const row = table.insertRow(0);
        for (const value of [new Date(key.at).toLocaleTimeString('tr'), key.kind, key.code, key.repeat ? 'Evet' : 'Hayır'])
            row.insertCell().textContent = value;
        if (table.rows.length > 100) table.deleteRow(-1);
    }).catch(() => { status.textContent = 'Olay kaydedilemedi.'; }).finally(() => { pending--; });
}
pad.addEventListener('keydown', capture);
pad.addEventListener('keyup', capture);
