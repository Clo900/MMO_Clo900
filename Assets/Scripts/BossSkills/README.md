# Boss技能系统设计（状态机与技能彻底分离）

## 文档目的
- 专注Boss技能体系的设计，明确“时间轴+状态机”驱动的施放方式
- 为策划提供可配置的资产结构与流程，避免改代码即可组合技能
- 与现有伤害与Buff系统打通，保持模块化与解耦

## 设计原则
- 严格解耦：Boss 状态机仅负责“状态/阶段决策与事件发布”，不直接触发技能
- 单一职责：技能系统仅负责“时间轴调度与技能执行”，不参与状态决策
- 事件驱动：状态机通过事件总线发布 PhaseChanged/StateChanged；技能调度订阅事件并切换时间轴
- 强策划可配置：状态机、时间轴、技能、模块均以 ScriptableObject 资产配置组合
- 可视化提示：技能层面提供 Telegraph/VFX/SFX；状态机仅产出阶段事件

## 架构总览（分离后的组件边界）
- 状态机侧（决策域）
  - BossStateController（挂在 Boss）：运行状态机，评估条件，发布 PhaseChanged/StateChanged 事件
  - BossPhaseAsset（ScriptableObject）：阶段定义与进入/退出条件（血量/时间/计数器/外部信号）
  - BossConditionModule（ScriptableObject）：条件插件（HP≤X%、时间≥T、技能命中次数≥N、外部剧情标记等）
- 技能侧（执行域）
  - BossSkillScheduler（挂在 Boss）：订阅状态事件；选择并启动对应 BossTimeline；调度技能执行
  - BossTimeline（ScriptableObject）：技能时间轴（事件序列：timeOffset/skillRef/循环/并发/syncTag）
  - BossSkillData（ScriptableObject）：技能配置（类型、目标、形状、时序、模块、联动 Buff/VFX/SFX）
  - BossSkillInfo（运行时）：施放实例状态（状态机、计时器、目标集、上下文）
  - BaseBossSkillModule（ScriptableObject）：技能效果模块（Damage/ApplyBuff/Spawn/位移/Telegraph等）
