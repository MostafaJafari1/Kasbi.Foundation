<div dir="rtl" align="right" lang="fa">

# راهنمای استفاده از الگوی Result در Kasbi.Foundation

این راهنما قرارداد فعلی کتابخانه را توضیح می‌دهد و برای توسعه‌دهندگان سرویس‌های مصرف‌کننده، مانند Kasbi.DispatchEngine، نوشته شده است. هدف این است که خطاهای مورد انتظار به‌صورت نتیجهٔ قابل بررسی برگردند و مسیر موفقیت و شکست در کد خوانا باشد.

## ۱. نقطهٔ شروع

نوع‌های نتیجه در پروژهٔ `Kasbi.Foundation.CleanArchitecture.Common` و نوع‌های خطا در فضای نام `Errors` قرار دارند. پس از افزودن Reference یا بستهٔ NuGet متناظر با نسخهٔ سازگار، فضای نام‌ها را وارد کنید.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
```

<div dir="rtl" align="right" lang="fa">

| نوع | کاربرد |
| --- | --- |
| `Result` | عملیات بدون دادهٔ خروجی، مانند لغو سفر |
| `Result<T>` | عملیات دارای دادهٔ خروجی، مانند یافتن سفر یا ایجاد سفر و بازگرداندن شناسه |
| `Error` | یک خطا با کد، پیام و دسته‌بندی |
| `IResultFactory<TSelf>` | ساخت نتیجهٔ شکست در کد عمومی مانند رفتار اعتبارسنجی |

## ۲. ساختار نتیجه و قراردادهای آن

| ویژگی | نتیجهٔ موفق | نتیجهٔ ناموفق |
| --- | --- | --- |
| `IsSuccess` | true | false |
| `IsFailure` | false | true |
| `Error` | Error.None | اولین خطا |
| `Errors` | مجموعهٔ خالی | حداقل یک خطای معتبر |
| `Value` در نوع عمومی | مقدار خروجی | پرتاب InvalidOperationException |

مجموعهٔ خطاهای ورودی هنگام ساخت نتیجه کپی می‌شود و به‌صورت فقط‌خواندنی در اختیار مصرف‌کننده قرار می‌گیرد. خطای null، مقدار Error.None و مجموعهٔ خالی برای ساخت نتیجهٔ ناموفق مجاز نیستند. نتیجهٔ موفق عمومی می‌تواند در صورت مناسب بودن قرارداد نوع، مقدار null داشته باشد؛ موفقیت و نبود مقدار یک مفهوم یکسان نیستند.

## ۳. استفاده از Result بدون مقدار خروجی

برای عملیات لغو سفر، موفقیت فقط نشان می‌دهد عملیات انجام شده است. متد زیر نمونهٔ سادهٔ آموزشی است که وضعیت قابل لغو بودن را از بیرون می‌گیرد؛ در سرویس واقعی، تغییر وضعیت سفر باید در دامنه و ذخیره‌سازی در مسیر مناسب انجام شود.

</div>

```csharp
public static Result CancelTrip(bool canCancel)
{
    if (!canCancel)
        return Result.Failure(
            Error.Conflict("Trip.CannotCancel", "Trip cannot be cancelled."));

    return Result.Success();
}
```

<div dir="rtl" align="right" lang="fa">

همین نتیجه را با تبدیل ضمنی خطا می‌توان کوتاه‌تر نوشت.

</div>

```csharp
public static Result CancelTrip(bool canCancel)
{
    if (!canCancel)
        return Error.Conflict("Trip.CannotCancel", "Trip cannot be cancelled.");

    return Result.Success();
}
```

<div dir="rtl" align="right" lang="fa">

## ۴. استفاده از Result<T> دارای مقدار خروجی

در این مثال شناسهٔ سفر موجود است و در صورت اعتبار نداشتن ورودی، خطای مناسب برمی‌گردد.

</div>

```csharp
public static Result<long> ParseTripId(string input)
{
    if (!long.TryParse(input, out var tripId) || tripId <= 0)
        return Result<long>.Failure(
            Error.Validation("Trip.InvalidId", "Trip ID must be positive."));

    return Result<long>.Success(tripId);
}
```

<div dir="rtl" align="right" lang="fa">

نسخهٔ کوتاه‌تر با تبدیل ضمنی، همان رفتار را دارد.

</div>

```csharp
public static Result<long> ParseTripId(string input)
{
    if (!long.TryParse(input, out var tripId) || tripId <= 0)
        return Error.Validation("Trip.InvalidId", "Trip ID must be positive.");

    return tripId;
}
```

<div dir="rtl" align="right" lang="fa">

## ۵. تبدیل‌های ضمنی (Implicit Conversions)

در پیاده‌سازی فعلی پنج عملگر تبدیل ضمنی تعریف شده است. وقتی نوع مقصد از قبل مشخص باشد، کامپایلر این عملگرها را در انتساب، آرگومان متد یا دستور return به کار می‌گیرد.

| نوع مبدأ | نوع مقصد | رفتار معادل |
| --- | --- | --- |
| `Error` | `Result` | Result.Failure(error) |
| `List<Error>` | `Result` | Result.Failure(errors) |
| `T` | `Result<T>` | Result<T>.Success(value) |
| `Error` | `Result<T>` | Result<T>.Failure(error) |
| `List<Error>` | `Result<T>` | Result<T>.Failure(errors) |

</div>

```csharp
var error = Error.NotFound("Trip.NotFound", "Trip not found.");

