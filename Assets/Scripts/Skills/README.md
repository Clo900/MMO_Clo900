# 技能系统设计（基于现有 Buff 系统）

## 设计目标
- 面向 Boss 团战：支持多阶段机制、范围技能、目标选择与仇恨交互
- 高度可配置：策划用资产即可组合技能，无需改动代码
- 解耦清晰：技能执行与效果模块、战斗事件、Buff 应用互相独立
- 易扩展：沿用 ScriptableObject 模块化思想，统一入口方法

## 架构思路
- 组件
  - SkillHandler（挂在角色）：统一管理施法、冷却、GCD 与技能队列
  - SkillData（ScriptableObject）：技能配置资产（时序、资源、范围、目标、模块钩子）
  - SkillInfo（运行时）：一次施法实例的状态（计时、目标集、阶段）
  - BaseSkillModule（ScriptableObject）：技能效果模块基类（统一 Apply 入口）
- 钩子
  - 生命周期：OnCastStart/OnCastTick/OnCastEnd/OnInterrupt/OnChannelStart/OnChannelEnd
  - 命中：OnHit/OnMiss（驱动 DamageManager 与 BuffHandler）
  - 阶段：OnPhaseEnter/OnPhaseExit（配合 Boss 多阶段）
- 与现有系统的衔接
  - 伤害：通过 [DamageManger.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Damage/DamageManger.cs) 提交伤害与触发 Buff 战斗钩子
  - Buff：技能模块可直接创建 BuffInfo 并调用 [BuffHandler.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffHandler.cs) 的 AddBuff

## 流程总览
- 输入校验 → 目标选择 → 施法开始 →（可选）引导/通道 → 发射/生成 → 命中判定 → 提交伤害/应用 Buff → 结束与冷却/GCD → 中断处理

## 数据结构（说明）
- SkillData（配置）
  - 基本：skillID、skillName、skillDescription、skillIcon、category/tags、priority
  - 时序：castTime、isChannel、channelDuration、tickInterval、canMoveWhileCasting
  - 冷却：cooldown、gcd、charges/maxCharges、rechargeTime
  - 资源：resourceType（Mana/怒气等）、costValue、costPerSecond（通道时）
  - 目标：targetType（Self/Single/Area/Cone/Line）、maxTargets、range、areaShape（Circle/Cone/Rect）、areaParams（半径/角度/长度）
  - 选择器：targetFilters（敌/友/自身/标签）、优先级（最近/最高仇恨/血量最低）
  - 钩子模块列表：OnCastStart/OnCastTick/OnCastEnd/OnInterrupt/OnHit/OnMiss/OnChannelStart/OnChannelEnd/OnPhaseEnter/OnPhaseExit
  - 联动：applyBuffs（BuffData 数组与目标作用域）、spawnPrefabs、vfx/sfx
  - 阶段：phaseId、nextPhaseId 条件（血量阈值/时间/触发事件）
- SkillInfo（运行时）
  - caster、targets[]、aimPoint
  - currentState（Idle/Casting/Channeling/Ending/Interrupted）
  - timers：castTimer、channelTimer、cooldownTimer、gcdTimer、tickTimer
  - chargesLeft、lastCastTime
  - phaseState：currentPhase、pendingPhase
  - context：外部数据（例如命中结果、随机种子）
- BaseSkillModule
  - Apply(SkillInfo, DamageInfo?)：效果入口；子类实现（生成物体、位移、伤害、应用 Buff 等）
  - 可选：Undo(SkillInfo) 用于中断或结束时的回滚
- SkillHandler
  - Cast(skillData, inputContext)：校验资源/冷却/GCD与范围；建立 SkillInfo；驱动时序与钩子
  - Update()：处理计时器与 Tick；在合适节点调用模块

## 思维导图（文本）
- SkillSystem
  - Components
    - SkillHandler
    - SkillData
    - SkillInfo
    - BaseSkillModule
  - Hooks
    - OnCastStart
    - OnCastTick
    - OnCastEnd
    - OnInterrupt
    - OnChannelStart
    - OnChannelEnd
    - OnHit
    - OnMiss
    - OnPhaseEnter
    - OnPhaseExit
  - Config(SkillData)
    - Basic(ID/Name/Desc/Icon/Tags/Priority)
    - Timeline(Cast/Channel/TickInterval)
    - Cooldown(CD/GCD/Charges)
    - Resource(Type/Cost/CostPerSec)
    - Targeting(Type/Range/Shape/Params/Filters/Priority)
    - Link(applyBuffs/spawn/vfx/sfx)
    - Phase(PhaseId/Condition)
  - Runtime(SkillInfo)
    - Caster/Targets/AimPoint
    - StateMachine(Idle/Casting/Channeling/Ending/Interrupted)
    - Timers(Cast/Channel/CD/GCD/Tick)
    - Charges/LastCast
    - PhaseState
  - Integration
    - DamageManger(SubmitDamage)
    - BuffHandler(AddBuff)
    - UI(CD/GCD/Progress)
    - BossController(PhaseSwitch)
- 技能系统
  - 组件
    - SkillHandler
    - SkillData
    - SkillInfo
    - BaseSkillModule
  - 钩子
    - OnCastStart / OnCastTick / OnCastEnd
    - OnInterrupt / OnChannelStart / OnChannelEnd
    - OnHit / OnMiss
    - OnPhaseEnter / OnPhaseExit
  - 配置（SkillData）
    - 基本：ID/名称/描述/图标/标签/优先级
    - 时序：cast/Channel/tickInterval
    - 冷却：cooldown/GCD/charges
    - 资源：类型/消耗
    - 目标：类型/范围/形状/过滤
    - 联动：applyBuffs/spawn/vfx/sfx
    - 阶段：phase 与条件
  - 运行时（SkillInfo）
    - caster/targets/aimPoint
    - 状态机：Idle/Casting/Channeling/Ending/Interrupted
    - timers：cast/channel/cooldown/gcd/tick
    - charges/lastCast
    - phaseState
  - 交互
    - DamageManger：提交伤害
    - BuffHandler：施加 Buff
    - UI：读图标/CD/GCD/进度条
    - Boss控制：阶段切换

## 与 Buff 系统的协同
- 技能命中时发起 DamageInfo → DamageManger.SubmitDamge → 触发 Buff 战斗钩子
- 技能模块直接应用 Buff：构造 BuffInfo 并调用 BuffHandler.AddBuff，实现“技能带状态”

## 策划使用流程（说明）
- 在 Project 右键：Create → Skills → SkillData（待实现，先文档） 
- 按需填写：时序/冷却/资源/目标/钩子模块列表
- 通过模块组合完成技能效果；命中模块可选择“提交伤害/应用 Buff/生成物体”
- Boss 阶段技能：在 SkillData 中配置 phase 与条件；由控制器或模块触发阶段切换

## 设计确认事项
- GCD 是否全局生效或按职业分类？
- charges 与 cooldown 并存的细节（补充：是否允许部分充能、快速回充）
- 目标选择优先级的默认规则（最近/仇恨/血量等）
- 通道技能的中断条件与回滚策略
- 阶段切换的触发来源（技能模块/外部Boss控制器）

（本文件为说明文档，待你确认后再生成脚本与资产模板）
