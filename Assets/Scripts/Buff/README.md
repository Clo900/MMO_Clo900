# Buff系统设计与策划配置指南

## 文档目的
- 总结项目内 Buff 系统的架构、数据流与触发点
- 为策划提供面向 Unity 的 Buff 配置说明与规范
- 为程序提供扩展 Buff 模块的指引

## 系统总览
- 核心组件
  - BuffHandler：挂在角色 GameObject 上，维护与调度 Buff 的生命周期与 Tick
  - BuffData：ScriptableObject 形式的 Buff 配置数据
  - BuffInfo：运行时 Buff 状态载体（目标、创建者、层数、计时等）
  - BaseBuffModule：Buff 行为模块基类，所有效果以模块形式承载
  - DamageManger：伤害流程驱动，联动 Buff 的战斗事件钩子
- 关键源码位置
  - [BuffHandler.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffHandler.cs)
  - [BuffData.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffData.cs)
  - [BaseBuffModule.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BaseBuffModule.cs)
  - [BuffDesign.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffDesign/BuffDesign.cs)
  - [ChangePropertyBM.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffModules/ChangePropertyBM.cs)
  - [SpawnGOBM.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffModules/SpawnGOBM.cs)
  - [DamageManger.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Damage/DamageManger.cs)
  - [Character.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Character/Character.cs)

## 核心概念与数据结构
- BuffData（配置）
  - 基本：buffID、buffName、buffDescription、buffIcon、maxStack、pronity
  - 时间：isForever、duration、tickTime
  - 策略：buffTimeUpdateEnum（Add/Replace/Keep）、buffRemoveStackEnum（Reduce/Clear）
  - 钩子：OnCreate/OnReMove/OnTick + OnAttack/OnBeAttacked/OnKill/OnBeKilled
- BuffInfo（运行时）
  - 字段：buffData、buffCreator、buffTarget、currentStack、durationTimer、tickTimer
- BuffHandler（调度）
  - AddBuff：查重与叠加、按策略更新持续时间、调用 OnCreate；随后按 pronity 排序
  - RemoveBuff：按移除策略（Reduce/Clear）处理层数与持续时间并调用 OnReMove
  - Update：逐帧处理 BuffTickAndRemove（Tick 与 生命周期）
- BaseBuffModule（模块基类）
  - Apply(BuffInfo, DamageInfo?)：统一入口，子类实现具体效果
- 战斗事件联动（DamageManger）
  - SubmitDamge：驱动攻击者与受击者的 Buff 事件钩子
    - OnAttack、OnBeAttacked、OnBeKilled、OnKill

## 生命周期与计时
- Tick 执行：tickTimer ≤ 0 时执行 OnTick.Apply；否则 tickTimer 递减
- 生命周期：durationTimer ≤ 0 时移除；否则 durationTimer 递减
- 时间更新策略（叠加时）
  - Add：duration += 配置时长
  - Replace：duration = 配置时长
  - Keep：维持原有时长
- 注意
  - 当前实现将“生命周期与 Tick 的递减”置于 OnTick 非空的条件内。如果不配置 OnTick，则该 Buff 的计时不会递减，可能导致永久存在。配置时请谨慎：不需要 Tick 的 Buff 建议设置一个轻量 OnTick 模块，或确保程序端有移除逻辑。

## 叠加、移除与优先级
- 叠加
  - 判定：存在相同 buffID 时，若 currentStack < maxStack 则叠加一层
  - 时长：按 BuffTimeUpdateEnum 更新 duration
- 移除
  - Reduce：层数自减；归零移除；未归零则刷新持续时间
  - Clear：直接清除全部层数并移除
- 优先级
  - pronity 数值越小，排序越靠前（使用插入排序按 BuffData.pronity 升序）

## 现有模块示例
- 属性变更模块 ChangePropertyBM
  - 位置：[ChangePropertyBM.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffModules/ChangePropertyBM.cs)
  - 作用：按配置对目标 Character.property 的 hp/speed/atk 增减
- 生成物体模块 SpawnGOBM
  - 位置：[SpawnGOBM.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffModules/SpawnGOBM.cs)
  - 作用：在 buffTarget 下实例化预制体并设置局部位置（常用于 OnAttack）

