<div dir="rtl" align="right">

# استفاده از لایهٔ کاربرد

قراردادهای پیام و پردازشگر در پروژهٔ Contracts قرار دارند. پیاده‌سازی پایهٔ پردازشگرها در Application و نوع‌های نتیجه و خطا در Common قرار دارند. این سه پروژه به MediatR یا سایر پیام‌رسان‌ها وابسته نیستند.

## انتخاب نوع خروجی

| کاربرد | قرارداد | نتیجه |
| --- | --- | --- |
| دستور بدون دادهٔ خروجی | `ICommand` | `Result` |
| دستور دارای دادهٔ خروجی | `ICommand<T>` | `Result<T>` |
| پرس‌وجو | `IQuery<T>` | `Result<T>` |

برای اجرای دستور بدون مقدار خروجی، دیگر به نوع Unit نیاز نیست. نمونهٔ زیر از قرارداد مستقل Foundation استفاده می‌کند.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Commands;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;
using Microsoft.Extensions.Logging;

public sealed record CancelTrip(long TripId) : ICommand;

public sealed class CancelTripHandler(ILogger<CancelTripHandler> logger)
    : BaseCommandHandler<CancelTrip>(logger)
{
    protected override Task<Result> HandleAsync(
        CancelTrip command, CancellationToken cancellationToken)
    {
        if (command.TripId <= 0)
            return Task.FromResult<Result>(
                Error.Validation("Trip.InvalidId", "Invalid trip."));

        return Task.FromResult(Result.Success());
    }
}
```

<div dir="rtl" align="right">

## نتیجه و خطا

- نتیجهٔ موفق مجموعهٔ خالی خطا دارد. ویژگی `Error` در حالت موفق برابر `Error.None` است.
- نتیجهٔ ناموفق حداقل یک خطای معتبر دارد. دسترسی به `Value` در نتیجهٔ دارای مقدار ناموفق استثنا ایجاد می‌کند.
- مجموعهٔ خطاها هنگام ساخت نتیجه کپی می‌شود و بعد از آن قابل تغییر نیست.
- برای نوع‌های هم‌پوشان مانند `Result<Error>` یا مقداری که خودش null است، متد صریح `Success` یا `Failure` را به کار ببرید.
- دستورهای دارای خروجی و بدون خروجی هر دو از نشانگر `ICommandBase` استفاده می‌کنند.
- نقطهٔ ورود عمومی پردازشگرها `Handle` است. منطق اختصاصی سرویس در متد محافظت‌شدهٔ `HandleAsync` نوشته می‌شود.
- اعتبارسنجی، ثبت وقایع درخواست و اندازه‌گیری زمان اجرا هنگام استفاده از MediatR در افزونه انجام می‌شوند. اجرای مستقیم دستورات و پرس‌وجوها بدون واسط تنها منطق پردازشگر، کنترل لغو و بررسی نتیجهٔ null را اجرا می‌کند.
- پردازشگرهای پایهٔ رویداد دامنه و رویداد یکپارچه‌سازی همچنان ثبت وقایع مربوط به رویدادها را انجام می‌دهند.

برای نمونه‌های بیشتر، تبدیل‌های ضمنی، انتقال شکست و پیاده‌سازی Result در متدهای غیرهم‌زمان، به [راهنمای الگوی Result](result-pattern.md) مراجعه کنید.

برای ثبت پردازشگرها و استفاده از مسیر پردازش MediatR، به [راهنمای افزونهٔ MediatR](mediatr.md) مراجعه کنید.

</div>
