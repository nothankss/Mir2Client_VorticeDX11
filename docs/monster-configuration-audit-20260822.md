# Crystal / Vortice 怪物配置全量审计（2026-08-22）

> 修复状态：本报告记录的是修复前发现。2026-08-22 第一轮已修复 P0 重复 Index、P1/P2 中有明确实现依据的 32 个 AI/Effect 项，以及 3 个 Undead 标志；修复详情与测试指令见 `vortice-crystal-progress.md` 和 `monster-fix-test-list-20260822.md`。FrozenZombie、FrozenDoor、IcePhantom、SandStorm、Pig/Bull 等不确定项仍按本报告说明保留。

## 审计结论

本轮只读审计覆盖当前 `Server.MirDB` 的全部 **564** 条怪物记录、全部地图刷怪项、Crystal 服务端 AI 工厂、Crystal 客户端动作分支、本地 `Crystal.Database` 三套数据库及其 Git 历史，并用 LOMCN 怪物表和 Artificial Mir 的实现记录交叉验证。

当前数据库不能简单地“重新复制 Jev 数据库”：当前 564 条中有 554 条与 Jev 同名，公共记录几乎完全相同，而 Jev 二进制本身仍保留了多项与其 README、LOMCN 和服务端源码不一致的旧配置。正确策略应是逐项修复有源码依据的记录。

关键统计：

- 564 条怪物记录，436 条被自然刷怪表引用。
- 564 条均可由当前服务端工厂创建，没有未知 AI 导致的 `<null>` 工厂。
- 怪物名称没有重复；但存在 **8 组重复 Index**，这是当前最高风险问题。
- 436 条已启用怪物的掉落文件全部能在运行目录中解析到，没有缺失掉落文件。
- 当前库比 Jev 多 10 个名称：9 个 `HellFire*` 别名和 `YamaPrince`；Jev 独有 `HellLord`，当前以 `YamaPrince`（Image 247、AI 98）承接。

## P0：重复 Index 导致 HellFire 刷怪解析错误

服务端刷怪表只保存 `MonsterIndex`，`GetMonsterInfo(int)` 从列表中返回第一条相同 Index 的记录。当前新增的 8 条 `HellFire*` 复用了 Jev 已存在的 565–572，因而 HellFire 地图的数字引用会优先解析成左侧原记录，而不是右侧预期记录。

| Index | 服务端实际优先解析 | 冲突记录 | 受影响刷怪区域 |
| ---: | --- | --- | --- |
| 565 | Frozen_ZumaGuardian | HellFireHammer | HellFire_1F，50 只 |
| 566 | Frozen_RedZuma | HellFireBomber | HellFire_1F/2F/2F_East，110 只 |
| 567 | StoneTrap | HellFireStoner | HellFire_1F/2F/2F_East，110 只 |
| 568 | SabukGate | HellFireKing | HellFire_1F，1 只 |
| 569 | PalaceWallLeft | HellFireSpear | HellFire_2F/2F_East/3F/YamaPalace，160 只 |
| 570 | PalaceWall1 | HellFireMage | HellFire_2F/2F_East/3F/YamaPalace，160 只 |
| 571 | PalaceWall2 | HellFireScythe | HellFire_3F/YamaPalace，90 只 |
| 572 | MudZombie | HellFireAssassin | HellFire_3F/YamaPalace，90 只 |

`HellFireQueen` 的 573 是唯一编号，不冲突。建议第一修复批次只处理数据完整性：给上述 8 条冲突记录分配 574–581，更新数据库 `MonsterIndex` 计数器，并只重写 `hell301/hell302/hell302e/hell303/hell_boss` 内对应刷怪引用。修复后必须验证重复 Index 为 0，同时保证原 Frozen Zuma、StoneTrap、城门/城墙和 MudZombie 记录仍保留原编号。

## P1：高置信度 AI / Effect 错配

下表项目同时满足至少两类证据：LOMCN 明确 AI、Crystal 服务端已有对应工厂类/分支、Crystal 枚举注释或数据库版本说明。`刷怪量`是配置 Count 的合计，用于排优先级，不代表同时在线数量。

