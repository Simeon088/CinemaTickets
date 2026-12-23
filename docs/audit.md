# Одит (Етап 2)
Базова точка: `834ea10` (след .NET 10); `baseline-net7` запазва първоначалния код.
Приоритет P0 – критичен, P1 – висок, P2 – поддръжка. Последната колона сочи локалния клон с поправката (реални PR се създават след push).
| ID | Дефект и място | Въздействие | Приоритет | Поправка |
|---|---|---|---|---|
| D01 | ProducersService.Delete използва Actors | Грешно изтриване на данни | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D02 | Program няма IMoviesService; MovieService е в единствено число | /Movies не работи | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D03 | Update във всички services не изчаква SaveChangesAsync | Загуба на промени и грешки | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D04 | Create/Edit контролери не са async | Блокиране и незавършени операции | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a), [stage2/async](https://github.com/Simeon088/CinemaTickets/commit/3ab902f6822b381d4d31604a3879f3d5754f3596) |
| D05 | View("NotFound") липсва | HTTP 500 вместо 404 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D06 | Remove(null) в Delete | HTTP 500 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D07 | Movies.Details няма null проверка и изглед | HTTP 500 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| D08 | Movies/Index има неработещи Orders/Edit връзки | Некоректна навигация | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a), [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/a07345da86eaaab4939e3fc49044ae0f73f0fd77) |
| D09 | Filter прави точно съвпадение в паметта | Грешни резултати/производителност | P1 | [stage2/filter](https://github.com/Simeon088/CinemaTickets/commit/04d74f994737c19cdaf5c4eaf0650323a3e81f85) |
| D10 | MovieService.GetById не включва навигации; Cinema.Name може да е null | Непълни детайли | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/379730d599e59d4cf2daafe9691664d690389f7a) |
| S01 | POST без antiforgery | CSRF | P1 | [stage2/csrf](https://github.com/Simeon088/CinemaTickets/commit/2a4bc3073be8383a536b82473c15cf474ce16502) |
| S02 | Identity без конфигурация | Мъртъв код, публични промени | P1 | [stage2/identity](https://github.com/Simeon088/CinemaTickets/commit/bd80c0767e7dca7a6dc39415493b1d64a51c50ef) (учебно приложение без login; не за публичен продукционен достъп) |
| S03 | Entity binding и [Bind] | Overposting | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/a07345da86eaaab4939e3fc49044ae0f73f0fd77) |
| S04 | Edit не проверява route id | Грешна редакция | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/a07345da86eaaab4939e3fc49044ae0f73f0fd77) |
| A01 | EnsureCreated заедно с миграции | Несъвместима схема | P1 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/50c1cbd2f0ab2498d948440a426720208d86af10) |
| A02 | Seed във всички среди и твърди ID | Крехки връзки | P1 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/50c1cbd2f0ab2498d948440a426720208d86af10) |
| A03 | HTTP изображения в seed | Mixed content/външна зависимост | P2 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/50c1cbd2f0ab2498d948440a426720208d86af10) |
| A04 | Movie няма валидиране на цена и период | Некоректни данни | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/a07345da86eaaab4939e3fc49044ae0f73f0fd77) |
| A05 | Nullable несъответствия | Предупреждения, NRE | P1 | [stage2/nullable](https://github.com/Simeon088/CinemaTickets/commit/9202c9e4e7da582d68b89ce98151fdaf4a34a351) |
| A06 | Дублиран CRUD, Actor и Producer | Поддръжка | P2 | [stage2/dry](https://github.com/Simeon088/CinemaTickets/commit/7b5b4b5bb43cae303c09bb1669266c10422969a7) |
| A07 | Липсват ViewModels | Обвързване на UI и база | P2 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/a07345da86eaaab4939e3fc49044ae0f73f0fd77) |
| A08 | Недостатъчно логване/страници за грешки | Диагностика | P2 | [stage2/errors](https://github.com/Simeon088/CinemaTickets/commit/11fb50c57b61e5515c421d0122558f0b1038a5b9) |
| A09 | Няма тестове | Регресии | P1 | [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/722eeecb3d620b33b9fb0a98e17803db268ec8e2) |
| R01 | bin/obj/.vs и структура | Хигиена | P2 | Етап 1; [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/722eeecb3d620b33b9fb0a98e17803db268ec8e2) поправя Linux path |
| R02 | wwwroot/wwwroot, двойно Bootstrap и BS4 класове | Дублиране, лош UI | P2 | [stage2/frontend](https://github.com/Simeon088/CinemaTickets/commit/f73b9abfe4ebb67502070cb7a730ea702e1a1e99) |
| R03 | HTML и input за Bio | Достъпност и HTML | P2 | [stage2/frontend](https://github.com/Simeon088/CinemaTickets/commit/f73b9abfe4ebb67502070cb7a730ea702e1a1e99) |
| R04 | Имена Actor_Movie/Actors_Movies | Конвенции | P2 | запазени имена за съвместимост с историческата схема; параметрите са camelCase |
| R05 | CI само build, без тестове | Не хваща регресии | P1 | [stage2/ci](https://github.com/Simeon088/CinemaTickets/commit/5264814c918050d8963fb04c81430b3af446bc55) |
| R06 | Solution път с неправилен регистър | Linux build се проваля | P0 | [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/722eeecb3d620b33b9fb0a98e17803db268ec8e2) |
| S05 | Connection string в конфигурация | Риск от тайни | P1 | [stage2/config](https://github.com/Simeon088/CinemaTickets/commit/0b90d7c79ef05132cf672b62cc7866894b9f91b7); оригиналът е LocalDB без парола |
