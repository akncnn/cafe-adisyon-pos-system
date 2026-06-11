# 🍽️ Adisyon Sistemi

Kafe ve restoranlar için geliştirilmiş, masaüstünde çalışan yerel adisyon yönetim sistemi. ASP.NET Core Web API backend, SQLite veritabanı ve saf HTML/JS arayüzlerden oluşur. Uygulama başlatıldığında tarayıcı otomatik açılır — kurulum gerektirmez.

## ✨ Özellikler

### 🖥️ Kasa Ekranı (`kasa.html`)
- Masa görünümü — dolu/boş durum takibi
- Sipariş oluşturma ve mevcut siparişe ürün ekleme
- İndirim uygulama
- Nakit / Kredi Kartı ödeme
- Kısmi ödeme ve bölünmüş hesap desteği
- Masa kapatma ve adisyon yazdırma

### 📱 Mobil Garson Ekranı (`mobil.html`)
- Masaya sipariş ekleme (telefon/tablet uyumlu)
- Aktif siparişleri görüntüleme

### 👨‍🍳 Mutfak Ekranı (`mutfak.html`)
- Gelen siparişleri gerçek zamanlı görüntüleme
- Sipariş durumu yönetimi

### ⚙️ Admin Paneli (`admin.html`)
- Ürün ve kategori yönetimi
- Ürün aktif/pasif durumu
- Masa yönetimi
- Kullanıcı yönetimi
- Günlük Z Raporu (ciro, sipariş sayısı, ürün bazlı satış)
- Saatlik satış raporu
- Sistem log takibi (ürün silme, indirim vb. kayıtlar)

## 🛠️ Teknolojiler

- **Backend:** ASP.NET Core Web API (.NET)
- **Veritabanı:** SQLite (Entity Framework Core)
- **Frontend:** Vanilla HTML / CSS / JavaScript
- **ORM:** Entity Framework Core

## 🚀 Kurulum & Çalıştırma

```bash
# Bağımlılıkları yükle ve çalıştır
dotnet run
```

Uygulama başladığında Brave Browser veya varsayılan tarayıcı otomatik olarak `http://localhost:5239/kasa.html` adresini açar.

Manuel erişim:

| Ekran | URL |
|---|---|
| Kasa | `http://localhost:5239/kasa.html` |
| Mobil Garson | `http://localhost:5239/mobil.html` |
| Mutfak | `http://localhost:5239/mutfak.html` |
| Admin | `http://localhost:5239/admin.html` |

## ⚙️ Gereksinimler

- .NET 8 SDK
- Windows (tarayıcı otomatik açma özelliği için)

## 📂 Proje Yapısı

```
AdisyonSistemi/
├── Controllers/
│   ├── OrdersController.cs       # Sipariş işlemleri
│   ├── ProductsController.cs     # Ürün yönetimi
│   ├── CategoriesController.cs   # Kategori yönetimi
│   ├── TablesController.cs       # Masa yönetimi
│   ├── UsersController.cs        # Kullanıcı yönetimi
│   ├── ReportsController.cs      # Z raporu & saatlik satış
│   └── SystemController.cs       # Sistem logları
├── Entities/
│   ├── Order.cs / OrderDetail.cs
│   ├── Product.cs / Category.cs
│   ├── Table.cs / User.cs
│   └── SystemLog.cs
├── Data/
│   └── AppDbContext.cs
├── wwwroot/
│   ├── kasa.html
│   ├── mobil.html
│   ├── mutfak.html
│   └── admin.html
└── Program.cs
```
