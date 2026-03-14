# Akıllı Depo Yönetimi

DEVELOPER_TEST dökümanına uygun geliştirilmiş depo yönetim sistemi.

## Gereksinimler

- .NET 9 SDK
- Node.js 18+
- MS SQL Server (LocalDB veya SQL Server)

## Kurulum

### Backend

```bash
cd AkilliDepo.API
dotnet restore
dotnet ef database update   # Veritabanı oluştur (EF Core Tools: dotnet tool install -g dotnet-ef)
dotnet run
```

### Migration güncellemeleri

EF Core Tools yüklü değilse (bir kez):

```bash
dotnet tool install -g dotnet-ef
```

Veritabanını güncellemek (mevcut migration'ları uygula):

```bash
cd AkilliDepo.API
dotnet ef database update
```

Entity veya DbContext değişikliğinden sonra yeni migration eklemek:

```bash
cd AkilliDepo.API
dotnet ef migrations add <MigrationAdi>
dotnet ef database update
```

Örnek: Yeni bir tablo ekledikten sonra:

```bash
dotnet ef migrations add AddNewTable
dotnet ef database update
```

Son eklenen migration'ı geri almak (veritabanı henüz güncellenmediyse):

```bash
dotnet ef migrations remove
```

Uygulanmış migration'ları listelemek:

```bash
dotnet ef migrations list
```

Belirli bir migration'a geri dönmek:

```bash
dotnet ef database update <MigrationAdi>
```

Tüm migration'ları silip veritabanını sıfırdan oluşturmak :

```bash
dotnet ef database drop
dotnet ef database update
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

## Kullanım

1. Backend: `https://localhost:7001`
2. Frontend: `http://localhost:3000`
3. Şirket ID olarak `COMP001` kullanın
4. Sırasıyla: Ürün ekle → Depo ekle → Raf ekle → Stok giriş yap
