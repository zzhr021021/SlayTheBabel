using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SerializeReferenceEditor;

/* 
buff系统设计：
buffid

buff类型，采用枚举形式
是否唯一？唯一的buff不能叠加，唯一存在，再次接受时无效。
是否叠加？叠加buff会在数值上直接相加
（除开唯一与叠加外，其余buff都是多重buff，多次计算生效，例如环绕轨道）
是否可见？有些buff不在游戏内的view里可见但是正常计算

条件action：
数值-1 条件action （受伤、回合）
数值+1 条件action （出牌、回合）

轮回Buff：
loopcount：降到0时重置为n，或者加到n时重置为0

触发action：
降到0时候触发action
升到loopcount的时候触发action
action（回合开始、回合结束...） -> action（造成一次群体伤害、增加2mana等）

...




*/

public enum BuffStackPolicy
{
    Ignore,             // 已存在时忽略
    AddStacks,          // 增加层数
    MultipleInstances   // 允许多个独立实例
}

[CreateAssetMenu(menuName = "Data/Buff")]
public class BuffData : ScriptableObject
{
    [field : SerializeField] public int ID {get; private set;}
    [field : SerializeField] public string Description {get; private set;}
    [field : SerializeField] public Sprite Image {get; private set;}
    
    [field : SerializeReference, SR] public Effect ManualTargetEffect {get; private set;} = null;
    [field : SerializeField] public List<AutoTargetEffect> OtherEffects {get; private set;}
    [field : SerializeField] public bool IsDeplete {get; private set;}
    [field : SerializeField] public bool IsVoid {get; private set;}
}
