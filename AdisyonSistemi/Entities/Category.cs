namespace AdisyonSistemi.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Kategori adı boş olamaz

        // Bir kategorinin birden fazla ürünü olabilir (İlişki)
        public List<Product> Products { get; set; } = new List<Product>();
    }
}