var errors = new List<Error>
{
    Error.Validation("Trip.InvalidId", "Trip ID is invalid."),
    Error.Validation("Trip.InvalidOrigin", "Origin is required.")
};

Result failure = error;
Result multipleFailures = errors;

Result<long> success = 42L;
Result<long> typedFailure = error;
Result<long> typedMultipleFailures = errors;
```

<div dir="rtl" align="right" lang="fa">

تبدیل نتیجهٔ عمومی به نوع پایه نیز مجاز است، اما از وراثت کلاس‌ها ناشی می‌شود و یک عملگر implicit اختصاصی نیست. از این تبدیل فقط هنگامی استفاده کنید که دادهٔ خروجی مورد نیاز نیست.

</div>

```csharp
Result<long> typedResult = 42L;
Result result = typedResult;
```

<div dir="rtl" align="right" lang="fa">

### مواردی که تبدیل ضمنی ندارند

- مقدارهای bool، رشته یا شناسه به Result غیرعمومی تبدیل نمی‌شوند؛ برای موفقیت بدون مقدار از Result.Success() استفاده کنید.
- نتیجه به مقدار T یا bool تبدیل ضمنی ندارد؛ ابتدا IsSuccess یا IsFailure را بررسی کنید.
- آرایهٔ Error[]، نوع IReadOnlyList&lt;Error&gt; و IEnumerable&lt;Error&gt; عملگر تبدیل اختصاصی ندارند. برای آرایه و IReadOnlyList از Failure استفاده کنید؛ برای IEnumerable ابتدا مجموعه را با ToArray یا ToList مادی‌سازی کنید.
- متغیر var نوع مقصد Result را ایجاد نمی‌کند. برای نمونه، عبارت var result = 42L یک long می‌سازد، نه Result&lt;long&gt;.

</div>

```csharp
Error[] errors =
[
    Error.Validation("Trip.InvalidId", "Trip ID is invalid.")
];

Result failure = Result.Failure(errors);
Result<long> typedFailure = Result<long>.Failure(errors);

