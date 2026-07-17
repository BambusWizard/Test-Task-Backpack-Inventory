# Backpack Inventory - тестовое задание

## RU

### О проекте

Прототип от первого лица на Unity: игрок поднимает предметы в мире, удерживает/перетаскивает их рукой
на физике и укладывает в рюкзак с произвольным числом обезличенных слотов. Задание выполнено с прицелом на
чистую архитектуру и расширяемость, а не только на "чтобы работало". Ниже разобраны конкретные решения.

### Управление

- **E** - поднять предмет, на который смотрит игрок (подсказка `[E] Подобрать`).
- **ЛКМ по предмету, удержание + отвод взгляда** - предмет переходит в режим перетаскивания по физике
  (следует за курсором через `Rigidbody.linearVelocity`, а не телепортируется). Момент перехода - не таймер
  и не угол, а факт того, что рейкаст обзора перестал попадать именно в тот объект, на котором была нажата
  кнопка (ушел в пустоту либо соскользнул на другой интерактивный объект).
- **ЛКМ по пустому месту с предметом в руке** - отпустить/бросить предмет (после чего действует короткая
  задержка перед повторным подбором/броском, чтобы не было мгновенного повторного клика).
- **ЛКМ по рюкзаку** - открыть инвентарь (`[LMB] Открыть`) с пустыми руками, либо положить удерживаемый
  предмет (`[LMB] Положить`), если в рюкзаке есть свободный слот - слоты обезличены, подойдет любой предмет.
  Если у предмета есть выделенная точка крепления на модели рюкзака (см. ниже) и такая же копия уже лежит в
  рюкзаке, подсказка сменится на "`{название}` уже в рюкзаке"; если все слоты заняты - "Нет свободного места".
- **ЛКМ по слоту в открытом инвентаре** - достать предмет обратно в руку и закрыть инвентарь.
- **Esc / клик мимо панели или на крестик** - закрыть инвентарь.
- Предмет также можно положить в рюкзак физически - перетащив предмет вплотную и коснувшись триггер-коллайдера
  рюкзака, пока предмет перетаскивается.

### Архитектура

Код разложен по фиче-сборкам (`Assets/Scripts/<Feature>`), каждая - свой `.asmdef` и namespace, без единой
`Assembly-CSharp`. Внутри каждой фичи - паттерн **MVP**:

- **View** (`MonoBehaviour`) - единственная точка в инспекторе: сериализованные поля, `[Inject]`,
  UnityEvent-колбэки, жизненный цикл Unity, DOTween/физика/трансформы.
- **Presenter** - чистый C#-класс без `UnityEngine.Object`, создается View в `Awake`, несет всю логику
  принятия решений. Благодаря этому презентеры тестируются в изоляции (см. ниже).
- **Model** - пассивные данные/запросы поверх того, что View уже выставила через `[SerializeField]`.

Связи между системами (игрок <-> предметы <-> рюкзак) не завязаны на прямые ссылки друг на друга: используется
DI-контейнер **Extenject/Zenject** и его типизированная шина сигналов (`SignalBus`). `Game.Contracts` держит
только контракты (интерфейсы вроде `IHoverPromptProvider` и классы сигналов) - это разрывает зависимость
между сборками `Game.Items`/`Game.Inventory` и `Game.Player`, который на эти сигналы реагирует. Композиционный
корень - `GameInstaller`, он биндит сквозные сервисы (`ICameraProvider`, `ICursorService`, `IModalUIStack`)
как синглтоны.

Граф сборок без циклов: `Game.Core` <-> `Game.Contracts` <-> `Game.Items` <-> `Game.Player` / `Game.Inventory`;
`Game.Networking` <-> `Game.Items`; `Game.Installers` - композиционный корень поверх `Game.Core`/`Game.Contracts`.

### Технические решения и компромиссы

