namespace AdisyonSistemi.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } // Para birimi için decimal kullanılır
        // YENİ: Ürün stokta var mı? (Varsayılan: Evet)
        public bool IsActive { get; set; } = true;

        // İlişki: Hangi kategoriye ait?
        public int CategoryId { get; set; }
        public Category? Category { get; set; } // Nullable (?) yaptık ki döngüsel hata olmasın
    }
}