IReadOnlyList<Error> readOnlyErrors = errors;
Result<long> failureFromInterface = Result<long>.Failure(readOnlyErrors);
```

<div dir="rtl" align="right" lang="fa">

### حالت‌های هم‌پوشان و مقدار null

وقتی T خودش Error یا List&lt;Error&gt; است، تبدیل ضمنی ممکن است مبهم باشد یا خلاف منظور توسعه‌دهنده انتخاب شود. همیشه کارخانهٔ صریح Success یا Failure را به کار ببرید. برای null نیز نوع خروجی و منظور را صریح کنید.

</div>

```csharp
var error = Error.NotFound("Trip.NotFound", "Trip not found.");

Result<Error> errorAsData = Result<Error>.Success(error);
Result<Error> errorAsFailure = Result<Error>.Failure(error);

var errors = new List<Error> { error };

Result<List<Error>> errorsAsData = Result<List<Error>>.Success(errors);
Result<List<Error>> errorsAsFailure = Result<List<Error>>.Failure(errors);

Result<string?> optionalValue = Result<string?>.Success(null);
```

<div dir="rtl" align="right" lang="fa">

از null مستقیم به‌عنوان Result استفاده نکنید. کارخانهٔ Success برای T مرجع، کنترل زمان اجرای غیرnull بودن را انجام نمی‌دهد؛ بنابراین قرارداد Nullable و قواعد کاربردی باید رعایت شوند. اگر نبودن داده در این Use Case خطاست، به‌جای موفقیت با null، خطای NotFound برگردانید.

## ۶. انتخاب دسته‌بندی خطا

| کارخانه | نوع خطا | نمونهٔ کاربرد | نمونهٔ وضعیت HTTP در مرز API |
| --- | --- | --- | --- |
| `Error.Validation` | Validation | ورودی نامعتبر | 400 |
| `Error.NotFound` | NotFound | سفر موجود نیست | 404 |
| `Error.Unauthorized` | Unauthorized | احراز هویت نشده | 401 |
| `Error.Forbidden` | Forbidden | کاربر مجوز عملیات ندارد | 403 |
| `Error.Conflict` | Conflict | سفر قبلاً تخصیص یافته است | 409 |
| `Error.Failure` | Failure | شکست مورد انتظار که در دستهٔ دیگری قرار نمی‌گیرد | بر اساس قرارداد API؛ نمونهٔ عمومی 500 |

کد خطا باید پایدار، معنادار و قابل استفاده در برنامه باشد؛ مانند Trip.NotFound یا Dispatch.OfferExpired. از متن پیام به‌عنوان شناسهٔ منطقی استفاده نکنید. پیام‌های داخلی، جزئیات اتصال، اطلاعات شخصی و Stack Trace نباید به مصرف‌کنندهٔ خارجی ارسال شوند. نگاشت HTTP در لایهٔ Endpoint انجام می‌شود و این جدول یک سیاست نمونه است، نه رفتار خودکار کلاس Error.

</div>

```csharp
public static class TripErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Trip.NotFound", "Trip not found.");

    public static readonly Error AlreadyAssigned =
        Error.Conflict("Trip.AlreadyAssigned", "Trip is already assigned.");

    public static readonly Error InvalidId =
        Error.Validation("Trip.InvalidId", "Trip ID must be positive.");
}
```

<div dir="rtl" align="right" lang="fa">

## ۷. جمع‌آوری چند خطای اعتبارسنجی

در اعتبارسنجی ورودی، بهتر است چند خطای مستقل را در یک پاسخ برگردانیم. نتیجه را فقط وقتی از فهرست خطا بسازید که حداقل یک خطا وجود داشته باشد.

</div>

```csharp
public static Result ValidateTrip(long passengerId, string? origin)
{
    var errors = new List<Error>();

    if (passengerId <= 0)
        errors.Add(Error.Validation(
            "Trip.InvalidPassengerId", "Passenger ID must be positive."));

    if (string.IsNullOrWhiteSpace(origin))
        errors.Add(Error.Validation(
            "Trip.OriginRequired", "Origin is required."));

    if (errors.Count > 0)
        return errors;

    return Result.Success();
}
```

<div dir="rtl" align="right" lang="fa">

ویژگی Error تنها اولین خطا را برمی‌گرداند. برای اعتبارسنجی فرم، پاسخ API یا انتقال شکست بین دو Result، از مجموعهٔ Errors استفاده کنید تا سایر خطاها از بین نروند.

## ۸. بررسی نتیجه و انتقال شکست

همیشه پیش از خواندن Value موفقیت را بررسی کنید. در نتیجهٔ شکست خواندن Value خطا ایجاد می‌کند؛ مقدار پیش‌فرض به‌صورت خودکار برگردانده نمی‌شود.

</div>

```csharp
Result<long> result = ParseTripId("42");

