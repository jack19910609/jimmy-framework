# Jimmy Framework — 路線圖

> 先看「一眼看現況」；細節在「里程碑」。做完一個里程碑或一個步驟時，更新這份文件。

## 一眼看現況（2026-12-11）

| | 內容 |
|---|------|
| ✅ 已完成 | **M0 環境整理**：Unity 6000.6、依賴全部裝好並鎖版本、AGENTS.md 工作流、skills 同步腳本、Unity CLI 建置／測試流程 |
| ✅ 已完成 | **Core 定位初步定案**（2026-12-11）：Core 只放介面和機制，所有系統都是選裝模組（見「已決定」） |
| 🟡 進行中 | **M1 第 1 步：底層函式庫練習**。VContainer Stage1、Stage2 完成；下一步 Stage3、Stage4，做完決定更新迴圈要用哪個方案。狀態機 Stage0 還在等你寫 TODO |
| ⬜ 接下來 | M1 其餘步驟：R3 / MessagePipe 練習 → 痛點清單 → 極小範例遊戲 → 定位文件 → 重寫層級表與 skills |
| ⬜ 之後 | M2 起才開始寫 `com.jimmy.*` 套件（目前一個都沒有） |

## 里程碑

### ✅ M0 — 環境整理（2026-11-30 完成）
- [x] 決定 Unity 版本（6000.6）並確認可以編譯（batch mode，0 錯誤、0 警告）
- [x] AGENTS.md 當主檔、CLAUDE.md 只匯入它；skills 同步腳本
- [x] 安裝 VContainer、MessagePipe + MessagePipe.VContainer、UniTask、R3.Unity（UPM git URL，鎖 tag）
- [x] `.gitignore` 加 `*.slnx`，並 `git rm --cached jimmy-framework.slnx`
- [x] AGENTS.md 加上建置與測試步驟
- [x] 改用 Unity CLI 取代 Unity MCP：裝 `com.unity.pipeline` 1.0.1，移除 `com.coplaydev.unity-mcp` 和本機的 `Assets/Plugins/Roslyn`
      （原本「unity-mcp 和 server 鎖同一版」「Roslyn DLL 只進 Editor」兩項已因此不再需要）

### 🟡 M1 — 框架定位定案（進行中）
抽象程度、註冊方式、事件 API 先不決定（2026-11-28）：還沒實際用過 VContainer，
也還沒釐清框架要解決哪些問題，現在選只是猜。改成照下面的順序，用實作來回答：

- [ ] **1. 底層函式庫各寫一個小練習**（路線和進度在 `docs/learning.md`）
  - 🟡 VContainer：✅ Stage1（建構子注入）、✅ Stage2（`[Inject]` 方法注入）。接下來兩個階段要回答 Core 的待決定問題：
    - Stage3：Entry point。驗證多個 `IAsyncStartable.StartAsync` 是不是同時開始；試著用一個 Flow 明確寫出初始化順序
    - Stage4：父子 scope。子 scope 被釋放時清掉什麼；每個 scope 一個 Flow 行不行得通
    - Stage5：故意少註冊，看錯誤訊息
  - ⬜ R3：未開始
  - ⬜ MessagePipe：未開始
  - （另外：狀態機 Stage0 待你完成 TODO 1–3，之後會變成 `com.jimmy.state` 的雛形）
  - （另外：多場景架構練習，接在 VContainer Stage4 之後，會變成第 3 步範例遊戲的場景骨架）
- [ ] **2. 痛點清單**：每一條寫「一般寫法的問題」和「用框架之後」（草稿見下）
- [ ] **3. 極小範例遊戲**（主選單 → 遊玩 → 結算 → 存最高分），
      先用一般 Unity 寫法寫一次，看痛點實際出現在哪裡
- [ ] **4. 一頁定位文件**：回頭決定抽象程度、註冊方式、事件 API，以及層級結構（含 pool 放哪一層）
- [ ] **5. 依結論調整層級表與 skills**
  - 重寫時逐項檢查（來源：2026-12 用 `/claude-api` prompt-audit 健檢舊版 skills 的發現）：
    - 同一件事只在一個地方定義，其他地方引用它，不重複寫（舊版的 C# event 範圍、core 介面有兩份互相矛盾的說法）
    - 只引用已經存在的檔案（舊版引用了還沒寫的「套件結構文件」）
    - evals 的預期答案逐題對照規則，特別是「遊戲用語不能出現在 `com.jimmy.*`」（舊版有兩題把遊戲事件放進框架套件）
    - 還沒決定的事不寫成定案（舊版命名寫「locked」，roadmap 卻列為待決定）
    - 規則的理由不依賴特定 Unity 版本的行為（例如 `Camera.main` 的說明）
  - 改完後再跑一次 prompt-audit 確認

#### 痛點清單（草稿）

