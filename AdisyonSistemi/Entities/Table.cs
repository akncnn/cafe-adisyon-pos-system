namespace AdisyonSistemi.Entities
{
    public class Table
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty; // Örn: "Masa 1", "Bahçe 3"
        public bool IsOccupied { get; set; } = false; // Varsayılan: Boş
    }
}