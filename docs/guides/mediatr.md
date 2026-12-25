<div dir="rtl" align="right">

# استفاده از افزونهٔ MediatR

پروژهٔ `Kasbi.Foundation.Extensions.MediatR` قراردادهای مستقل Foundation را به MediatR متصل می‌کند. نسخهٔ 12.5.0 با مجوز Apache-2.0 انتخاب شده است. پروژه‌های Domain، Common، Contracts و Application وابستگی به MediatR ندارند.

## ثبت وابستگی‌ها

در نقطهٔ ترکیب برنامه، اسمبلی‌های حاوی Handler و Validator را مشخص کنید. این متد پردازشگرهای MediatR و اعتبارسنج‌های FluentValidation را ثبت می‌کند. آستانهٔ پیش‌فرض درخواست کند ۵۰۰ میلی‌ثانیه است و می‌توان آن را تغییر داد.

</div>

```csharp
using Kasbi.Foundation.Extensions.MediatR;

builder.Services.AddFoundationMediatR(
    TimeSpan.FromMilliseconds(500),
    typeof(CreateTrip).Assembly);
```

<div dir="rtl" align="right">

## تعریف دستور و پرس‌وجو

در میکروسرویسی که از MediatR استفاده می‌کند، قراردادها و کلاس‌های پایه را از فضای نام افزونه دریافت کنید. هر پردازشگر یک قرارداد Foundation و قرارداد MediatR را پیاده‌سازی می‌کند.

</div>

```csharp
using FluentValidation;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.Extensions.MediatR.CQRS.Commands;
using Kasbi.Foundation.Extensions.MediatR.CQRS.Queries;
using Microsoft.Extensions.Logging;

public sealed record CreateTrip(long PassengerId) : ICommand<long>;
public sealed record CancelTrip(long TripId) : ICommand;
public sealed record GetTrip(long TripId) : IQuery<long>;

public sealed class CancelTripValidator : AbstractValidator<CancelTrip>
{
    public CancelTripValidator()
        => RuleFor(command => command.TripId).GreaterThan(0);
}

public sealed class CancelTripHandler(ILogger<CancelTripHandler> logger)
    : BaseCommandHandler<CancelTrip>(logger)
{
    protected override Task<Result> HandleAsync(
        CancelTrip command, CancellationToken cancellationToken)
        => Task.FromResult(Result.Success());
}
```

```csharp
Result result = await sender.Send(new CancelTrip(42), cancellationToken);
```

<div dir="rtl" align="right">

## ترتیب اجرای درخواست

</div>

```mermaid
flowchart TD
    A["ISender.Send"] --> B["LoggingBehavior"]
    B --> C["PerformanceBehavior"]
    C --> D["ValidationBehavior"]
    D -->|Valid| E["TransactionBehavior"]
    D -->|Invalid| F["Failure Result"]
    E --> G["Handler"]
```

<div dir="rtl" align="right">

- در LoggingBehavior وضعیت موفقیت، شکست یا لغو درخواست ثبت می‌شود. محتوای پیام و متن خطاهای مورد انتظار ثبت نمی‌شود.
- در PerformanceBehavior زمان اجرا اندازه‌گیری می‌شود و درخواست کند با سطح Warning ثبت می‌شود.
- در ValidationBehavior اعتبارسنج‌ها به‌ترتیب اجرا می‌شوند. این کار از اجرای موازی اعتبارسنج‌هایی که منبع دادهٔ مشترک دارند جلوگیری می‌کند. خطاها با کد متشکل از نام ویژگی و کد اعتبارسنج به Result تبدیل می‌شوند و Handler اجرا نمی‌شود.
- رفتارهای فوق برای پاسخ‌های Result طراحی شده‌اند. درخواست‌های بومی MediatR با نوع پاسخ دیگر همچنان قابل ارسال هستند.

## تراکنش اختیاری

فقط دستورهایی که نیاز به تراکنش دارند نشانگر `ITransactionalCommand` را پیاده‌سازی می‌کنند. کارخانهٔ تراکنش از پروژهٔ Contracts تأمین می‌شود. با ثبت AddFoundationSqlWrite برای EF Core، کارخانهٔ پیش‌فرض ثبت می‌شود. برای زیرساخت اختصاصی می‌توان کارخانه‌ای دیگر ثبت کرد.

</div>

```csharp
using Kasbi.Foundation.Extensions.MediatR.Transactions;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public sealed record AssignDriver(long TripId, long DriverId)
    : ICommand, ITransactionalCommand;

// Only for custom infrastructure; EF Core registration already provides a factory.
builder.Services.AddFoundationMediatRTransactions<SqlCommandTransactionFactory>();
```

<div dir="rtl" align="right">

رفتار تراکنش فقط پس از اعتبارسنجی موفق وارد عمل می‌شود و فقط نتیجهٔ موفق را Commit می‌کند. پیاده‌سازی تراکنش باید در `DisposeAsync` منابع را آزاد کند و تراکنش Commit نشده را Rollback کند، حتی اگر توکن درخواست لغو شده باشد. مسئولیت تراکنش‌های تودرتو و سیاست تلاش مجدد نیز با زیرساخت سرویس است. دستور علامت‌گذاری‌شده بدون کارخانهٔ تراکنش، قبل از اجرای Handler خطا می‌دهد. افزونه به EF Core یا SQL Server وابسته نیست.

## انتشار رویداد دامنه

برای پردازش رویداد دامنه درون همان پردازه، پردازشگر `BaseDomainEventHandler<TEvent>` را پیاده‌سازی کنید. دامنه به MediatR وابسته نمی‌شود. انتشاردهنده با توجه به نوع واقعی رویداد، اعلان مناسب MediatR را ایجاد می‌کند.

</div>

```csharp
using Kasbi.Foundation.Extensions.MediatR.CQRS.Events;

await publisher.PublishDomainEventAsync(domainEvent, cancellationToken);
```

<div dir="rtl" align="right">

این روش انتشار پیام پایدار نیست. برای انتقال پیام بین سرویس‌ها، از زیرساخت پیام‌رسان و الگوهای Inbox و Outbox استفاده شود.

## ملاحظات مهاجرت

قراردادهای ICommandTransaction و ICommandTransactionFactory از فضای نام افزونهٔ MediatR به Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write منتقل شده‌اند. فضای نام ITransactionalCommand تغییری نکرده است.

اگر در نسخهٔ قبلی از `ICommand<Unit>` استفاده شده است، به `ICommand` تغییر دهید. پردازشگر `BaseCommandHandler<TCommand, Unit>` نیز باید به `BaseCommandHandler<TCommand>` و خروجی آن به `Task<Result>` تغییر کند. برای دستور دارای خروجی، ساختار عمومی `ICommand<T>` و `Result<T>` به قوت خود باقی است. برای تشخیص تمام دستورها از نشانگر `ICommandBase` استفاده کنید.

</div>