- **Слоты рюкзака ни к чему не привязаны, а предметы не делятся на типы.** `ItemData` описывает предмет как
  `{ guid, itemName, icon, weight }` - без поля типа/категории, каждый предмет самостоятелен и различается
  только своим `guid`. `BackpackSlot` - просто обезличенная единица вместимости (`isOccupied`/`item`/`itemData`, идентичность -
  позиция в списке, а не отдельное ID-поле), в нее подходит любой предмет, а число слотов - это один
  `int slotCount` в инспекторе `BackpackView`. Отдельно от вместимости есть *необязательный* список
  `ItemAttachmentPoint` (`{ itemData: ItemData, attachmentPoint: Transform }`) на самом рюкзаке - сопоставление
  идет по прямой ссылке на конкретный ассет `ItemData` (то есть фактически по его `guid`), а не по типу.
  Если для положенного предмета в этом списке нашлась свободная точка - он визуально анимируется туда; если
  нет (ни одной точки для этого ассета, либо она уже занята другой его копией) - предмет просто прячется
  внутрь рюкзака, оставаясь при этом физически "в инвентаре". Как побочный эффект
  этого же списка: предметы, у которых есть точка крепления, становятся "уникальными" (в рюкзаке может лежать
  только одна копия - это отдельно проверяет `BackpackModel`), а предметы без точки крепления свободно
  стакаются в любом количестве. Новый предмет - это просто новый ассет `ItemData` (+ префаб): он сразу кладется
  в рюкзак без изменений кода; появится ли у него видимая точка на модели и будет ли он уникальным - решается
  добавлением (или нет) одной строчки в `itemAttachments` конкретного рюкзака, а не кодом.
- **Презентеры тестируемы через интерфейсы**: `BackpackPresenter` работает с
  `IBackpackAttachmentView`, что позволяет подменять реальную `BackpackView` фейком в EditMode-тестах без
  поднятия сцены.
- **Внешний API-вызов вынесен в отдельный сервис** (`Game.Networking`) и включается только по флагу.
  Настоящий эндпоинт/токен нигде не хранятся: `NetworkSecrets.cs` содержит только плейсхолдеры, а
  `InventoryNetworkService` собирает запрос для демонстрации интеграции, но не отправляет его.

### Тесты

`Assets/Scripts/Tests/EditMode` - NUnit EditMode-тесты на презентеры (`BackpackPresenterTests`,
`ItemPresenterTests`, `PlayerPresenterTests`) и на два сервиса `Game.Core` (`ModalUIStackTests`,
`CameraProviderTests`). Общий сетап - в `TestFixtures.cs`: поднимает реальный `SignalBus` через одноразовый
`DiContainer` и собирает минимальный `ItemView` без сцены. Запуск - **Window > General > Test Runner > EditMode** в редакторе.

### Стек

Unity **6000.3.10f1**, Extenject/Zenject (DI + SignalBus), DOTween, TextMesh Pro, ассет
"Modular First Person Controller" (контроллер персонажа, взят как готовое решение и не дорабатывался).

### Что доработать при наличии большего времени

- Добавить PlayMode-тесты поверх текущих EditMode-тестов презентеров.
- Вынести реальные сетевые креды в незакоммиченный конфиг, если потребуется живая интеграция.

---

## EN

### About

A first-person Unity prototype: the player picks up world items, holds/drags them by hand on physics, and
stows them into a backpack with an arbitrary number of generic slots. Built with an eye toward clean,
extensible architecture rather than "just make it work". The decisions below are called out deliberately.

### Controls

- **E** - pick up the item the player is looking at (`[E] Pick up` prompt).
- **LMB on an item, hold + look away** - the item enters drag mode on physics (follows the cursor via
  `Rigidbody.linearVelocity`, not teleported). The trigger isn't a timer or an angle - it fires the instant
  the look-raycast stops hitting the exact object the button was pressed on (either it hits nothing
  interactable anymore, or it slides onto a different interactable).
