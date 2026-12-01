using Microsoft.AspNetCore.Mvc;
using БПтД_ЛБ_5.Data;
using БПтД_ЛБ_5.Models;

namespace БПтД_ЛБ_5.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // Відображення форми оформлення замовлення
        [HttpGet]
        public IActionResult Create(int planId)
        {
            var plan = GetPlan(planId);

            if (plan == null)
            {
                return NotFound();
            }

            var model = new OrderCreateViewModel
            {
                PlanId = plan.Id,
                PlanName = plan.Name,
                Amount = plan.Price
            };

            return View(model);
        }

        // Обробка форми та створення замовлення
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
        {
            var plan = GetPlan(model.PlanId);

            if (plan == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.PlanName = plan.Name;
                model.Amount = plan.Price;

                return View(model);
            }

            // Створення нового замовлення
            var order = new Order
            {
                CustomerName = model.CustomerName,
                Email = model.Email,
                PlanName = plan.Name,
                Amount = plan.Price,
                Status = "Очікує оплату",
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);

            // Створення запису про платіж
            var payment = new Payment
            {
                Order = order,
                Amount = plan.Price,
                Status = "Очікує оплату",
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            // Перехід до сторінки оплати
            return RedirectToAction(
                "Checkout",
                "Payment",
                new { orderId = order.Id }
            );
        }

        // Отримання інформації про тариф
        private SubscriptionPlan? GetPlan(int planId)
        {
            var plans = new List<SubscriptionPlan>
            {
                new SubscriptionPlan
                {
                    Id = 1,
                    Name = "Basic",
                    Description = "Для знайомства з цифровим контентом",
                    Price = 4.99m,
                    DurationDays = 30,
                    Features = "Доступ до базового контенту"
                },

                new SubscriptionPlan
                {
                    Id = 2,
                    Name = "Standard",
                    Description = "Більше можливостей для користувачів",
                    Price = 8.99m,
                    DurationDays = 30,
                    Features = "Доступ до розширеного контенту"
                },

                new SubscriptionPlan
                {
                    Id = 3,
                    Name = "Premium",
                    Description = "Повний доступ до можливостей сервісу",
                    Price = 14.99m,
                    DurationDays = 30,
                    Features = "Доступ до всього цифрового контенту"
                }
            };

            return plans.FirstOrDefault(p => p.Id == planId);
        }
    }
}