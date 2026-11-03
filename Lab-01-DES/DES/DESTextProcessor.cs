
using System;
using System.Text;

namespace БПтД_ЛБ_1.DES
{
    public static class DESTextProcessor
    {
        // Кодування тексту з використанням алгоритму DES
        public static string EncryptText(string text, byte[] key)
        {
            if (text == null)
            {
                throw new ArgumentNullException(
                    "Текст для шифрування не може бути відсутнім."
                );
            }

            // Перетворення тексту на масив байтів UTF-8
            byte[] data = Encoding.UTF8.GetBytes(text);

            // Доповнення даних відповідно до PKCS#7
            int paddingLength = 8 - (data.Length % 8);

            byte[] paddedData = new byte[data.Length + paddingLength];

            Array.Copy(data, paddedData, data.Length);

            for (int i = data.Length; i < paddedData.Length; i++)
            {
                paddedData[i] = (byte)paddingLength;
            }

            // Масив для збереження зашифрованих даних
            byte[] encryptedData = new byte[paddedData.Length];

            // Поділ даних на блоки по 8 байтів
            for (int i = 0; i < paddedData.Length; i += 8)
            {
                byte[] block = new byte[8];

                Array.Copy(paddedData, i, block, 0, 8);

                // Шифрування чергового блоку
                byte[] encryptedBlock =
                    DESAlgorithm.EncryptBlock(block, key);

                Array.Copy(
                    encryptedBlock,
                    0,
                    encryptedData,
                    i,
                    8
                );
            }

            // Перетворення результату в шістнадцятковий формат
            return Convert.ToHexString(encryptedData);
        }

        // Розшифрування тексту
        public static string DecryptText(string encryptedHex, byte[] key)
        {
            if (string.IsNullOrEmpty(encryptedHex))
            {
                throw new ArgumentException(
                    "Введіть зашифровані дані."
                );
            }

            // Перетворення шістнадцяткового рядка на байти
            byte[] encryptedData;

            try
            {
                encryptedData = Convert.FromHexString(encryptedHex);
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Зашифровані дані повинні містити лише шістнадцяткові символи."
                );
            }

            // Перевірка довжини зашифрованих даних
            if (encryptedData.Length == 0 ||
                encryptedData.Length % 8 != 0)
            {
                throw new ArgumentException(
                    "Довжина зашифрованих даних повинна бути кратною 8 байтам."
                );
            }

            // Масив для збереження розшифрованих даних
            byte[] decryptedData = new byte[encryptedData.Length];

            // Розшифрування блоків по 8 байтів
            for (int i = 0; i < encryptedData.Length; i += 8)
            {
                byte[] block = new byte[8];

                Array.Copy(encryptedData, i, block, 0, 8);

                // Розшифрування чергового блоку
                byte[] decryptedBlock =
                    DESAlgorithm.DecryptBlock(block, key);

                Array.Copy(
                    decryptedBlock,
                    0,
                    decryptedData,
                    i,
                    8
                );
            }

            // Отримання кількості байтів доповнення
            int paddingLength = decryptedData[decryptedData.Length - 1];

            if (paddingLength < 1 || paddingLength > 8)
            {
                throw new ArgumentException(
                    "Неправильне доповнення розшифрованих даних."
                );
            }

            // Перевірка правильності доповнення PKCS#7
            for (int i = decryptedData.Length - paddingLength;
                 i < decryptedData.Length;
                 i++)
            {
                if (decryptedData[i] != paddingLength)
                {
                    throw new ArgumentException(
                        "Не вдалося перевірити доповнення даних."
                    );
                }
            }

            // Видалення доповнення
            int originalLength = decryptedData.Length - paddingLength;

            byte[] originalData = new byte[originalLength];

            Array.Copy(
                decryptedData,
                0,
                originalData,
                0,
                originalLength
            );

            // Відновлення початкового тексту UTF-8
            try
            {
                return new UTF8Encoding(false, true)
                    .GetString(originalData);
            }
            catch (DecoderFallbackException)
            {
                throw new ArgumentException(
                    "Не вдалося відновити текст. Перевірте ключ і зашифровані дані."
                );
            }
        }
    }
}
