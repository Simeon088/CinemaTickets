# Как да предадете проекта чрез GitHub
## 1. Разархивиране и проверка
Разархивирайте ZIP в нова папка, не върху стария проект. Отворете папката Refaktorirane във VS Code. В терминала:
```bash
git status
git branch
git log --oneline --graph --all
git remote -v
git tag
dotnet restore
dotnet test
```
Активният клон е stage2/readme. За следващи собствени комити настройте локално `git config user.name "Вашето име"` и `git config user.email "вашият GitHub email"`. Създадените при рефакторинга комити са обозначени с CinemaTickets Refactoring. Не правете git init: .git е в архива. main и origin/main в пакета сочат оригиналния комит 834ea10. Уверете се, че origin е вашето съществуващо хранилище; ако адресът не е ваш, сменете го с реалния чрез git remote set-url origin URL. Не използвайте force push.

## 2. Отделни малки PR по заданието (предпочитан вариант)
Клоновете са последователни: всеки съдържа предишния и една група промени. Първо проверете с git fetch origin, че main в GitHub не е променен след архива. Ако има нови комити, не презаписвайте; обединете ги внимателно или потърсете помощ.
За всеки ред от таблицата:
1. Изпълнете командата в терминала.
2. Отворете репото в GitHub. Pull requests → New pull request.
3. Изберете base: main, compare: съответния stage2 клон.
4. Create pull request, опишете дефектите и проверките. Изберете **Create a merge commit**, а не squash/rebase, за да се запази предшествеността между клоновете.
5. След merge преминете към следващия ред. Не изтривайте локалните клонове до предаване.

| Ред | Команда за push | Съдържание |
|---:|---|---|
| 1 | git push -u origin stage2/audit | Одит |
| 2 | git push -u origin stage2/tests | Тестове и начален CI преди поправката (3 очаквано червени) |
| 3 | git push -u origin stage2/critical | Критични бъгове |
| 4 | git push -u origin stage2/async | Async + CancellationToken |
| 5 | git push -u origin stage2/nullable | Nullable и warnings-as-errors |
| 6 | git push -u origin stage2/dry | Person и общ service |
| 7 | git push -u origin stage2/forms | Формуляри, Movie CRUD, decimal |
| 8 | git push -u origin stage2/csrf | CSRF |
| 9 | git push -u origin stage2/filter | SQL филтриране |
| 10 | git push -u origin stage2/database | Миграции и seed |
| 11 | git push -u origin stage2/identity | Премахване на неизползван Identity |
| 12 | git push -u origin stage2/config | Конфигурация и тайни |
| 13 | git push -u origin stage2/frontend | Bootstrap и HTML |
| 14 | git push -u origin stage2/errors | Логване и грешки |
| 15 | git push -u origin stage2/ci | CI и пакетни поправки |
| 16 | git push -u origin stage2/readme | README и доказателства |

**Важно:** ранните междинни клонове съдържат умишлено непоправените дефекти и стари зависимости. Те са история на работата, не крайни версии. Регресионният клон е проверен червен. Ако съществуващата защита на main не допуска такъв PR, не я премахвайте и не лъжете за тестовете: използвайте PR на stage2/tests към stage2/audit само за преглед или покажете червените резултати в docs/verification.md; след това направете един общ PR от stage2/readme към main или съгласувайте с преподавателя. Пълен зелен CI се очаква (след междинните червени проверки) за stage2/ci и stage2/readme, след изпълнение в GitHub. В този архив няма създадени от нас remote PR, push или настройки.

## 3. Защита на main и Dependabot
След първия успешен CI в GitHub:
- Settings → Rules → Rulesets (или Branches → Branch protection rules).
- Създайте правило за main и го активирайте.
- Require a pull request before merging, Require status checks to pass → build-and-test.
- Забранете директни push, force push и изтриване на main; не добавяйте ненужен bypass.
- Ако сте единственият разработчик, не изисквайте друг одобряващ, освен ако преподавателят не го изисква.
- В Actions отворете CI run; в Summary → Artifacts ще намерите test-results (TRX и Cobertura).
- В Security → Dependabot проверете автоматичните обновявания. .github/dependabot.yml вече е добавен.
- CodeQL е по избор и не е включен.

## 4. След последния merge
```bash
git switch main
git pull --ff-only origin main
dotnet restore
dotnet test
```
Проверете README badge, страницата Actions, списъка с PR и Git историята. Това са доказателства за предаване. Не качвайте bin/obj, пароли или .vs.
