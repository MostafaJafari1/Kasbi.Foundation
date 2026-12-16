<div dir="rtl" align="right" lang="fa">

# تصمیم ۰۰۰۶ — انتخاب بین کلاس `Enumeration<TEnum>` و نوع `enum` در دامنه

**وضعیت** پذیرفته‌شده ‌ · ‌ **حوزه** لایهٔ دامنه ‌ · ‌ **تاریخ** ۱۶ دسامبر ۲۰۲۶

## تصمیم

برای مجموعه‌ای ثابت از گزینه‌ها که **هر گزینه باید رفتار مشخصی داشته باشد**، از کلاس `Enumeration<TEnum>` استفاده می‌کنیم. برای دسته‌بندی ساده، مثل نوع سوخت خودرو، همان `enum` کافی است.

## چرا این انتخاب؟

فرض کنیم دو روش برای محاسبهٔ تخفیف سفر داریم. در روش مبلغ ثابت، تخفیف نمی‌تواند از کرایه بیشتر شود. در روش دوم، ده درصد کرایه را تا سقف مصوب کمپین کم می‌کنیم.

با یک `enum` و یک متد کمکی هم می‌توان هر دو فرمول را در یک `switch` متمرکز کرد. مسئله هنگام افزودن روش سوم پیش می‌آید. اگر متد برای حالت پیش‌فرض صفر برگرداند، ممکن است روش جدید بدون تخفیف اجرا شود و کسی متوجه نشود.

در طراحی زیر، **سازنده برای هر روش یک تابع محاسبه می‌خواهد**. اگر توسعه‌دهنده هنگام تعریف روش سوم فرمول را جا بیندازد، کد کامپایل نمی‌شود. صحت خود فرمول همچنان به تست نیاز دارد.

## نمونهٔ محاسبهٔ تخفیف سفر

فرض می‌کنیم کرایه و سقف تخفیف نامنفی و بر حسب تومان‌اند. در روش ثابت، سقف کمپین همان مبلغ تخفیف است.

</div>

<div dir="ltr" align="left">

```csharp
using System;
using Kasbi.Foundation.CleanArchitecture.Domain.Primitives;

public sealed class DiscountType : Enumeration<DiscountType>
{
    public static readonly DiscountType Fixed = new(
        1, nameof(Fixed), (fare, cap) => Math.Min(fare, cap));

    public static readonly DiscountType TenPercent = new(
        2, nameof(TenPercent), (fare, cap) => Math.Min(fare * 0.10m, cap));

    private readonly Func<decimal, decimal, decimal> _calculate;

    private DiscountType(int value, string name,
        Func<decimal, decimal, decimal> calculate) : base(value, name)
        => _calculate = calculate ?? throw new ArgumentNullException(nameof(calculate));

    public decimal Calculate(decimal fare, decimal cap)
        => _calculate(fare, cap);
}
```

</div>

<div dir="rtl" align="right" lang="fa">

## نحوهٔ استفاده

برای کرایهٔ ۲۰۰ هزار تومانی، تخفیف ده‌درصدی ۲۰ هزار تومان می‌شود. با سقف ۱۵ هزار تومان، مسافر **۱۸۵ هزار تومان** می‌پردازد.

</div>

<div dir="ltr" align="left">

```csharp
var discount = DiscountType.FromValue(2)
    ?? throw new InvalidOperationException("Unknown discount type.");

decimal fare = 200_000m;
decimal payable = fare - discount.Calculate(fare, cap: 15_000m);
// payable = 185_000
```

</div>

<div dir="rtl" align="right" lang="fa">

## پیامدها و محدودیت‌ها

تبدیل مستقیم عدد به `enum` می‌تواند مقداری تعریف‌نشده بسازد. در کلاس پایهٔ کسبی، متد `FromValue` برای کد ناشناخته `null` برمی‌گرداند و فراخواننده می‌تواند آن را صریحاً رد کند.

هزینهٔ این انتخاب، کد بیشتر، شناسایی نمونه‌ها با `Reflection` و نگاشت صریح کد عددی در پایگاه داده است. اگر نرخ‌ها با هر کمپین تغییر کنند، یک روش درصدی تعریف می‌کنیم و نرخ را از کمپین می‌گیریم.

</div>
