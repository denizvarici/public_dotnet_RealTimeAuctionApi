# Real-Time Microservices Auction Platform

Bu proje, **Clean Architecture**, **CQRS** ve **Event-Driven** prensiplerine sadık kalınarak geliştirilmiş, gerçek zamanlı ve yüksek ölçeklenebilir bir açık artırma (Auction) backend sistemidir.

## Mimari ve Teknolojiler

Proje, birbirinden tamamen izole ve bağımsız veritabanlarına sahip mikroservislerden oluşmaktadır.

* **API Gateway (YARP):** Tüm dış istekleri karşılayan ve ilgili servislere yönlendiren ters vekil sunucusu (Reverse Proxy).
* **Identity Microservice:** Kullanıcı yönetimi, JWT tabanlı kimlik doğrulama, bakiye (cüzdan) işlemleri. (Veritabanı: MS SQL Server)
* **Auction Microservice:** Açık artırmaların oluşturulması, listelenmesi ve zaman yönetimini (Background Worker ile) üstlenir. (Veritabanı: PostgreSQL)
* **Bidding Microservice:** Açık artırmalara verilen teklifleri işler, güncel en yüksek teklifi tutar ve kalıcı kayıtları saklar. (Veritabanı: Redis & MongoDB)

### Kullanılan Teknolojiler

* .NET 10 (ASP.NET Core Web API)
* MediatR (CQRS Pattern)
* gRPC (Mikroservisler arası hızlı senkron iletişim)
* RabbitMQ & MassTransit (Asenkron Event-Driven iletişim)
* Entity Framework Core (SQL Server & Npgsql)
* Redis (In-Memory State Management)
* MongoDB (NoSQL Document Store)
* Docker (Altyapı konteynerizasyonu)

---

## Temel İş Kuralları (Business Rules)

Bu proje sıradan bir CRUD uygulaması değildir. Aşağıdaki gelişmiş finansal ve operasyonel kuralları barındırır:

1. **Escrow (Bakiye Bloke ve İade) Sistemi**
   Bir kullanıcı teklif verdiğinde, teklif tutarı cüzdanından anında düşülür (Identity Service ile gRPC üzerinden). Başka bir kullanıcı daha yüksek bir teklif verdiğinde, önceki kullanıcının parası anında hesabına iade edilir.

2. **Başlangıç Fiyatı Koruması (Reserve Price)**
   İhaleye gelen ilk teklif, satıcının belirlediği başlangıç fiyatından düşük olamaz.

3. **Zaman ve Durum Koruması**
   Süresi dolmuş (`AuctionEnd`) veya kapanmış (`Status=Finished`) ihalelere kesinlikle teklif verilemez.

4. **Otonom Kapatıcı Robot (Background Worker)**
   Auction servisi içinde çalışan bir worker, süresi dolan ihaleleri tespit eder, kapatır ve kazananı belirler.

---

## Kurulum ve Çalıştırma Rehberi

Projeyi yerel ortamınızda ayağa kaldırmak için aşağıdaki adımları izleyin.

### 1. Ön Koşullar

* .NET SDK
* Docker Desktop

### 2. Altyapı Servislerini Ayağa Kaldırma (Docker)

```bash
docker-compose up -d
```

Not: appsettings.json dosyalarındaki connection string'lerin docker-compose ile uyumlu olduğundan emin olun.

---

### 3. Entity Framework Migrations

Identity servisi:

```bash
cd Identity.API
dotnet ef database update --project ../Identity.Infrastructure
```

Auction servisi:

```bash
cd ../Auction.API
dotnet ef database update --project ../Auction.Infrastructure
```

Not: Bidding servisi MongoDB ve Redis kullandığı için migration gerektirmez.

---

### 4. Projeleri Çalıştırma

Visual Studio kullanıyorsanız:

Multiple startup projects seçin:

* Gateway.API
* Identity.API
* Auction.API
* Bidding.API

Terminal kullanıyorsanız:

```bash
dotnet run
```

(her proje klasöründe ayrı ayrı çalıştırın)

---

## API Uç Noktaları (Gateway Üzerinden)

Tüm istekler Gateway üzerinden yapılmalıdır.

Örnek:

```
https://localhost:7275
```

### Identity Service

* POST /identity-service/api/auth/register
* POST /identity-service/api/auth/login
* GET /identity-service/api/users
* POST /identity-service/api/users/add-balance

### Auction Service

* POST /auction-service/api/auctions
* GET /auction-service/api/auctions

### Bidding Service

* POST /bidding-service/api/bids
