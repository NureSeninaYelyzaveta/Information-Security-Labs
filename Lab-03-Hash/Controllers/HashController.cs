
using Microsoft.AspNetCore.Mvc;
using System.Text;
using БПтД_ЛБ_3.Models;
using БПтД_ЛБ_3.Services;

namespace БПтД_ЛБ_3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HashController : ControllerBase
    {
        private readonly FileHashService _fileHashService;
        private readonly HashCollisionGenerator _collisionGenerator;

        public HashController(
            FileHashService fileHashService,
            HashCollisionGenerator collisionGenerator)
        {
            _fileHashService = fileHashService;
            _collisionGenerator = collisionGenerator;
        }

        // Обчислення хешу тексту
        [HttpPost("text")]
        public IActionResult ComputeTextHash([FromBody] HashRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { message = "Введіть текст для хешування." });

            try
            {
                byte hash = CustomHash.ComputeHash(
                    request.Text,
                    request.OutputBits);

                return Ok(new
                {
                    originalText = request.Text,
                    outputBits = request.OutputBits,
                    hash = CustomHash.ToBinary(hash, request.OutputBits),
                    hexadecimal = CustomHash.ToHex(hash, request.OutputBits)
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Обчислення хешів завантаженого файлу
        [HttpPost("file")]
        public async Task<IActionResult> ComputeFileHash(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Оберіть файл для обробки." });

            string tempFile = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            try
            {
                await using (var stream = System.IO.File.Create(tempFile))
                {
                    await file.CopyToAsync(stream);
                }

                var hashes = await _fileHashService
                    .GetFormattedHashesAsync(tempFile);

                return Ok(new
                {
                    fileName = Path.GetFileName(file.FileName),
                    hashes = hashes.Select(item => new
                    {
                        bits = item.Key,
                        hash = item.Value
                    })
                });
            }
            finally
            {
                if (System.IO.File.Exists(tempFile))
                    System.IO.File.Delete(tempFile);
            }
        }

        // Пошук колізії
        [HttpPost("collision")]
        public IActionResult FindCollision(
            [FromBody] CollisionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { message = "Введіть початковий текст." });

            if (request.MaxAttempts <= 0 || request.MaxAttempts > 1000000)
                return BadRequest(new { message = "Некоректна кількість спроб." });

            try
            {
                byte[] originalData = Encoding.UTF8.GetBytes(request.Text);

                var result = _collisionGenerator.FindCollision(
                    originalData,
                    request.OutputBits,
                    request.MaxAttempts);

                return Ok(new
                {
                    collisionFound = result.CollisionFound,
                    originalHash = CustomHash.ToBinary(
                        result.OriginalHash, request.OutputBits),
                    modifiedHash = result.CollisionFound
                        ? CustomHash.ToBinary(
                            result.CollisionHash, request.OutputBits)
                        : null,
                    originalText = Encoding.UTF8.GetString(
                        result.OriginalData),
                    modifiedText = result.CollisionFound
                        ? Convert.ToBase64String(result.ModifiedData)
                        : null,
                    attempts = result.Attempts
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }





        [HttpPost("avalanche")]
        public IActionResult AnalyzeAvalanche([FromBody] HashRequest request)
        {
            if (string.IsNullOrEmpty(request.Text))
                return BadRequest(new { message = "Введіть текст для перевірки." });

            try
            {
                byte[] data = System.Text.Encoding.UTF8.GetBytes(request.Text);

                var result = CustomHash.AnalyzeAvalanche(
                    data,
                    request.OutputBits
                );

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Пошук колізії для завантаженого файлу
        [HttpPost("collision/file")]
        public async Task<IActionResult> FindFileCollision(
            IFormFile file,
            [FromForm] int outputBits = 8,
            [FromForm] int maxAttempts = 10000)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Оберіть файл для перевірки." });

            if (outputBits != 2 && outputBits != 4 && outputBits != 8)
                return BadRequest(new { message = "Розмір хешу має бути 2, 4 або 8 біт." });

            if (maxAttempts <= 0 || maxAttempts > 100000)
                return BadRequest(new { message = "Кількість спроб має бути від 1 до 100000." });

            try
            {
                byte[] originalData;

                await using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    originalData = memoryStream.ToArray();
                }

                var result = _collisionGenerator.FindCollision(
                    originalData,
                    outputBits,
                    maxAttempts);

                return Ok(new
                {
                    fileName = Path.GetFileName(file.FileName),
                    collisionFound = result.CollisionFound,
                    outputBits = outputBits,

                    originalHash = CustomHash.ToBinary(
                        result.OriginalHash, outputBits),

                    modifiedHash = result.CollisionFound
                        ? CustomHash.ToBinary(result.CollisionHash, outputBits)
                        : null,

                    attempts = result.Attempts,

                    originalFileBase64 = Convert.ToBase64String(
                        result.OriginalData),

                    modifiedFileBase64 = result.CollisionFound
                        ? Convert.ToBase64String(result.ModifiedData)
                        : null,

                    modifiedFileName = result.CollisionFound
                        ? Path.GetFileNameWithoutExtension(file.FileName)
                            + "_collision"
                            + Path.GetExtension(file.FileName)
                        : null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
