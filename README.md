# BookLibrary — Міні-бібліотека (ASP.NET Core, Clean Architecture & DDD)

Навчальний проєкт на **C# (.NET 10 / ASP.NET Core)**, який поетапно розвивається та рефакториться в межах курсу з архітектури програмного забезпечення (Практичні роботи №1–9).

## Навігація по практичних роботах

Кожна практична робота оформлена як окремий етап розвитку проєкту з власною гілкою та тегом у Git:

| ПР | Тема | Гілка | Тег | Статус |
| :-: | :--- | :--- | :--- | :-: |
| **1** | Чиста архітектура та Domain-Driven Design | `pr-1-clean-arch-ddd` | `pr-1` | ✅ Виконано |
| **2** | Подієво-орієнтований підхід (Event-Driven Design) | `pr-2-event-driven` | `pr-2` | ⏳ Заплановано |
| **3** | Принципи SOLID у проєктуванні компонентів ПЗ | `pr-3-solid` | `pr-3` | ⏳ Заплановано |
| **4** | Dependency Injection та інверсія керування | `pr-4-di-ioc` | `pr-4` | ⏳ Заплановано |
| **5** | Репозиторій та Unit of Work | `pr-5-repository-uow` | `pr-5` | ⏳ Заплановано |
| **6** | Об’єкти передавання даних (DTO) та мапінг | `pr-6-dto-mapping` | `pr-6` | ⏳ Заплановано |
| **7** | Архітектурні стилі та компроміси в розподілених системах | `pr-7-distributed-systems` | `pr-7` | ⏳ Заплановано |
| **8** | Валідація даних засобами FluentValidation | `pr-8-fluent-validation` | `pr-8` | ⏳ Заплановано |
| **9** | Кешування в архітектурі програмних систем | `pr-9-caching` | `pr-9` | ⏳ Заплановано |

## Архітектура рішення

```text
BookLibrary/
├── BookLibrary.sln
└── src/
    ├── BookLibrary.Domain          # Доменний шар (Entity, Value Object, Aggregate, Bounded Contexts)
    ├── BookLibrary.Application     # Прикладний шар (Use Cases, інтерфейси, контракти між контекстами)
    ├── BookLibrary.Infrastructure  # Інфраструктура (сховища даних, реалізації контрактів)
    └── BookLibrary.WebApi          # Веб-інтерфейс (тонкі ASP.NET Core контролери)
```

## Як запустити локально (VS Code / термінал)

```powershell
dotnet build
dotnet run --project src/BookLibrary.WebApi
```

Після запуску API доступне за адресою `http://localhost:5290`.
Готові приклади HTTP-запитів для тестування знаходяться у файлі `src/BookLibrary.WebApi/BookLibrary.WebApi.http`.
