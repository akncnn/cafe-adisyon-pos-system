namespace AdisyonSistemi.Entities
{
    public class SystemLog
    {
        public int Id { get; set; }
        public string ActionType { get; set; } // Örn: "Ürün Silme", "Sipariş İptali"
        public string Description { get; set; } // Örn: "Masa 1'den 2 Çay silindi"
        public decimal Amount { get; set; }     // Silinen tutar (Şüpheli kayıp)
        public DateTime Date { get; set; }
    }
}