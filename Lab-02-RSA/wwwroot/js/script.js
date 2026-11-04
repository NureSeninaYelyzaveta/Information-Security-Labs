// Отримання елементів інтерфейсу
const generateBtn = document.getElementById("generateBtn");
const encryptBtn = document.getElementById("encryptBtn");
const decryptBtn = document.getElementById("decryptBtn");
const copyBtn = document.getElementById("copyBtn");

const inputText = document.getElementById("inputText");
const cipherText = document.getElementById("cipherText");

const publicE = document.getElementById("publicE");
const publicN = document.getElementById("publicN");

const decryptedText = document.getElementById("decryptedText");
const serverStatus = document.getElementById("serverStatus");
const inputCount = document.getElementById("inputCount");
const cipherCount = document.getElementById("cipherCount");

const notification = document.getElementById("notification");

let notificationTimer = null;

// Відображення повідомлення користувачу
function showNotification(message, isError = false) {
    notification.textContent = message;
    notification.classList.add("show");

    notification.style.borderColor = isError
        ? "#ff5b69"
        : "#36d6e7";

    clearTimeout(notificationTimer);

    notificationTimer = setTimeout(() => {
        notification.classList.remove("show");
    }, 3500);
}

// Зміна стану підключення до сервера
function setServerStatus(isOnline) {
    const dot = document.querySelector(".status-dot");

    if (isOnline) {
        serverStatus.textContent = "Сервер доступний";
        dot.classList.add("online");
        dot.classList.remove("offline");
    } else {
        serverStatus.textContent = "Сервер недоступний";
        dot.classList.remove("online");
        dot.classList.add("offline");
    }
}

// Обробка HTTP-запитів
async function sendRequest(url, method = "GET", data = null) {
    const options = {
        method: method,
        headers: {
            "Content-Type": "application/json"
        }
    };

    if (data !== null) {
        options.body = JSON.stringify(data);
    }

    const response = await fetch(url, options);

    const result = await response.json();

    if (!response.ok) {
        throw new Error(
            result.error || "Під час виконання запиту виникла помилка."
        );
    }

    setServerStatus(true);

    return result;
}

// Генерація ключів RSA
generateBtn.addEventListener("click", async () => {
    generateBtn.disabled = true;
    generateBtn.textContent = "Генерація...";

    try {
        const result = await sendRequest(
            "/api/RSA/generate"
        );

        publicE.textContent = result.publicKey.e;
        publicN.textContent = result.publicKey.n;

        cipherText.value = "";
        decryptedText.innerHTML =
            '<span class="placeholder">Очікування результату розшифрування...</span>';

        cipherCount.textContent = "0 символів";

        showNotification(
            "Пару ключів RSA успішно згенеровано."
        );
    } catch (error) {
        setServerStatus(false);
        showNotification(error.message, true);
    } finally {
        generateBtn.disabled = false;
        generateBtn.innerHTML =
            "<span>⟳</span> Згенерувати ключі";
    }
});

// Шифрування повідомлення
encryptBtn.addEventListener("click", async () => {
    const text = inputText.value;

    if (!text.trim()) {
        showNotification(
            "Введіть текст для шифрування.",
            true
        );
        return;
    }

    if (publicE.textContent === "—") {
        showNotification(
            "Спочатку згенеруйте ключі RSA.",
            true
        );
        return;
    }

    encryptBtn.disabled = true;
    encryptBtn.textContent = "Шифрування...";

    try {
        const result = await sendRequest(
            "/api/RSA/encrypt",
            "POST",
            { text: text }
        );

        cipherText.value = result.cipherText;

        cipherCount.textContent =
            result.cipherText.length + " символів";

        decryptedText.innerHTML =
            '<span class="placeholder">Очікування результату розшифрування...</span>';

        showNotification(
            "Повідомлення успішно зашифровано."
        );
    } catch (error) {
        if (error instanceof TypeError) {
            setServerStatus(false);
        }

        showNotification(error.message, true);
    } finally {
        encryptBtn.disabled = false;
        encryptBtn.innerHTML =
            "<span>⌁</span> Зашифрувати";
    }
});

// Розшифрування повідомлення
decryptBtn.addEventListener("click", async () => {
    const text = cipherText.value.trim();

    if (!text) {
        showNotification(
            "Введіть шифротекст для розшифрування.",
            true
        );
        return;
    }

    if (publicE.textContent === "—") {
        showNotification(
            "Спочатку згенеруйте ключі RSA.",
            true
        );
        return;
    }

    decryptBtn.disabled = true;
    decryptBtn.textContent = "Розшифрування...";

    try {
        const result = await sendRequest(
            "/api/RSA/decrypt",
            "POST",
            { cipherText: text }
        );

        decryptedText.textContent =
            result.decryptedText;

        showNotification(
            "Повідомлення успішно розшифровано."
        );
    } catch (error) {
        if (error instanceof TypeError) {
            setServerStatus(false);
        }

        showNotification(error.message, true);
    } finally {
        decryptBtn.disabled = false;
        decryptBtn.innerHTML =
            "<span>↻</span> Розшифрувати";
    }
});

// Копіювання розшифрованого повідомлення
copyBtn.addEventListener("click", async () => {
    const text = decryptedText.textContent;

    if (
        !text ||
        text.includes("Очікування результату")
    ) {
        showNotification(
            "Немає результату для копіювання.",
            true
        );
        return;
    }

    try {
        await navigator.clipboard.writeText(text);

        showNotification(
            "Результат скопійовано."
        );
    } catch {
        showNotification(
            "Не вдалося скопіювати результат.",
            true
        );
    }
});

// Оновлення лічильника символів вхідного тексту
inputText.addEventListener("input", () => {
    inputCount.textContent =
        inputText.value.length + " символів";
});

// Оновлення лічильника символів шифротексту
cipherText.addEventListener("input", () => {
    cipherCount.textContent =
        cipherText.value.length + " символів";
});

