using Microsoft.AspNetCore.Mvc;
using БПтД_ЛБ_5.Models;

namespace БПтД_ЛБ_5.Controllers
{
    public class HomeController : Controller
    {
        // Відображення головної сторінки з тарифами підписки
        public IActionResult Index()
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

            return View(plans);
        }
    }
}