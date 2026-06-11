namespace AdisyonSistemi.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Örn: Ahmet, Ayşe
        public string PinCode { get; set; } = string.Empty; // Örn: 1234
        public string Role { get; set; } = "Personel"; // Admin veya Personel
    }
}