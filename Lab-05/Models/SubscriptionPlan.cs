namespace БПтД_ЛБ_5.Models
{
    public class SubscriptionPlan
    {
        // Ідентифікатор тарифу
        public int Id { get; set; }

        // Назва тарифу
        public string Name { get; set; } = string.Empty;

        // Опис підписки
        public string Description { get; set; } = string.Empty;

        // Вартість підписки
        public decimal Price { get; set; }

        // Тривалість підписки у днях
        public int DurationDays { get; set; }

        // Перелік можливостей тарифу
        public string Features { get; set; } = string.Empty;
    }
}