if (result.IsFailure)
{
    foreach (var error in result.Errors)
        Console.WriteLine(error.Code);
}
else
{
    Console.WriteLine(result.Value);
}
```

<div dir="rtl" align="right" lang="fa">

برای انتقال شکست از یک نوع نتیجه به نوع دیگر، تمام خطاها را حفظ کنید.

</div>

```csharp
public record TripReference(long TripId);

public static Result<TripReference> CreateReference(string input)
{
    var parsed = ParseTripId(input);

    if (parsed.IsFailure)
        return Result<TripReference>.Failure(parsed.Errors);

    return new TripReference(parsed.Value);
}
```

<div dir="rtl" align="right" lang="fa">

## ۹. استفاده در متدهای غیرهم‌زمان و CQRS

در متد async با خروجی Task&lt;Result&lt;T&gt;&gt;، نوع مقصد دستور return همان Result&lt;T&gt; است. پس امکان بازگرداندن مقدار یا Error به‌صورت ضمنی وجود دارد. در متد غیرasync که Task برمی‌گرداند، باید نوع عمومی Task.FromResult را صریح تعیین کنید.

مثال زیر یک Query Handler کامل با قرارداد Foundation است؛ پیاده‌سازی ITripReader متعلق به سرویس مصرف‌کننده است.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Application.CQRS.Queries;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;
using Microsoft.Extensions.Logging;

public sealed record TripDto(long Id);

public sealed record GetTrip(long TripId) : IQuery<TripDto>;

public interface ITripReader
{
    Task<TripDto?> FindAsync(long tripId, CancellationToken cancellationToken);
}

public sealed class GetTripHandler(
    ITripReader reader,
    ILogger<GetTripHandler> logger)
    : BaseQueryHandler<GetTrip, TripDto>(logger)
{
    protected override async Task<Result<TripDto>> HandleAsync(
        GetTrip query,
        CancellationToken cancellationToken)
    {
        if (query.TripId <= 0)
            return Error.Validation("Trip.InvalidId", "Trip ID is invalid.");

        var trip = await reader.FindAsync(query.TripId, cancellationToken);

        if (trip is null)
            return Error.NotFound("Trip.NotFound", "Trip not found.");

        return trip;
    }
}
```

<div dir="rtl" align="right" lang="fa">

برای مسیر بدون await، از این شکل استفاده کنید.

</div>

```csharp
public static Task<Result<long>> ParseTripIdAsync(string input)
    => Task.FromResult(ParseTripId(input));

public static Task<Result<long>> InvalidTripAsync()
    => Task.FromResult<Result<long>>(
        Error.Validation("Trip.InvalidId", "Trip ID is invalid."));
```

<div dir="rtl" align="right" lang="fa">

عبارت Task.FromResult(error) نوع Task&lt;Error&gt; تولید می‌کند. تبدیل ضمنی Error به Result به نوع پوشانندهٔ Task تسری نمی‌یابد.

| قرارداد درخواست | نوع خروجی |
| --- | --- |
| `ICommand` | Task&lt;Result&gt; |
| `ICommand<T>` | Task&lt;Result&lt;T&gt;&gt; |
| `IQuery<T>` | Task&lt;Result&lt;T&gt;&gt; |

