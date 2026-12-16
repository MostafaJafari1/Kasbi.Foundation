<div dir="rtl" align="right">

# الگوی قوانین کسب‌وکار (Business Rule Pattern)

**پروژه:** Kasbi.Foundation — CleanArchitecture / Domain

**وضعیت:** راهنمای پیشنهادی برای طراحی؛ کلاس‌های زیر هنوز به مخزن منتقل نشده‌اند.

## هدف

الگوی Business Rule برای جدا کردن قوانین دامنه از موجودیت‌ها و فراهم کردن امکان تست مستقل آن‌ها استفاده می‌شود. برای مثال، در دیسپچ کسبی، راننده فقط زمانی می‌تواند پیشنهاد سفر را دریافت کند که در دسترس باشد.

## ۱. تعریف قرارداد قانون

فایل `Rules/IBusinessRule.cs` سه عضو دارد:

- ویژگی `Code`: شناسه پایدار و ماشینی خطا.
- ویژگی `Message`: پیام قابل فهم برای توسعه‌دهنده یا مصرف‌کننده.
- متد `IsBroken()`: در صورت نقض قانون مقدار true برمی‌گرداند.

</div>

<div dir="ltr" align="left">

```csharp
namespace Kasbi.Foundation.CleanArchitecture.Domain.Rules;

public interface IBusinessRule
{
    string Code { get; }

    string Message { get; }

    bool IsBroken();
}
```

</div>

<div dir="rtl" align="right">

## ۲. تعریف خطای نقض قانون

فایل `Exceptions/BusinessRuleValidationException.cs` از کلاس موجود `DomainException` ارث‌بری می‌کند. کد خطا و پیام در لحظه ساخت Exception ثبت می‌شوند؛ بازنویسی ToString لازم نیست تا اطلاعات Stack Trace از دست نرود.

</div>

<div dir="ltr" align="left">

```csharp
using Kasbi.Foundation.CleanArchitecture.Domain.Rules;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;

public sealed class BusinessRuleValidationException : DomainException
{
    public string Code { get; }

    public BusinessRuleValidationException(IBusinessRule rule)
        : base((rule ?? throw new ArgumentNullException(nameof(rule))).Message)
    {
        Code = rule.Code;
    }
}
```

</div>

<div dir="rtl" align="right">

## ۳. اجرای قانون

فایل `Rules/Check.cs` قانون را بررسی می‌کند. در صورت نقض قانون، اجرای عملیات متوقف می‌شود. وضعیت معتبر بدون ایجاد خطا ادامه پیدا می‌کند.

</div>

<div dir="ltr" align="left">

```csharp
using Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Rules;

public static class Check
{
    public static void Rule(IBusinessRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        if (rule.IsBroken())
            throw new BusinessRuleValidationException(rule);
    }
}
```

</div>

<div dir="rtl" align="right">

## ۴. مثال واقعی در دیسپچ کسبی

قانون زیر متعلق به دامنه Dispatch است، نه کتابخانه عمومی Foundation. این قانون فقط داده مورد نیاز خودش را دریافت می‌کند و به دیتابیس یا شبکه وابسته نیست.

</div>

<div dir="ltr" align="left">

```csharp
using Kasbi.Foundation.CleanArchitecture.Domain.Rules;

namespace Kasbi.Dispatch.Domain.Rules;

public sealed class DriverMustBeAvailableRule(
    bool isAvailable) : IBusinessRule
{
    public string Code => "Dispatch.DriverNotAvailable";

    public string Message => "Driver must be available.";

    public bool IsBroken() => !isAvailable;
}
```

</div>

<div dir="rtl" align="right">

## ۵. استفاده داخل موجودیت

موجودیت راننده پیش از ثبت پیشنهاد، قانون را بررسی می‌کند. اگر قانون برقرار باشد وضعیت راننده تغییر می‌کند؛ در غیر این صورت تغییری در وضعیت ایجاد نمی‌شود.

</div>

<div dir="ltr" align="left">

```csharp
using Kasbi.Dispatch.Domain.Rules;
using Kasbi.Foundation.CleanArchitecture.Domain.Primitives;
using Kasbi.Foundation.CleanArchitecture.Domain.Rules;

namespace Kasbi.Dispatch.Domain;

public sealed class Driver : Entity<int>
{
    public bool IsAvailable { get; private set; }

    public Guid? OfferedTripId { get; private set; }

    public Driver(int id, bool isAvailable) : base(id)
    {
        IsAvailable = isAvailable;
    }

    public void OfferTrip(Guid tripId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(tripId, Guid.Empty);

        Check.Rule(new DriverMustBeAvailableRule(IsAvailable));

        OfferedTripId = tripId;
        IsAvailable = false;
    }
}
```