- 系统协同
  - 伤害：构造 DamageInfo → 调用 [DamageManger.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Damage/DamageManger.cs)
  - Buff：构造 BuffInfo → 调用 [BuffHandler.cs](file:///d:/UnityOfClo900/MMO9/Assets/Scripts/Buff/BuffHandler.cs)
  - 事件总线：状态机仅发布阶段事件；调度器仅消费事件进行时间轴切换与技能触发

## 数据结构（说明）
- BossPhaseAsset（配置）
  - phaseId、phaseName
  - enterConditions（ConditionModule[]）
  - exitConditions（ConditionModule[]）
  - meta：优先级/并发策略/是否可循环
- BossConditionModule（配置）
  - 参数：hpThreshold、timeThreshold、counterKey与目标值、externalTag 等
  - 评估：返回 true/false；仅供状态机使用
- BossTimeline（配置）
  - events[]：timeOffset、skillRef（BossSkillData）、repeat（循环规则）、syncTag（同步标记）
  - rules：并发、循环窗口、节拍同步（分段AOE）
- BossSkillData（配置）
  - 基本：skillID、skillName、skillDescription、skillIcon、category（AOE/单体/环境）、priority
  - 时序：castTime、isChannel、channelDuration、telegraphTime、tickInterval
  - 目标：scope（Global/Area/Single）、maxTargets、range
  - 形状：areaShape（Circle/Cone/Line/Rect）、areaParams（半径/角度/长度/宽度）
  - 选择器：selector（HighestAggro/Random/Nth/Farthest/Nearest/指定角色Tag）
  - 模块列表：OnCastStart/OnCastTick/OnCastEnd/OnInterrupt/OnChannelStart/OnChannelEnd/OnHit/OnMiss
  - 联动：applyBuffs（BuffData[] + 作用目标）、spawnPrefabs、vfx/sfx、knockback/move
- BossSkillInfo（运行时）
  - caster（Boss）、targets[]、aimPoint
  - state（Idle/Casting/Channeling/Ending/Interrupted）
  - timers：cast/channel/tick
  - context：命中结果、随机种子、syncTag
- BaseBossSkillModule
  - Apply(BossSkillInfo, DamageInfo?)：效果入口；子类实现具体行为
  - 可选Undo(BossSkillInfo)：用于中断/阶段切换的回滚
- BossStateController
  - 仅持有：阶段集合、条件模块、当前阶段与计时器
  - 仅发布：PhaseChanged/StateChanged 事件；不触发技能
- BossSkillScheduler
  - 仅持有：当前Timeline、事件指针、全局技能计时器
  - 仅订阅：状态事件；仅负责 timeline 触发技能

## 事件与数据流（严格分离）
- 状态机域
  - 输入：Boss 属性（HP/计时器/外部标记）、ConditionModule
  - 输出事件：PhaseChanged(phaseId)、StateChanged(stateName)
- 技能域
  - 输入事件：PhaseChanged → 选择并启动对应 BossTimeline
  - 时间轴执行：到达 timeOffset → 触发 BossSkillData → 产出 Telegraph/VFX/SFX → 命中 → Damage/ApplyBuff
  - 输出：可选技能级事件（SkillStarted/SkillEnded）供 UI 或分析使用
- 约束：状态机不得直接持有或调用 BossSkillData/Module；技能调度不得评估状态机条件（只消费事件）

## 技能类型与目标选择
- 全屏AOE：scope=Global；对全体目标施放；常用于狂怒阶段或节奏点
- 范围技能：scope=Area + areaShape/areaParams；单次或持续伤害；可配警告区域
- 单体指向：scope=Single + selector；如对仇恨最高或随机玩家释放技能
- 复合技能：在模块层面组合（如先Telegraph→延迟命中→应用Buff→击退）

## 与Buff/伤害系统协同
- 命中时构造DamageInfo → SubmitDamge → 驱动Buff战斗钩子
- 直接应用Buff：构造BuffInfo → AddBuff，实现“技能附带状态/禁锢/易伤等”

## 策划配置流程
- 配置状态机域
  - 创建 BossPhaseAsset：设置 enter/exit 条件（ConditionModule[]）
  - 创建 BossStateController 资产或组件：注册各 Phase；设置初始 Phase
- 配置技能域
  - 创建 BossTimeline：按时间线添加 Event（timeOffset+skillRef+循环+并发+syncTag）
  - 创建 BossSkillData：配置时序/目标/形状/选择器与模块列表；按需绑定 Buff/VFX/SFX
  - 在场景给 Boss 添加 BossSkillScheduler：订阅 BossStateController 的事件，指向不同 Phase 的时间轴映射

## 思维导图（文本）
- BossStateDomain
  - Components
    - BossStateController
    - BossPhaseAsset
    - BossConditionModule
  - Events
    - PhaseChanged
    - StateChanged
  - Conditions
    - HP/Time/Counters/ExternalTags
- BossSkillDomain
  - Components
    - BossSkillScheduler
    - BossTimeline
    - BossSkillData
    - BossSkillInfo
    - BaseBossSkillModule
  - Timeline
    - Events(timeOffset/skillRef/repeat/syncTag)
    - Concurrency/Loops/Sync
  - Targeting
    - Scope(Global/Area/Single)
    - Shape(Circle/Cone/Line/Rect)
    - Selector(Aggro/Random/Farthest/Nearest/RoleTag)
  - Modules
    - Damage/ApplyBuff/Spawn/Move/Telegraph/VFX/SFX
  - Integration
    - DamageManger(SubmitDamage)
    - BuffHandler(AddBuff)
    - UI(Warnings/PhaseIndicator)
  - Runtime
    - State/Timers/Context

## 设计确认事项
- 目标选择默认策略：优先仇恨最高或可配置优先级序列？
 - 时间轴循环：是否支持全局循环与阶段内局部循环同时存在？
 - Telegraph时长与命中延迟：统一约束或每技能自定义？
 - 并发上限与冲突策略：技能并发的资源/动画优先级
 - 阶段切换来源：仅条件驱动还是允许外部剧情强制切换？
 - 事件总线实现：使用轻量事件系统或集中式消息中心？是否需要持久化事件日志用于复盘？

（本文件为Boss技能系统说明文档。请确认后，我将生成脚本骨架与资产模板，并接入现有伤害/Buff系统。）
