# FinanceTracker API

Gelir ve giderleri takip etmek için geliştirdiğim ASP.NET Core Web API projesi.

## Özellikler

- Kategori ve işlem (gelir/gider) için CRUD işlemleri
- Tarih, kategori ve türe göre filtreleme
- Sayfalama
- Aylık özet raporu (toplam gelir, gider, bakiye, kategori bazlı döküm)
- DTO kullanımı ve model doğrulama
- Swagger ile API dokümantasyonu

## Kullanılan Teknolojiler

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger (OpenAPI)

## Çalıştırma

```bash
git clone https://github.com/akgunhasan993/FinanceTracker.git
cd FinanceTracker/FinanceTracker.Api
dotnet ef database update
dotnet run
```

Ardından tarayıcıda `http://localhost:5220/swagger` adresini aç.

## Örnek Endpoint'ler

| Metot | Adres | Açıklama |
|-------|-------|----------|
| GET | `/api/Categories` | Kategorileri listeler |
| POST | `/api/Transactions` | Yeni işlem ekler |
| GET | `/api/Transactions?Type=2&Page=1&PageSize=10` | Filtreli ve sayfalı liste |
| GET | `/api/Transactions/summary?year=2026&month=11` | Aylık özet |

## Yol Haritası

- [ ] JWT ile kullanıcı kaydı ve girişi
- [ ] Kullanıcıya özel veri erişimi
- [ ] Birim testler
