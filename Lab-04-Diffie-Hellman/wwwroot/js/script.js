// Налаштування та змінні

const Q = 23n;
const A = 5n;

let connection = null;
let currentUser = null;
let privateKey = null;
let selectedUser = null;
let sharedKey = null;

let users = [];
const conversations = new Map();

// Елементи інтерфейсу
const loginScreen = document.getElementById("loginScreen");
const chatScreen = document.getElementById("chatScreen");
const loginForm = document.getElementById("loginForm");
const usernameInput = document.getElementById("usernameInput");

const usersList = document.getElementById("usersList");
const usersCount = document.getElementById("usersCount");

const myUsername = document.getElementById("myUsername");
const myAvatar = document.getElementById("myAvatar");

const chatTitle = document.getElementById("chatTitle");
const chatSubtitle = document.getElementById("chatSubtitle");

const messagesList = document.getElementById("messagesList");
const messagesContainer = document.getElementById("messagesContainer");
const welcomeMessage = document.getElementById("welcomeMessage");

const messageForm = document.getElementById("messageForm");
const messageInput = document.getElementById("messageInput");
const sendButton = document.getElementById("sendButton");

const connectionStatus = document.getElementById("connectionStatus");
const logoutButton = document.getElementById("logoutButton");
const toast = document.getElementById("toast");

// Допоміжні функції

// Піднесення числа до степеня за модулем
function modPow(base, exponent, modulus) {
    let result = 1n;

    base %= modulus;

    while (exponent > 0n) {
        if (exponent % 2n === 1n) {
            result = (result * base) % modulus;
        }

        exponent /= 2n;
        base = (base * base) % modulus;
    }

    return result;
}

// Перетворення BigInt у масив байтів
function bigIntToBytes(value) {
    const bytes = [];

    do {
        bytes.unshift(Number(value & 255n));
        value >>= 8n;
    } while (value > 0n);

    return new Uint8Array(bytes);
}

// Перетворення масиву байтів у Base64
function toBase64(bytes) {
    let binary = "";

    for (const byte of bytes) {
        binary += String.fromCharCode(byte);
    }

    return btoa(binary);
}

// Перетворення Base64 у масив байтів
function fromBase64(value) {
    const binary = atob(value);

    const bytes = new Uint8Array(binary.length);

    for (let i = 0; i < binary.length; i++) {
        bytes[i] = binary.charCodeAt(i);
    }

    return bytes;
}

// Відображення повідомлення про помилку
function showToast(message) {
    toast.textContent = message;
    toast.classList.add("show");

    setTimeout(() => {
        toast.classList.remove("show");
    }, 3000);
}

// Алгоритм Діффі — Геллмана

// Обчислення спільного секрету
async function deriveSharedKey(otherPublicKey) {
    if (!privateKey || !otherPublicKey) {
        throw new Error("Відсутні ключі для обміну.");
    }

    const publicKey = BigInt(otherPublicKey);

    if (publicKey < 2n || publicKey >= Q) {
        throw new Error("Некоректний відкритий ключ.");
    }

    // K = Y^X mod Q
    const sharedSecret = modPow(
        publicKey,
        BigInt(privateKey),
        Q
    );

    // Отримання байтів спільного секрету
    const secretBytes = bigIntToBytes(sharedSecret);

    // Формування 256-бітного ключа AES
    const hash = await crypto.subtle.digest(
        "SHA-256",
        secretBytes
    );

    return await crypto.subtle.importKey(
        "raw",
        hash,
        { name: "AES-GCM" },
        false,
        ["encrypt", "decrypt"]
    );
}

// Шифрування AES-GCM

async function encryptMessage(message, key) {
    const encoder = new TextEncoder();

    const plainBytes = encoder.encode(message);

    // Генерація випадкового 96-бітного nonce
    const nonce = crypto.getRandomValues(
        new Uint8Array(12)
    );

    const encrypted = new Uint8Array(
        await crypto.subtle.encrypt(
            {
                name: "AES-GCM",
                iv: nonce,
                tagLength: 128
            },
            key,
            plainBytes
        )
    );

    // Web Crypto повертає ciphertext разом із tag
    const cipherText = encrypted.slice(0, -16);
    const tag = encrypted.slice(-16);

    return {
        cipherText: toBase64(cipherText),
        nonce: toBase64(nonce),
        tag: toBase64(tag)
    };
}

// Розшифрування AES-GCM

