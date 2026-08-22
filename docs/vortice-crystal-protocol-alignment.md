# VorticeDX11 与 Crystal 协议对齐工程

## 目标

让 `Mir2Client_VorticeDX11` 在不改变 DX11 渲染实现、不修改服务器玩法逻辑和数据库的前提下，与当前 `Crystal` 服务端使用完全一致的线上协议。

第一阶段专门解决技能动作已发生、技能动画或效果不出现的问题，并建立防止协议再次漂移的自动检查。

## 已确认根因

Crystal 与 Vortice 使用了不同的内部技能编号。例如：

| 技能 | Crystal 线上编号 | Vortice 内部编号 |
| --- | ---: | ---: |
| FireBall | 31 | 51 |
| GreatFireBall | 34 | 54 |
| MagicShield | 43 | 63 |
| Healing | 61 | 101 |

当前封包已经按 `byte` 读写，但读出的 Crystal 编号被直接强制转换为 Vortice 的 `Spell`。因此施法动作能够进入队列，按 Vortice 技能枚举分派动画时却匹配不到对应分支。

`SpellEffect` 也因为 Vortice 插入了稀有效果而发生序号偏移，必须一起转换。

## 第一阶段设计

### 1. Crystal 编号作为共有技能的唯一编号

- Crystal 编号是线上协议的唯一标准。
- Vortice 与 Crystal 共有的 `Spell` 和 `SpellEffect` 直接使用相同编号。
- Vortice 独有成员放入明确的客户端扩展编号区，禁止占用 Crystal 编号。
- 所有网络及共享数据的技能读写仍必须经过集中式转换器，以保护未知值和独有值。

### 2. 转换方向

```text
服务端字节 -> Crystal/Vortice 共有 Spell/SpellEffect
共有 Spell/SpellEffect -> Crystal 协议字节
Vortice 独有成员 -> 拒绝写入 Crystal 协议
```

### 3. 安全规则

- Vortice 独有、Crystal 不支持的技能不得截断或直接发送。
- 未登记的线上编号必须明确失败，不能静默解释成另一个技能。
- 禁止在协议代码中继续出现裸 `(Spell)reader.ReadByte()` 或 `writer.Write((byte)Spell)`。
- 技能音效公式 `20000 + Spell * 10 + offset` 必须自然落到 Crystal 的 `Mxx-y` 文件编号。
- 不在第一阶段整体复制 Crystal `Shared`，避免覆盖 Vortice 独有的数据结构和既有改动。

## 第一阶段范围

- `Spell` 双向映射。
- `SpellEffect` 双向映射。
- `ClientMagic`、客户端技能请求、服务端技能通知及对象技能广播的所有读写入口。
- 映射完整性、未知值保护和关键技能字节级检查。
- Vortice 客户端完整构建。

## 第一阶段不包含

- 修改 DX11 绘制器或素材文件。
- 修改服务器技能伤害、消耗、冷却或数据库。
- 启用 Vortice 独有但当前 Crystal 服务端不存在的技能。
- 一次性合并两个差异很大的 `Shared` 目录。

## 验收标准

1. 所有 Crystal `Spell` 成员都有唯一的 Vortice 映射。
2. 所有 Crystal `SpellEffect` 成员都有唯一的 Vortice 映射。
3. 技能协议读写入口全部使用集中式转换器。
4. 火球术、雷电术、火墙、魔法盾、冰系范围技能和瞬移的出站字节等于 Crystal 编号。
5. 同一编号入站后能还原为 Vortice 对应技能并命中特效分支。
6. Vortice 解决方案构建成功。
7. 战士、道士、刺客、弓手的共有技能映射不发生回归。

## 实机回归矩阵

| 类别 | 代表技能 | 检查项 |
| --- | --- | --- |
| 目标弹道 | FireBall / GreatFireBall | 抬手、弹道、命中、伤害 |
| 目标落雷 | ThunderBolt | 落雷、命中位置、伤害 |
| 地面持续 | FireWall | 地面对象、持续帧、持续伤害 |
| 自身状态 | MagicShield | 开启/关闭效果、状态同步 |
| 范围攻击 | IceStorm / ThunderStorm | 范围动画、多个目标、伤害 |
| 位移 | Teleport / StormEscape | 起止效果、坐标同步 |
| 其他职业 | 各职业至少两个技能 | 动画、伤害、耗蓝、冷却 |

## 后续阶段

完成第一阶段并通过实机验证后，再进行全协议字段和 Packet ID 的自动审计。最终目标是把线上协议抽成服务器和两个客户端共同引用的唯一契约，彻底消除复制产生的漂移。
