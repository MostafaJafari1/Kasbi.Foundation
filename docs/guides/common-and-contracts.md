<div dir="rtl" align="right">

# راهنمای اجزای مشترک و قراردادها

پروژهٔ Common بدون وابستگی به دامنه، دیتابیس یا پیام‌رسان است. پروژهٔ Contracts قراردادهای لایهٔ کاربرد و زیرساخت را نگه می‌دارد. پیاده‌سازی ابزارهای خارجی در پروژه‌های زیرساخت یا افزونه‌ها قرار می‌گیرد.

## الگوی Result

برای انتخاب Result یا Result&lt;T&gt;، ساخت خطا، تبدیل‌های ضمنی و نمونه‌های کاربردی به [راهنمای الگوی Result](result-pattern.md) مراجعه کنید.

## کنترل آرگومان‌ها

کلاس Guard از ورود مقادیر نامعتبر به متدها جلوگیری می‌کند. کنترل قوانین تجاری همچنان با الگوی Business Rule در دامنه انجام می‌شود و Guard جایگزین آن نیست.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Common.Guards;
using Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

var name = Guard.Against.NullOrWhiteSpace(request.Name);
var id = Guard.Against.NotEmpty(request.Id);
var price = Guard.Against.Positive(request.Price);
var count = Guard.Against.NonNegative(request.Count);
var radius = Guard.Against.InRange(request.Radius, 100, 5000);
var expiresAt = Guard.Against.InFuture(request.ExpiresAt, clock.GetUtcNow());
```

<div dir="rtl" align="right">

- در کنترل Positive مقدار صفر نامعتبر است، ولی در NonNegative مجاز است. مقادیر عددی نامتناهی و NaN پذیرفته نمی‌شوند.
- در کنترل InRange دو انتهای بازه مجاز هستند. پارامترهای بازه نیز بررسی می‌شوند.
- در کنترل NotEmpty برای مجموعه، از IReadOnlyCollection استفاده می‌شود تا برای بررسی خالی‌بودن نیازی به پیمایش یا مصرف یک دنبالهٔ تنبل نباشد.
- در کنترل InFuture زمان مرجع از بیرون و با DateTimeOffset دریافت می‌شود تا تست‌پذیر و مستقل از ساعت محلی باشد.
- در کنترل MaxLength مقدار null پذیرفته نمی‌شود، اما رشتهٔ خالی در صورت رعایت محدودیت طول مجاز است. برای بررسی متن اجباری آن را با NullOrWhiteSpace ترکیب کنید.
- در کنترل قوانین تجاریِ مورد انتظار، استفاده از Result یا Business Rule مناسب‌تر از خطای آرگومان است.

## صفحه‌بندی

در سمت Query، مدل PageRequest شمارهٔ صفحه را از یک در نظر می‌گیرد و Offset را از صفر محاسبه می‌کند. مدل PagedResult نتیجه و تعداد کل رکوردها را همراه متادیتا ارائه می‌دهد.

</div>

```csharp
var page = new PageRequest(pageNumber: 2, pageSize: 20);

// Use page.Offset and page.PageSize in a parameterized query.
// Order by a stable unique key before applying pagination.
var items = await ReadTripsAsync(page.Offset, page.PageSize, cancellationToken);
var total = await CountTripsAsync(cancellationToken);

return new PagedResult<TripDto>(items, page, total);
```

<div dir="rtl" align="right">

تعداد کل صفحات حتی برای تعداد رکوردهای بزرگ بدون سرریز محاسبه می‌شود. مجموعهٔ آیتم‌ها کپی شده و قابل تغییر نیست. این مدل از JSON نیز پشتیبانی می‌کند. سقف PageSize و سیاست سازگاری بین کوئری تعداد و داده بر اساس نیاز هر سرویس تعیین می‌شوند. برای صفحات بسیار عمیق از Keyset Pagination اختصاصی استفاده کنید.

## قرارداد رویداد بین سرویس‌ها

کلاس IntegrationEvent شناسه و زمان وقوع رویداد را به‌صورت ثابت نگه می‌دارد. شناسه باید هنگام ایجاد رویداد تولید شود و در تلاش مجدد یا بازسازی پیام تغییر نکند.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public sealed record TripAssigned : IntegrationEvent
{
    public TripAssigned(Guid eventId, DateTimeOffset occurredAt, long tripId)
        : base(eventId, occurredAt) => TripId = tripId;

    public long TripId { get; }
}

// Create the event once; preserve its identity on retries.
var message = new TripAssigned(eventId, clock.GetUtcNow(), tripId);
await publisher.PublishAsync(message, cancellationToken);
```

<div dir="rtl" align="right">

در این مثال publisher از نوع IIntegrationEventPublisher است. این قرارداد به MediatR، Wolverine یا RabbitMQ وابسته نیست. پیاده‌سازی و اتصال آن به DI در سرویس مصرف‌کننده یا افزونهٔ پیام‌رسان انجام می‌شود. قرارداد به‌تنهایی تضمین ثبت Outbox، تحویل پیام یا پردازش دقیقاً یک‌بار را فراهم نمی‌کند. برای انتشار پایدار، هماهنگی تراکنش داده و Outbox لازم است.

برای جلوگیری از افزایش وابستگی، قرارداد عمومی Cache، Repository خواندن، Dispatcher و Unit به این بسته اضافه نشده است. برای اجرای Query همچنان می‌توان مستقیماً از Dapper و برای تراکنش و پیام‌رسانی از امکانات زیرساخت و افزونه‌ها استفاده کرد.

</div>
