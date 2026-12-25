<div dir="rtl" align="right">

# راهنمای زیرساخت داده

سه بستهٔ مستقل برای دسترسی به داده در نظر گرفته شده است.

| بسته | مسئولیت |
| --- | --- |
| Data.Write | ثبت و انتشار صریح رویدادهای دامنه، بدون وابستگی به ORM |
| Data.Sql.Write | عملیات EF Core، تراکنش، Audit و مدیریت تعارض هم‌زمانی |
| Data.Sql.Read | خواندن داده با Dapper و اتصال مستقل |

قراردادهای Repository، Unit of Work، تراکنش و خواندن داده در پروژهٔ Contracts قرار دارند؛ لایهٔ کاربرد به EF Core یا Dapper وابسته نیست. پروژهٔ مصرف‌کننده باید بستهٔ ارائه‌دهندهٔ دیتابیس خود، مانند Microsoft.EntityFrameworkCore.SqlServer، را نصب کند.

## نمونهٔ پیکربندی

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;
using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

builder.Services.AddScoped<ICurrentUserAccessor, HttpCurrentUserAccessor>();

builder.Services.AddFoundationSqlWrite<DispatchDbContext>(
    (_, options) => options.UseSqlServer(writeConnectionString));

builder.Services.AddFoundationCommandRepository<DispatchDbContext, DispatchTrip, long>();
builder.Services.AddFoundationSqlRead(SqlClientFactory.Instance, readConnectionString, 30);
builder.Services.AddFoundationMediatR(typeof(AssignDriverHandler).Assembly);
```

<div dir="rtl" align="right">

کلاس DbContext سرویس از کلاس پایه ارث‌بری می‌کند و پیکربندی مدل را در ConfigureModel انجام می‌دهد. شناسهٔ موجودیت‌های دامنه توسط برنامه تخصیص پیدا می‌کند. کالکشن DomainEvents در پایگاه داده نگاشت نمی‌شود. مسئولیت نگاشت Aggregate، کلیدهای خارجی، Value Object و Concurrency Token با سرویس مصرف‌کننده است.

</div>

```csharp
public sealed class DispatchDbContext(DbContextOptions<DispatchDbContext> options)
    : BaseCommandDbContext(options)
{
    protected override void ConfigureModel(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DispatchDbContext).Assembly);
    }
}
```

<div dir="rtl" align="right">

## نوشتن و تراکنش

متد GetByIdAsync موجودیت را به‌صورت Tracking برمی‌گرداند و فیلترهای سراسری EF را رعایت می‌کند. برای بازیابی فرزندان Aggregate، می‌توان Query را در Repository اختصاصی بازنویسی کرد. تغییر وضعیت باید از طریق متدهای دامنه انجام شود. عملیات Add و Remove به‌تنهایی ذخیره نمی‌کنند؛ حذف نیز به‌صورت پیش‌فرض فیزیکی است.

</div>

```csharp
var trip = await repository.GetByIdAsync(command.TripId, cancellationToken);
if (trip is null)
    return Result.Failure(Error.NotFound("Trip.NotFound", "Trip not found."));

trip.AssignDriver(command.DriverId);
await unitOfWork.SaveChangesAsync(cancellationToken);
return Result.Success();
```

<div dir="rtl" align="right">

در دستور دارای نشانگر ITransactionalCommand، رفتار MediatR قبل از اجرای پردازشگر تراکنش را باز می‌کند و پس از Result موفق، خود عملیات SaveChanges و Commit را انجام می‌دهد. نیازی به ثبت کارخانهٔ دیگری برای همان DbContext نیست. در حالت شکست یا استثنا، تراکنش برگشت داده شده و ChangeTracker پاک می‌شود. در دستورهای معمولی، مسئولیت فراخوانی SaveChangesAsync با پردازشگر است.

تراکنش تودرتو، تراکنش Ambient و اجرای ضمنی مجدد پردازشگر پشتیبانی نمی‌شوند. برای دستورهای تراکنشی EF، گزینهٔ EnableRetryOnFailure را فعال نکنید. برای چند DbContext، قراردادهای اختصاصی و سیاست تراکنش صریح مورد نیاز است. نتیجهٔ نامشخص Commit پس از قطع اتصال نباید کورکورانه تکرار شود.

## ثبت تغییرات و هم‌زمانی

زمان ثبت و ویرایش از TimeProvider و شناسهٔ کاربر از ICurrentUserAccessor تأمین می‌شود. اگر سرویس کاربری معرفی نکند، شناسهٔ کاربر null است. مقادیر اولیهٔ Audit در ویرایش مجدد حفظ می‌شوند.

برای جلوگیری از بازنویسی ناخواستهٔ اطلاعات توسط دو درخواست هم‌زمان، در نگاشت EF یک Concurrency Token تعریف کنید؛ برای نمونه در SQL Server می‌توان از RowVersion استفاده کرد. زیرساخت خطای DbUpdateConcurrencyException را به ConcurrencyException تبدیل می‌کند. تصمیم دربارهٔ پاسخ Conflict یا تلاش مجدد با سرویس است.

## رویدادهای دامنه

جمع‌آوری رویدادها از ChangeTracker صریح است. برای پیاده‌سازی Outbox، رویدادها را قبل از ذخیره دریافت کرده و رکوردهای Outbox را **در همان DbContext و تراکنش** اضافه کنید. فقط پس از Commit موفق، دستهٔ رویدادها را تأیید کنید. اگر در این فاصله رویداد جدیدی اضافه شود، عملیات تأیید متوقف می‌شود تا رویدادی از دست نرود.

</div>

```csharp
var batch = collector.Capture();
// Add durable outbox records to the same context using batch.Events.
await transaction.CommitAsync(cancellationToken);
batch.Acknowledge();
```

<div dir="rtl" align="right">

این نمونه برای مدیریت صریح تراکنش است. پردازشگر داخل TransactionBehavior نباید تراکنش مستقلی باز کند یا قبل از Commit نهایی رویدادها را پاک کند. برای پردازش درون‌پردازه، DomainEventDispatcher را با انتشاردهندهٔ ثبت‌شده در DI به‌صورت Scoped ثبت کنید. انتشار درون‌پردازه تضمین تحویل پایدار ندارد و ممکن است بخشی از پردازش موفق و بخش دیگر ناموفق باشد. این بسته پیاده‌سازی Inbox، Outbox یا RabbitMQ نیست.

## خواندن داده

خواندن داده با اتصال کوتاه‌عمر و پارامترهای SQL انجام می‌شود. نتیجه قبل از آزادشدن اتصال در حافظه بارگذاری می‌شود.

</div>

```csharp
var offers = await queries.QueryAsync<OfferDto>(
    "SELECT Id, DriverId FROM Offers WHERE TripId = @TripId",
    new { TripId = tripId },
    cancellationToken);
```

<div dir="rtl" align="right">

برای کنترل واقعی دسترسی، از کاربر پایگاه داده با مجوز فقط خواندن استفاده کنید. کلاس QueryExecutor اعتبارسنج دستور SQL یا محدودکنندهٔ دسترسی نیست. برای صفحات بزرگ از Pagination استفاده کنید و SQL را با دادهٔ ورودی کاربر به‌صورت رشته‌ای ترکیب نکنید.

</div>
