# VorticeDX11 与 Crystal 技能差异清单

最后更新：2026-08-22

## 汇总

- Crystal `Spell`：130 个。
- Vortice `Spell`：166 个。
- 同名共有：128 个。
- 同技能改名：2 个。
- Vortice 真正独有：36 个。
- Crystal 技能在 Vortice 中缺失：0 个。
- Crystal `SpellEffect`：35 个。
- Vortice `SpellEffect`：50 个。
- Vortice 独有 `SpellEffect`：15 个。
- Crystal `SpellEffect` 在 Vortice 中缺失：0 个。

## 同技能改名

| Crystal | Vortice | Crystal 编号 |
| --- | --- | ---: |
| HornedCommanderRockFall | Mon409BRockFall | 217 |
| HornedCommanderRockSpike | Mon409BRockSpike | 218 |

这两项属于名称差异，不是功能缺失。协议转换器保留了显式别名映射。

## Vortice 独有角色技能

以下 13 个成员在当前 Crystal 服务端中不存在，已经放入 `1000-1012` 客户端扩展区，并禁止写入 Crystal 协议：

- EntrapmentRare
- ImmortalSkinRare
- LionRoarRare
- DimensionalSword
- DimensionalSwordRare
- HeavenlySecrets
- GreatFireBallRare
- StormEscapeRare
- HealingRare
- HealingcircleRare
- PetEnhancerRare
- MultipleEffects
- MultipleEffectsRare

## Vortice 独有地图或怪物技能

以下 23 个成员在当前 Crystal 服务端中不存在，已经放入 `1100-1122` 客户端扩展区：

- Mon409BShield
- YangDragonFlame
- YangDragonIcyBurst
- ShardGuardianIceBomb
- GroundFissure
- SkeletonBomb
- FlameExplosion
- ButcherFlyAxe
- RiklebitesBlast
- RiklebitesRollCall
- SwordFormation
- Mon564NWhirlwind
- Mon570BRupture
- Mon570BLightningCloud
- Mon571BFireBomb
- Mon572BFlame
- Mon572BDarkVortex
- Mon573BBigCobweb
- Mon580BPoisonousMist
- Mon580BDenseFog
- Mon580BRoot
- Mon603BWhirlPool
- Mon609NBomb

## Vortice 独有 SpellEffect

以下 15 个效果放入 `128-142` 客户端扩展区，并禁止写入 Crystal 协议：

- HealingRare
- EntrapmentRare
- StormEscapeRare
- HealingcircleRare
- HealingcircleRare1
- BloodthirstySpike
- GroundBurstIce
- MirEmperor
- Mon562NLightning
- Mon563NPoisonCloud
- Mon564NFlame
- Mon572BLightning
- Mon573BCobweb
- Mon580BLightning
- Mon580BSpikeTrap

## 法师音效资源映射

运行目录采用 Crystal 音效命名规则。共有技能现已直接使用 Crystal 编号：

| Spell | 编号 | 基础音效 |
| --- | ---: | --- |
| ThunderBolt | 36 | M36-0.wav |
| Teleport | 37 | M37-0.wav |
| FireBang | 38 | M38-0/1.wav |
| FireWall | 39 | M39-0/1.wav |
| Lightning | 40 | M40-0.wav |
| FrostCrunch | 41 | M41-0/1/2.wav |
| ThunderStorm | 42 | M42-0.wav |
| MagicShield | 43 | M43-0.wav |
| TurnUndead | 44 | M44-0/1.wav |
| Vampirism | 45 | M45-0/1/2.wav |
| IceStorm | 46 | M46-0/1.wav |
| FlameDisruptor | 47 | M47-0.wav |
| Mirroring | 48 | M48-0/1.wav |
| FlameField | 49 | M49-0.wav |
| Blizzard | 50 | M50-0/1.wav |
| MagicBooster | 51 | M51-0.wav |
| MeteorStrike | 52 | M52-0/1/2.wav |
| IceThrust | 53 | M53-0.wav |
| FastMove | 54 | 当前运行目录无 M54 音效文件 |
| StormEscape | 55 | M55-0.wav |

`FastMove` 的资源缺失单独记录，不使用其他技能音效代替，避免产生错误声音。

## Crystal 未实现占位技能

### FastMove（移形换位，编号 54）

