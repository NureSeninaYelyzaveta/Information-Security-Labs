
const API_URL = "/api/Hash";

const statusMessage = document.getElementById("statusMessage");

// Показ повідомлень користувачу
function showStatus(message, isError = true) {
    statusMessage.textContent = message;
    statusMessage.classList.remove("hidden");

    statusMessage.style.background = isError ? "#39262a" : "#193b31";
    statusMessage.style.color = isError ? "#ffaaaa" : "#83e6b2";
}

function hideStatus() {
    statusMessage.classList.add("hidden");
}

// Відображення помилки
function handleError(error) {
    console.error(error);
    showStatus(error.message || "Сталася помилка під час виконання запиту.");
}

// Обчислення хешу тексту
document.getElementById("hashTextBtn").addEventListener("click", async () => {
    const text = document.getElementById("inputText").value;
    const outputBits = Number(document.getElementById("textBits").value);
    const result = document.getElementById("textHashResult");
    const hashValue = document.getElementById("textHashValue");
    const hashHex = document.getElementById("textHashHex");
    const button = document.getElementById("hashTextBtn");

    if (!text.trim()) {
        showStatus("Введіть текст для обчислення хешу.");
        return;
    }

    hideStatus();
    button.disabled = true;
    button.textContent = "Обчислення...";

    try {
        const response = await fetch(`${API_URL}/text`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                text: text,
                outputBits: outputBits
            })
        });

        const data = await response.json();

        if (!response.ok) {
            throw new Error(data.message || "Не вдалося обчислити хеш.");
        }

        hashValue.textContent = data.hash;
        hashHex.textContent = data.hexadecimal;
        result.classList.remove("hidden");

    } catch (error) {
        handleError(error);
    } finally {
        button.disabled = false;
        button.textContent = "Обчислити хеш";
    }
});

// Обчислення хешів файлу
document.getElementById("hashFileBtn").addEventListener("click", async () => {
    const fileInput = document.getElementById("fileInput");
    const result = document.getElementById("fileHashResult");
    const list = document.getElementById("fileHashList");
    const button = document.getElementById("hashFileBtn");

    if (!fileInput.files.length) {
        showStatus("Оберіть файл для обчислення хешу.");
        return;
    }

    const formData = new FormData();
    formData.append("file", fileInput.files[0]);

    hideStatus();
    button.disabled = true;
    button.textContent = "Обчислення...";

    try {
        const response = await fetch(`${API_URL}/file`, {
            method: "POST",
            body: formData
        });

        const data = await response.json();

        if (!response.ok) {
            throw new Error(data.message || "Не вдалося обчислити хеш файлу.");
        }

        list.innerHTML = "";

        data.hashes.forEach(item => {
            const row = document.createElement("div");
            row.className = "hash-row";

            const label = document.createElement("span");
            label.textContent = `${item.bits}-бітний хеш`;

            const value = document.createElement("strong");
            value.textContent = item.hash;

            row.appendChild(label);
            row.appendChild(value);
            list.appendChild(row);
        });

        result.classList.remove("hidden");

    } catch (error) {
        handleError(error);
    } finally {
        button.disabled = false;
        button.textContent = "Обчислити хеш файлу";
    }
});

// Пошук колізії
document.getElementById("collisionBtn").addEventListener("click", async () => {
    const text = document.getElementById("collisionText").value;
    const outputBits = Number(document.getElementById("collisionBits").value);
    const maxAttempts = Number(document.getElementById("maxAttempts").value);

    const result = document.getElementById("collisionResult");
    const info = document.getElementById("collisionInfo");
    const button = document.getElementById("collisionBtn");

    if (!text.trim()) {
        showStatus("Введіть початковий текст для пошуку колізії.");
        return;
    }

    if (!Number.isInteger(maxAttempts) || maxAttempts < 1 || maxAttempts > 1000000) {
        showStatus("Кількість спроб має бути від 1 до 1 000 000.");
        return;
    }

    hideStatus();
    button.disabled = true;
    button.textContent = "Пошук колізії...";

    try {
        const response = await fetch(`${API_URL}/collision`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                text: text,
                outputBits: outputBits,
                maxAttempts: maxAttempts
            })
        });

        const data = await response.json();

        if (!response.ok) {
            throw new Error(data.message || "Не вдалося виконати пошук колізії.");
        }

        result.classList.remove("hidden");

        if (data.collisionFound) {
            info.innerHTML = `
                <span class="collision-success">Колізію знайдено!</span>
                <p><strong>Початковий хеш:</strong> ${data.originalHash}</p>
                <p><strong>Хеш змінених даних:</strong> ${data.modifiedHash}</p>
                <p><strong>Кількість спроб:</strong> ${data.attempts}</p>
                <p><strong>Змінені дані (Base64):</strong> ${data.modifiedText}</p>
            `;
        } else {
            info.innerHTML = `
                <span class="collision-error">Колізію не знайдено.</span>
                <p>Виконано спроб: ${data.attempts}</p>
                <p>Збільште кількість спроб або змініть початковий текст.</p>
            `;
        }

    } catch (error) {
        handleError(error);
    } finally {
        button.disabled = false;
        button.textContent = "Знайти колізію";
    }
});




