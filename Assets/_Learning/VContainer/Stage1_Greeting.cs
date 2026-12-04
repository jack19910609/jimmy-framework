using UnityEngine;
using VContainer.Unity;

namespace Learning.VContainerLab
{
    // ===== VContainer Stage1:「需要什麼，別人送來」=====
    //
    // 目標:Greeter 需要 GreetingService,但它「不自己找」——
    //   不寫 GreetingService.Instance、不寫 FindObjectOfType、也不自己 new。
    //   只在建構子上宣告「我需要一個 GreetingService」,由容器(LifetimeScope)送進來。
    //
    // 你要寫的地方(共 5 個 TODO):
    //   - 這個檔案:Greeter 的 TODO 1–3
    //   - Stage1LifetimeScope.cs:TODO 4–5
    //
    // 怎麼跑:
    //   打開 Assets/_Learning/VContainer/Stage1.unity → 按 Play → 看 Console。
    //
    // 跑起來應該看到(順序也要一樣,共三行):
    //   [GreetingService] 被建立了
    //   [Greeter] 被建立了,拿到 GreetingService
    //   [Greeter] Hello, VContainer!
    //
    // 自我檢查:
    //   - 一行都沒有?→ Greeter 沒有被「叫起來」。檢查 TODO 5 是不是用 RegisterEntryPoint。
    //   - 只有前兩行?→ Start() 裡的 TODO 3 還沒寫。
    //   - 紅字 VContainerException?→ 先讀訊息,它會告訴你「誰」缺了「什麼」(第 5 個練習會專門看這個)。
    //
    // 加分實驗(做完主線再玩):
    //   自己再寫一個 Farewell 類別(一樣 IStartable,建構子也要 GreetingService,Start 印 Goodbye),
    //   也註冊成 entry point。然後比較:
    //     a) GreetingService 用 Lifetime.Singleton  →「[GreetingService] 被建立了」印幾次?
    //     b) 改成 Lifetime.Transient                →  又印幾次?為什麼?

    // ---- 這個類別直接給你,不用改 ----
    // 一個普通的 C# 類別:不繼承 MonoBehaviour、沒有 static Instance。
    public sealed class GreetingService
    {
        public GreetingService()
        {
            // 這行讓你親眼看到:是容器幫你 new 的,而且看得出是什麼時候。
            Debug.Log("[GreetingService] 被建立了");
        }

        public string Greet(string name) => $"Hello, {name}!";
    }

    // ---- 你的練習 ----
    // IStartable 是 VContainer 的 entry point 介面(第 3 個練習會細講):
    // 用 RegisterEntryPoint 註冊後,容器建好時會幫你 new 出 Greeter,
    // 並在 Unity 的 Start 時機呼叫它的 Start()。
    // 純 C# 類別本來沒有 Start / Update,這就是讓它「被叫起來」的方法。
    public sealed class Greeter : IStartable
    {
        // TODO 1: 宣告一個欄位存放 GreetingService。
        //         想想:拿到之後還會換掉嗎?用什麼修飾字能讓編譯器幫你保證「不會被換掉」?

        readonly GreetingService greetingService;

        // TODO 2: 寫建構子 —— 參數要一個 GreetingService。
        //         把它存進 TODO 1 的欄位,然後 Debug.Log("[Greeter] 被建立了,拿到 GreetingService")。
        //         注意:你從頭到尾都不會寫 new Greeter(...),是容器看了這個建構子的參數,自己把東西湊齊的。
        public Greeter(GreetingService greetingService)
        {
            this.greetingService = greetingService;
            Debug.Log("[Greeter] 被建立了,拿到 GreetingService");
        }

        public void Start()
        {
            // TODO 3: 用 GreetingService 跟 "VContainer" 打招呼,
            //         印出 "[Greeter] " 加上 Greet 回傳的字串。
            Debug.Log("[Greeter] " + greetingService.Greet("VContainer"));
        }
    }
}
