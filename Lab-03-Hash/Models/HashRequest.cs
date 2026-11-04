
namespace БПтД_ЛБ_3.Models
{
    // Модель запиту для обчислення хешу тексту
    public class HashRequest
    {
        public string Text { get; set; } = string.Empty;

        public int OutputBits { get; set; } = 8;
    }

    // Модель запиту для пошуку колізії
    public class CollisionRequest
    {
        public string Text { get; set; } = string.Empty;

        public int OutputBits { get; set; } = 8;

        public int MaxAttempts { get; set; } = 100000;
    }
}
