using System;
using System.Collections.Generic;

namespace Learning.StateMachineLab
{
    // 詞彙先給你(這部分不是邏輯,直接用)。
    public enum DoorState { Closed, Open, Locked }

    public enum DoorTrigger { Open, Close, Lock, Unlock }

    // ===== 你的練習 =====
    // 把這個類別實作完成,讓 Stage0Demo 跑出預期輸出。
    //
    // 規格:
    // 1. 內部有一張「(現態, 觸發) -> 新態」的查表。允許的轉移只有這四條:
    //      Closed --Open-->   Open
    //      Open   --Close-->  Closed
    //      Closed --Lock-->   Locked
    //      Locked --Unlock--> Closed
    // 2. Current:起始為 Closed,外界只能讀、不能寫。
    // 3. Fire(trigger):查表查得到新態 → 更新 Current;
    //    查不到 → 丟 InvalidOperationException,
    //    訊息帶出現態與觸發(例如:Door cannot 'Open' while 'Locked'.)。
    public sealed class DoorStateMachine
    {
        // TODO 1: 宣告並初始化那張轉移表(想想 key 該用什麼型別才能同時表達「現態 + 觸發」)。

        // TODO 2: Current —— 可讀、起始 Closed、只能由類別內部改。

        // TODO 3: Fire(DoorTrigger trigger) —— 查表 → 更新 Current / 丟例外。
    }
}
