# 學習追蹤（`Assets/_Learning/`）

`_Learning/` 是沙盒：裡面的程式**不套用** jimmy-csharp / jimmy-unity / jimmy-architecture 的規則，
目的是先把寫法搞懂。要放進框架時一律**照規則重寫**，不直接搬程式。

每個主題記四件事：學什麼、有趣的地方、跟框架的關係、目前進度。
新增練習時在這裡加一筆；畢業時填上去向。

| 主題 | 檔案 | 進度 | 畢業去向 |
|------|------|------|----------|
| Fluent Builder | `FluentBuilder/` | ✅ 範例完成 | 設計框架的設定 API 時參考 |
| ObservableCollections | `ObservableCollections/` | ✅ 範例完成 | `com.jimmy.ui` 列表綁定（待定） |
| 狀態機 | `StateMachine/Stage0_DoorStateMachine.cs` | 🟡 Stage0 待你完成（TODO 1–3，`Stage0Demo` 還沒建立） | `com.jimmy.state` |
| VContainer 基礎 | `VContainer/Stage1_*`、`Stage2_*`（各有 LifetimeScope 和場景） | ✅ Stage1 完成（建構子注入、少註冊的錯誤）；✅ Stage2 完成（`[Inject]` 方法注入；元件沒註冊只會得到 NRE）；下一步：Entry point `ITickable` | 決定框架的抽象程度 |
| R3 基礎 | （尚未建立） | ⬜ 可以開始 | 同上 |
| MessagePipe 基礎 | （尚未建立） | ⬜ 可以開始 | 同上 |

## 底層函式庫路線（框架定位的前置作業）

框架要把這三個函式庫「藏起來」，作者自己得先知道藏的是什麼。每一步都是一個小練習，
做完在上表打勾。

### VContainer — 「需要什麼，別人送來」
1. 一個 `LifetimeScope`，註冊一個純 C# 類別，另一個類別在建構子裡拿到它
   （體會：不用 `Instance`、不用 `Find`）
2. MonoBehaviour 用 `[Inject]` 方法拿到服務（MonoBehaviour 不能有建構子）
3. Entry point：`IStartable` / `ITickable`，讓純 C# 類別也能有 Start / Update
4. 父子 scope：全遊戲共用的服務放在根 scope，只屬於某個場景的放在子 scope，
   換場景時自動清掉
5. 故意少註冊一個東西，看錯誤訊息長什麼樣（之後設計產生器和檢查時會用到）

### R3 — 「可以觀察的值」
1. `ReactiveProperty<int>` + `Subscribe`：值一變就收到通知；晚訂閱的人也會立刻拿到目前的值
2. 訂閱的生命週期：`AddTo(destroyCancellationToken)`，以及忘了解除會發生什麼
3. 幾個常用運算子：`Where`、`Select`、`DistinctUntilChanged`

### MessagePipe — 「發事件的人不用知道誰在聽」
1. `IPublisher<T>` / `ISubscriber<T>` 經由 VContainer 注入，發一個事件、兩個地方收到
2. 為什麼每種訊息都要 `RegisterMessageBroker<T>`（Unity / IL2CPP 的限制）
3. 跟 R3 的分工：持續變化的值用 R3，一次性的事件用 MessagePipe

---

## Fluent Builder

- **學什麼**：每個 `WithX()` 都回傳 `this`，所以設定可以串成一行，最後由 `Build()` 一次產生物件。
- **有趣的地方**：把「怎麼設定」和「產出什麼」分開，呼叫端讀起來就像在描述需求。
- **跟框架的關係**：VContainer 的註冊就是這種寫法
  （`builder.Register<Foo>(Lifetime.Singleton).As<IFoo>()`）。jimmy-architecture 的
  Law of Demeter 也特別說明了：這種每一步回傳同層級值的串接**不算**違規。
- **可以再想的**：
  - 這版 builder 是可變的（同一個 builder 呼叫兩次 `Build()` 會共用設定）。
    另一種做法是每一步都回傳新的 builder（不可變），各有什麼代價？
  - `Build()` 是檢查設定合不合法的最佳時機，例如 radius ≤ 0 就丟例外。

## ObservableCollections

- **學什麼**：`ObservableRingBuffer<T>` + `CreateView(...)`：資料集合一變，對應的 view
  （這裡是按鈕 GameObject）就自動新增或移除。
- **有趣的地方**：資料和畫面的同步交給 `ISynchronizedView` 管理，不用自己比對差異。
  `ViewChanged` 事件用 `in` 參數傳 struct，避免複製。
- **跟框架的關係**：UI 列表（背包、排行榜）的資料綁定。作者另外出了 R3 整合版，
  跟框架的 R3 路線相容。
- **可以再想的**：view 被移除時要自己 `Destroy` GameObject（範例在 `ViewChanged` 裡做了），
  這個責任將來放在 presenter 還是 view？

## 狀態機

- **學什麼**：用一張「(現態, 觸發) → 新態」的表來描述所有合法轉移；
  表裡查不到就代表這個轉移不合法。
- **有趣的地方**：轉移規則變成資料，不再是一堆 `if/switch`。想新增轉移只要加一列，
  不用改邏輯（開放封閉原則）。
- **跟框架的關係**：這是 `com.jimmy.state` 的 `IStateMachine<TState, TTrigger>` 的雛形。
  框架提供機制，遊戲自己定義狀態和觸發（DoorState 這種名詞只會出現在遊戲層）。
- **建議的後續階段**（Stage0 做完再開始）：
  1. Stage1：改成泛型 `StateMachine<TState, TTrigger>`，用 Fluent 寫法設定轉移表
     （跟上面的 Builder 主題接起來）
  2. Stage2：`Current` 改成 R3 `ReadOnlyReactiveProperty<TState>`，UI 可以直接訂閱
  3. Stage3：加 guard 條件、進入／離開狀態時的動作
  4. Stage4：用 VContainer 註冊，畫面只拿到唯讀介面（`IStateReader<TState>`），
     只有流程控制拿得到 `Fire`
