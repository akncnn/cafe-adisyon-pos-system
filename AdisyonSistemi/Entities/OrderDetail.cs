namespace AdisyonSistemi.Entities
{
    public class OrderDetail
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public bool IsReady { get; set; } = false;
        public int Quantity { get; set; } // Adet
        public decimal UnitPrice { get; set; } // O anki fiyat (Ürün fiyatı değişse bile sipariş etkilenmez)
    }
}