| 怪物 | 当前 | 建议 | 刷怪量 | 影响 |
| --- | --- | --- | ---: | --- |
| WingedOma | AI 0 | AI 8 | 548 | 当前不会使用弓箭/远程攻击分支 |
| CyanoGhast | AI 0 / Effect 0 | AI 28 / Effect 1 | 765 | 丢失 ToxicGhoul 专用攻击和发光/效果语义 |
| MutatedManworm | AI 0 | AI 65 | 950 | 丢失弱化传送及双攻击 |
| CrazyManworm | AI 0 | AI 66 | 1140 | 丢失专用双攻击 |
| HellSlasher | AI 0 | AI 76 | 260 | 丢失普通/半月双攻击 |
| HellPirate | AI 0 | AI 77 | 205 | 丢失普通/全月双攻击 |
| HellCannibal | AI 0 | AI 78 | 300 | 丢失专用行为 |
| HellBolt | AI 0 | AI 31 | 90 | 丢失近战和远程魔法攻击 |
| WitchDoctor | AI 0 | AI 75 | 205 | 丢失专用法术行为 |
| ManectricClaw | AI 0 | AI 86 | 1206 | 丢失专用攻击，影响量最大 |
| ManectricStaff | AI 0 | AI 44 | 935 | 丢失近战/直线攻击 |
| ManectricBlest | AI 0 | AI 87 | 1 | BOSS/精英专用行为失效 |
| ManectricKing | AI 0 | AI 88 | 1 | BOSS 专用行为失效 |
| IcePilar | AI 0 | AI 89 | 12 | 静态冰柱机制没有启用 |
| DeathCrawler | AI 0 | AI 106 | 330 | 专用攻击失效 |
| BurningZombie | AI 0 | AI 107 | 330 | 冲锋/近远双攻击失效 |
| DemonWolf | AI 0 | AI 110 | 290 | 专用攻击失效 |
| WhiteMammoth | AI 0 | AI 111 | 115 | 专用攻击失效 |
| DarkBeast | AI 0 | AI 112 | 115 | 双近战攻击失效 |
| LightBeast | AI 0 | AI 112 | 290 | 枚举已注明 AI 112 |
| BloodBaboon | AI 0 / Effect 0 | AI 112 / Effect 1 | 115 | 丢失双攻击；Effect 1 控制次级攻击流血 |
| HardenRhino | AI 0 | AI 109 | 365 | 专用攻击失效 |
| FrozenKnight | AI 0 | AI 177 | 3 | Jev README 明确写过 0→177，实际 DB 回退成 0 |

建议按地图拆成四批实施和实测，而不是一次写入：红洞（153–163）、Hell/Ice Hell（215–231）、死亡/冰雪区域（261–271）、FrozenKnight。每批都先备份、严格匹配旧值、保存后重新导出工厂类型并逐项召唤。

## P2：未启用或低频记录中的明确/较强差异

| 怪物 | 当前 | 建议或状态 | 自然刷怪 |
| --- | --- | --- | ---: |
| Pig / Bull | AI 1 | LOMCN 为 AI 9；当前没有自然刷怪，可低优先级验证 | 0 |
| DarkDevourer | AI 0 | AI 67 | 1 |
| DreamDevourer | AI 0 / Effect 0 | AI 67 / Effect 1 | 1 |
| StoningStatue | AI 0 | AI 135 | 0 |
| FlyingStatue | AI 0 | AI 136 | 0 |
| ValeBat | AI 0 | AI 7 | 0 |
| VenomWeaver / ArmingWeaver | AI 0 | AI 4 | 0 |
| CrystalWeaver | AI 0 | AI 37 | 0 |
| GreaterWeaver | AI 0 / CanPush=true | AI 39 / CanPush=false；建议 MoveSpeed=0 表达不可移动 | 0 |
| IcePhantom | AI 0 | 工厂已有 AI 178，但源码仍标 TODO；先独立实测再启用 | 60 |

`GreaterWeaver` 的 AI 39 创建 `RootSpider`：继承不可移动逻辑，只在三个有效方向中选择朝向，并在攻击时生成 `BombSpider`。爆炸与绿毒属于生成的小蜘蛛，不是 GreaterWeaver 本体自爆。Crystal.Database 24.05.23 说明和 LOMCN 都写 AI 39；Artificial Mir 也记录了 GreaterWeaver spawning AI 以及 RootSpider/BombSpider 克隆。Jev 最新二进制仍是 AI 0，属于参考库自身未落实/回退的问题。

## 需要代码决策，不能仅改数据库

