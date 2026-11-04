namespace БПтД_ЛБ_2.Models
{
    // Модель запиту на шифрування
    public class EncryptRequest
    {
        public string Text { get; set; } = string.Empty;
    }

    // Модель запиту на розшифрування
    public class DecryptRequest
    {
        public string CipherText { get; set; } = string.Empty;
    }
}
