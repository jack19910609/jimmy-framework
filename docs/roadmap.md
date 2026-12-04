# Jimmy Framework — 現況與路線圖

> 先前的規劃沒有存在 repo、memory、Notion 或對話紀錄裡，「現況」是 2026-11-25 從檔案重建的。
> 框架的定位正在重新討論（見「框架重新討論」），M1 之後的里程碑等討論結束再定案。

## 現況（2026-11-25）

| 項目 | 狀態 |
|------|------|
| 規則（skills：jimmy-csharp / jimmy-unity / jimmy-architecture + evals） | ✅ 已完成（2026-06），會隨框架重新討論調整 |
| 專案指示 | ✅ `AGENTS.md` 是唯一來源；`CLAUDE.md` 只 `@AGENTS.md` |
| skills 同步 | ✅ `.agents/skills` 是來源，`tools/sync-skills.ps1` 鏡像到 `.claude/skills` |
| `com.jimmy.*` 套件 | ❌ 一個都還沒有 |
| 套件骨架規格（package-rules.md 寫「pending」） | ❌ 未寫 |
| 依賴：R3 1.3.1、ObservableCollections 3.3.4（NuGet） | ✅ 已裝 |
| 依賴：VContainer 1.19.0、MessagePipe + MessagePipe.VContainer 1.8.2、UniTask 2.5.11、R3.Unity 1.3.1 | ✅ 已裝（UPM git URL，鎖 tag）。R3.Unity 是 R3 官方 Unity 安裝步驟的第二步 |
| 建置／測試流程 | ✅ AGENTS.md「Build & test」，全部用 Unity CLI（Editor 關：batch mode；Editor 開：`com.unity.pipeline` 1.0.1）。目前沒有任何測試 |
| Unity | ✅ 6000.6（`6000.6.0f1`，LangVersion 9.0 / netstandard2.1）。batch mode 開啟編譯 0 錯誤、0 警告 |
| 學習練習 | 🟡 見 `docs/learning.md` |
| Git | ✅ 工作流、Unity 升級、依賴、M0 收尾都已 commit 到 `main` 並 push |

## 已決定（2026-11-25）

- Unity 版本：**6000.6**。
- `AGENTS.md` 當主檔，`CLAUDE.md` 只匯入它。
- skills 以 `.agents/skills` 為來源，用同步腳本產生 `.claude/skills`（Windows 上 symlink 不可靠）。
- `_Learning/` 是沙盒，不套用規則；畢業時照規則重寫。進度記在 `docs/learning.md`。
- Editor 自動化改用 Unity CLI + `com.unity.pipeline`，移除 Unity MCP（2026-11-30）。
  理由：只要裝 CLI，clone 下來 manifest 就會帶好套件；不用 Python server、不用對齊版號，也不用手動放 Roslyn。
  使用者層級的 Unity MCP 留給其他專案用，本專案用 `.claude/settings.local.json` 的 deny 和 `.codex/config.toml` 的 `enabled = false` 關掉。

## 框架重新討論（進行中）

### 定位（2026-11-26）

- **開源公開**，給所有 Unity 開發者用，不只自己的團隊。
- 使用者**不需要懂** DI、R3、事件驅動；照框架的方式寫，就自然寫出職責分明、低耦合的程式。
  VContainer + R3 + MessagePipe 是底層，不是使用者的入門門檻。
- 實作過程也是作者自己的學習（`docs/learning.md`）。

### 定位帶來的新問題（待決定）

- **授權**：repo 目前沒有 LICENSE（沒有授權＝別人在法律上不能用）。常見選擇是 MIT。
- **套件名稱**：公開套件的 reverse-domain 應該是自己擁有的名字；`com.jimmy` 很通用，
  上 OpenUPM 可能撞名。要不要換成 `com.<品牌或帳號>.*`？（會動到「Naming (locked)」）
- **抽象程度**：「不用懂 DI / R3」要做到多徹底？
  - 完全包住：使用者只看到框架自己的 API，換底層也不影響他們；代價是要維護整套包裝。
  - 部分包住：日常寫法用框架的基底類別、產生器、範本；進階需求可以直接用 VContainer / R3。
- **安裝門檻**：R3 核心目前要透過 NuGetForUnity 安裝，對新手是一道關卡。
  使用者裝框架時要裝哪些東西、能不能一步完成，是「人人能用」的關鍵。
- **對外文件**：README、上手教學、範例專案、CHANGELOG、貢獻指南。skills 也可以隨框架附上，
  讓用 AI 寫程式的使用者自動遵守框架規則。
- **品質把關**：公開後要有 CI（GitHub Actions 跑 Unity 測試）和版本規則（SemVer）。

