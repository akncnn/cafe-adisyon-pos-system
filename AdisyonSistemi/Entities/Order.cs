using System.ComponentModel.DataAnnotations.Schema;

namespace AdisyonSistemi.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public Table? Table { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsClosed { get; set; } = false;
        public decimal PaidCashAmount { get; set; } = 0; 
        public decimal PaidCardAmount { get; set; } = 0; 
        public decimal PaidAmount { get; set; } = 0;
        public decimal DiscountAmount { get; set; } = 0;
        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}