async function decryptMessage(message, key) {
    const cipherText = fromBase64(message.cipherText);
    const nonce = fromBase64(message.nonce);
    const tag = fromBase64(message.tag);

    // Об'єднання ciphertext та tag
    const encrypted = new Uint8Array(
        cipherText.length + tag.length
    );

    encrypted.set(cipherText);
    encrypted.set(tag, cipherText.length);

    const decrypted = await crypto.subtle.decrypt(
        {
            name: "AES-GCM",
            iv: nonce,
            tagLength: 128
        },
        key,
        encrypted
    );

    return new TextDecoder().decode(decrypted);
}

// ==========================================
// Робота з користувачами
// ==========================================

function updateUsersList() {
    usersList.innerHTML = "";

    const otherUsers = users.filter(
        user => user.id !== currentUser.id
    );

    usersCount.textContent = otherUsers.length;

    if (otherUsers.length === 0) {
        const empty = document.createElement("p");

        empty.className = "empty-users";
        empty.textContent = "Поки немає інших учасників";

        usersList.appendChild(empty);
        return;
    }

    otherUsers.forEach(user => {
        const button = document.createElement("button");

        button.className = "user-item";

        if (selectedUser && selectedUser.id === user.id) {
            button.classList.add("active");
        }

        const avatar = document.createElement("div");
        avatar.className = "user-avatar";
        avatar.textContent = user.username.charAt(0).toUpperCase();

        const details = document.createElement("div");
        details.className = "user-details";

        const name = document.createElement("strong");
        name.textContent = user.username;

        const status = document.createElement("small");
        status.textContent = "У мережі";

        details.appendChild(name);
        details.appendChild(status);

        button.appendChild(avatar);
        button.appendChild(details);

        button.addEventListener("click", () => {
            selectUser(user);
        });

        usersList.appendChild(button);
    });
}

// Вибір співрозмовника
async function selectUser(user) {
    selectedUser = user;

    try {
        sharedKey = await deriveSharedKey(user.publicKey);

        chatTitle.textContent = user.username;
        chatSubtitle.textContent = "Захищена переписка";

        messageInput.disabled = false;
        sendButton.disabled = false;

        welcomeMessage.classList.add("hidden");

        updateUsersList();
        renderConversation(user.id);

        messageInput.focus();
    } catch (error) {
        showToast("Не вдалося встановити спільний ключ.");
        console.error(error);
    }
}

// ==========================================
// Відображення повідомлень
// ==========================================

function addMessage(message, text, isOwn) {
    const messageElement = document.createElement("div");

    messageElement.className = isOwn
        ? "message own"
        : "message other";

    const author = document.createElement("span");
    author.className = "message-author";
    author.textContent = message.sender;

    const content = document.createElement("div");
    content.className = "message-content";
    content.textContent = text;

    const time = document.createElement("span");
    time.className = "message-time";

    time.textContent = new Date(
        message.sentAt
    ).toLocaleTimeString("uk-UA", {
        hour: "2-digit",
        minute: "2-digit"
    });

    messageElement.appendChild(author);
    messageElement.appendChild(content);
    messageElement.appendChild(time);

    messagesList.appendChild(messageElement);

    messagesContainer.scrollTop =
        messagesContainer.scrollHeight;
}

// Відображення історії поточної переписки
function renderConversation(userId) {
    messagesList.innerHTML = "";

    const conversation = conversations.get(userId) || [];

    conversation.forEach(item => {
        addMessage(
            item.message,
            item.text,
            item.isOwn
        );
    });
}

// Збереження повідомлення у локальній історії
function saveMessage(userId, message, text, isOwn) {
    if (!conversations.has(userId)) {
        conversations.set(userId, []);
    }

    conversations.get(userId).push({
        message,
        text,
        isOwn
    });

    if (selectedUser && selectedUser.id === userId) {
        addMessage(message, text, isOwn);
    }
}

// ==========================================
// Підключення до SignalR
// ==========================================

