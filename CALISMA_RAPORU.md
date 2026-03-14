# Akıllı Depo Yönetimi - Çalışma Raporu

## Özet

Bu proje, DEVELOPER_TEST dökümanındaki gereksinimlere uygun olarak geliştirilmiş bir **Akıllı Depo Yönetim Sistemi**dir. Backend .NET 9 Web API, Frontend React 18 + TypeScript + Material-UI ile geliştirilmiştir. Veritabanı MS SQL Server kullanılmakta ve Entity Framework Core ile ORM katmanı sağlanmaktadır.

### Yardımcı Araçlar

Proje geliştirme sürecinde **ChatGPT** ve **Cursor** kullanıldı. Bu araçlar özellikle **frontend aşamasında** ağırlıklı olarak kullanıldı (React bileşenleri, API entegrasyonu, tip tanımları ve arayüz düzenlemeleri).

## Kullanılan Teknolojiler ve Versiyonları

| Katman | Teknoloji | Versiyon |
|--------|-----------|----------|
| Backend | .NET | 9.0 |
| Backend | ASP.NET Core Web API | 9.0 |
| Backend | Entity Framework Core | 9.0.0 |
| Backend | MS SQL Server | - |
| Frontend | React | 18.3.x |
| Frontend | TypeScript | 5.6.x |
| Frontend | Material-UI (MUI) | 6.1.x |
| Frontend | Vite | 6.x |

## Mimari Kararlar ve Nedenleri

### Veritabanı Tasarımı

- **Product**: Ürün tanımları (ad, kod, birim)
- **Warehouse**: Depolar (depo bazlı organizasyon)
- **Shelf**: Raf/Bölge (her depo birden fazla rafa sahip)
- **StockMovement**: Stok giriş/çıkış hareketleri
- **StockBalance**: Ürün-Raf bazlı güncel stok miktarları (performans için ayrı tablo)

### Katmanlı Mimari

- **Controller → Manager → Repository → Entity** yapısı uygulandı
- Her endpoint’te CompanyId ile multi-tenant güvenlik sağlandı
- Soft delete (IsDeleted) tüm entity’lerde uygulandı

### HTTP Metod Kuralları

- PUT ve DELETE kullanılmadı
- Güncelleme: `POST /update`
- Silme: `POST /delete`

## Karşılaşılan Sorunlar ve Çözüm Yolları

1. **EntityState.Modified**: Güncelleme işlemlerinde production ortamında değişikliklerin kaydedilmesi için `EntityState.Modified` açıkça set edildi.
2. **PascalCase / camelCase**: Backend PascalCase, frontend camelCase kullandığı için API istek/cevap dönüşümü yapıldı.
3. **CORS**: Frontend farklı portta çalıştığı için backend’de CORS policy tanımlandı.

## Uyulması Zorunlu Kurallar Kontrol Listesi

- [x] Her entity’de CompanyId (multi-tenant)
- [x] Soft delete (IsDeleted)
- [x] Server-side pagination (en az bir listeleme endpoint’i)
- [x] EF Core Migration ile veritabanı şeması
- [x] Frontend tek sayfa (SPA)
- [x] Özet kartları, sayfalanmış tablo, ekleme/düzenleme/silme modalları
- [x] PUT/DELETE HTTP metodları kullanılmadı
- [x] EntityState.Modified güncellemelerde kullanıldı
- [x] Raw SQL / Dapper yasak – sadece EF Core

## Proje Yapısı

```
mülakat/
├── AkilliDepo.API/          # Backend
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Entities/
│   ├── Managers/
│   ├── Migrations/
│   └── Repositories/
├── frontend/                # React SPA
│   └── src/
│       ├── components/
│       ├── api.ts
│       ├── theme.ts
│       └── types.ts
└── CALISMA_RAPORU.md
```

## Çalıştırma Talimatları

### Backend

```bash
cd AkilliDepo.API
dotnet ef database update   # Migration uygula (EF Core Tools gerekli)
dotnet run
```

Backend `https://localhost:7001` adresinde çalışacaktır.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend `http://localhost:3000` adresinde açılacaktır. API URL’i varsayılan olarak `https://localhost:7001/api` kullanılır.

### İlk Kullanım

Sayfa açıldığında **Şirket ID** alanına `COMP001` yazılıdır. Bu ID ile ürün, depo ve raf ekleyip stok giriş/çıkış işlemlerini yapabilirsiniz.



