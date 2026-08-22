# VorticeDX11 与 Crystal 怪物协议对齐方案

最后更新：2026-08-22

## 目标

让 Crystal 服务端发送的怪物对象在 VorticeDX11 中同时满足：模型素材正确、动作分支正确、附加特效正确、音效正确，并且不因两端枚举编号不同而串到其他怪物。

## 已确认的关键规则

怪物对象必须分成四层处理，不能直接把同名枚举值当成同一个素材编号：

1. Crystal 协议编号：服务端在 `S.ObjectMonster.Image` 中发送的值。
2. Vortice 语义：用于客户端 `switch (BaseImage)` 的动作和特效分派。
3. Crystal 素材编号：运行目录 `Data\Monster\NNN.Lib` 的实际文件号。
4. 音效基址：当前 Crystal 资源通常按协议/素材号乘 10 计算。

月灵已经实机证明：协议 `117` 应进入 Vortice `HolyDeva` 语义，但必须继续读取 `117.Lib`；读取 Vortice 枚举槽 `172.Lib` 会显示投石车。

## 全量差异基线

`tools\MonsterEnumAudit` 对两个 `Monster` 枚举进行自动比较，当前结果：

| 项目 | 数量 |
| --- | ---: |
| Crystal 成员 | 505 |
| Vortice 成员 | 582 |
| 同名成员 | 470 |
| 同名但编号不同 | 439 |
| Crystal 独有名称 | 35 |
| Vortice 独有名称 | 112 |

这说明编号错位不是召唤物的局部现象。直接全表转换会让大量对象进入不同的素材槽，风险不可接受；必须按服务端实际发送值和运行素材逐批验证。

## 已落地的显式映射

| Crystal 协议/素材 | Vortice 语义 | 状态 |
| ---: | --- | --- |
| 78 | BoneFamiliar | 已实现，保留 `078.Lib` |
| 79 | Shinsu | 已实现，保留 `079.Lib` |
| 80 | Shinsu1 | 已实现，保留 `080.Lib` |
| 117 | HolyDeva | 已实现并实机确认，保留 `117.Lib` |
| 358 | StoningSpider | 已实现，保留 `358.Lib` |
| 359 | VampireSpider | 已实现，保留 `359.Lib` |
| 360 | SpittingToad | 已实现，保留 `360.Lib` |
| 361 | SnakeTotem | 已实现，保留 `361.Lib` |
| 362 | CharmedSnake | 已实现，保留 `362.Lib` |

## 分批策略

### 批次 A：玩家召唤物

道士与弓箭手召唤物。服务端专用类和实机入口明确，已经完成首轮改造，等待完整动作回归。

### 批次 B：有专用客户端分支的常见怪物

筛选 Vortice `MonsterObject` 中直接以怪物枚举选择额外绘制、弹道、变身、出现或死亡特效的对象。只有同时满足以下条件才加入映射：

- Crystal 服务端或数据库能证明实际发送编号；
- 对应 Crystal 编号的运行素材文件存在；
- Crystal 客户端存在同名专用分支，或帧表能证明动作布局；
- 所有主体、附加特效和音效引用都能改为 Crystal 素材编号。

### 批次 C：普通帧表怪物

不含专用分支、仅依赖 `.Lib` 内置 `FrameSet` 的怪物优先保持协议原值。只有发现行为缺失或语义分派需求时才建立显式映射。

### 批次 D：独有名称与别名

Crystal 独有和 Vortice 独有成员单独建立别名或不支持清单，不按相同数值猜测对应关系。`10000+` 智能宠物虽然中英文名称不同，但数值与独立 `Pets` 素材体系一致，应与普通怪物分开处理。

## 回归要求

每个新增映射至少验证：站立、移动、受击、死亡；有专用能力时再验证出现、变身、近战/远程攻击、弹道、持续特效和声音。每批变更均需通过协议自动检查、完整构建、运行文件哈希校验和可回滚部署。

## 当前进度

- [x] 建立全量枚举差异审计工具。
- [x] 建立语义/素材分离模型。
- [x] 完成玩家召唤物第一批映射。
- [x] 生成批次 B 的专用分支候选清单：246 个对象在 DX11 专用逻辑中直接读取自身枚举素材槽。
- [x] 完成 470 个同名项与 20 个 Crystal 独有/别名项的协议、语义、素材关联。
- [x] 将怪物主体、专用效果与声音引用统一改为 Crystal 素材编号。
- [x] 完成批次 B 第一轮全量静态改造及 505 项协议往返检查。
- [ ] 完成游戏内回归。

## 2026-08-22：第一轮全量怪物对齐已部署

- `CrystalMonsterProtocol` 现覆盖 Crystal 的全部 505 个怪物枚举项；同名错位项按 Vortice 语义分派，同时回读 Crystal 的 `.Lib` 素材槽。
- 已确认并映射 9 组 Vortice 占位/旧名：`SpiderBarbarian→Mon271N`、`Blank2→Blank3`、`CaveStatue→Mon380P`、`HornedCommander→Mon409B`、`FrozenAxeman→Mon443N`、`RedFaeFlower→Mon472N`，以及四职业卷轴。
- 其余 10 个 Crystal 独有项使用 `20000+` 客户端语义隔离号，避免与 Vortice 同编号怪物串模；素材和声音仍使用 Crystal 原编号。
- 代码中怪物主体、特效素材及声音基址不再直接使用 Vortice 枚举数值；静态检查未发现残留的直接 `Libraries.Monsters[(ushort)Monster.*]` 或 `BaseImage * 10`。
- 自动检查通过：130 个技能、35 个技能效果、505 个 Crystal 怪物编号；客户端完整构建成功，0 错误、23 个既有警告。
- 已部署 `Client.dll` 与客户端 `Shared.dll`，运行目录 SHA-256 与构建产物一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-full-monster-alignment-20260822-004601`。
- 启动烟测进入登录场景初始化并持续响应，日志无本轮新增异常；测试客户端随后自行退出。
- 已按当前 `Server.MirDB` 生成 309 条去重后的可召唤测试指令：`docs\vortice-crystal-monster-test-commands.md`。
