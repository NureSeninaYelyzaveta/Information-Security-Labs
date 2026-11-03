
using System;
using System.Drawing;
using System.Windows.Forms;

namespace БПтД_ЛБ_1
{
    public partial class Form1 : Form
    {
        private TextBox txtInput;
        private TextBox txtKey;
        private TextBox txtOutput;
        private Label lblKeyStatus;

        private Button btnEncrypt;
        private Button btnDecrypt;
        private Button btnValidate;
        private Button btnCopy;
        private Button btnClear;

        public Form1()
        {
            InitializeComponent();
            CreateInterface();
        }

        // Створення графічного інтерфейсу
        private void CreateInterface()
        {
            Text = "DES — Система шифрування даних";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(940, 760);
            MinimumSize = new Size(820, 700);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            // Заголовок програми
            Label lblTitle = new Label
            {
                Text = "Система шифрування DES",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                Location = new Point(30, 20),
                Size = new Size(850, 45)
            };

            Controls.Add(lblTitle);

            Label lblSubtitle = new Label
            {
                Text = "Шифрування та розшифрування текстових даних",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(33, 70),
                Size = new Size(850, 25)
            };

            Controls.Add(lblSubtitle);

            // Поле введення тексту
            Label lblInput = CreateLabel(
                "Вхідний текст або шифротекст:",
                32, 115, 850, 25
            );

            Controls.Add(lblInput);

            txtInput = new TextBox
            {
                Location = new Point(32, 145),
                Size = new Size(875, 145),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true,
                Font = new Font("Consolas", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Controls.Add(txtInput);

            // Поле введення ключа
            Label lblKey = CreateLabel(
                "Ключ DES (16 шістнадцяткових символів):",
                32, 305, 850, 25
            );

            Controls.Add(lblKey);

            txtKey = new TextBox
            {
                Location = new Point(32, 335),
                Size = new Size(490, 35),
                Font = new Font("Consolas", 12),
                Text = "133457799BBCDFF1",
                BorderStyle = BorderStyle.FixedSingle
            };

            Controls.Add(txtKey);

            // Кнопка перевірки ключа
            btnValidate = CreateButton(
                "Перевірити ключ",
                540, 333, 180, 40,
                Color.FromArgb(71, 85, 105)
            );

            btnValidate.Click += BtnValidate_Click;
            Controls.Add(btnValidate);

            // Повідомлення про стан ключа
            lblKeyStatus = new Label
            {
                Text = "Ключ ще не перевірено",
                Location = new Point(32, 380),
                Size = new Size(850, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray
            };

            Controls.Add(lblKeyStatus);

            // Кнопка шифрування
            btnEncrypt = CreateButton(
                "Зашифрувати",
                32, 420, 200, 45,
                Color.FromArgb(37, 99, 235)
            );

            btnEncrypt.Click += BtnEncrypt_Click;
            Controls.Add(btnEncrypt);

            // Кнопка розшифрування
            btnDecrypt = CreateButton(
                "Розшифрувати",
                245, 420, 200, 45,
                Color.FromArgb(22, 132, 91)
            );

            btnDecrypt.Click += BtnDecrypt_Click;
            Controls.Add(btnDecrypt);

            // Поле результату
            Label lblOutput = CreateLabel(
                "Результат операції:",
                32, 485, 850, 25
            );

            Controls.Add(lblOutput);

            txtOutput = new TextBox
            {
                Location = new Point(32, 515),
                Size = new Size(875, 145),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Controls.Add(txtOutput);

            // Кнопка копіювання результату
            btnCopy = CreateButton(
                "Копіювати результат",
                32, 680, 200, 40,
                Color.FromArgb(71, 85, 105)
            );

            btnCopy.Click += BtnCopy_Click;
            Controls.Add(btnCopy);

            // Кнопка очищення полів
            btnClear = CreateButton(
                "Очистити поля",
                245, 680, 180, 40,
                Color.FromArgb(185, 75, 75)
            );

            btnClear.Click += BtnClear_Click;
            Controls.Add(btnClear);
        }

        // Створення текстового напису
        private Label CreateLabel(
            string text,
            int x,
            int y,
            int width,
            int height)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };
        }

        // Створення кнопки
        private Button CreateButton(
            string text,
            int x,
            int y,
            int width,
            int height,
            Color color)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // Отримання та перевірка ключа
        private byte[] GetValidKey()
        {
            string keyText = txtKey.Text.Trim();

            if (keyText.Length != 16)
            {
                throw new ArgumentException(
                    "Ключ повинен містити рівно 16 шістнадцяткових символів."
                );
            }

            byte[] key;

            try
            {
                key = Convert.FromHexString(keyText);
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Ключ містить недопустимі символи. " +
                    "Використовуйте символи від 0 до 9 та від A до F."
                );
            }

            DES.KeyValidator.ValidateKey(key);

            return key;
        }

        // Перевірка ключа
        private void BtnValidate_Click(object sender, EventArgs e)
        {
            try
            {
                GetValidKey();

                lblKeyStatus.Text = "Ключ допустимий. Можна виконувати операції.";
                lblKeyStatus.ForeColor = Color.FromArgb(22, 132, 91);

                MessageBox.Show(
                    "Ключ успішно перевірено. Його можна використовувати.",
                    "Перевірка ключа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                lblKeyStatus.Text = "Ключ недопустимий: " + ex.Message;
                lblKeyStatus.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Помилка перевірки ключа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Шифрування тексту
        private void BtnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtInput.Text))
                {
                    throw new ArgumentException(
                        "Введіть текст для шифрування."
                    );
                }

                byte[] key = GetValidKey();

                string encrypted =
                    DES.DESTextProcessor.EncryptText(
                        txtInput.Text,
                        key
                    );

                txtOutput.Text = encrypted;

                lblKeyStatus.Text = "Шифрування успішно виконано.";
                lblKeyStatus.ForeColor = Color.FromArgb(22, 132, 91);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка шифрування",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Розшифрування тексту
        private void BtnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    throw new ArgumentException(
                        "Введіть зашифровані дані для розшифрування."
                    );
                }

                byte[] key = GetValidKey();

                string decrypted =
                    DES.DESTextProcessor.DecryptText(
                        txtInput.Text.Trim(),
                        key
                    );

                txtOutput.Text = decrypted;

                lblKeyStatus.Text = "Розшифрування успішно виконано.";
                lblKeyStatus.ForeColor = Color.FromArgb(22, 132, 91);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка розшифрування",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Копіювання результату
        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text))
            {
                MessageBox.Show(
                    "Немає результату для копіювання.",
                    "Повідомлення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            Clipboard.SetText(txtOutput.Text);

            MessageBox.Show(
                "Результат скопійовано.",
                "Копіювання",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Очищення полів
        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();

            lblKeyStatus.Text = "Поля очищено. Введіть нові дані.";
            lblKeyStatus.ForeColor = Color.Gray;
        }

        // Обробник завантаження форми
        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