برای اجرای درخواست با افزونهٔ MediatR، قراردادها و Handlerهای مربوط به افزونه را طبق [راهنمای MediatR](mediatr.md) وارد کنید.

## ۱۰. استفاده در رفتارهای عمومی (Pipeline Behaviors)

اینترفیس IResultFactory&lt;TSelf&gt; یک عضو استاتیک انتزاعی برای ساخت شکست دارد. این قرارداد به کد عمومی اجازه می‌دهد بدون Reflection یا شناخت T نوع درست نتیجه را بسازد.

</div>

```csharp
public static TResponse CreateFailure<TResponse>(
    IReadOnlyList<Error> errors)
    where TResponse : Result, IResultFactory<TResponse>
    => TResponse.CreateFailure(errors);

Result failure = CreateFailure<Result>(
    [Error.Validation("Trip.InvalidId", "Trip ID is invalid.")]);

Result<long> typedFailure = CreateFailure<Result<long>>(
    [Error.Validation("Trip.InvalidId", "Trip ID is invalid.")]);
```

<div dir="rtl" align="right" lang="fa">

در افزونهٔ MediatR، رفتار ValidationBehavior خطاهای FluentValidation را به همین روش تبدیل می‌کند و در صورت وجود خطا Handler را اجرا نمی‌کند. رفتار TransactionBehavior برای دستورهای علامت‌گذاری‌شده با ITransactionalCommand تنها پس از دریافت نتیجهٔ موفق Commit می‌کند. تراکنش Commit نشده باید در DisposeAsync توسط زیرساخت Rollback شود. بازگرداندن شکست به‌تنهایی خارج از این مسیر تضمین Rollback یا جبران عملیات خارجی نیست.

## ۱۱. مرز Result و Exception

- برای خطاهای قابل انتظار مانند دادهٔ نامعتبر، سفر پیدا نشده یا تخصیص قبلی، Result مناسب است.
- برای خطاهای برنامه‌نویسی، نقض قرارداد آرگومان و خرابی غیرمنتظرهٔ زیرساخت، Exception مناسب است؛ آن‌ها را با catch عمومی به Error.Failure تبدیل نکنید.
- برای نقض قواعد دامنه مطابق قرارداد فعلی دامنه و Business Rule عمل کنید. در مرز کاربرد فقط خطاهای دامنهٔ شناخته‌شده و قابل انتظار را به Error مناسب تبدیل کنید.
- برای لغو عملیات، OperationCanceledException را حفظ کنید و لغو را به شکست عادی کسب‌وکار تبدیل نکنید.
- برای عملیات چندمرحله‌ای، قوانین تراکنش و ترتیب تغییر وضعیت را جداگانه تضمین کنید. Result به‌تنهایی قفل، اتمیک بودن، Outbox یا قابلیت تلاش مجدد ایجاد نمی‌کند.

## ۱۲. نگاشت نتیجه به پاسخ HTTP

نوع Result یک قرارداد درون‌پردازه‌ای است. به‌جای بازگرداندن مستقیم آن به‌عنوان JSON، در Endpoint نتیجه را به قرارداد پاسخ HTTP تبدیل کنید؛ زیرا Value در شکست استثنا ایجاد می‌کند و جزئیات داخلی نوع نتیجه نباید قرارداد شبکه شود.

این نمونهٔ مستقل برای Minimal API، اولین نوع خطا را مبنای وضعیت HTTP قرار می‌دهد و پیام عمومی برمی‌گرداند. اگر قرارداد API ارسال همهٔ خطاهای اعتبارسنجی را لازم می‌داند، از مدل ProblemDetails اختصاصی با کدهای قابل انتشار استفاده کنید.

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Microsoft.AspNetCore.Http;