- 协议编号已对齐，不属于 DX11 映射错误。
- Crystal 服务端的默认技能创建代码被注释。
- 服务端施法分支没有 `case Spell.FastMove`，施法会进入 `default` 并返回 `cast=false`。
- Crystal 和 Vortice 客户端都只有技能说明，没有完整效果实现。
- 掉落表和 GM 脚本仍可能发放该技能，因此数据库中可能存在可学习但无效果的记录。
- 当前状态：标记为未实现；禁止映射成 `Teleport` 或其他技能。
- 后续处理：正式设计“引导/定身技能期间移动”的服务器规则后再实现，或从发放来源与角色技能数据中安全清理。

## 道士技能问题追踪（2026-08-21）

### 召唤神兽 / 召唤月灵

- 技能协议编号已经对齐：`SummonShinsu=78`、`SummonHolyDeva=80`。
- Crystal 服务端生成链路完整，配置名分别是 `Shinsu` 和 `HolyDeva`。
- 当前运行数据库中已确认存在 `Shinsu`、`Shinsu1`、`HolyDeva` 和 `SummonHolyDeva` 记录。
- 曾依据两个源码枚举推导怪物外观编号转换，但实机结果证明该假设错误：转换前骷髅、神兽建模正确，转换后建模错误。
- 该转换已完整撤销；`S.ObjectMonster.Image` 恢复原值透传。
- 只读数据库核查确认：`HolyDeva` 唯一记录为 `AI=38`、`Image=HolyDeva`，怪物工厂创建的是 `Server.MirObjects.Monsters.HolyDeva`；配置 `AngelName=HolyDeva`，对象生成链路正确。
- 测试角色 `aaaa` 的持久化宠物正好有 2 只：`Shinsu` 和 `BoneFamiliar`。Crystal 的 `SummonHolyDeva` 在 `Pets.Count(x => x.Race == ObjectType.Monster) >= 2` 时静默返回，这与测试日志中先测试骷髅、再测试神兽、最后测试月灵的顺序完全吻合。
- 月灵“无法生成”的原因是触发 Crystal 原有的两只怪物宠物上限；清除其他宠物后已经实机确认能够生成，不提高宠物上限。
- 月灵生成后呈纯白色是另一个独立问题：服务端 `HolyDeva.GetInfo()` 固定发送 Crystal 外观号 `117`，而 Vortice 默认按自身枚举把它当普通 `117` 怪物绘制，没有进入月灵专用动作分支。
- 把它直接改到 Vortice 枚举名 `HolyDeva=172` 后，实机显示为绿色投石车；运行素材证明 `172.Lib` 并非月灵，这一素材槽方案已经证伪。
- 正确方案将“语义编号”和“素材库编号”分开：协议 `117` 进入月灵专用分支，但身体素材仍读取 `117.Lib`，并采用 Crystal 的 `226-422` 月灵动作帧。骷髅、神兽和其他怪物不做编号转换。
- 共存规则按用户提供的官方说明与实机目标调整：骷髅、神兽、月灵允许各存在一只；不会把通用宠物上限无条件提高到 3。

### PoisonCloud（毒云术，编号 83）

- 技能协议编号、客户端分支和 Crystal 实现一致。
- 服务端会生成 3×3 `SpellObject`，仅中心对象设置 `Show=true`；客户端使用 `Magic2` 的 `1650-1669` 共 20 帧。
- 运行目录 `Magic2.Lib` 存在，版本 2、共 2790 帧；`1650-1669` 均为有效非空图像，因此不是资源帧缺失。
- `S.ObjectSpell(83)` 已加入字节级封包往返检查；当前状态仍未找到静态代码差异。
- 测试角色 `aaaa` 只装备了红毒 `Shape=2` 和普通护身符，没有装备绿毒 `Shape=1`。服务端要求 5 张护身符及 5 份绿毒，条件不足会返回 `Cast=false` 且不创建 `ObjectSpell`。
- 本次“人物抬手但没有毒云”已确认是施法材料不足，不是协议、动画帧或 DX11 绘制故障。复测时必须装备至少 5 份绿毒。

### PetEnhancer / HealingCircle 音效

- 代码按 Crystal 规则查找 `M85-0.wav`、`M86-0.wav` 和 `M86-1.wav`。
- 当前全部工作区均未找到任何 `M85-*`，属于原始资源缺失，不能用其他技能音效冒充。
- 运行目录缺少 `M86-*`；本地韩版 Crystal 素材中已找到 `M86-0.wav`，但尚未找到 `M86-1.wav`。
- 后续处理：可补入有来源的 `M86-0.wav`；`M85-*`、`M86-1.wav` 保持资源缺口标记，等待正确原始资源。

## 维护规则

