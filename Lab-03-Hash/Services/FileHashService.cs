
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace БПтД_ЛБ_3.Services
{
    public class FileHashService
    {
        // Обчислення хешу файлу для заданої довжини
        public async Task<byte> ComputeFileHashAsync(
            string filePath, int outputBits)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Файл не знайдено.", filePath);

            byte[] fileData = await File.ReadAllBytesAsync(filePath);

            return CustomHash.ComputeHash(fileData, outputBits);
        }

        // Обчислення хешів файлу для всіх доступних довжин
        public async Task<Dictionary<int, byte>> ComputeAllFileHashesAsync(
            string filePath)
        {
            var results = new Dictionary<int, byte>();

            int[] hashLengths = { 2, 4, 8 };

            foreach (int bits in hashLengths)
            {
                byte hash = await ComputeFileHashAsync(filePath, bits);
                results.Add(bits, hash);
            }

            return results;
        }

        // Формування результатів у зручному текстовому вигляді
        public async Task<Dictionary<int, string>> GetFormattedHashesAsync(
            string filePath)
        {
            var hashes = await ComputeAllFileHashesAsync(filePath);
            var results = new Dictionary<int, string>();

            foreach (var item in hashes)
            {
                int bits = item.Key;
                byte hash = item.Value;

                results.Add(
                    bits,
                    CustomHash.ToBinary(hash, bits)
                );
            }

            return results;
        }
    }
}
