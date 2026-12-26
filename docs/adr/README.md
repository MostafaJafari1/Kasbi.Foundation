# دفتر تصمیم‌های معماری

هر سند ADR یک تصمیم مهم، گزینه‌های جایگزین و پیامدهای آن را ثبت می‌کند. مستندات بر اساس خانواده معماری و حوزه دسته‌بندی می‌شوند.

## ثبت تصمیم

۱. از [قالب تصمیم](template.md) یک کپی در پوشه حوزه مرتبط بسازید؛ برای مثال `clean-architecture/domain/`.

۲. شماره چهاررقمی بعدی در کل دفتر را انتخاب کنید. شماره سندهای قبلی را تغییر ندهید.

۳. وضعیت را «پیشنهادی» بگذارید و پیوند سند را در جدول زیر اضافه کنید. پس از بررسی، وضعیت سند و جدول را با هم به‌روز کنید.

۴. اگر تصمیم پذیرفته‌شده تغییر کرد، سند جدید بسازید. وضعیت قبلی را «جایگزین‌شده» کنید و دو سند را به هم پیوند دهید.

## فهرست تصمیم‌ها

| شماره | عنوان و پیوند | وضعیت | تاریخ | حوزه |
| --- | --- | --- | --- | --- |
| 0001 | [هویت و برابری Entity](clean-architecture/domain/0001-entity-identity-and-equality.md) | پذیرفته‌شده | 2026-12-16 | CleanArchitecture / Domain |
| 0002 | [مقدارهای دامنه بر پایه Record](clean-architecture/domain/0002-record-based-value-objects.md) | پذیرفته‌شده | 2026-12-16 | CleanArchitecture / Domain |
| 0003 | [قرارداد قوانین کسب‌وکار](clean-architecture/domain/0003-business-rule-pattern.md) | پیشنهادی | 2026-12-16 | CleanArchitecture / Domain |
| 0004 | [طراحی قرارداد Domain Event](clean-architecture/domain/0004-domain-event-design.md) | پیشنهادی | 2026-12-16 | CleanArchitecture / Domain |
| 0005 | [طراحی Aggregate Root](clean-architecture/domain/0005-aggregate-root-design.md) | پیشنهادی | 2026-12-16 | CleanArchitecture / Domain |
| 0006 | [طراحی Enumeration](clean-architecture/domain/0006-enumeration-pattern.md) | پیشنهادی | 2026-12-16 | CleanArchitecture / Domain |
| 0007 | [الگوی Result و تبدیل‌های ضمنی](clean-architecture/common/0007-result-pattern.md) | پیشنهادی | 2026-12-26 | CleanArchitecture / Common |

وضعیت‌های قابل استفاده عبارت‌اند از پیشنهادی (Proposed)، پذیرفته‌شده (Accepted)، ردشده (Rejected) و جایگزین‌شده (Superseded).

[بازگشت به مستندات](../README.md)