</div>

<div dir="rtl" align="right">

نمونه فراخوانی:

</div>

<div dir="ltr" align="left">

```csharp
var driver = new Driver(23, isAvailable: true);

driver.OfferTrip(Guid.NewGuid()); // Success

driver.OfferTrip(Guid.NewGuid()); // BusinessRuleValidationException
```

</div>

<div dir="rtl" align="right">

## ۶. تست واحد با xUnit

تست‌ها باید هم رفتار قانون و هم حفظ وضعیت موجودیت هنگام نقض قانون را پوشش دهند.

</div>

<div dir="ltr" align="left">

```csharp
using Kasbi.Dispatch.Domain;
using Kasbi.Dispatch.Domain.Rules;
using Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;
using Xunit;

public sealed class DriverBusinessRuleTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Rule_checks_availability(
        bool isAvailable, bool expectedBroken)
    {
        var rule = new DriverMustBeAvailableRule(isAvailable);

        Assert.Equal(expectedBroken, rule.IsBroken());
    }

    [Fact]
    public void Available_driver_can_receive_offer()
    {
        var driver = new Driver(23, true);
        var tripId = Guid.NewGuid();

        driver.OfferTrip(tripId);

        Assert.Equal(tripId, driver.OfferedTripId);
        Assert.False(driver.IsAvailable);
    }

    [Fact]
    public void Unavailable_driver_cannot_receive_offer()
    {
        var driver = new Driver(23, false);

        var exception = Assert.Throws<BusinessRuleValidationException>(
            () => driver.OfferTrip(Guid.NewGuid()));

        Assert.Equal("Dispatch.DriverNotAvailable", exception.Code);
        Assert.Null(driver.OfferedTripId);
        Assert.False(driver.IsAvailable);
    }
}
```

</div>

<div dir="rtl" align="right">

## ۷. ساختار پوشه‌ها

</div>

<div dir="ltr" align="left">

```plaintext
Kasbi.Foundation.CleanArchitecture.Domain/
├── Rules/
│   ├── IBusinessRule.cs
│   └── Check.cs
└── Exceptions/
    ├── DomainException.cs
    └── BusinessRuleValidationException.cs

Kasbi.Dispatch.Domain/
├── Rules/
│   └── DriverMustBeAvailableRule.cs
└── Driver.cs
```

</div>

<div dir="rtl" align="right">

## ۸. ملاحظات معماری

- قانون دامنه باید همگام، قطعی و بدون اثر جانبی باقی بماند.
- کد خطا باید پایدار باشد؛ تغییر متن پیام نباید رفتار مصرف‌کننده را تغییر دهد.
- اعتبارسنجی ورودی API جایگزین قانون دامنه نیست.
- اجرای قانون به تنهایی از Race Condition بین چند پردازش جلوگیری نمی‌کند؛ برای دیسپچ همزمان باید کنترل Concurrency در مرز ذخیره‌سازی و تراکنش اعمال شود.
- ترجمه پیام و تبدیل خطا به پاسخ HTTP مسئولیت لایه‌های بیرونی است.
- برای شکست‌های مورد انتظار و پرتعداد، الگوی Result نیز ارزش بررسی دارد؛ انتخاب Exception در این مثال یک پیشنهاد است، نه سیاست نهایی سازمان.
- مثال راننده یک مدل ساده آموزشی است؛ چرخه پیشنهاد، پذیرش، انقضا و آزادسازی رزرو عمداً در آن پیاده‌سازی نشده است.

## ۹. تصمیم معماری مرتبط

سند [ADR-0003 — Business Rule Pattern](https://github.com/MostafaJafari1/Kasbi.Foundation/blob/main/docs/adr/clean-architecture/domain/0003-business-rule-pattern.md) دلیل انتخاب، گزینه‌های جایگزین و پیامدهای معماری را توضیح می‌دهد.

نمونه‌ها برای بازبینی طراحی ارائه شده‌اند و در این مرحله Build یا Test نشده‌اند.

</div>
