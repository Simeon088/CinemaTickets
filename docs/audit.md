# Одит (Етап 2)
Базова точка: `834ea10` (след .NET 10); `baseline-net7` запазва първоначалния код.
Приоритет P0 – критичен, P1 – висок, P2 – поддръжка. Последната колона сочи локалния клон с поправката (реални PR се създават след push).
| ID | Дефект и място | Въздействие | Приоритет | Поправка |
|---|---|---|---|---|
| D01 | ProducersService.Delete използва Actors | Грешно изтриване на данни | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D02 | Program няма IMoviesService; MovieService е в единствено число | /Movies не работи | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D03 | Update във всички services не изчаква SaveChangesAsync | Загуба на промени и грешки | P0 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D04 | Create/Edit контролери не са async | Блокиране и незавършени операции | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3), [stage2/async](https://github.com/Simeon088/CinemaTickets/commit/f6f0f3a188e8260fafdfa0beeda250f9c741fd43) |
| D05 | View("NotFound") липсва | HTTP 500 вместо 404 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D06 | Remove(null) в Delete | HTTP 500 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D07 | Movies.Details няма null проверка и изглед | HTTP 500 | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| D08 | Movies/Index има неработещи Orders/Edit връзки | Некоректна навигация | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3), [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/f623cdf1774766ad546ccf1c9bcef04dd185d912) |
| D09 | Filter прави точно съвпадение в паметта | Грешни резултати/производителност | P1 | [stage2/filter](https://github.com/Simeon088/CinemaTickets/commit/9026acf28d99fdd322c7281da7c624138d560350) |
| D10 | MovieService.GetById не включва навигации; Cinema.Name може да е null | Непълни детайли | P1 | [stage2/critical](https://github.com/Simeon088/CinemaTickets/commit/024664e27bfeec916d1479bec2ebea59284cb6f3) |
| S01 | POST без antiforgery | CSRF | P1 | [stage2/csrf](https://github.com/Simeon088/CinemaTickets/commit/d4efa7c0d4298df3f68c562b0527b658c3804fed) |
| S02 | Identity без конфигурация | Мъртъв код, публични промени | P1 | [stage2/identity](https://github.com/Simeon088/CinemaTickets/commit/eb5a67506dabc20eab87e97202fd43ef367d370e) (учебно приложение без login; не за публичен продукционен достъп) |
| S03 | Entity binding и [Bind] | Overposting | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/f623cdf1774766ad546ccf1c9bcef04dd185d912) |
| S04 | Edit не проверява route id | Грешна редакция | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/f623cdf1774766ad546ccf1c9bcef04dd185d912) |
| A01 | EnsureCreated заедно с миграции | Несъвместима схема | P1 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/08abe5ab6dc4bebe157c0f7e5174194edd5020ea) |
| A02 | Seed във всички среди и твърди ID | Крехки връзки | P1 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/08abe5ab6dc4bebe157c0f7e5174194edd5020ea) |
| A03 | HTTP изображения в seed | Mixed content/външна зависимост | P2 | [stage2/database](https://github.com/Simeon088/CinemaTickets/commit/08abe5ab6dc4bebe157c0f7e5174194edd5020ea) |
| A04 | Movie няма валидиране на цена и период | Некоректни данни | P1 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/f623cdf1774766ad546ccf1c9bcef04dd185d912) |
| A05 | Nullable несъответствия | Предупреждения, NRE | P1 | [stage2/nullable](https://github.com/Simeon088/CinemaTickets/commit/2b71aca16f69781f2922caba87a97962d1e92524) |
| A06 | Дублиран CRUD, Actor и Producer | Поддръжка | P2 | [stage2/dry](https://github.com/Simeon088/CinemaTickets/commit/71a2ddfbe10c4f657f380081d000f55c2f97adde) |
| A07 | Липсват ViewModels | Обвързване на UI и база | P2 | [stage2/forms](https://github.com/Simeon088/CinemaTickets/commit/f623cdf1774766ad546ccf1c9bcef04dd185d912) |
| A08 | Недостатъчно логване/страници за грешки | Диагностика | P2 | [stage2/errors](https://github.com/Simeon088/CinemaTickets/commit/7d3a8887fd0378656146c85b8ad27d754f716f5c) |
| A09 | Няма тестове | Регресии | P1 | [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/51062fb1755e495b53fc3f379ea03189231b3536) |
| R01 | bin/obj/.vs и структура | Хигиена | P2 | Етап 1; [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/51062fb1755e495b53fc3f379ea03189231b3536) поправя Linux path |
| R02 | wwwroot/wwwroot, двойно Bootstrap и BS4 класове | Дублиране, лош UI | P2 | [stage2/frontend](https://github.com/Simeon088/CinemaTickets/commit/0206e5a8f66dfd552d21b028790350abbf783ac3) |
| R03 | HTML и input за Bio | Достъпност и HTML | P2 | [stage2/frontend](https://github.com/Simeon088/CinemaTickets/commit/0206e5a8f66dfd552d21b028790350abbf783ac3) |
| R04 | Имена Actor_Movie/Actors_Movies | Конвенции | P2 | запазени имена за съвместимост с историческата схема; параметрите са camelCase |
| R05 | CI само build, без тестове | Не хваща регресии | P1 | [stage2/ci](https://github.com/Simeon088/CinemaTickets/commit/4b07e7f18a23947e721c453183936b084044aef5) |
| R06 | Solution път с неправилен регистър | Linux build се проваля | P0 | [stage2/tests](https://github.com/Simeon088/CinemaTickets/commit/51062fb1755e495b53fc3f379ea03189231b3536) |
| S05 | Connection string в конфигурация | Риск от тайни | P1 | [stage2/config](https://github.com/Simeon088/CinemaTickets/commit/cdde3ba476e3dbf4529c9742d5b0b3f5bf5fa4fd); оригиналът е LocalDB без парола |
