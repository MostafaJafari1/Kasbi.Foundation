<div dir="rtl" align="right">

# استفاده از لایهٔ کاربرد

قراردادهای پیام و پردازشگر در پروژهٔ Contracts قرار دارند. پیاده‌سازی پایهٔ پردازشگرها در Application و نوع‌های نتیجه و خطا در Common قرار دارند. این لایه‌ها به کتابخانهٔ پیام‌رسان یا واسط اجرای درخواست وابسته نیستند.

## دستور بدون مقدار خروجی

در دستورهایی که فقط موفقیت یا شکست اهمیت دارد، از نوع Unit استفاده کنید. تبدیل ضمنی مقدار و خطا به Result در زمان بازگشت از پردازشگر انجام می‌شود.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Application.Common;
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Commands;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;
using Microsoft.Extensions.Logging;

public sealed record CreateTrip(long PassengerId) : ICommand<Unit>;

public sealed class CreateTripHandler(ILogger<CreateTripHandler> logger)
    : BaseCommandHandler<CreateTrip, Unit>(logger)
{
    protected override Task<Result<Unit>> HandleAsync(
        CreateTrip command, CancellationToken cancellationToken)
    {
        if (command.PassengerId <= 0)
            return Task.FromResult<Result<Unit>>(
                Error.Validation("Trip.InvalidPassenger", "Invalid passenger."));

        // Persist the trip using the application's own repository.
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
```

<div dir="rtl" align="right">

## نتیجه و خطا

- نتیجهٔ موفق، مقدار و مجموعهٔ خالی خطا دارد. ویژگی `Error` در حالت موفق برابر `Error.None` است.
- نتیجهٔ ناموفق حداقل یک خطای معتبر دارد. دسترسی به `Value` در این حالت استثنا ایجاد می‌کند.
- مجموعهٔ خطاها هنگام ساخت نتیجه کپی می‌شود و بعد از آن قابل تغییر نیست.
- برای نوع‌های هم‌پوشان مانند `Result<Error>` یا مقداری که خودش null است، متد صریح `Success` یا `Failure` را به کار ببرید.
- خطاهای مورد انتظار کسب‌وکار با Result بازگردانده می‌شوند. استثناهای غیرمنتظره پس از ثبت دوباره پرتاب می‌شوند تا سیاست‌های زیرساختی بتوانند آن‌ها را مدیریت کنند.

## دستور، پرس‌وجو و رویداد

برای همهٔ پردازشگرها نقطهٔ ورود عمومی `Handle` است و منطق اختصاصی سرویس در متد محافظت‌شدهٔ `HandleAsync` نوشته می‌شود. در قرارداد پرس‌وجو، متد `HandleAsync` نیز برای فراخوانی از طریق اینترفیس در دسترس است و از مسیر عمومی پردازش عبور می‌کند.

قرارداد رویداد دامنه از Domain و قرارداد رویداد یکپارچه‌سازی از Contracts دریافت می‌شود. هر دو شناسهٔ `EventId` و زمان `OccurredAt` با نوع `DateTimeOffset` دارند. مالکیت تراکنش، ذخیرهٔ پیام، تکرار پیام و مدیریت Inbox/Outbox باید در لایهٔ زیرساخت و افزونهٔ پیام‌رسان تعیین شود.

ثبت وقایع ساختاریافته، زمان اجرای پردازشگر، نوع پیام و شناسهٔ رویداد را در بر می‌گیرد. خطای قابل انتظار با کد آن ثبت می‌شود. متن خطاهای مورد انتظار و محتوای پیام به‌صورت پیش‌فرض ثبت نمی‌شوند. استثناهای غیرمنتظره با جزئیات استثنا ثبت می‌شوند. لغو درخواست از طریق توکن ورودی، خطای غیرمنتظره محسوب نمی‌شود.

</div>