## 策划配置说明
### 1. 创建 BuffData 资产
- 在 Project 视图右键：Create → BuffSystem → BuffData
- 填写字段：
  - buffID：全局唯一标识（示例：Test1_BuffData.asset 的 buffID=1；Test2_BuffData.asset 的 buffID=2）
  - buffName/buffDescription：名称与描述
  - buffIcon：用于 UI 展示的图标（当前项目未含 UI；可预留）
  - maxStack：最大叠加层数（>=1）
  - pronity：优先级（越小越靠前）
  - isForever：是否永久（当前实现未直接使用；见“注意”）
  - duration：持续时间（秒）
  - tickTime：Tick 间隔（秒）
  - buffTimeUpdateEnum：叠加时的持续时间更新策略（Add/Replace/Keep）
  - buffRemoveStackEnum：移除策略（Reduce/Clear）
  - 回调点：按需求绑定模块（OnCreate/OnReMove/OnTick/OnAttack/OnBeAttacked/OnKill/OnBeKilled）
- 示例资产
  - [Test1_BuffData.asset](file:///d:/UnityOfClo900/MMO9/Assets/Data/Test1_BuffData.asset)：30s 攻击力+10，OnCreate/OnReMove 绑定 ChangePropertyBM
  - [Test2_BuffData.asset](file:///d:/UnityOfClo900/MMO9/Assets/Data/Test2_BuffData.asset)：60s，OnAttack 绑定 SpawnGOBM（攻击时生成炸弹）

### 2. 创建并绑定效果模块
- 在 Project 视图右键：Create → BuffSystem → ChangePropertyBM 或 SpawnGOBM
- 在模块资产上配置参数：
  - ChangePropertyBM：property.hp/speed/atk（正负均可）
  - SpawnGOBM：prefab（需为有效预制体）、localPosition（生成位置）
- 在 BuffData 中将模块资产拖拽到对应钩子：
  - OnCreate：Buff 应用时触发（常用于加属性/加状态）
  - OnReMove：Buff 移除时触发（常用于恢复属性/清理状态/销毁物体）
  - OnTick：按 tickTime 周期触发（持续伤害/周期加成等）
  - OnAttack/OnBeAttacked/OnKill/OnBeKilled：由战斗流程驱动的事件钩子

### 3. 程序端应用 Buff（供参考）
```csharp
// 角色需挂载 BuffHandler 组件
var handler = targetGO.GetComponent<BuffHandler>();
var info = new BuffInfo {
    buffData = yourBuffDataAsset,
    buffCreator = creatorGO,
    buffTarget = targetGO,
    currentStack = 1
};
handler.AddBuff(info);
```
- 说明
  - DamageManger 的战斗事件会自动遍历角色的 buffList，触发对应钩子，无需额外代码接线
  - 若 Buff 不需要 Tick 但需要计时，请参考“注意”处理 OnTick 的空值问题

## 配置规范与注意事项
- buffID 必须唯一，避免不同 Buff 出现覆盖或叠加冲突
- maxStack ≥ 1；叠加策略由 buffTimeUpdateEnum 控制
- pronity 越小越先执行；用于决定多个 Buff 的效果顺序
- isForever 当前未被 BuffHandler 显式使用；如需永久 Buff，可设大 duration 或由程序控制
- 不配置 OnTick 时，当前实现不会递减计时与生命周期；如需计时且无 Tick 效果：
  - 建议提供一个空的 OnTick 模块（内部不做任何操作），确保计时递减
  - 或由程序端在特定时机调用 RemoveBuff
- 模块设计建议：
  - 仅在 Apply 中使用 BuffInfo / DamageInfo，不直接依赖具体场景对象
  - 需要回滚的效果在 OnReMove 中对称处理

## UI 展望（供策划/程序参考）
- 可用字段：buffName、buffDescription、buffIcon、currentStack、durationTimer、pronity
- 建议实现：角色 Buff 列表与图标栈显示、剩余时间条、优先级排序展示、详情面板

## 常见问题
- 叠加不生效？
  - 检查 maxStack 与 buffID 是否相同、AddBuff 是否被调用、模块是否在 OnCreate 上绑定
- Buff 不会消失？
  - 检查是否未配置 OnTick；按“注意”处理
- 战斗事件无效果？
  - 确认 DamageManger.SubmitDamge 被调用，角色挂载了 BuffHandler，BuffData 钩子已绑定模块

## 术语表
- Buff：对角色状态/属性的临时或永久性影响
- Tick：按固定间隔执行的周期性效果
- 叠加：同一 Buff 多层叠加的机制
- 钩子：生命周期或战斗事件触发入口