要討論清楚的問題：
- 目標專案：平台（行動、PC、Quest/MR？）、遊戲類型、團隊規模和成員熟悉度
- 「全面」的範圍：要內建哪些模組（流程/狀態、場景、UI、存檔、資源載入、音效、輸入、設定、在地化…），哪些先不做
- 團隊協作要靠什麼：範本／產生器（建套件、Installer、Presenter）、規則自動檢查（Roslyn analyzer）、範例專案、文件、除錯視窗
- 發佈方式：embedded 套件、git URL 或私有 registry；版本號規則
- 層級結構要不要調整（原本的 pool 層級矛盾一起解：jimmy-unity 叫 feature modules 用 `com.jimmy.pool`，
  但層級表不允許）

### 已回答（2026-11-25）

- **平台**：不限。框架只管程式架構，不碰平台相關功能。
- **團隊**：多數成員不熟 VContainer / R3 / MessagePipe → 框架要把複雜度藏起來，
  靠範本、範例和自動檢查帶人，而不是靠每個人讀懂函式庫。
- **第一版模組**：流程 + 場景、UI 框架、存檔 + 設定、資源 + 物件池。
- **協作工具**：程式碼產生器、規則自動檢查（Roslyn analyzer）、範例專案 + 文件、除錯視窗——四個都要。

### 其他基礎模組候選（建議，待確認）

注意用詞：`com.jimmy.core` 在目前架構裡指「只放介面和純資料的套件」，跟「每個遊戲都需要的基礎模組」不是同一件事。
除了上面四組，常見的基礎模組還有：

| 模組 | 做什麼 | 建議 |
|------|--------|------|
| 日誌（logger） | 統一的 `ILogger`，可切換輸出、分等級 | 第一版必要（其他模組都會用） |
| 時間 / 計時 | 暫停、時間縮放、計時器、冷卻 | 第一版 |
| 音效 | BGM / SE 播放、音量分類、跟設定連動 | 第一版或第二版 |
| 輸入抽象 | 把 Input System 包成遊戲動作，UI 和遊戲可切換輸入模式 | 第二版 |
| 在地化 | 文字 / 資源多語系 | 第二版（或直接用 Unity Localization） |
| 非同步載入進度 | 統一的 loading 畫面與進度回報（場景、資源共用） | 跟「流程 + 場景」一起做 |
| 網路、分析、廣告、內購 | 平台或服務相關 | 不放框架（符合「不碰平台」） |

## 里程碑

### M0 — 環境整理
- [x] 決定 Unity 版本
- [x] AGENTS.md / CLAUDE.md 主從關係；skills 同步腳本
- [x] Commit 目前的工作流檔案與 Unity 升級
- [x] 安裝 VContainer、MessagePipe + MessagePipe.VContainer、UniTask、R3.Unity（鎖 tag）
- [x] `com.coplaydev.unity-mcp` 目前追 `#main`，但 MCP server 鎖 10.2.0（使用者層級已是 10.3.0）→ 兩邊鎖同一版
      （2026-11-30：套件鎖 `#v10.3.0`，本機 server 設定同步 `mcpforunityserver==10.3.0`；套件版號與 server 版號一一對應）
- [x] `Assets/Plugins/Roslyn/*.dll.meta` 只有 guid，沒有平台設定 → 確認只勾 Editor，不要進 Player build（已設為不進 git）
      （2026-11-30：本機已改成 Any Platform 關、Editor 開；`execute_code` 強制 Roslyn 驗證可用。資料夾不進 git，新 clone 要重設）
      （已被下方「改用 Unity CLI」取代：Roslyn 資料夾已刪除，Pipeline 自帶 Roslyn）
- [x] `.gitignore` 加 `*.slnx`，並 `git rm --cached jimmy-framework.slnx`
- [x] 確認 6000.6 下可以編譯（batch mode，0 錯誤）
- [x] AGENTS.md 加上建置與測試步驟
- [x] 改用 Unity CLI 取代 Unity MCP：裝 `com.unity.pipeline` 1.0.1、移除 `com.coplaydev.unity-mcp` 和本機的 `Assets/Plugins/Roslyn`（2026-11-30）

### M1 — 框架定位定案
抽象程度、註冊方式、事件 API 先不決定（2026-11-28）：還沒實際用過 VContainer，
也還沒釐清框架要解決哪些問題，現在選只是猜。改成照下面的順序，用實作來回答：
- [ ] 跟著 `docs/learning.md` 的「底層函式庫」路線，各寫一個小練習（需要先完成 M0 的安裝）
- [ ] 列出框架要解決的痛點清單（草稿見下），每一條寫「一般寫法的問題」和「用框架之後」
- [ ] 做一個極小的範例遊戲（主選單 → 遊玩 → 結算 → 存最高分），
      先用一般 Unity 寫法寫一次，看痛點實際出現在哪裡
- [ ] 回頭決定抽象程度、註冊方式、事件 API，寫成一頁定位文件
- [ ] 依結論調整層級表與 skills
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

### M2 之後（待 M1 定案）
原本的順序供參考：套件骨架規格 → core + logger → runtime + 開機流程 → 第一個 feature module
（`com.jimmy.state`，從 `_Learning/StateMachine` 畢業）→ scene、save → ui、pool、editor。
