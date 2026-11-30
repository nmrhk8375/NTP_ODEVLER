const field = document.querySelector('#field');
const drawing = field.getContext('2d');
const status = document.querySelector('#status');
const score = document.querySelector('#score');
const socket = new WebSocket(`${location.protocol === 'https:' ? 'wss' : 'ws'}://${location.host}/game`);
let flap = false;
let ready = false;

socket.onmessage = event => {
    const round = JSON.parse(event.data);
    drawing.fillStyle = '#d9ebeb';
    drawing.fillRect(0, 0, 760, 360);
    drawing.fillStyle = '#b3d2cd';
    for (let index = 0; index < 8; index++) {
        drawing.beginPath();
        drawing.moveTo(index * 110 - 35, 360);
        drawing.lineTo(index * 110 + 40, 245 + index % 3 * 18);
        drawing.lineTo(index * 110 + 136, 360);
        drawing.fill();
    }
    drawing.fillStyle = '#37566c';
    for (const gate of round.Gates) {
        drawing.fillRect(gate.X, 0, 34, gate.Gap - 77);
        drawing.fillRect(gate.X, gate.Gap + 77, 34, 360 - gate.Gap - 77);
    }
    const y = Math.max(13, Math.min(347, round.Y));
    drawing.fillStyle = '#b54935';
    drawing.beginPath();
    drawing.ellipse(140, y, 15, 12, -.15, 0, Math.PI * 2);
    drawing.fill();
    drawing.fillStyle = '#ffd589';
    drawing.beginPath();
    drawing.ellipse(131, y + 2, 8, 5, -.4, 0, Math.PI * 2);
    drawing.fill();
    drawing.fillRect(153, y, 6, 3);
    drawing.fillStyle = '#fff';
    drawing.fillRect(145, y - 5, 3, 3);
    score.textContent = `Puan ${round.Score}`;
    if (status.textContent !== round.Status) status.textContent = round.Status;
    ready = true;
};
socket.onclose = () => { status.textContent = 'Bağlantı kapandı. Sayfayı yenileyin.'; };
setInterval(() => {
    if (!ready || socket.readyState !== WebSocket.OPEN) return;
    ready = false;
    socket.send(flap ? '1' : '0');
    flap = false;
}, 20);
field.onpointerdown = () => { flap = true; };
document.onkeydown = event => {
    if (event.code !== 'Space') return;
    event.preventDefault();
    if (!event.repeat) flap = true;
};
