
buff系统设计：
buffid
buffdesc

buff叠加类型，采用枚举形式
是否唯一？唯一的buff不能叠加，唯一存在，再次接受时无效。
是否叠加？叠加buff会在数值上直接相加
除开唯一与叠加外，其余buff都是多重buff，多次计算生效，例如环绕轨道

buff可见类型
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