| 常見痛點 | 一般寫法的問題 | 框架給的 |
|----------|----------------|----------|
| 系統之間互相找（`GameManager.Instance`、`FindObjectOfType`） | 依賴藏在程式裡，改一個壞一片，很難測試 | 需要什麼就在建構子寫出來，框架送過來（VContainer） |
| UI 要跟著資料變 | 每幀在 `Update` 檢查，或到處手動刷新，常常漏刷 | 資料一變，UI 自動更新（R3） |
| A 發生事情要通知 B、C、D | 直接呼叫就互相認識；C# event 忘了取消訂閱會洩漏 | 發送的人不用知道誰在聽，訂閱自動解除（MessagePipe） |
| 遊戲流程散在各處 | 開機 → 選單 → 遊戲 → 結算寫在一堆 `if` 和場景裡，流程看不見 | 狀態機驅動流程，場景載入跟著狀態走 |
| UI 畫面開關、返回鍵、彈窗堆疊 | 每個專案都重寫一次 | UI 畫面管理 |
| 存檔、設定 | 格式各寫各的，改版後舊檔讀不了 | 存檔模組（含版本升級） |
| 頻繁生成和銷毀物件 | GC 造成卡頓 | 物件池 |
| 出問題時不知道是誰改了值、誰發了事件 | 只能到處加 log | 除錯視窗 |

### ⬜ M2 之後（待 M1 定案）
原本的順序供參考：套件骨架規格 → core + logger → runtime + 開機流程 → 第一個 feature module
（`com.jimmy.state`，從 `_Learning/StateMachine` 畢業）→ scene、save → ui、pool、editor。
公開前還要處理「待決定」裡的授權、套件名稱、安裝門檻、對外文件、CI。

## 已決定

### 定位（2026-11-26）
- **開源公開**，給所有 Unity 開發者用，不只自己的團隊。
- 使用者**不需要懂** DI、R3、事件驅動；照框架的方式寫，就自然寫出職責分明、低耦合的程式。
  VContainer + R3 + MessagePipe 是底層，不是使用者的入門門檻。
- 實作過程也是作者自己的學習（`docs/learning.md`）。

### Core 定位（2026-12-11）
- **框架形態**：以 VContainer 為基礎的通用模組化框架。每個系統都是選裝套件；
  使用者可以用 Jimmy 的實作，也可以自己寫，只要實作 Core 的介面。Core 必裝。
- **Core 只放介面和機制，不放任何系統**：
  1. 模組註冊約定：直接採用 VContainer 的 `IInstaller`，每個模組附一個安裝類別，不自己發明
  2. 生命週期與暫停：依順序初始化（含非同步）、可暫停的更新
  3. 日誌介面
- 場景、存檔、音效、UI、資源、事件都是選裝模組。
- **依據**：對照作者舊專案的 ServiceLocator（Global／Scene／GameObject 三層容器、Update 類生命週期介面、
  `IPausable` + 暫停等級、SOAP 事件）和 VContainer，只有「暫停」和「非同步初始化順序」是 VContainer 沒有的，
  所以 Core 自己要補的只有這兩項。舊架構最痛的是「註冊順序容易出錯」。
- **研究結果**（GitHub 上的同類專案）：
  - 沒有專案依照依賴自動排初始化順序。常見做法是每個 scope 一個 Flow，在裡面明確寫出載入順序，
    或依註冊順序逐一 await 並提供 ready 狀態。
  - VContainer 文件確認：所有 `IAsyncStartable.StartAsync` 會同時開始，後面的階段不會等它們。
  - VContainer 沒有暫停；另一種做法是把遊戲時間和不受暫停影響的時間分開（暫停時遊戲時鐘的 delta 為 0）。

### 範圍（2026-11-25）
- **平台**：不限。框架只管程式架構，不碰平台相關功能。
- **使用者**：多數人不熟 VContainer / R3 / MessagePipe → 框架要把複雜度藏起來，
  靠範本、範例和自動檢查帶人，而不是靠每個人讀懂函式庫。
- **第一版模組**：流程 + 場景、UI 框架、存檔 + 設定、資源 + 物件池。
- **協作工具**：程式碼產生器、規則自動檢查（Roslyn analyzer）、範例專案 + 文件、除錯視窗——四個都要。

### 開發環境
- Unity **6000.6**（2026-11-25）。
- `AGENTS.md` 當主檔，`CLAUDE.md` 只匯入它（2026-11-25）。
- skills 以 `.agents/skills` 為來源，用同步腳本產生 `.claude/skills`（Windows 上 symlink 不可靠）（2026-11-25）。
- `_Learning/` 是沙盒，不套用規則；畢業時照規則重寫。進度記在 `docs/learning.md`（2026-11-25）。
- Editor 自動化改用 Unity CLI + `com.unity.pipeline`，移除 Unity MCP（2026-11-30）。
  理由：只要裝 CLI，clone 下來 manifest 就會帶好套件；不用 Python server、不用對齊版號，也不用手動放 Roslyn。
  使用者層級的 Unity MCP 留給其他專案用，本專案用 `.claude/settings.local.json` 的 deny 和 `.codex/config.toml` 的 `enabled = false` 關掉。