- **FrozenZombie**：当前 AI 0、自然刷怪量 330；服务端存在完整 `FrozenZombie` 类，但 `MonsterObject.GetMonster` 没有任何 AI case 能创建它。需要为该类分配稳定 AI 编号并同步客户端动作协议，不能猜一个现有 AI。
- **FrozenDoor**：当前记录实际是 Image 230（素材枚举槽为 Blank，只有极少静态帧），而 Crystal 正式 `FrozenDoor` 枚举是 964 且标注 Not Coded。LOMCN 的 Image 230 槽为 AI 3 静态树类。可将现有 230 记录按 AI 3、CanPush=false 作为静态占位，但不能宣称它等同于已实现的官方 964 门。
- **SandStorm**：Jev 版本记录明确说从刷怪表移除；当前自然刷怪为 0。AI 8 是本项目为避免测试时动作越界采用的兼容方案，不是 Crystal 官方已确认 AI。应保持禁用，直到找到匹配素材与服务端行为。
- **BoneBlademan22 / BoneCaptain22**：Image 0、AI 0、无自然刷怪，显然是未完成占位记录；不要加入正常刷怪。

## 属性标志问题

Crystal.Database 2022-07-26 提交明确把一批怪物改为 Undead，但当前实际二进制中以下三个 `22` 记录仍是 false：

- BoneSpearman22：应为 `Undead=true`。
- BoneBlademan22：应为 `Undead=true`，但它同时是 Image 0 未完成占位。
- BoneArcher22：应为 `Undead=true`。

其余该提交列出的 Undead 项、Ancient Zuma 驯服限制和 Scarecrow 驯服限制与当前数据一致。

## 已确认正确或属于特殊设计

- `DarkSpirit`：AI 8 正确；Jev 的 AI 181 会创建初始隐藏的 WaterDragon，不能恢复。
- `HellFireHammer/TrollHammer`：AI 0 正确；AI 2 会创建 Deer。但它目前还受重复 Index 问题影响。
- `BoulderSpirit`：AI 170 正确；接近目标后自毁并造成范围伤害，是一次性陷阱设计。
- `StoneTrap`：AI 255 正确，Crystal.Database 版本记录明确为 130→255。
- `HellKeeper`：AI 79、MoveSpeed 0 正确。
- `Hydra`：AI 181 正确；`SmallDrake`：AI 182 正确。
- `WarriorScroll/TaoistScroll/WizardScroll/AssassinScroll`：AI 210 正确，Effect 0/1/2/3 区分职业。
- 所有 436 条自然刷怪记录都有可解析的掉落文件；没有发现因 DropPath 指向不存在文件而完全无掉落的记录。

## 声音与数据库配置的边界

此前用户报告的 FrozenAxeman、四种 Scroll、GhastlyLeecher、StoneTrap、五种弓手召唤物、Manticore、Keel 系列、Lamia、冰雪系列、MirStatue 和 HellBomb1–3 无音效，属于客户端声音资源缺失；Crystal 客户端代码会尝试播放，并非怪物数据库把它们设计为静音。本轮没有用相邻编号猜配声音。

## 推荐实施顺序

1. 修复 8 组重复 Index 和 HellFire 地图刷怪引用；这是结构性错误，应先于 AI 批改。
2. 修复 GreaterWeaver（AI 39、不可推动、不可移动）并实测其生成 BombSpider 的完整链路。
3. 按地图分批修复 P1 AI/Effect，每批导出差异、构建服务端并逐项召唤回归。
4. 单独为 FrozenZombie 设计未冲突的新 AI；FrozenDoor 230 只作为静态占位处理。
5. 最后处理未启用占位记录、Undead 标志和缺失声音资源。

## 审计产物

- `docs/monster-audit-before-fix-20260822.csv`：修复前 564 条完整配置和 8 组 Index 冲突。
- `docs/monster-audit-current-20260822.csv`、`docs/monster-audit-after-fix-20260822.csv`：修复后完整配置；重复 Index 为 0。
- `docs/monster-audit-reference-local-crystal-database-jev.csv`：本地 Jev 基线。
- `docs/monster-audit-reference-local-crystal-database-cjlaaa.csv`、`...-daneo1989.csv`：其他本地基线。
- `docs/monster-audit-reference-crystal-database-24.05.23.csv`、`...-26.06.23.csv`、历史提交 CSV：版本回溯样本。
- `tools/MonsterRecordAudit`：只读导出工具；不会加载/保存账号数据，不修改数据库。

`baidupan/韩版六职业/水晶 202601` 的数据库格式版本为 148，而当前 Crystal 源码最高支持 117，因此未强行用旧反序列化器读取，避免把字段错位结果当证据。若后续取得该版本对应源码，可再加入交叉审计。

外部交叉资料：

- LOMCN Monster Database：https://www.lomcn.net/wiki/index.php/Monster_Database
- Crystal.Database 24.05.23 Release：https://github.com/Suprcode/Crystal.Database/releases/tag/24.05.23
- Artificial Mir Consolidated Changelog：https://www.artificialmir.com/wp-content/uploads/2020/01/Artificial-Mir-2-Consolidated-Changelog-Jan-BETA.pdf
