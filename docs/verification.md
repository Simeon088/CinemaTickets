# Реални проверки — 23.12.2026
SDK 10.0.401, .NET runtime 10.0.12, Linux. EF Core и MVC Testing 10.0.12. Пакетът Pkcs е фиксиран на 10.0.13 след откритите NuGet advisories (GHSA-2fmv-rv2c-59x7 и GHSA-846f-f764-76mx).

## Преди поправките
Отделен worktree на `722eeec` (stage2/tests):
```text
Failed!  - Failed: 3, Passed: 1, Skipped: 0, Total: 4
```
- DeleteProducerLeavesActorWithSameId — FAIL: Actor е изтрит.
- DetailsMissingReturnsNotFound — FAIL: ViewResult вместо NotFoundResult.
- MoviesReturnsOk — FAIL: InternalServerError вместо OK.
- InvalidCreateReturnsSameModel — PASS.

## След поправките
Изпълнени в корена на solution (флагът -m:1 е за ограничената среда):
```text
dotnet restore -m:1
Restore succeeded.

dotnet build -c Release --no-restore -m:1
Build succeeded.
    0 Warning(s)
    0 Error(s)

dotnet test -c Release --no-build -m:1 --collect:"XPlat Code Coverage"
Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7
```

| Проверка | Резултат |
|---|---|
| Producer със същото ID като Actor | PASS |
| Details на липсващ Actor връща 404 | PASS |
| Невалиден Create връща същия модел, без запис | PASS |
| /Movies HTTP 200; липсващ филм 404; POST без token 400 | PASS |
| Seed идемпотентен, частично търсене, Include и липсващ ID | PASS |
| Movie цена и период | PASS |
| SQL Server моделът съвпада с migration snapshot | PASS |

В `docs/results/test-results.trx` е действителният отчет от тестовете. Колекторът създаде `coverage.cobertura.xml`, но отчете 0 покрити реда въпреки изпълнените тестове. Затова тук не твърдим валиден процент coverage. Проверете отчета след първия GitHub CI run.

## Форматиране
`dotnet format whitespace --folder .` е изпълнен; проверката `dotnet format whitespace --folder . --verify-no-changes` завърши с exit code 0.
Пълният `dotnet format --no-restore` не завърши в работната среда: MSBuildWorkspace BuildHostProcessManager, InvalidOperationException. CI съдържа пълната проверка, както изисква заданието. При необходимост изпълнете локално `dotnet format` и комитнете резултата.

## Ограничения
- Тестовете използват SQLite; няма жива SQL Server/LocalDB инстанция. Миграциите са проверени за съответствие на модел/снимка, но не са изпълнявани срещу жива SQL Server база.
- GitHub Actions, реалните PR и branch protection не са изпълнявани/променяни дистанционно (потребителят не е разрешил push).
- Опционалният CodeQL не е включен. Bootstrap 5.3.8 е локален, Bootstrap Icons остава CDN.
- 16 локални клона за PR; първите комити демонстрират проблемите и не са крайна работеща версия.
