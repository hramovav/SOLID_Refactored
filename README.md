# Практическая работа: Современные принципы ООП. Принципы SOLID

## Цель работы
Изучить практическое применение принципов SOLID и выполнить рефакторинг исходной библиотеки классов с приведением к архитектуре, соответствующей принципам SOLID.

## Состав решения
Решение состоит из двух проектов:

- `SOLID.Fundamentals.Refactored` — библиотека классов после рефакторинга.
- `SOLID.ConsoleApp` — консольное приложение, демонстрирующее использование библиотеки.

## Структура решения
```text
SOLID_Refactored/
├── SOLID_Refactored.sln
├── README.md
└── src/
    ├── SOLID.Fundamentals.Refactored/
    │   ├── Abstractions/
    │   ├── Accounts/
    │   ├── Discounts/
    │   ├── Notifications/
    │   ├── Orders/
    │   ├── Shipping/
    │   ├── Order.cs
    │   └── SOLID.Fundamentals.Refactored.csproj
    └── SOLID.ConsoleApp/
        ├── Program.cs
        └── SOLID.ConsoleApp.csproj
```

## Анализ нарушений и выполненный рефакторинг

### 1. `OrderProcessor.cs` — нарушение SRP
**Проблема:** класс `OrderProcessor` одновременно отвечал за:
- хранение заказов;
- валидацию;
- обработку оплаты;
- обновление склада;
- отправку email;
- логирование;
- генерацию чека;
- формирование отчёта;
- экспорт в Excel.

**Почему это нарушение SRP:** у класса было много причин для изменения.

**Рефакторинг:** ответственность разделена между отдельными абстракциями и сервисами:
- `IOrderRepository` / `InMemoryOrderRepository`
- `IOrderValidator` / `OrderValidator`
- `IPaymentService` / `ConsolePaymentService`
- `IInventoryService` / `ConsoleInventoryService`
- `ILogService` / `ConsoleLogService`
- `IReceiptGenerator` / `ConsoleReceiptGenerator`
- `IOrderReportService` / `ConsoleOrderReportService`
- `IOrderExportService` / `ConsoleOrderExportService`

Обновлённый `OrderProcessor` теперь координирует работу зависимостей, а не выполняет все задачи сам.

---

### 2. `DiscountCalculator.cs` — нарушение OCP
**Проблема:** расчёт скидок и доставки был реализован через цепочки `if/else` и `switch`.

**Почему это нарушение OCP:** при добавлении нового типа клиента или нового способа доставки нужно изменять уже существующий класс.

**Рефакторинг:** добавлены стратегии:
- для скидок: `IDiscountStrategy` и отдельные реализации (`RegularDiscountStrategy`, `PremiumDiscountStrategy`, `VipDiscountStrategy`, `StudentDiscountStrategy`, `SeniorDiscountStrategy`);
- для доставки: `IShippingCostStrategy` и отдельные реализации (`StandardShippingStrategy`, `ExpressShippingStrategy`, `OvernightShippingStrategy`, `InternationalShippingStrategy`).

`DiscountCalculator` теперь работает через коллекции стратегий. Для расширения поведения достаточно добавить новую реализацию интерфейса, не меняя существующий код.

---

### 3. `Bank.cs` — нарушение LSP
**Проблема:** базовый тип `Account` предполагал, что любой счёт поддерживает стандартное снятие средств, однако `FixedDepositAccount` имеет особые ограничения и не может использоваться как обычный счёт без изменения поведения клиентского кода.

**Почему это нарушение LSP:** `FixedDepositAccount` не является полноценной заменой для общего типа счёта в банковских операциях снятия и перевода.

**Рефакторинг:**
- введены абстракции `IAccount` и `IWithdrawableAccount`;
- `SavingsAccount` и `CheckingAccount` реализуют `IWithdrawableAccount`;
- `FixedDepositAccount` больше не подставляется в операции, требующие обычного снятия средств, и использует отдельную операцию `Redeem` после наступления даты погашения;
- `Bank` теперь работает с `IWithdrawableAccount` там, где действительно требуется снятие.

Это устраняет неверную подстановку неподходящего типа.

---

### 4. `OrderOperations.cs` — нарушение ISP
**Проблема:** интерфейс `IOrderOperations` содержал слишком много методов, не связанных одной обязанностью.

**Почему это нарушение ISP:** класс `CustomerPortal` был вынужден реализовывать методы, которые ему не нужны, и выбрасывать `NotImplementedException`.

**Рефакторинг:** интерфейс разделён на специализированные:
- `IOrderCrudOperations`
- `IPaymentProcessor`
- `IShipmentService`
- `IInvoiceGenerator`
- `INotificationSender`
- `IReportingService`
- `IExcelExporter`
- `IDatabaseMaintenance`

`CustomerPortal` теперь реализует только `IOrderCrudOperations`, а `OrderManager` — только те контракты, которые ему действительно нужны.

---

### 5. `Services.cs` — нарушение DIP
**Проблема:** `OrderService` и `NotificationService` создавали зависимости через `new EmailService()` и `new SmsService()` внутри себя.

**Почему это нарушение DIP:** модули верхнего уровня напрямую зависят от конкретных реализаций, а не от абстракций.

**Рефакторинг:**
- добавлены интерфейсы `IEmailService` и `ISmsService`;
- `EmailService` и `SmsService` реализуют соответствующие интерфейсы;
- зависимости передаются в `OrderService` и `NotificationService` через конструктор.

Теперь классы зависят от абстракций, что упрощает расширение и тестирование.

## Демонстрация в консольном приложении
В `Program.cs` показано:
- создание заказа и его обработка через рефакторенный `OrderProcessor`;
- использование `OrderService` и `NotificationService` через внедрение зависимостей;
- вычисление скидок и доставки через стратегии;
- операции со счетами через `Bank`, `CheckingAccount`, `SavingsAccount` и `FixedDepositAccount`;
- работа `CustomerPortal` только с нужным интерфейсом.

## Как запустить
1. Открыть решение `SOLID_Refactored.sln` в Visual Studio / Rider.
2. Назначить стартовым проектом `SOLID.ConsoleApp`.
3. Выполнить запуск приложения.

Либо через .NET CLI:
```bash
dotnet restore
dotnet build
dotnet run --project src/SOLID.ConsoleApp
```

## Вывод
В ходе работы были найдены и исправлены нарушения всех пяти принципов SOLID:
- SRP — разделение ответственностей;
- OCP — расширяемость через стратегии;
- LSP — корректная иерархия и выделение подходящих абстракций;
- ISP — разделение крупного интерфейса на специализированные;
- DIP — внедрение зависимостей через абстракции.

После рефакторинга решение стало:
- слабосвязанным;
- расширяемым;
- более удобным для тестирования;
- более понятным и поддерживаемым.

## Примечание
В текущем контейнере отсутствует установленный .NET SDK, поэтому автоматическую сборку здесь выполнить не удалось. Структура решения и код подготовлены для обычного запуска в локальной среде разработки с .NET 8 SDK.
