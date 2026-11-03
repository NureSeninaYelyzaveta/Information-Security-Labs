using System;

namespace БПтД_ЛБ_1.DES
{
    public static class KeyValidator
    {
        // Чотири стандартні слабкі ключі DES
        private static readonly string[] WeakKeysHex =
        {
            "0101010101010101",
            "FEFEFEFEFEFEFEFE",
            "E0E0E0E0F1F1F1F1",
            "1F1F1F1F0E0E0E0E"
        };

        // Таблиця перестановки PC-1
        private static readonly int[] PC1 =
        {
            57, 49, 41, 33, 25, 17, 9,
            1, 58, 50, 42, 34, 26, 18,
            10, 2, 59, 51, 43, 35, 27,
            19, 11, 3, 60, 52, 44, 36,
            63, 55, 47, 39, 31, 23, 15,
            7, 62, 54, 46, 38, 30, 22,
            14, 6, 61, 53, 45, 37, 29,
            21, 13, 5, 28, 20, 12, 4
        };

        // Перевірка належності ключа до слабких ключів DES
        public static bool IsWeakKey(byte[] key)
        {
            if (key == null || key.Length != 8)
            {
                throw new ArgumentException(
                    "Ключ DES повинен містити рівно 8 байтів."
                );
            }

            // Отримання ефективних 56 бітів ключа
            int[] candidate = ApplyPC1(key);

            // Порівняння з усіма слабкими ключами
            foreach (string weakKeyHex in WeakKeysHex)
            {
                byte[] weakKey = Convert.FromHexString(weakKeyHex);

                int[] weakBits = ApplyPC1(weakKey);

                if (AreEqual(candidate, weakBits))
                {
                    return true;
                }
            }

            return false;
        }

        // Перевірка можливості використання ключа
        public static void ValidateKey(byte[] key)
        {
            if (key == null || key.Length != 8)
            {
                throw new ArgumentException(
                    "Ключ DES повинен містити рівно 8 байтів."
                );
            }

            if (IsWeakKey(key))
            {
                throw new ArgumentException(
                    "Використання слабкого ключа DES заборонено. " +
                    "Будь ласка, введіть інший ключ."
                );
            }
        }

        // Перетворення байтів на біти
        private static int[] BytesToBits(byte[] bytes)
        {
            int[] bits = new int[bytes.Length * 8];

            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    bits[i * 8 + j] =
                        (bytes[i] >> (7 - j)) & 1;
                }
            }

            return bits;
        }

        // Виконання перестановки PC-1
        private static int[] ApplyPC1(byte[] key)
        {
            int[] bits = BytesToBits(key);
            int[] result = new int[PC1.Length];

            for (int i = 0; i < PC1.Length; i++)
            {
                result[i] = bits[PC1[i] - 1];
            }

            return result;
        }

        // Порівняння двох масивів бітів
        private static bool AreEqual(int[] first, int[] second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            for (int i = 0; i < first.Length; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
