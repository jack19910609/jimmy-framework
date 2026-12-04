using VContainer;
using VContainer.Unity;

namespace Learning.VContainerLab
{
    // LifetimeScope = 一個「容器」,掛在場景的 GameObject 上。
    // 場景載入時(Awake)它會呼叫 Configure,照你寫的清單把容器建起來。
    // 規格與預期輸出見 Stage1_Greeting.cs 最上面。
    //
    // 註:這個類別是 MonoBehaviour(LifetimeScope 繼承自它),
    //     所以檔名必須跟類別名一樣,Unity 才能把它掛到 GameObject 上。
    public sealed class Stage1LifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // TODO 4: 註冊 GreetingService,Lifetime 用 Singleton。
            //         語法:builder.Register<型別>(Lifetime.XXX);
            //         Lifetime 決定「要幾個實體」:
            //           Singleton = 整個 scope 只有一個,大家拿到同一個
            //           Transient = 每次有人要,就 new 一個新的
            //           Scoped    = 每個 scope 一個(第 4 個練習「父子 scope」才看得出差別)
            builder.Register<GreetingService>(Lifetime.Singleton);

            // TODO 5: 把 Greeter 註冊成 entry point。
            //         語法:builder.RegisterEntryPoint<型別>();
            //         想想:如果改用一般的 Register<Greeter>(...),會發生什麼事?
            //         (提示:容器很「懶」,沒人跟它要 Greeter,它就不會 new。)
            builder.RegisterEntryPoint<Greeter>();
        }
    }
}
