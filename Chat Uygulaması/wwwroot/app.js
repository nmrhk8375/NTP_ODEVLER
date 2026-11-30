const join = document.querySelector('#join');
const compose = document.querySelector('#compose');
const room = document.querySelector('#room');
const list = document.querySelector('#messages');
const status = document.querySelector('#status');
const nickname = document.querySelector('#nickname');
const message = document.querySelector('#message');
const separator = String.fromCharCode(30);
let socket;
let nextId = 0;
const pending = new Map();

function transmit(payload) {
    socket.send(JSON.stringify(payload) + separator);
}
async function invoke(target, argument) {
    const invocationId = String(++nextId);
    const completion = new Promise(resolve => pending.set(invocationId, resolve));
    try {
        transmit({type: 1, invocationId, target, arguments: [argument]});
        const error = await completion;
        if (error) throw new Error(error);
    } finally {
        pending.delete(invocationId);
    }
}
join.onsubmit = event => {
    event.preventDefault();
    if (socket && socket.readyState < WebSocket.CLOSING) return;
    const name = nickname.value.trim();
    if (!name) return;
    status.textContent = 'Bağlanıyor…';
    socket = new WebSocket(`${location.protocol === 'https:' ? 'wss' : 'ws'}://${location.host}/chat`);
    socket.onopen = () => transmit({protocol: 'json', version: 1});
    socket.onclose = () => {
        join.hidden = false;
        room.hidden = true;
        status.textContent = 'Bağlantı kapandı. Yeniden katılabilirsiniz.';
        for (const complete of pending.values()) complete('Bağlantı kapandı.');
        pending.clear();
    };
    socket.onmessage = async event => {
        for (const frame of event.data.split(separator).filter(Boolean)) {
            const response = JSON.parse(frame);
            if (!response.type) {
                try {
                    if (response.error) throw new Error(response.error);
                    list.replaceChildren();
                    await invoke('Join', name);
                    join.hidden = true;
                    room.hidden = false;
                    status.textContent = `${name} olarak bağlandınız.`;
                    message.focus();
                } catch {
                    socket.close();
                }
            }
            if (response.type === 3) pending.get(response.invocationId)?.(response.error);
            if (response.type === 1 && response.target === 'Message') {
                const [author, body, at] = response.arguments;
                const item = document.createElement('li');
                item.textContent = `${new Date(at).toLocaleTimeString('tr')} · ${author} — ${body}`;
                list.append(item);
                if (list.children.length > 100) list.firstElementChild.remove();
            }
            if (response.type === 6) transmit({type: 6});
            if (response.type === 7) socket.close();
        }
    };
};
compose.onsubmit = async event => {
    event.preventDefault();
    const body = message.value.trim();
    if (room.hidden || !body) return;
    message.value = '';
    try {
        await invoke('Send', body);
    } catch {
        if (!message.value) message.value = body;
        status.textContent = 'Mesaj gönderilemedi.';
    }
};
