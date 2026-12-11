# Smart Queue API

Xidmət mərkəzi üçün eyni anda gələn sorğulara davamlı növbə idarəetmə REST API-si. Layihə **C# / .NET**, **Entity Framework Core** və **PostgreSQL** ilə **Clean Architecture** prinsiplərinə uyğun qurulub.

## Arxitektura

Layihə dörd əsas qata bölünüb:

* **SmartQueue.Domain:** `BaseEntity`, `QueueStatus` enum və `QueueItem` domen entity-si (status keçid qaydaları ilə).
* **SmartQueue.Application:** DTO `record`-lar, `IQueueRepository`, `IUnitOfWork`, `IQueueService` interfeysləri, `QueueService` biznes məntiqi və `NotFoundException`.
* **SmartQueue.Infrastructure:** EF Core `AppDbContext`, `QueueItemConfiguration`, `UnitOfWork`, `QueueRepository` və PostgreSQL tranzaksiya + row-level lock mexanizmi.
* **SmartQueue.Api:** `QueueController`, qlobal xəta idarəetməsi (`ExceptionHandlingMiddleware`), Swagger/OpenAPI və `Program.cs`.

## Model və Status Axını

`QueueItem` modelinin əsas sahələri:

* `id` (`int`) — Unikal sıra/identifikator
* `name` (`string`) — Müştərinin adı
* `status` (`string` / `QueueStatus`) — Növbə statusu
* `createdAt` (`DateTime`) — Növbəyə əlavə olunma vaxtı (UTC)

Status keçidləri:

`Waiting` -> `Serving` -> `Completed` (həmçinin ləğv edildikdə `Cancelled`)

## API Endpoint-lər

| Method | Endpoint | Təsvir | Əsas Status Kodları |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/queue` | Müştərini `Waiting` statusu ilə növbəyə əlavə edir | `201 Created`, `400 Bad Request` |
| `GET` | `/api/queue` | Gözləyən (`Waiting`) müştəriləri sıra ilə qaytarır | `200 OK` |
| `GET` | `/api/queue/{id}` | Müştərinin məlumatını və növbədəki yerini (`positionInQueue`) qaytarır | `200 OK`, `404 Not Found` |
| `POST` | `/api/queue/next` | Növbəti gözləyən müştərini çağırır (`Serving`) və əvvəlki `Serving` müştərini `Completed` edir | `200 OK`, `404 Not Found` |
| `DELETE` | `/api/queue/{id}` | Müştərini növbədən çıxarır / ləğv edir (`Cancelled`) | `204 No Content`, `400 Bad Request`, `404 Not Found` |

## Concurrency Həlli: Eyni Müştərinin İki Dəfə Çağırılmasının Qarşısının Alınması

İki və ya daha çox operator eyni anda `POST /api/queue/next` sorğusu göndərdikdə eyni müştərinin iki dəfə çağırılmaması üçün **database transaction + row-level lock (`FOR UPDATE SKIP LOCKED`)** tətbiq olunub:

1. Əməliyyat verilənlər bazası tranzaksiyası (`BeginTransactionAsync`) daxilində başladılır.
2. Hazırda `Serving` olan müştəri varsa, statusu `Completed` vəziyyətinə gətirilir.
3. Növbəti gözləyən müştəri `SELECT ... FROM queue_items WHERE status = 'Waiting' ORDER BY id ASC LIMIT 1 FOR UPDATE SKIP LOCKED` sorğusu ilə seçilir.
4. `FOR UPDATE` seçilən sətri tranzaksiya bitənədək **row-level lock** ilə kilidləyir; `SKIP LOCKED` isə paralel gələn digər sorğunun həmin kilidlənmiş sətri gözləmədən növbəti boş sətrə keçməsinə imkan verir.
5. Seçilən müştərinin statusu `Serving` edilir, dəyişikliklər `SaveChangesAsync()` ilə yazılır və tranzaksiya `CommitAsync()` ilə təsdiqlənir. Gözləyən müştəri qalmadıqda `404 Not Found` qaytarılır.

## Quraşdırma və İşə Salma

### Docker ilə (Tövsiyə olunur)

```bash
git clone <https://github.com/Ahmadzadali/SmartQueue>
cd SmartQueue
docker compose up --build
