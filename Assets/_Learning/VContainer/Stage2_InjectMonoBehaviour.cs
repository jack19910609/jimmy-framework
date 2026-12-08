using UnityEngine;
using VContainer;

namespace Learning.VContainerLab
{
    // ===== VContainer Stage2:MonoBehaviour 也要「別人送來」=====
    //
    // 問題:MonoBehaviour 是 Unity 自己 new 的(場景載入、AddComponent、Instantiate),
    //   你不能幫它寫建構子參數,所以 Stage1 的「建構子注入」在這裡用不上。
    // 解法:寫一個普通方法,標上 [Inject]。容器會在 MonoBehaviour 已經存在之後,
    //   呼叫這個方法,把需要的東西當參數送進來。這叫「方法注入」。
    //
    // 你要寫的地方(共 5 個 TODO):
    //   - 這個檔案:GreetingLabel 的 TODO 1–3
    //   - Stage2LifetimeScope.cs:TODO 4–5
    //   GreetingService 沿用 Stage1_Greeting.cs 裡的那個,不用重寫。
    //
    // 怎麼跑:
    //   在 Project 視窗「雙擊」打開 Assets/_Learning/VContainer/Stage2.unity(只開這一個場景)→ Play → 看 Console。
    //   場景裡已經有兩個 GameObject:Stage2LifetimeScope 和 GreetingLabel,都掛好元件了。
    //
    // 跑起來應該看到(順序也要一樣,共四行):
    //   [GreetingService] 被建立了
    //   [GreetingLabel] Construct 被呼叫,拿到 GreetingService
    //   [GreetingLabel] Awake
    //   [GreetingLabel] Hello, MonoBehaviour!
    //   觀察:Construct 比 Awake 還早。想想為什麼(提示:LifetimeScope 也是 MonoBehaviour,而且搶先跑)。
    //
    // 自我檢查:
    //   - 沒有 Construct 那行,而且 Start 噴 NullReferenceException?
    //     → 容器沒有對 GreetingLabel 注入。檢查 TODO 2 有沒有 [Inject]、TODO 5 有沒有寫。
    //
    // 加分實驗(做完主線再玩):
    //   把 TODO 5 那行註解掉再 Play,跟 Stage1「少註冊 GreetingService」的錯誤比較:
    //     a) 這次 Console 有沒有 VContainerException?錯誤在哪裡、哪個時機才出現?
    //     b) 哪一種比較好抓?這對「之後要不要在開場就檢查整張清單」有什麼啟示?

    // ---- 你的練習 ----
    public sealed class GreetingLabel : MonoBehaviour
    {
        // TODO 1: 宣告一個欄位存放 GreetingService。
        //         想想:Stage1 用了 readonly,這裡還能用嗎?為什麼?
        //         (提示:readonly 欄位只能在哪裡被賦值?)

        private GreetingService _greetingService;

        // TODO 2: 寫一個方法,名字慣例叫 Construct,參數要一個 GreetingService。
        //         在方法上面標 [Inject](它在 VContainer 這個 namespace,檔案最上面已經 using 了)。
        //         方法裡:存進 TODO 1 的欄位,然後 Debug.Log("[GreetingLabel] Construct 被呼叫,拿到 GreetingService")。
        //         注意:這個方法你自己一次都不會呼叫,是容器呼叫的。

        [Inject]
        void Construct(GreetingService greetingService)
        {
            _greetingService = greetingService;
            Debug.Log("[GreetingLabel] Construct 被呼叫,拿到 GreetingService");
        }

            // ---- 這個直接給你,用來看順序 ----
        void Awake()
        {
            Debug.Log("[GreetingLabel] Awake");
        }

        void Start()
        {
            // TODO 3: 用 GreetingService 跟 "MonoBehaviour" 打招呼,
            //         印出 "[GreetingLabel] " 加上 Greet 回傳的字串。
            Debug.Log("[GreetingLabel] " + _greetingService.Greet("MonoBehaviour"));
        }
    }
}
