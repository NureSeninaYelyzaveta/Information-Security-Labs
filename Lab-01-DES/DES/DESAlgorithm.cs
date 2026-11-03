
using System;

namespace БПтД_ЛБ_1.DES
{
    public class DESAlgorithm
    {
        // Генерація 16 раундових ключів
        public static int[][] GenerateRoundKeys(byte[] key)
        {
            KeyValidator.ValidateKey(key);

            int[] keyBits = BytesToBits(key);
            int[] permutedKey = Permute(keyBits, DESTables.PC1);

            int[] C = new int[28];
            int[] D = new int[28];

            Array.Copy(permutedKey, 0, C, 0, 28);
            Array.Copy(permutedKey, 28, D, 0, 28);

            int[][] roundKeys = new int[16][];

            for (int i = 0; i < 16; i++)
            {
                C = LeftShift(C, DESTables.Shifts[i]);
                D = LeftShift(D, DESTables.Shifts[i]);

                int[] combined = new int[56];

                Array.Copy(C, 0, combined, 0, 28);
                Array.Copy(D, 0, combined, 28, 28);

                roundKeys[i] = Permute(combined, DESTables.PC2);
            }

            return roundKeys;
        }

        // Функція шифрування f
        public static int[] FeistelFunction(int[] right, int[] roundKey)
        {
            if (right == null || right.Length != 32)
                throw new ArgumentException(
                    "Права частина повинна містити 32 біти."
                );

            if (roundKey == null || roundKey.Length != 48)
                throw new ArgumentException(
                    "Раундовий ключ повинен містити 48 бітів."
                );

            int[] expanded = Permute(right, DESTables.E);
            int[] mixed = XOR(expanded, roundKey);

            int[] substituted = new int[32];

            for (int i = 0; i < 8; i++)
            {
                int[] block = new int[6];
                Array.Copy(mixed, i * 6, block, 0, 6);

                int row = block[0] * 2 + block[5];

                int column =
                    block[1] * 8 +
                    block[2] * 4 +
                    block[3] * 2 +
                    block[4];

                int value = DESTables.SBoxes[i, row, column];

                for (int j = 0; j < 4; j++)
                {
                    substituted[i * 4 + j] =
                        (value >> (3 - j)) & 1;
                }
            }

            return Permute(substituted, DESTables.P);
        }

        // Шифрування одного 64-бітового блоку
        public static byte[] EncryptBlock(byte[] block, byte[] key)
        {
            ValidateBlock(block);

            int[][] roundKeys = GenerateRoundKeys(key);

            int[] permuted = Permute(
                BytesToBits(block),
                DESTables.IP
            );

            int[] L = new int[32];
            int[] R = new int[32];

            Array.Copy(permuted, 0, L, 0, 32);
            Array.Copy(permuted, 32, R, 0, 32);

            for (int i = 0; i < 16; i++)
            {
                int[] newL = R;
                int[] newR = XOR(
                    L,
                    FeistelFunction(R, roundKeys[i])
                );

                L = newL;
                R = newR;
            }

            int[] combined = new int[64];

            Array.Copy(R, 0, combined, 0, 32);
            Array.Copy(L, 0, combined, 32, 32);

            return BitsToBytes(
                Permute(combined, DESTables.IP_1)
            );
        }

        // Розшифрування одного 64-бітового блоку
        public static byte[] DecryptBlock(byte[] block, byte[] key)
        {
            ValidateBlock(block);

            int[][] roundKeys = GenerateRoundKeys(key);

            int[] permuted = Permute(
                BytesToBits(block),
                DESTables.IP
            );

            int[] L = new int[32];
            int[] R = new int[32];

            Array.Copy(permuted, 0, L, 0, 32);
            Array.Copy(permuted, 32, R, 0, 32);

            // Виконання раундів у зворотному порядку ключів
            for (int i = 15; i >= 0; i--)
            {
                int[] newL = R;

                int[] newR = XOR(
                    L,
                    FeistelFunction(R, roundKeys[i])
                );

                L = newL;
                R = newR;
            }

            // Об'єднання половин у зворотному порядку
            int[] combined = new int[64];

            Array.Copy(R, 0, combined, 0, 32);

            // Виправлено індекс джерела: 0 замість 32
            Array.Copy(L, 0, combined, 32, 32);

            return BitsToBytes(
                Permute(combined, DESTables.IP_1)
            );
        }

        // Перевірка вхідного блоку
        private static void ValidateBlock(byte[] block)
        {
            if (block == null || block.Length != 8)
            {
                throw new ArgumentException(
                    "Вхідний блок повинен містити рівно 8 байтів."
                );
            }
        }

        // Виконання операції XOR
        private static int[] XOR(int[] first, int[] second)
        {
            if (first == null || second == null ||
                first.Length != second.Length)
            {
                throw new ArgumentException(
                    "Довжини масивів повинні збігатися."
                );
            }

            int[] result = new int[first.Length];

            for (int i = 0; i < first.Length; i++)
            {
                result[i] = first[i] ^ second[i];
            }

            return result;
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

        // Перетворення бітів на байти
        private static byte[] BitsToBytes(int[] bits)
        {
            if (bits.Length % 8 != 0)
            {
                throw new ArgumentException(
                    "Кількість бітів повинна бути кратною восьми."
                );
            }

            byte[] bytes = new byte[bits.Length / 8];

            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    bytes[i] = (byte)(
                        (bytes[i] << 1) | bits[i * 8 + j]
                    );
                }
            }

            return bytes;
        }

        // Виконання перестановки
        private static int[] Permute(int[] input, int[] table)
        {
            int[] output = new int[table.Length];

            for (int i = 0; i < table.Length; i++)
            {
                output[i] = input[table[i] - 1];
            }

            return output;
        }

        // Циклічний зсув бітів вліво
        private static int[] LeftShift(int[] bits, int shift)
        {
            int[] result = new int[bits.Length];

            for (int i = 0; i < bits.Length; i++)
            {
                result[i] = bits[(i + shift) % bits.Length];
            }

            return result;
        }
    }
}