- skills 先不逐行修改，等 M1 第 5 步照新架構重寫（2026-12-04）。

## 待決定

### M1 會回答的
- **更新迴圈怎麼做**（VContainer Stage3、Stage4 做完再決定）：
  - A：Core 完全接手所有更新
  - B：全部用 VContainer 的 `ITickable`，每個服務自己檢查暫停
  - C：混合，要暫停的用 Core 的介面，不暫停的用 `ITickable`（目前傾向這個）
  - D：遊戲時鐘暫停，暫停時 delta 為 0
- **驅動器放哪一層**：驅動更新和初始化的程式需要 VContainer，可能要從純 C# 的 core 移到 runtime 層。
- **共用介面放哪裡**：資源載入這類多個模組都要用的介面，要放進 Core，
  還是各自成一個 abstractions 套件（目前傾向後者）。
- **抽象程度**：「不用懂 DI / R3」要做到多徹底？
  - 完全包住：使用者只看到框架自己的 API，換底層也不影響他們；代價是要維護整套包裝。
  - 部分包住：日常寫法用框架的基底類別、產生器、範本；進階需求可以直接用 VContainer / R3。
- **註冊方式、事件 API**：跟著抽象程度一起決定。
- **層級結構**：要不要調整。順便解決 pool 的矛盾：jimmy-unity 叫功能模組用 `com.jimmy.pool`，
  但層級表把 pool 放在功能模組之上，不允許它們依賴。

### 公開前要決定的
- **授權**：repo 目前沒有 LICENSE（沒有授權＝別人在法律上不能用）。常見選擇是 MIT。
- **套件名稱**：公開套件的 reverse-domain 應該是自己擁有的名字；`com.jimmy` 很通用，
  上 OpenUPM 可能撞名。要不要換成 `com.<品牌或帳號>.*`？（會動到 AGENTS.md 的「Naming (locked)」）
- **安裝與發佈**：R3 核心目前要透過 NuGetForUnity 安裝，對新手是一道關卡。
  使用者要裝哪些東西、能不能一步完成；發佈用 git URL 還是 OpenUPM。
- **對外文件**：README、上手教學、範例專案、CHANGELOG、貢獻指南。skills 也可以隨框架附上，
  讓用 AI 寫程式的使用者自動遵守框架規則。
- **品質把關**：CI（GitHub Actions 跑 Unity 測試）和版本規則（SemVer）。

### 其他基礎模組候選（建議，待確認）

注意用詞：`com.jimmy.core` 在目前架構裡指「只放介面和純資料的套件」，跟「每個遊戲都需要的基礎模組」不是同一件事。
除了第一版的四組，常見的基礎模組還有：

| 模組 | 做什麼 | 建議 |
|------|--------|------|
| 日誌（logger） | 統一的 `ILogger`，可切換輸出、分等級 | 第一版必要（其他模組都會用） |
| 時間 / 計時 | 暫停、時間縮放、計時器、冷卻 | 第一版 |
| 音效 | BGM / SE 播放、音量分類、跟設定連動 | 第一版或第二版 |
| 輸入抽象 | 把 Input System 包成遊戲動作，UI 和遊戲可切換輸入模式 | 第二版 |
| 在地化 | 文字 / 資源多語系 | 第二版（或直接用 Unity Localization） |
| 非同步載入進度 | 統一的 loading 畫面與進度回報（場景、資源共用） | 跟「流程 + 場景」一起做 |
| 網路、分析、廣告、內購 | 平台或服務相關 | 不放框架（符合「不碰平台」） |

## 目前環境

| 項目 | 狀態 |
|------|------|
| Unity | 6000.6（`6000.6.0f1`，LangVersion 9.0 / netstandard2.1） |
| 依賴（UPM git URL，鎖 tag） | VContainer 1.19.0、MessagePipe + MessagePipe.VContainer 1.8.2、UniTask 2.5.11、R3.Unity 1.3.1、`com.unity.pipeline` 1.0.1 |
| 依賴（NuGetForUnity） | R3 1.3.1、ObservableCollections 3.3.4 |
| 建置／測試 | AGENTS.md「Build & test」，全部用 Unity CLI。目前沒有任何測試 |
| 規則 | skills：jimmy-csharp / jimmy-unity / jimmy-architecture + evals（2026-06 寫的，M1 第 5 步會重寫） |
| `com.jimmy.*` 套件 | 一個都還沒有；套件骨架規格也還沒寫 |
