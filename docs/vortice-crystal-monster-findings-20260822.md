# 2026-08-22 怪物实机问题诊断

本轮诊断已经完成；下方“已实施修复”所列项目已于 2026-08-22 部署。声音资源仍保持原样，避免用错误音效占位。

## 结论摘要

| 问题 | 判定 | 证据 |
| --- | --- | --- |
| FrozenDoor 闪烁、攻击隐身 | 数据配置错误 | 数据库实际使用 `Blank2(230)`；`230.Lib` 只有 11 帧且无内置动作表，通用走路从 32、攻击从 80 开始，必然越界。 |
| GreaterWeaver 闪烁、攻击隐身 | 素材动作表不完整 | `212.Lib` 只有 66 帧；动作表没有 Walking，而且按 8 方向计算后多个攻击方向也超出 66 帧。数据库却配置 `AI=0`、`MoveSpeed=2000`。 |
| SandStorm 闪烁、攻击隐身 | 数据库 AI 与素材不匹配 | 使用 `ArcherGuard3(378)`，素材只定义 Standing 和 AttackRange1；数据库 `AI=0` 会发送 Walking 和 Attack1。 |
| 列出的 24 种怪物无音效 | 声音资源缺失 | Crystal 客户端代码会调用怪物音效，但运行目录没有对应的 `M152/M358-362/M373-387/M414-417/M902-905` 声音文件；旧 Vortice 语义号下也没有可用替代。不是本轮编号映射造成。 |
| EliteArcher、BoneArcher 弹道变成怪物 | DX11 客户端代码错误 | Crystal 原版使用 `ZumaArcher` 素材第 224 帧作为 1 帧箭矢；Vortice 改成第 38 帧、方向偏移 6 且启用 16 方向，实际读到怪物身体帧。 |
| HellFireHammer 不攻击 | 数据库 AI 错误 | 数据库为 `TrollHammer(234)` 配置 `AI=2`，工厂因此创建 `Deer`；该 AI 按鹿/采集怪逻辑运行，不是 TrollHammer 攻击逻辑。 |
| BoulderSpirit 出现后消失 | Crystal 原版设计 | 服务端类明确 `CanMove=false`、`CanAttack=false`；发现范围内目标便 `Die()`，死亡时造成范围伤害，是一次性自爆陷阱。 |
| DarkSpirit 无形象 | 数据库 AI 错误 | 枚举源码注明 `DarkSpirit` 应使用 `AI 8 (AxeSkeleton)`，当前数据库却是 `AI=181`，创建 `WaterDragon`；它继承 `EvilCentipede`，初始 `Visible=false` 且隐藏时 `GetInfo()` 返回 null。`386.Lib` 本身存在且关键帧尺寸有效。 |
| DarkSpirit 无音效 | 声音资源缺失 | `M386-*` 不存在。 |

## 无音效记录

下列对象在 Crystal 客户端均存在通用或专用声音调用，并非被代码设计为静音：

- FrozenAxeman
- WarriorScroll、AssassinScroll、TaoistScroll、WizardScroll
- GhastlyLeecher、StoneTrap
- VampireSpider、SpittingToad、SnakeTotem、CharmedSnake
- Manticore、KeelWarrior、KeelArcher、Lamia
- FrozenMiner、FrozenMagician、SnowYeti、IceCrystalSolider、SinseokMiner
- MirStatue
- HellBomb1、HellBomb2、HellBomb3

当前运行 `Sound` 目录没有上述 Crystal 后期怪物需要的文件。补充检查了 `D:\Game\legend\baidupan\韩版六职业\水晶 202601\Client\Sound`、13GB 历史“水晶客户端”压缩包和 `D:\Game\lomcn\Sound`；这些来源也没有目标编号 `M152/M358-362/M373-387/M414-417/M902-905`。修复时必须继续寻找可验证的同版本资源，不能把相邻编号或旧 Vortice 声音按名称猜配。

## 已实施修复

- `EliteArcher/BoneArcher`：恢复 Crystal 官方箭矢参数，使用 `ZumaArcher` 素材第 224 帧、单帧弹道，不再从第 38 帧读取怪物身体。
- `FrozenDoor`：对缺少动作表且只有 11 帧的 `230.Lib` 使用有效静态帧回退，移动和攻击期间不再读越界帧。
- `GreaterWeaver`：缺失 Walking 时回退站立；其 66 帧素材按实际存在的 3 个方向块循环选择，避免高方向越界。该素材本身没有完整八方向动作，修复目标是保持可见而非伪造缺失动画。
- `SandStorm`：数据库由 `AI=0` 改为 `AI=8`，使攻击动作改发素材实际支持的 `AttackRange1`；缺失 Walking 时客户端回退站立。
- `HellFireHammer`：数据库由 `AI=2` 改为 `AI=0`，不再由工厂错误创建为 `Deer`。
- `DarkSpirit`：数据库由 `AI=181` 改为枚举注释指定的 `AI=8`，不再创建初始隐藏的 `WaterDragon`。
- `BoulderSpirit`：保留 Crystal 原版自爆陷阱逻辑，不修改。
- 上述数据库修改工具会核对唯一名称、旧 Image 和旧 AI；任一条件不符即拒绝写入。

部署备份：

- 数据库：`D:\Game\legend\Mir2Workspace\backups\server-db-before-monster-feedback-fix-20260822-023413\Server.MirDB`
- 客户端 DLL：`D:\Game\legend\Mir2Workspace\backups\client-before-monster-feedback-fix-20260822-023413`

## 建议修复顺序

1. 修复 EliteArcher/BoneArcher 弹道，这是来源明确、无需改数据库的客户端回归。
2. 修复 DarkSpirit 和 HellFireHammer 的数据库 AI，并为 FrozenDoor、GreaterWeaver、SandStorm 选择与素材动作表相容的配置或禁用移动。
3. 单独处理 DarkSpirit 的半透明绘制回归；先用正确 AI 验证，避免把服务端隐藏机制误判为 DX11 混合故障。
4. 从可信 Crystal 资源包补齐后期怪物音效；没有来源前保持缺失，不使用错误声音占位。
5. 保留 BoulderSpirit 现有逻辑，只在测试说明中标为自爆陷阱。
