# CinemaTickets — Етап 2
![CI](https://github.com/Simeon088/CinemaTickets/actions/workflows/ci.yml/badge.svg)

Учебно MVC приложение за управление на филми, актьори, продуценти и кина. Запазена е Git историята от Етап 1, включително `baseline-net7` и .NET 10.

## Преди / след
| Преди | След |
|---|---|
| Изтриването на Producer засяга Actor | Коректна таблица и регресионен тест с еднакви ID |
| /Movies връща 500, липсват детайли | DI, работещ CRUD, свързани Cinema, Producer и Actors |
| SaveChangesAsync без await | Async CRUD с CancellationToken |
| Entity binding, липсващи проверки | Form models, валидиране на цена/дати и route ID, antiforgery |
| Точно съвпадение в паметта | Contains върху IQueryable, изпълнение в SQL |
| EnsureCreated, seed с ID | Миграции и seed с навигации само в Development/по флаг |
| Неизползван Identity | Премахнат, с миграция за празните Identity таблици |
| Дублирани файлове, Bootstrap 5.1 | Локален Bootstrap 5.3.8, един bundle, коригиран HTML |
| Build-only CI | Restore, format, Release build, tests, coverage и Dependabot |

[Одит на дефектите](docs/audit.md) · [Инструкции за GitHub](docs/github-bg.md) · [Резултати от проверките](docs/verification.md)

## Стартиране (Windows / VS Code)
Необходими са .NET 10 SDK (global.json: 10.0.401 или съвместима по-нова feature версия), SQL Server LocalDB и Git. На Linux/macOS може да се използва достъпен SQL Server с подходяща connection string; тестовете не изискват SQL Server.

От корена на проекта:

```powershell
dotnet --version
dotnet restore
dotnet build
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\mssqllocaldb;Database=CinemaTicketsStage2;Trusted_Connection=True;TrustServerCertificate=True' --project src/CinemaTickets
dotnet run --project src/CinemaTickets
```

Отворете HTTP/HTTPS адреса, изписан в терминала. В Development приложението автоматично прилага миграциите и добавя демонстрационни данни, ако таблиците на каталога са празни. Използвайте нова база (CinemaTicketsStage2): стара база, създадена от EnsureCreated, може да няма migration history. Не изтривайте старата си база без backup. Миграцията RemoveUnusedIdentity премахва Identity таблиците – проверете, че в тях няма нужни данни; нейният Down възстановява само схемата, не данните.

За друга среда задайте `ConnectionStrings__DefaultConnection` като environment variable (не записвайте пароли в Git). `SeedDemoData=true` включва seed изрично. В production предпочитайте контролирано мигриране/backup; това учебно приложение няма автентикация и не трябва да се излага публично с отворени административни операции.

## Тестове
```bash
dotnet test
dotnet test --configuration Release --collect:"XPlat Code Coverage"
dotnet format --verify-no-changes --no-restore
```

Тестовете използват SQLite in-memory и WebApplicationFactory; няма нужда от LocalDB. За проверка на EF модела се използва SQL Server provider само за метаданни, без връзка към сървър.

## Решения
- Общ Person, но Actor и Producer остават отделни таблици, за да се запазят съществуващите ID.
- Общ IEntityService/EntityService за Actor, Producer, Cinema; MoviesService е отделен за заявките и актьорските връзки.
- MVC actions запазват URL имената (Index/Create/Edit/Details/Delete); Async суфиксите са върху сървисните методи.
- Изборът е учебен каталог без login и пазаруване. Неработещата връзка към Orders е премахната; Movie CRUD е реализиран.
- Старите имена Actor_Movie и Actors_Movies са запазени за съвместимост с историческите миграции.
- CI използва checkout@v7, setup-dotnet@v6, cache@v5 и upload-artifact@v7; проверени спрямо официалните GitHub releases на 23.12.2026.
