using VContainer;
using VContainer.Unity;

namespace Learning.VContainerLab
{
    // Stage2 的容器。規格與預期輸出見 Stage2_InjectMonoBehaviour.cs 最上面。
    public sealed class Stage2LifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // TODO 4: 註冊 GreetingService,Lifetime 用 Singleton(跟 Stage1 一樣)。
            builder.Register<GreetingService>(Lifetime.Singleton);

            // TODO 5: 告訴容器「場景裡已經有一個 GreetingLabel,去找到它並注入」。
            //         語法:builder.RegisterComponentInHierarchy<型別>();
            //         想想跟 Stage1 的差別:
            //           Register / RegisterEntryPoint = 容器「自己 new」一個出來
            //           RegisterComponentInHierarchy  = 東西 Unity 已經做好了,容器只負責「找到」+「注入」
            builder.RegisterComponentInHierarchy<GreetingLabel>();
        }
    }
}