// Пошук колізії для завантаженого файлу
document.getElementById("fileCollisionBtn").addEventListener("click", async () => {
    const fileInput = document.getElementById("fileCollisionInput");
    const outputBits = Number(
        document.getElementById("fileCollisionBits").value
    );
    const maxAttempts = Number(
        document.getElementById("fileCollisionAttempts").value
    );

    const result = document.getElementById("fileCollisionResult");
    const info = document.getElementById("fileCollisionInfo");
    const button = document.getElementById("fileCollisionBtn");

    if (!fileInput.files.length) {
        showStatus("Оберіть файл для пошуку колізії.");
        return;
    }

    if (!Number.isInteger(maxAttempts) ||
        maxAttempts < 1 ||
        maxAttempts > 100000) {
        showStatus("Кількість спроб має бути від 1 до 100000.");
        return;
    }

    const file = fileInput.files[0];

    const formData = new FormData();
    formData.append("file", file);
    formData.append("outputBits", outputBits);
    formData.append("maxAttempts", maxAttempts);

    hideStatus();
    button.disabled = true;
    button.textContent = "Пошук колізії...";

    try {
        const response = await fetch(`${API_URL}/collision/file`, {
            method: "POST",
            body: formData
        });

        const data = await response.json();

        if (!response.ok) {
            throw new Error(data.message || "Помилка пошуку колізії.");
        }

        info.replaceChildren();

        if (data.collisionFound) {
            const success = document.createElement("p");
            success.className = "collision-success";
            success.textContent = "Колізію знайдено!";
            info.appendChild(success);

            const details = [
                `Файл: ${data.fileName}`,
                `Початковий хеш: ${data.originalHash}`,
                `Хеш зміненого файлу: ${data.modifiedHash}`,
                `Кількість спроб: ${data.attempts}`,
                `Новий файл: ${data.modifiedFileName}`
            ];

            details.forEach(text => {
                const paragraph = document.createElement("p");
                paragraph.textContent = text;
                info.appendChild(paragraph);
            });

            // Кнопка завантаження зміненого файлу
            const downloadButton = document.createElement("button");
            downloadButton.className = "button secondary";
            downloadButton.textContent = "Завантажити змінений файл";

            downloadButton.addEventListener("click", () => {
                const binary = atob(data.modifiedFileBase64);
                const bytes = new Uint8Array(binary.length);

                for (let i = 0; i < binary.length; i++) {
                    bytes[i] = binary.charCodeAt(i);
                }

                const blob = new Blob(
                    [bytes],
                    { type: "application/octet-stream" }
                );

                const url = URL.createObjectURL(blob);
                const link = document.createElement("a");

                link.href = url;
                link.download = data.modifiedFileName;

                document.body.appendChild(link);
                link.click();
                link.remove();

                URL.revokeObjectURL(url);
            });

            info.appendChild(downloadButton);

        } else {
            const message = document.createElement("p");
            message.className = "collision-error";
            message.textContent = "Колізію не знайдено.";

            const attempts = document.createElement("p");
            attempts.textContent = `Виконано спроб: ${data.attempts}`;

            info.appendChild(message);
            info.appendChild(attempts);
        }

        result.classList.remove("hidden");

    } catch (error) {
        handleError(error);
    } finally {
        button.disabled = false;
        button.textContent = "Знайти колізію файлу";
    }
});
