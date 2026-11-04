
using System;
using System.Text;

namespace БПтД_ЛБ_3.Services
{
    public class CustomHash
    {
        // Обчислення хеш-значення для тексту
        public static byte ComputeHash(string text, int outputBits)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            byte[] data = Encoding.UTF8.GetBytes(text);

            return ComputeHash(data, outputBits);
        }

        // Обчислення хеш-значення для масиву байтів
        public static byte ComputeHash(byte[] data, int outputBits)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                throw new ArgumentException(
                    "Довжина хешу повинна становити 2, 4 або 8 біт.");

            uint hash = 2166136261;

            // Обробка кожного байта вхідних даних
            foreach (byte b in data)
            {
                hash ^= b;
                hash *= 16777619;

                hash ^= hash >> 13;
                hash *= 0x85EBCA6B;
            }

            // Додаткове перемішування бітів
            hash ^= hash >> 16;
            hash *= 0x7FEB352D;
            hash ^= hash >> 15;
            hash *= 0x846CA68B;
            hash ^= hash >> 16;

            // Формування результату потрібної довжини
            byte mask = (byte)((1 << outputBits) - 1);

            return (byte)(hash & mask);
        }

        // Представлення хешу у двійковому форматі
        public static string ToBinary(byte hash, int outputBits)
        {
            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                throw new ArgumentException(
                    "Довжина хешу повинна становити 2, 4 або 8 біт.");

            return Convert.ToString(hash, 2).PadLeft(outputBits, '0');
        }

        // Представлення хешу у шістнадцятковому форматі
        public static string ToHex(byte hash, int outputBits)
        {
            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                throw new ArgumentException(
                    "Довжина хешу повинна становити 2, 4 або 8 біт.");

            return hash.ToString("X2");
        }






        public static object AnalyzeAvalanche(byte[] data, int outputBits)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("Дані не можуть бути порожніми.");

            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                throw new ArgumentException(
                    "Довжина хешу має бути 2, 4 або 8 біт.");

            byte originalHash = ComputeHash(data, outputBits);

            int minChangedBits = outputBits;
            int maxChangedBits = 0;
            long totalChangedBits = 0;
            int testedChanges = 0;
            int unchangedHashes = 0;

            // Перевіряємо кожен байт вхідних даних
            for (int i = 0; i < data.Length; i++)
            {
                byte originalByte = data[i];

                // Перевіряємо всі можливі значення байта,
                // крім початкового
                for (int value = 0; value <= 255; value++)
                {
                    if (value == originalByte)
                        continue;

                    byte[] modifiedData = (byte[])data.Clone();
                    modifiedData[i] = (byte)value;

                    byte modifiedHash = ComputeHash(modifiedData, outputBits);

                    int changedBits = System.Numerics.BitOperations.PopCount(
                        (uint)(originalHash ^ modifiedHash));

                    if (changedBits == 0)
                        unchangedHashes++;

                    minChangedBits = Math.Min(minChangedBits, changedBits);
                    maxChangedBits = Math.Max(maxChangedBits, changedBits);

                    totalChangedBits += changedBits;
                    testedChanges++;
                }
            }

            double minPercentage =
                (double)minChangedBits / outputBits * 100;

            double maxPercentage =
                (double)maxChangedBits / outputBits * 100;

            double averagePercentage =
                (double)totalChangedBits / (testedChanges * outputBits) * 100;

            return new
            {
                OutputBits = outputBits,
                TestedChanges = testedChanges,
                MinChangedBits = minChangedBits,
                MaxChangedBits = maxChangedBits,
                MinPercentage = Math.Round(minPercentage, 2),
                MaxPercentage = Math.Round(maxPercentage, 2),
                AveragePercentage = Math.Round(averagePercentage, 2),
                UnchangedHashes = unchangedHashes,
                RequirementPassed = minPercentage >= 30
            };
        }


     }








}



