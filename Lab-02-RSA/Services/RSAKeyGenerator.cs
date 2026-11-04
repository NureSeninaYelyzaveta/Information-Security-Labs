using System;
using System.Numerics;

namespace БПтД_ЛБ_2.Services
{
    public class RSAKeyGenerator
    {
        private readonly Random random = new Random();

        // Генерація простого числа
        public BigInteger GeneratePrime(int min, int max)
        {
            while (true)
            {
                int number = random.Next(min, max);

                if (IsPrime(number))
                {
                    return number;
                }
            }
        }

        // Перевірка простого числа
        public bool IsPrime(BigInteger number)
        {
            if (number < 2)
                return false;

            for (BigInteger i = 2; i * i <= number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        // Обчислення функції Ейлера
        public BigInteger CalculateEuler(BigInteger p, BigInteger q)
        {
            return (p - 1) * (q - 1);
        }

        // Обчислення найбільшого спільного дільника
        public BigInteger GCD(BigInteger a, BigInteger b)
        {
            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }

            return BigInteger.Abs(a);
        }

        // Пошук відкритого показника E
        public BigInteger GenerateE(BigInteger phi)
        {
            for (BigInteger e = 3; e < phi; e += 2)
            {
                if (GCD(e, phi) == 1)
                    return e;
            }

            throw new Exception("Не вдалося знайти відкритий ключ.");
        }

        // Обчислення закритого показника D
        public BigInteger ModInverse(BigInteger e, BigInteger phi)
        {
            BigInteger oldR = e;
            BigInteger r = phi;

            BigInteger oldS = 1;
            BigInteger s = 0;

            while (r != 0)
            {
                BigInteger quotient = oldR / r;

                BigInteger tempR = r;
                r = oldR - quotient * r;
                oldR = tempR;

                BigInteger tempS = s;
                s = oldS - quotient * s;
                oldS = tempS;
            }

            if (oldR != 1)
                throw new Exception("Обернений елемент не існує.");

            return (oldS % phi + phi) % phi;
        }
    }
}
