using AdisyonSistemi.Data;
using AdisyonSistemi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. MASADAKİ AKTİF SİPARİŞİ GETİR
        [HttpGet("table/{tableId}")]
        public async Task<IActionResult> GetActiveOrder(int tableId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.TableId == tableId && !o.IsClosed);

            if (order == null) return NotFound("Bu masada açık sipariş yok.");

            return Ok(order);
        }

        // 2. SİPARİŞ OLUŞTUR VEYA MEVCUDA EKLE
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        {
            var existingOrder = await _context.Orders
                .FirstOrDefaultAsync(o => o.TableId == request.TableId && !o.IsClosed);

            Order order;

            if (existingOrder != null)
            {
                order = existingOrder;
            }
            else
            {
                order = new Order
                {
                    TableId = request.TableId,
                    CreatedDate = DateTime.Now,
                    IsClosed = false,
                    PaidAmount = 0, // Yeni siparişte ödenen tutar 0'dır
                    DiscountAmount = 0
                };
                _context.Orders.Add(order);

                var table = await _context.Tables.FindAsync(request.TableId);
                if (table != null) table.IsOccupied = true;
            }

            foreach (var item in request.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null) continue;

                var orderDetail = new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                if (existingOrder != null)
                {
                    orderDetail.OrderId = order.Id;
                    _context.OrderDetails.Add(orderDetail);
                }
                else
                {
                    order.OrderDetails.Add(orderDetail);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Sipariş alındı/güncellendi.", orderId = order.Id });
        }
        public class PaymentDto
        {
            public decimal Amount { get; set; }
            public string Method { get; set; } = "Nakit"; // "Nakit" veya "Kredi Kartı"
        }

        // 3. SİPARİŞ DETAYI SİLME (GÜVENLİK GÜNCELLEMESİ)
        // URL Artık Şöyle Çağrılacak: api/orders/detail/55?userId=1
        [HttpDelete("detail/{orderDetailId}")]
        public async Task<IActionResult> DeleteOrderDetail(int orderDetailId, [FromQuery] int? userId)
        {
            var detail = await _context.OrderDetails
                .Include(od => od.Product)
                .FirstOrDefaultAsync(od => od.Id == orderDetailId);

            if (detail == null) return NotFound("Ürün bulunamadı.");

            var order = await _context.Orders.FindAsync(detail.OrderId);
            if (order != null && order.IsClosed)
                return BadRequest("Kapatılmış masadan ürün silemezsiniz!");

            // KULLANICIYI BUL
            string personelAdi = "Bilinmiyor";
            if (userId.HasValue)
            {
                var user = await _context.Users.FindAsync(userId.Value);
                if (user != null) personelAdi = user.Name;
            }

            // --- GÜVENLİK KAYDI (LOGLAMA) ---
            var log = new SystemLog
            {
                ActionType = "Ürün İptali",
                // Log mesajına parantez içinde Personel adını ekledik!
                Description = $"Masa {order.TableId}: {detail.Product.Name} silindi. (Personel: {personelAdi})",
                Amount = detail.UnitPrice,
                Date = DateTime.Now
            };
            _context.SystemLogs.Add(log);
            // --------------------------------

            if (detail.Quantity > 1)
            {
                detail.Quantity--;
            }
            else
            {
                _context.OrderDetails.Remove(detail);
            }

            await _context.SaveChangesAsync();

            // Masa boşaldı mı kontrolü (Aynı kalıyor)
            var remainingCount = await _context.OrderDetails.CountAsync(x => x.OrderId == order.Id);
            if (remainingCount == 0)
            {
                order.IsClosed = true;
                order.PaidAmount = 0;
                order.DiscountAmount = 0;

                var table = await _context.Tables.FindAsync(order.TableId);
                if (table != null) table.IsOccupied = false;

                // Masa iptalini de kimin yaptığını logla
                _context.SystemLogs.Add(new SystemLog
                {
                    ActionType = "Masa İptali",
                    Description = $"Masa {order.TableId} tamamen boşaltıldı. (Personel: {personelAdi})",
                    Date = DateTime.Now
                });

                await _context.SaveChangesAsync();
                return Ok(new { message = "Son ürün silindi, masa boşaltıldı." });
            }

            return Ok(new { message = "Ürün güncellendi." });
        }

        // 4. İNDİRİM UYGULA
        [HttpPost("{id}/discount")]
        public async Task<IActionResult> ApplyDiscount(int id, [FromBody] decimal discountAmount)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            if (order.IsClosed) return BadRequest("Kapanmış masaya indirim yapılamaz.");

            order.DiscountAmount = discountAmount;
            await _context.SaveChangesAsync();
            return Ok(new { message = "İndirim uygulandı." });
        }

        // 5. ÖDEME AL (PARÇALI ÖDEME DESTEKLİ - FİX)
        [HttpPost("{id}/payment")]
        public async Task<IActionResult> ReceivePayment(int id, [FromBody] PaymentDto paymentData)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            if (order.IsClosed) return BadRequest("Zaten kapalı.");

            // Toplam Tutarı Hesapla
            decimal totalAmount = order.OrderDetails.Sum(x => x.Quantity * x.UnitPrice);
            decimal finalAmount = totalAmount - order.DiscountAmount;
            decimal remainingAmount = finalAmount - order.PaidAmount;

            if (paymentData.Amount > remainingAmount)
                return BadRequest($"Fazla ödeme! Kalan borç: {remainingAmount:C2}");

            // --- YENİ MANTIK: Gelen parayı ilgili kumbaraya ekle ---
            // Eski PaymentMethod kodunu sildik, yerine bunu yazdık:
            if (paymentData.Method == "Nakit")
            {
                order.PaidCashAmount += paymentData.Amount;
            }
            else // Kredi Kartı
            {
                order.PaidCardAmount += paymentData.Amount;
            }

            // Toplam ödeneni de güncelle
            order.PaidAmount += paymentData.Amount;

            // Borç bitti mi?
            bool isClosed = false;
            if (order.PaidAmount >= finalAmount)
            {
                order.IsClosed = true;
                isClosed = true;

                var table = await _context.Tables.FindAsync(order.TableId);
                if (table != null) table.IsOccupied = false;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Ödeme işlendi.", isClosed = isClosed });
        }

        // --- MUTFAK MODÜLÜ ---
        [HttpGet("kitchen")]
        public async Task<IActionResult> GetKitchenOrders()
        {
            var openOrders = await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Where(o => !o.IsClosed)
                .ToListAsync();

            var kitchenList = openOrders
                .Select(o => new
                {
                    TableId = o.TableId,
                    TableName = o.Table.TableName,
                    StartTime = o.CreatedDate,
                    Items = o.OrderDetails
                             .Where(od => !od.IsReady)
                             .Select(od => new { od.Id, ProductName = od.Product.Name, od.Quantity })
                             .ToList()
                })
                .Where(x => x.Items.Count > 0)
                .OrderBy(x => x.StartTime)
                .ToList();

            return Ok(kitchenList);
        }

        [HttpPost("detail/{id}/ready")]
        public async Task<IActionResult> MarkAsReady(int id)
        {
            var detail = await _context.OrderDetails.FindAsync(id);
            if (detail == null) return NotFound();

            detail.IsReady = true;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Ürün hazırlandı." });
        }
        // 6. TÜM SİPARİŞ GEÇMİŞİNİ GETİR (ADMİN İÇİN)
        // GET: api/orders/history
        [HttpGet("history")]
        public async Task<IActionResult> GetOrderHistory()
        {
            var history = await _context.Orders
                .Include(o => o.Table) // Masa ismini almak için
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product) // Ürünleri görmek için
                .Where(o => o.IsClosed == true) // Sadece kapanmış (bitmiş) siparişler
                .OrderByDescending(o => o.CreatedDate) // En yeniden eskiye
                .Take(100) // Performans için son 100 siparişi getir
                .Select(o => new
                {
                    Id = o.Id,
                    TableName = o.Table.TableName,
                    Date = o.CreatedDate,
                    Total = o.PaidAmount,
                    Cash = o.PaidCashAmount,
                    Card = o.PaidCardAmount,
                    Items = o.OrderDetails.Select(od => od.Product.Name + " (" + od.Quantity + ")").ToList()
                })
                .ToListAsync();

            return Ok(history);
        }
    }

    public class CreateOrderDto
    {
        public int TableId { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}