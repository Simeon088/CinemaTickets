# Одит (Етап 2)
Базова точка: `834ea10` (след .NET 10); `baseline-net7` запазва първоначалния код.
Приоритет P0 – критичен, P1 – висок, P2 – поддръжка. Последната колона сочи локалния клон с поправката (реални PR се създават след push).
| ID | Дефект и място | Въздействие | Приоритет | Поправка |
|---|---|---|---|---|
| D01 | ProducersService.Delete използва Actors | Грешно изтриване на данни | P0 | stage2/critical |
| D02 | Program няма IMoviesService; MovieService е в единствено число | /Movies не работи | P0 | stage2/critical |
| D03 | Update във всички services не изчаква SaveChangesAsync | Загуба на промени и грешки | P0 | stage2/critical |
| D04 | Create/Edit контролери не са async | Блокиране и незавършени операции | P1 | stage2/critical, stage2/async |
| D05 | View("NotFound") липсва | HTTP 500 вместо 404 | P1 | stage2/critical |
| D06 | Remove(null) в Delete | HTTP 500 | P1 | stage2/critical |
| D07 | Movies.Details няма null проверка и изглед | HTTP 500 | P1 | stage2/critical |
| D08 | Movies/Index има неработещи Orders/Edit връзки | Некоректна навигация | P1 | stage2/critical, stage2/forms |
| D09 | Filter прави точно съвпадение в паметта | Грешни резултати/производителност | P1 | stage2/filter |
| D10 | MovieService.GetById не включва навигации; Cinema.Name може да е null | Непълни детайли | P1 | stage2/critical |
| S01 | POST без antiforgery | CSRF | P1 | stage2/csrf |
| S02 | Identity без конфигурация | Мъртъв код, публични промени | P1 | stage2/identity (учебно приложение без login; не за публичен продукционен достъп) |
| S03 | Entity binding и [Bind] | Overposting | P1 | stage2/forms |
| S04 | Edit не проверява route id | Грешна редакция | P1 | stage2/forms |
| A01 | EnsureCreated заедно с миграции | Несъвместима схема | P1 | stage2/database |
| A02 | Seed във всички среди и твърди ID | Крехки връзки | P1 | stage2/database |
| A03 | HTTP изображения в seed | Mixed content/външна зависимост | P2 | stage2/database |
| A04 | Movie няма валидиране на цена и период | Некоректни данни | P1 | stage2/forms |
| A05 | Nullable несъответствия | Предупреждения, NRE | P1 | stage2/nullable |
| A06 | Дублиран CRUD, Actor и Producer | Поддръжка | P2 | stage2/dry |
| A07 | Липсват ViewModels | Обвързване на UI и база | P2 | stage2/forms |
| A08 | Недостатъчно логване/страници за грешки | Диагностика | P2 | stage2/errors |
| A09 | Няма тестове | Регресии | P1 | stage2/tests |
| R01 | bin/obj/.vs и структура | Хигиена | P2 | Етап 1; stage2/tests поправя Linux path |
| R02 | wwwroot/wwwroot, двойно Bootstrap и BS4 класове | Дублиране, лош UI | P2 | stage2/frontend |
| R03 | HTML и input за Bio | Достъпност и HTML | P2 | stage2/frontend |
| R04 | Имена Actor_Movie/Actors_Movies | Конвенции | P2 | запазени имена за съвместимост с историческата схема; параметрите са camelCase |
| R05 | CI само build, без тестове | Не хваща регресии | P1 | stage2/ci |
| R06 | Solution път с неправилен регистър | Linux build се проваля | P0 | stage2/tests |
| S05 | Connection string в конфигурация | Риск от тайни | P1 | stage2/config; оригиналът е LocalDB без парола |
