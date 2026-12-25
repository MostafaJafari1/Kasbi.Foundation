<div dir="rtl" align="right">

# نمای معماری

پروژه‌های اصلی معماری کلین بر اساس مسئولیت و جهت وابستگی از یکدیگر جدا شده‌اند. لایهٔ دامنه شامل اجزای پایهٔ مدل دامنه و لایهٔ کاربرد شامل قراردادهای پردازش درخواست و رویداد است. پروژه‌های زیرساخت شامل پیاده‌سازی مستقل خواندن و نوشتن داده هستند. افزونهٔ MediatR اتصال اختیاری قراردادهای کاربرد به واسط اجرای درخواست را فراهم می‌کند.

| مسیر | محتوا |
| --- | --- |
| [سورس معماری کلین](../../CleanArchitecture/src/) | هفت پروژه برای دامنه، کاربرد، قراردادها، اجزای مشترک، رابط وب و دسترسی به داده |
| [تست‌های معماری کلین](../../CleanArchitecture/tests/) | تست‌های دامنه، اجزای مشترک، قراردادها، کاربرد و زیرساخت داده |
| [افزونه‌ها](../../Extensions/) | پروژه‌های مستقل MediatR و Wolverine خارج از Solution معماری کلین |

فایل [راهکار معماری کلین](../../CleanArchitecture/Kasbi.Foundation.CleanArchitecture.slnx) شامل هفت پروژهٔ اصلی و پنج پروژهٔ تست است.

برای توسعه و اجرای یکجای تست‌های همهٔ پروژه‌ها، فایل [راهکار سراسری](../../Kasbi.Foundation.slnx) را از ریشهٔ مخزن باز کنید. راهکارهای مستقل معماری کلین و افزونهٔ MediatR نیز همچنان قابل استفاده هستند.

## تنظیمات مشترک ساخت و نسخهٔ بسته‌ها

تمام پروژه‌های معماری کلین، افزونه‌ها و تست‌ها از نسخهٔ .NET 11 استفاده می‌کنند. تنظیمات مشترک Framework و Nullable در فایل [Directory.Build.props](../../Directory.Build.props) قرار دارند. نسخه‌های بسته‌های NuGet در فایل [Directory.Packages.props](../../Directory.Packages.props) به‌صورت متمرکز مدیریت می‌شوند. برای ارتقای بسته‌های خانوادهٔ EF Core و بسته‌های صریح Microsoft.Extensions کافی است مقدار MicrosoftStackVersion را تغییر دهید. کتابخانه‌های Logging.Abstractions و DependencyInjection.Abstractions با هدف net11.0 از Shared Framework تأمین می‌شوند و نباید به‌صورت بستهٔ NuGet مستقل ثبت شوند.

نسخهٔ پایهٔ SDK در فایل [global.json](../../global.json) برابر 11.0.100 است. نسخه‌های پایدار جدیدتر در خانوادهٔ 11.0 مجاز هستند. برای ساخت و تست کل مخزن، از دستورهای زیر در ریشهٔ مخزن استفاده کنید.

</div>

```bash
dotnet restore Kasbi.Foundation.slnx
dotnet build Kasbi.Foundation.slnx --no-restore
dotnet test Kasbi.Foundation.slnx --no-build
```

<div dir="rtl" align="right">

بسته‌های تولیدشده با هدف net11.0 برای مصرف مستقیم در پروژه‌های net10.0 سازگار نیستند. سرویس‌های مصرف‌کننده باید به نسخهٔ مناسب .NET ارتقا پیدا کنند.

## وابستگی‌های لایهٔ کاربرد

</div>

```mermaid
flowchart TD
    Application --> Contracts
    Application --> Common
    Application --> Domain
    Contracts --> Common
    Contracts --> Domain
```

<div dir="rtl" align="right">

لایهٔ Application برای ثبت وقایع رویدادها به Microsoft.Extensions.Logging.Abstractions وابسته است. ثبت وقایع درخواست‌ها و اعتبارسنجی در افزونهٔ MediatR انجام می‌شود. پروژه‌های Domain و Common به لایهٔ کاربرد یا پیام‌رسان وابستگی ندارند.

برای کنترل آرگومان‌ها، صفحه‌بندی و قرارداد رویدادها به [راهنمای اجزای مشترک و قراردادها](../guides/common-and-contracts.md) مراجعه کنید.

برای نمونهٔ استفاده از دستور، نتیجه و پردازشگر به [راهنمای لایهٔ کاربرد](../guides/application-cqrs.md) مراجعه کنید. روش اتصال به واسط اجرا در [راهنمای افزونهٔ MediatR](../guides/mediatr.md) توضیح داده شده است.

برای پیکربندی EF Core، اتصال داده و تراکنش به [راهنمای زیرساخت داده](../guides/infrastructure-data.md) مراجعه کنید.

نمودارهای قابل ویرایش را در [پوشهٔ نمودارها](diagrams/) قرار دهید و از سند مربوط به آن‌ها پیوند بدهید. برای توضیح چرایی تغییرات از [دفتر تصمیم‌های معماری](../adr/README.md) استفاده کنید.

</div>