- **LMB on empty space while holding an item** - releases/drops it (followed by a short cooldown before it
  can be picked up or thrown again, so the same click can't immediately re-trigger).
- **LMB on the backpack** - opens the inventory (`[LMB] Open`) with empty hands, or stows the held item
  (`[LMB] Put away`) if the backpack has a free slot - slots are generic, any item fits. If the item has a
  dedicated attachment point on the backpack model (see below) and a copy of it is already stored, the prompt
  instead reads "`{item name}` is already in the backpack"; if every slot is full, it reads "No free space".
- **LMB on a slot** in the open inventory - takes the item back into hand and closes the inventory.
- **Esc / click outside the panel or on the close button** - closes the inventory.
- An item can also be stowed physically - by dragging it right up against the backpack so it touches the
  backpack's trigger collider while the item is being dragged.

### Architecture

Code is split into feature assemblies (`Assets/Scripts/<Feature>`), each with its own `.asmdef` and
namespace - no monolithic `Assembly-CSharp`. Each feature follows **MVP**:

- **View** (`MonoBehaviour`) - the only Inspector-facing surface: serialized fields, `[Inject]`, UnityEvent
  callbacks, Unity lifecycle, DOTween/physics/transform side effects.
- **Presenter** - a plain C# class with no `UnityEngine.Object` base, constructed by the View in `Awake`,
  holding all decision logic. This is what makes presenters unit-testable in isolation (see below).
- **Model** - passive data/queries over what the View already exposes via `[SerializeField]`.

Cross-system communication (player <-> items <-> backpack) avoids direct references between systems: it goes
through the **Extenject/Zenject** DI container and its typed `SignalBus`. `Game.Contracts` holds only
contracts (interfaces like `IHoverPromptProvider` and signal classes) - this decouples `Game.Items`/
`Game.Inventory` from `Game.Player`, which is what actually reacts to those signals. `GameInstaller` is the
composition root, and it binds cross-cutting services (`ICameraProvider`, `ICursorService`, `IModalUIStack`)
as singletons.

Assembly graph, no cycles: `Game.Core` <-> `Game.Contracts` <-> `Game.Items` <-> `Game.Player` / `Game.Inventory`;
`Game.Networking` <-> `Game.Items`; `Game.Installers` is the composition root on top of
`Game.Core`/`Game.Contracts`.

### Technical decisions and trade-offs

- **Backpack slots aren't tied to anything, and items don't have a type.** `ItemData` just describes an item
  as `{ guid, itemName, icon, weight }` - no type/category field; each item is standalone and distinguished
  only by its own `guid`. `BackpackSlot` is a plain unit of capacity (`isOccupied`/`item`/`itemData`; identity is
  its position in the list, not a separate ID field) that accepts any item, and the slot count is a single
  `int slotCount` on `BackpackView`. Separate from capacity, there's an *optional* `ItemAttachmentPoint` list
  (`{ itemData: ItemData, attachmentPoint: Transform }`) on the backpack - matching is by direct reference to
  a specific `ItemData` asset (effectively its `guid`), not by type. If a free attachment point exists for
  the stowed item, it's visually animated there; if not (no point configured for that asset, or it's already
  claimed by another copy of it), the item is simply tucked inside the backpack, staying physically "in the
  inventory". As a side effect of that same list: items with an attachment point become "unique"
  (only one copy can be stored - enforced separately by `BackpackModel`), while items without one stack
  freely in any quantity. A new item is just a new `ItemData` asset (+ prefab): it's storable immediately with
  zero code changes; whether it gets a visible mount point and becomes unique is decided by adding (or not)
  one entry to a given backpack's `itemAttachments` list, not by code.
- **Presenters are testable through interfaces**: `BackpackPresenter` depends on
  `IBackpackAttachmentView`, so the real `BackpackView` can be swapped for a fake in EditMode tests without
  spinning up a scene.
- **The external API call lives in its own service** (`Game.Networking`) and is gated behind a flag. No real
  endpoint or token is stored anywhere: `NetworkSecrets.cs` only holds placeholders, and
  `InventoryNetworkService` builds the request to demonstrate the integration but never sends it.

### Tests

`Assets/Scripts/Tests/EditMode` - NUnit EditMode tests covering the presenters (`BackpackPresenterTests`,
`ItemPresenterTests`, `PlayerPresenterTests`) and two `Game.Core` services (`ModalUIStackTests`,
`CameraProviderTests`). Shared setup lives in `TestFixtures.cs`: it spins up a real `SignalBus` from a
throwaway `DiContainer` and builds a minimal `ItemView` without a scene. Run via **Window > General > Test
Runner > EditMode** in the Editor.

### Stack

Unity **6000.3.10f1**, Extenject/Zenject (DI + SignalBus), DOTween, TextMesh Pro, the "Modular First Person
Controller" asset (used as-is for character movement, not modified).

### With more time

- Add PlayMode tests on top of the current presenter-level EditMode tests.
- Move real network credentials to an untracked config file if live integration is ever needed.
