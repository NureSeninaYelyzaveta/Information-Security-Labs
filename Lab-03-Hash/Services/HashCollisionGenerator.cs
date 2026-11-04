
using System;
using System.Collections.Generic;
using System.Linq;

namespace БПтД_ЛБ_3.Services
{
    public class HashCollisionGenerator
    {
        public class CollisionResult
        {
            public byte[] OriginalData { get; set; } = Array.Empty<byte>();
            public byte[] ModifiedData { get; set; } = Array.Empty<byte>();
            public byte OriginalHash { get; set; }
            public byte CollisionHash { get; set; }
            public int Attempts { get; set; }
            public bool CollisionFound { get; set; }
        }

        // Автоматичний пошук колізії
        public CollisionResult FindCollision(
            byte[] originalData,
            int outputBits,
            int maxAttempts = 100000)
        {
            if (originalData == null)
                throw new ArgumentNullException(nameof(originalData));

            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                throw new ArgumentException(
                    "Довжина хешу повинна становити 2, 4 або 8 біт.");

            if (maxAttempts <= 0)
                throw new ArgumentException(
                    "Кількість спроб повинна бути більшою за нуль.");

            byte originalHash =
                CustomHash.ComputeHash(originalData, outputBits);

            // Збереження вже перевірених варіантів
            var checkedHashes = new HashSet<string>();

            // Перебір змін останнього байта та додавання нових байтів
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                byte[] modifiedData;

                if (originalData.Length > 0 && attempt <= 255)
                {
                    modifiedData = (byte[])originalData.Clone();

                    int newValue = (originalData[^1] + attempt) % 256;
                    modifiedData[^1] = (byte)newValue;
                }
                else
                {
                    modifiedData = new byte[originalData.Length + 4];

                    Array.Copy(
                        originalData,
                        modifiedData,
                        originalData.Length);

                    uint counter = (uint)attempt;

                    modifiedData[^4] = (byte)(counter >> 24);
                    modifiedData[^3] = (byte)(counter >> 16);
                    modifiedData[^2] = (byte)(counter >> 8);
                    modifiedData[^1] = (byte)counter;
                }

                string dataKey = Convert.ToBase64String(modifiedData);

                if (!checkedHashes.Add(dataKey))
                    continue;

                byte modifiedHash =
                    CustomHash.ComputeHash(modifiedData, outputBits);

                if (modifiedHash == originalHash &&
                    !originalData.SequenceEqual(modifiedData))
                {
                    return new CollisionResult
                    {
                        OriginalData = originalData,
                        ModifiedData = modifiedData,
                        OriginalHash = originalHash,
                        CollisionHash = modifiedHash,
                        Attempts = attempt,
                        CollisionFound = true
                    };
                }
            }

            return new CollisionResult
            {
                OriginalData = originalData,
                OriginalHash = originalHash,
                Attempts = maxAttempts,
                CollisionFound = false
            };
        }
    }
}
