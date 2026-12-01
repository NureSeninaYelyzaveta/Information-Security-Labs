using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using БПтД_ЛБ_5.Data;

namespace БПтД_ЛБ_5.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public PaymentController(
            AppDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // Відображення сторінки оплати
        [HttpGet]
        public async Task<IActionResult> Checkout(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Створення замовлення у PayPal
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateOrder(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null || order.Status != "Очікує оплату")
            {
                return BadRequest(new
                {
                    error = "Замовлення не знайдено або воно вже обробляється."
                });
            }

            try
            {
                var accessToken = await GetAccessTokenAsync();

                var client = _httpClientFactory.CreateClient();

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var requestData = new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            reference_id = order.Id.ToString(),
                            description = $"Підписка DigitalSpace: {order.PlanName}",
                            amount = new
                            {
                                currency_code = "USD",
                                value = order.Amount.ToString("0.00",
                                    System.Globalization.CultureInfo.InvariantCulture)
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestData);

                var response = await client.PostAsync(
                    GetBaseUrl() + "/v2/checkout/orders",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(
                        (int)response.StatusCode,
                        new { error = "Не вдалося створити платіж у PayPal." }
                    );
                }

                using var document = JsonDocument.Parse(responseBody);

                var paypalOrderId = document.RootElement
                    .GetProperty("id")
                    .GetString();

                return Json(new { id = paypalOrderId });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    error = "Помилка під час створення платежу."
                });
            }
        }

        // Підтвердження платежу PayPal
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CaptureOrder(
            int orderId,
            string paypalOrderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId);

            if (order == null || payment == null ||
                order.Status != "Очікує оплату")
            {
                return BadRequest(new
                {
                    error = "Замовлення недоступне для оплати."
                });
            }

            if (string.IsNullOrWhiteSpace(paypalOrderId))
            {
                return BadRequest(new
                {
                    error = "Не отримано ідентифікатор платежу PayPal."
                });
            }

            try
            {
                var accessToken = await GetAccessTokenAsync();

                var client = _httpClientFactory.CreateClient();

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.PostAsync(
                    GetBaseUrl() + "/v2/checkout/orders/" +
                    Uri.EscapeDataString(paypalOrderId) + "/capture",
                    new StringContent("{}", Encoding.UTF8, "application/json")
                );

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return BadRequest(new
                    {
                        error = "PayPal не підтвердив платіж."
                    });
                }

                using var document = JsonDocument.Parse(responseBody);
                var root = document.RootElement;

                var paypalStatus = root.GetProperty("status").GetString();

                if (paypalStatus != "COMPLETED")
                {
                    return BadRequest(new
                    {
                        error = "Платіж ще не завершено."
                    });
                }

                var purchaseUnit = root
                    .GetProperty("purchase_units")[0];

                var referenceId = purchaseUnit
                    .GetProperty("reference_id")
                    .GetString();

                if (referenceId != order.Id.ToString())
                {
                    return BadRequest(new
                    {
                        error = "Ідентифікатор замовлення не збігається."
                    });
                }

                var capture = purchaseUnit
                    .GetProperty("payments")
                    .GetProperty("captures")[0];

                var captureStatus = capture
                    .GetProperty("status")
                    .GetString();

                var captureAmount = capture
                    .GetProperty("amount");

                var currency = captureAmount
                    .GetProperty("currency_code")
                    .GetString();

                var amount = decimal.Parse(
               captureAmount.GetProperty("value").GetString()!,
               System.Globalization.CultureInfo.InvariantCulture
               );

                if (captureStatus != "COMPLETED" ||
                    currency != "USD" ||
                    amount != order.Amount)
                {
                    return BadRequest(new
                    {
                        error = "Не вдалося перевірити суму платежу."
                    });
                }

                // Збереження результату оплати
                payment.TransactionId = capture
                    .GetProperty("id")
                    .GetString() ?? string.Empty;

                payment.Status = "Оплачено";
                payment.CompletedAt = DateTime.UtcNow;

                order.Status = "Оплачено";

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action(
                        "Result",
                        "Payment",
                        new { orderId = order.Id }
                    )
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("CAPTURE ERROR: " + ex);

                return StatusCode(500, new
                {
                    error = "Помилка під час підтвердження платежу: " + ex.Message
                });
            }
        }

        // Відображення результату оплати
        [HttpGet]
        public async Task<IActionResult> Result(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Отримання токена доступу PayPal
        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = _configuration["PayPal:ClientId"];
            var secret = _configuration["PayPal:Secret"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(secret))
            {
                throw new InvalidOperationException(
                    "Не налаштовано ключі PayPal."
                );
            }

            var client = _httpClientFactory.CreateClient();

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{secret}")
            );

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            var response = await client.PostAsync(
                GetBaseUrl() + "/v1/oauth2/token",
                new StringContent(
                    "grant_type=client_credentials",
                    Encoding.UTF8,
                    "application/x-www-form-urlencoded"
                )
            );

            var responseBody = await response.Content.ReadAsStringAsync();

        
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "Не вдалося отримати токен PayPal."
                );
            }

            using var document = JsonDocument.Parse(responseBody);

            return document.RootElement
                .GetProperty("access_token")
                .GetString()!;
        }

        // Отримання адреси API PayPal
        private string GetBaseUrl()
        {
            return _configuration["PayPal:BaseUrl"]
                ?? "https://api-m.sandbox.paypal.com";
        }
    }
}