async function connectToChat(username) {
    if (typeof signalR === "undefined") {
        throw new Error("Бібліотеку SignalR не завантажено.");
    }

    connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    // Новий користувач підключився
    connection.on("UserJoined", user => {
        if (user.id === currentUser.id) return;

        if (!users.some(item => item.id === user.id)) {
            users.push(user);
        }

        updateUsersList();

        showToast(`${user.username} приєднався до чату.`);
    });

    // Користувач відключився
    connection.on("UserLeft", userId => {
        users = users.filter(user => user.id !== userId);

        if (selectedUser && selectedUser.id === userId) {
            selectedUser = null;
            sharedKey = null;

            chatTitle.textContent = "Оберіть співрозмовника";
            chatSubtitle.textContent =
                "Користувач відключився";

            messageInput.disabled = true;
            sendButton.disabled = true;

            messagesList.innerHTML = "";
            welcomeMessage.classList.remove("hidden");
        }

        updateUsersList();
    });

    // Отримання повідомлення
    connection.on("ReceiveMessage", async message => {
        try {
            const sender = users.find(
                user => user.id === message.senderId
            );

            if (!sender) {
                throw new Error("Відправника не знайдено.");
            }

            const key = await deriveSharedKey(sender.publicKey);

            const text = await decryptMessage(message, key);

            saveMessage(
                message.senderId,
                message,
                text,
                false
            );
        } catch (error) {
            console.error("Помилка розшифрування:", error);
            showToast("Не вдалося розшифрувати повідомлення.");
        }
    });

    // Підтвердження надсилання власного повідомлення
    connection.on("MessageSent", async message => {
        try {
            const text = await decryptMessage(message, sharedKey);

            saveMessage(
                message.receiverId,
                message,
                text,
                true
            );
        } catch (error) {
            console.error(error);
            showToast("Помилка обробки відправленого повідомлення.");
        }
    });

    connection.onreconnecting(() => {
        connectionStatus.innerHTML =
            '<span class="status-dot"></span><span>Відновлення...</span>';
    });

    connection.onreconnected(() => {
        connectionStatus.innerHTML =
            '<span class="status-dot"></span><span>Підключено</span>';

        showToast("З'єднання відновлено.");
    });

    connection.onclose(() => {
        connectionStatus.innerHTML =
            '<span class="status-dot"></span><span>Відключено</span>';
    });

    // Встановлення з'єднання
    await connection.start();

    // Реєстрація користувача на сервері
    const result = await connection.invoke(
        "RegisterUser",
        username
    );

    currentUser = result.user;
    privateKey = result.privateKey;

    users = result.users || [];

    myUsername.textContent = currentUser.username;

    myAvatar.textContent =
        currentUser.username.charAt(0).toUpperCase();

    connectionStatus.innerHTML =
        '<span class="status-dot"></span><span>Підключено</span>';

    updateUsersList();

    loginScreen.classList.add("hidden");
    chatScreen.classList.remove("hidden");
}

// ==========================================
// Надсилання повідомлень
// ==========================================

messageForm.addEventListener("submit", async event => {
    event.preventDefault();

    const text = messageInput.value.trim();

    if (!text || !selectedUser || !sharedKey) {
        return;
    }

    try {
        sendButton.disabled = true;

        // Шифрування повідомлення
        const encrypted = await encryptMessage(
            text,
            sharedKey
        );

        // Надсилання зашифрованих даних через SignalR
        await connection.invoke(
            "SendMessage",
            selectedUser.id,
            encrypted.cipherText,
            encrypted.nonce,
            encrypted.tag
        );

        messageInput.value = "";
    } catch (error) {
        console.error(error);
        showToast("Не вдалося надіслати повідомлення.");
    } finally {
        sendButton.disabled = !selectedUser;
    }
});

// ==========================================
// Вхід до чату
// ==========================================

loginForm.addEventListener("submit", async event => {
    event.preventDefault();

    const username = usernameInput.value.trim();

    if (!username) {
        showToast("Введіть ім'я користувача.");
        return;
    }

    try {
        await connectToChat(username);
    } catch (error) {
        console.error(error);
        showToast("Не вдалося підключитися до сервера.");

        if (connection) {
            await connection.stop();
            connection = null;
        }
    }
});

// ==========================================
// Вихід із чату
// ==========================================

logoutButton.addEventListener("click", async () => {
    try {
        if (connection) {
            await connection.stop();
        }
    } catch (error) {
        console.error(error);
    }

    connection = null;
    currentUser = null;
    privateKey = null;
    selectedUser = null;
    sharedKey = null;

    users = [];
    conversations.clear();

    messagesList.innerHTML = "";
    messageInput.value = "";
    messageInput.disabled = true;
    sendButton.disabled = true;

    chatTitle.textContent = "Оберіть співрозмовника";
    chatSubtitle.textContent =
        "Виберіть користувача зі списку учасників";

    loginForm.reset();

    chatScreen.classList.add("hidden");
    loginScreen.classList.remove("hidden");
});

