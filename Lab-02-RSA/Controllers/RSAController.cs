using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using БПтД_ЛБ_2.Models;
using БПтД_ЛБ_2.Services;

namespace БПтД_ЛБ_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RSAController : ControllerBase
    {
        private readonly RSAKeyGenerator keyGenerator;
        private readonly RSAAlgorithm algorithm;

        // Ключі зберігаються на сервері між запитами
        private static BigInteger n;
        private static BigInteger e;
        private static BigInteger d;
        private static bool keysGenerated = false;

        public RSAController()
        {
            keyGenerator = new RSAKeyGenerator();
            algorithm = new RSAAlgorithm();
        }

        // Генерація пари ключів RSA
        [HttpGet("generate")]
        public IActionResult GenerateKeys()
        {
            try
            {
                BigInteger p;
                BigInteger q;

                do
                {
                    p = keyGenerator.GeneratePrime(100, 300);
                    q = keyGenerator.GeneratePrime(100, 300);
                }
                while (p == q);

                n = p * q;

                BigInteger phi =
                    keyGenerator.CalculateEuler(p, q);

                e = keyGenerator.GenerateE(phi);

                d = keyGenerator.ModInverse(e, phi);

                keysGenerated = true;

                return Ok(new
                {
                    Message = "Ключі RSA успішно згенеровано.",
                    PublicKey = new
                    {
                        E = e.ToString(),
                        N = n.ToString()
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = ex.Message
                });
            }
        }

        // Шифрування тексту
        [HttpPost("encrypt")]
        public IActionResult Encrypt([FromBody] EncryptRequest request)
        {
            try
            {
                if (!keysGenerated)
                    return BadRequest(new
                    {
                        Error = "Спочатку необхідно згенерувати ключі."
                    });

                if (string.IsNullOrWhiteSpace(request.Text))
                    return BadRequest(new
                    {
                        Error = "Введіть текст для шифрування."
                    });

                string cipherText = algorithm.EncryptText(
                    request.Text,
                    e,
                    n
                );

                return Ok(new
                {
                    Message = "Шифрування виконано успішно.",
                    CipherText = cipherText
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = ex.Message
                });
            }
        }

        // Розшифрування тексту
        [HttpPost("decrypt")]
        public IActionResult Decrypt([FromBody] DecryptRequest request)
        {
            try
            {
                if (!keysGenerated)
                    return BadRequest(new
                    {
                        Error = "Спочатку необхідно згенерувати ключі."
                    });

                if (string.IsNullOrWhiteSpace(request.CipherText))
                    return BadRequest(new
                    {
                        Error = "Введіть шифротекст для розшифрування."
                    });

                string decryptedText = algorithm.DecryptText(
                    request.CipherText,
                    d,
                    n
                );

                return Ok(new
                {
                    Message = "Розшифрування виконано успішно.",
                    DecryptedText = decryptedText
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = ex.Message
                });
            }
        }
    }
}
