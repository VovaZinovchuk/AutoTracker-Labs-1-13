
# Пояснення зв'язків між сутностями

## 1. CarLogEntry та Vehicle

CarLogEntry містить зовнішній ключ VehicleId
і навігаційну властивість Vehicle.

Один автомобіль може мати багато записів журналу.
Кожен запис може бути пов'язаний з одним автомобілем.

## 2. CarLogEntry та CarCategory

CarLogEntry містить зовнішній ключ CarCategoryId
і навігаційну властивість CarCategory.

Одна категорія може використовуватися в багатьох записах.
Кожен запис може належати до однієї категорії.

## 3. Напрямок зв'язків

Зв'язки налаштовані від CarLogEntry до довідників
Vehicle та CarCategory через HasOne().WithMany().

Для обох зв'язків використано DeleteBehavior.Restrict.
Це запобігає видаленню довідникового запису,
якщо на нього посилаються записи журналу.

Зовнішні ключі nullable, тому зв'язки необов'язкові.

## 4. Завантаження даних

Для відображення назв автомобілів і категорій
у журналі використано Include().

У формах Create та Edit реалізовано спадні списки
для вибору пов'язаних сутностей.

## Лабораторна робота №8
### Перевірка асинхронного доступу до даних

У проєкті AutoTracker перевірено використання
асинхронних методів Entity Framework Core.

Перевірені файли:
- CarLogEntryPages/Index.razor
- CarLogEntryPages/Create.razor
- CarLogEntryPages/Edit.razor
- CarLogEntryPages/Details.razor
- CarLogEntryPages/Delete.razor
- CarCategoryPages/
- VehiclePages/

Пошук у Visual Studio 2022 виконано за такими виразами:
- .ToList(
- .FirstOrDefault(
- .First(
- .SaveChanges(
- .Result
- .Wait()

За результатами пошуку збігів не виявлено.

У сторінці Index.razor використано асинхронні
запити ToListAsync() і CreateDbContextAsync().

Пошук, фільтрування та сортування виконуються
через LINQ на рівні бази даних SQLite.

Умови пошуку зберігаються в URL сторінки.