public static class ResultHttpMapper
{
    public static IResult ToHttp<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return ToFailure(result);
    }

    public static IResult ToHttp(Result result)
        => result.IsSuccess ? Results.NoContent() : ToFailure(result);

    private static IResult ToFailure(Result result)
    {
        var status = result.Error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Results.Problem(statusCode: status);
    }
}
```

<div dir="rtl" align="right" lang="fa">

این Mapper نمونه‌ای پیشنهادی در سرویس مصرف‌کننده است و بخشی از API فعلی Foundation نیست. برای پاسخ 401، چالش احراز هویت و هدرهای مربوط را طبق تنظیمات امنیتی Endpoint مدیریت کنید.

## ۱۳. تست نتیجه

</div>

```csharp
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Xunit;

public sealed class ResultUsageTests
{
    [Fact]
    public void ValueConvertsToSuccess()
    {
        Result<long> result = 42L;

        Assert.True(result.IsSuccess);
        Assert.Equal(42L, result.Value);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ErrorConvertsToFailure()
    {
        var error = Error.NotFound("Trip.NotFound", "Trip not found.");

        Result<long> result = error;

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void ErrorListConvertsToFailureAndIsProtected()
    {
        var errors = new List<Error>
        {
            Error.Validation("Trip.InvalidId", "Trip ID is invalid."),
            Error.Validation("Trip.OriginRequired", "Origin is required.")
        };

        Result result = errors;
        errors.Clear();

        Assert.True(result.IsFailure);
        Assert.Equal(2, result.Errors.Count);
    }
}
```

<div dir="rtl" align="right" lang="fa">

تست‌های مرجع کتابخانه در [ResultTests.cs](../../CleanArchitecture/tests/Kasbi.Foundation.CleanArchitecture.Common.Tests/Results/ResultTests.cs) موجودند. برای اجرای آن‌ها از ریشهٔ مخزن استفاده کنید.

</div>

```powershell
dotnet test CleanArchitecture/tests/Kasbi.Foundation.CleanArchitecture.Common.Tests/Kasbi.Foundation.CleanArchitecture.Common.Tests.csproj
```

<div dir="rtl" align="right" lang="fa">

## ۱۴. چک‌لیست استفاده صحیح

- [ ] برای عملیات بدون مقدار، نوع Result و برای عملیات دارای مقدار، نوع Result&lt;T&gt; انتخاب شده است.
- [ ] در مسیر موفقیت بدون مقدار از Result.Success() استفاده شده است.
- [ ] تبدیل ضمنی صرفاً هنگامی استفاده شده که نوع مقصد و معنای تبدیل روشن است.
- [ ] برای نوع‌های هم‌پوشان، null و مجموعه‌های غیر List&lt;Error&gt; از کارخانهٔ صریح استفاده شده است.
- [ ] قبل از Value موفقیت بررسی شده است.
- [ ] هنگام انتقال شکست، مجموعهٔ Errors حفظ شده است.
- [ ] کد خطا پایدار و دسته‌بندی آن متناسب با معنای شکست است.
- [ ] خطاهای غیرمنتظره، لغو و مسائل تراکنشی به‌عنوان خطای عادی پنهان نشده‌اند.
- [ ] نوع Result به قراردادهای عمومی شبکه یا پیام‌رسان نشت نکرده است.

## منابع مرتبط

- [تصمیم معماری ۰۰۰۷: الگوی Result و تبدیل‌های ضمنی](../adr/clean-architecture/common/0007-result-pattern.md)
- [پیاده‌سازی Result](../../CleanArchitecture/src/common/Result.cs)
- [پیاده‌سازی Result<T>](../../CleanArchitecture/src/common/ResultOfT.cs)
- [قرارداد IResultFactory](../../CleanArchitecture/src/common/IResultFactory.cs)
- [نوع Error](../../CleanArchitecture/src/common/Errors/Error.cs)
- [راهنمای کاربرد و CQRS](application-cqrs.md)
- [راهنمای اجزای مشترک و قراردادها](common-and-contracts.md)

</div>