每次 Crystal 增删 `Spell` 或 `SpellEffect` 后，必须先运行 `ProtocolAlignmentCheck`。检查工具会验证共有枚举编号、双向协议、法师关键音效基址和裸序列化入口。

## 刺客与弓箭手静态检查（2026-08-21）

### 协议与服务端

- 刺客 17 个技能为 `91-107`，弓箭手 21 个技能为 `121-141`；Vortice 内部值和 Crystal 已全部一致。
- 38 个技能均能在 Crystal 服务端找到主动施法、被动触发、状态切换或效果处理入口，没有发现类似 `FastMove` 的空白占位分支。
- `FatalSword`、`MPEater`、`Hemorrhage` 主要通过 `SpellEffect` 驱动客户端效果；`Meditation`、`Concentration`、`MentalState` 属于被动或状态技能，因此没有普通施法动画分支是正常设计。
- 当前服务器数据库和配置中存在弓箭手召唤技能及 `VampireSpider`、`SpittingToad`、`SnakeTotem`、`CharmedSnake`、`StoneTrap` 怪物记录。
- 默认数据库把 `CrescentSlash` 的技能名拼成 `CresentSlash`，但底层 `Spell.CrescentSlash=105` 正确；这是显示/脚本名称历史拼写，不是协议错位。

### 客户端动画

- 两客户端 `PlayerObject`/`SpellObject` 中的刺客和弓箭手共有技能分支数量一致。
- 核查了刺客 `Magic2`、`Magic3` 动画段和弓箭手弹道、命中、陷阱、状态效果段；所有引用索引都在运行素材库范围内。
- 部分动画段故意包含空白过渡帧，Crystal 客户端使用相同帧数和索引，不按“空帧”擅自裁剪。

### 弓箭手召唤物外观编号（语义映射，保留 Crystal 素材）

| 用途 | Crystal 外观编号 | Vortice 素材槽 |
| --- | ---: | ---: |
| StoneTrap / StoningSpider | 358 | 419 |
| VampireSpider | 359 | 420 |
| SpittingToad | 360 | 421 |
| SnakeTotem | 361 | 422 |
| CharmedSnake | 362 | 423 |

月灵实机确认后采用同一条安全规则：协议读取时把 `358-362` 转为 DX11 同名语义，使对象进入正确的专用动作分支；身体、弹道和附加特效仍读取 Crystal 的 `358-362.Lib`，绝不把 DX11 枚举值 `419-423` 当作素材文件号。映射由 Crystal 服务端各专用怪物类的 `GetInfo()` 固定发送值佐证，未列出的怪物仍保持原值。

### 道士召唤物动作补充检查

- `BoneFamiliar`：Crystal `78` 映射到 DX11 同名语义，但保留 `078.Lib` 和 `780` 音效基址。
- `Shinsu/Shinsu1`：Crystal `79/80` 映射到 DX11 同名语义，保留 `079/080.Lib` 和对应音效基址。
- 该修正使神兽能够进入 DX11 已存在的显形、战斗形态切换和攻击附加动画分支；攻击光效明确读取 `080.Lib`，解决“只有动作、没有攻击动画”的静态根因。
- `HolyDeva`：继续使用已实机确认正确的 `117.Lib` 及 Crystal `226-422` 帧段。

### 音效核查

- 刺客 `M91-M105` 大部分资源完整；运行目录原缺 `M94-*`、`M106-*`、`M107-*`。
- 已找到可靠来源：韩版五职业的 `M94-0/1.wav`，Crystal 202601 的 `M106-0.wav`、`M107-0/2.wav`。
- Crystal 代码原本让 `CatTongue` 命中时播放不存在的 `M107-1`；依据同套素材将 Vortice 修正为 `M107-2`。
- 弓箭手 `M121-M139` 的实际使用资源基本齐全。`SummonSnakes` 原代码调用不存在的 `M137-7`，同套素材只有明确的 `M137-6`，Vortice 已修正为后者。
- `BindingShot(140)` 的起手会复用普通箭 `M121-0`，但命中代码还会请求不存在的 `M140-7`；所有本地 Crystal/韩版素材均无 `M140-*`，因此保留为资源缺口，不用其他命中音效替代。
- `MentalState(141)` 是状态切换技能，当前代码不请求 `M141-*`，运行目录没有该组资源不构成已确认故障。
- Crystal 的 `MPEater` 效果代码播放 `FatalSword(M91)`，尽管存在 `M101-*`；当前保持 Crystal 行为并记录，不在缺少实机对照时擅自改声。
