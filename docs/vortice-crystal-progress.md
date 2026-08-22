# VorticeDX11 与 Crystal 对齐进度

最后更新：2026-08-22

## 当前状态

第一阶段技能协议改造及反馈修复已经完成。第二阶段怪物协议全量审计已启动：当前确认 470 个同名怪物中有 439 个编号不同，采用逐批“语义与素材分离”方案，不进行高风险全表转换。

怪物阶段方案与进度见 `docs\vortice-crystal-monster-alignment.md`。

第二阶段自动筛选已得到 246 个高风险候选：这些同名怪物编号不一致，并且 DX11 的专用动作/特效代码直接读取自身枚举素材槽。下一步按常见怪物和服务端专用类优先级分组验证，不一次性批量转换。

## 工作树保护

- 开始时 Vortice 仓库已有 21 个修改文件和 1 个未跟踪文件。
- 这些改动视为既有工作，不覆盖、不回退。
- 本工程新增内容保持集中，并在每次验证后记录构建结果。

## 第一阶段清单

- [x] 确认 `Spell` 数值错位根因。
- [x] 确认 `SpellEffect` 数值错位。
- [x] 选择双向协议转换方案。
- [x] 编写工程方案与验收标准。
- [x] 完成 `Spell` 映射。
- [x] 完成 `SpellEffect` 映射。
- [x] 接入所有技能序列化入口。
- [x] 加入协议检查工具。
- [x] 通过协议检查。
- [x] 通过完整构建。
- [ ] 完成游戏内法师技能回归。
- [ ] 完成其他职业抽样回归。

## 音效对齐追加清单

- [x] 确认错误音效由 Vortice 内部 `Spell` 编号参与 `Mxx-y` 计算造成。
- [x] 将全部 130 个 Crystal 技能映射到相同 Vortice 枚举编号。
- [x] 将全部 35 个 Crystal `SpellEffect` 映射到相同 Vortice 枚举编号。
- [x] 隔离 36 个 Vortice 独有技能和 15 个独有效果。
- [x] 记录同技能改名、Vortice 多出和 Vortice 缺失项。
- [x] 核对运行目录中法师 `M31-M55` 音效资源。
- [x] 增加关键法师技能音效 ID 自动检查。
- [x] 通过追加改造后的协议检查与完整构建。
- [x] 部署追加改造后的测试 DLL。
- [ ] 完成法师音效游戏内复测。

## 发现记录

### 2026-08-21：技能编号不一致

- Crystal `Spell` 底层类型为 `byte`，法师从 31 开始。
- Vortice `Spell` 底层类型为 `ushort`，法师从 51 开始，并包含 Crystal 不支持的扩展技能。
- 当前本地修改已把多个技能封包宽度改成 `byte`，但没有转换编号。
- 直接强制转换会让服务端的 `FireBall(31)` 在 Vortice 内成为未命名值 31，导致动画 switch 不命中。

### 2026-08-21：不采用整体 Shared 覆盖

两个 `Shared` 目录包含大量数据模型和本地化差异。第一阶段整体覆盖的回归面过大，因此仅在协议边界转换技能和技能效果。

## 构建与测试记录

### 2026-08-21：Shared 构建

- 命令：`dotnet build .\Shared\Shared.csproj --no-restore`
- 结果：成功，0 警告，0 错误。

### 2026-08-21：协议自动检查

- 命令：`dotnet run --project .\tools\ProtocolAlignmentCheck\ProtocolAlignmentCheck.csproj --no-restore -- ..\Crystal\Shared\Enums.cs`
- 结果：成功。
- 覆盖：130 个 Crystal 技能、35 个技能效果、`C.Magic` 字节级往返、Vortice 独有值拒绝保护、Shared 源码裸序列化扫描。

### 2026-08-21：完整解决方案构建

- 命令：`dotnet build ".\Legend of Mir.sln" --no-restore`
- 结果：成功，0 错误，23 个既有警告。
- 主要既有警告：WebView2 引入的 WindowsBase 版本冲突、未使用字段/变量、nullable 注解上下文和一处 CA2200。
- 输出：`Build\Client_VorticeDX11\Client.dll`。

### 2026-08-21：测试运行目录部署

- 已确认部署前没有 `Client` 进程运行。
- 已部署：`Client.dll`、`Shared.dll`。
- 目标：`D:\Game\legend\Mir2Workspace\runtime\Client`。
- 部署后源文件与目标文件 SHA-256 分别一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-skill-protocol-phase1-20260821-215352`。

### 2026-08-21：客户端启动冒烟测试

- 从测试运行目录隐藏启动客户端并观察 8 秒。
- 结果：进程持续运行、`Responding=True`，没有启动即崩溃。
- 测试进程随后已正常关闭。

### 2026-08-21：共有枚举与音效编号追加对齐

- 原因：协议转换已能让技能生效，但 Vortice 的 `Spell` 内部值仍被用于生成音效文件名，导致例如 `ThunderBolt` 寻找 `M56` 而不是 Crystal 的 `M36`。
- 改造：全部 Crystal 共有 `Spell`/`SpellEffect` 直接采用 Crystal 数值；Vortice 独有成员移入隔离扩展编号区。
- 差异清单：`docs\vortice-crystal-skill-inventory.md`。
- 资源核对：法师 M31-M55 中，当前运行目录仅 `FastMove(54)` 没有 M54 音效文件；其余用户报告技能对应资源存在。
- 协议检查：成功，覆盖 130 个技能、35 个技能效果、关键法师音效基址、封包往返和扩展值拒绝。
- 完整构建：成功，0 错误，23 个既有警告。
- 首次部署尝试：运行目录中的客户端 PID 11860 仍在运行，因此安全停止部署，没有覆盖正在使用的 DLL。

### 2026-08-21：音效对齐版本部署与启动检查

- 确认原客户端进程已经退出。
- 已部署：`Client.dll`、`Shared.dll`。
- 目标：`D:\Game\legend\Mir2Workspace\runtime\Client`。
- 构建目录与运行目录 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-crystal-sound-alignment-20260821-221808`。
- 隐藏启动观察 8 秒：进程持续运行，`Responding=True`，没有启动即崩溃。
- 冒烟测试进程已正常关闭。

## 待人工验证

启动当前 Crystal 服务端与 Vortice 客户端，按工程文档中的实机回归矩阵验证视觉、伤害、耗蓝和冷却。测试版本已部署，若出现阻断问题可使用上面的备份回滚 `Client.dll` 和 `Shared.dll`。

## 道士技能追加清单

- [x] 记录移形换位为 Crystal 未实现占位技能。
- [x] 确认召唤神兽/月灵的技能编号已经对齐。
- [x] 实机证伪怪物外观编号转换方案并完成撤销。
- [x] 从服务端生成链路独立诊断月灵失败原因：测试角色已有 2 只宠物，命中 Crystal 的宠物上限静默返回。
- [x] 核查 PoisonCloud 的代码分支及 `Magic2` 1650-1669 资源帧。
- [x] 确认 PoisonCloud 无动画的本次根因是测试角色未装备绿毒，服务端返回 `Cast=false`，未创建毒云对象。
- [x] 确认 PetEnhancer 的 `M85-*` 原始资源缺失。
- [x] 找到有来源的 HealingCircle `M86-0.wav`。
- [x] 补入有来源的 `M86-0.wav`；继续寻找 `M85-*` 与 `M86-1.wav`，不使用错误声音替代。

### 2026-08-22：PoisonCloud 无动画闭环

- Crystal 与 Vortice 的毒云对象代码一致：`Magic2.Lib`、起始帧 `1650`、20 帧、120ms、循环混合绘制。
- 运行素材 `1650-1669` 已确认均为有效非空帧，`ObjectSpell(83)` 封包往返检查通过。
- 只读检查测试角色 `aaaa` 的装备：护身符 453 张、红毒（`Shape=2`）107 份，没有绿毒（`Shape=1`）。
- 服务端 `PoisonCloud()` 必须同时取得 5 张护身符和 5 份绿毒；缺少绿毒时返回 `Cast=false`，不会生成或广播 `ObjectSpell`。客户端的预播放抬手动作因此容易被误认为动画丢失。
- 结论：本次不是 DX11 映射或绘制故障。保持 Crystal 规则，不允许红毒代替绿毒；正确复测条件是装备至少 5 份绿毒和 5 张护身符。
- `MonsterRecordAudit` 已扩展为同时打印角色装备物品的类型、Shape 和数量，便于后续排查技能消耗条件。

### 2026-08-21：道士召唤物编号转换试验（已证伪并撤销）

- 曾尝试按枚举名称转换 `BoneFamiliar/Shinsu/Shinsu1/HolyDeva` 外观编号。
- 实机结果：转换前骷髅和神兽建模正确，转换后建模错误，证明运行素材不采用该推导关系。
- 结论：`S.ObjectMonster.Image` 必须继续原值透传；该转换器和自动检查已经撤销。
- 协议检查：成功；完整解决方案构建：成功，0 错误、23 个既有警告。
- 已补入有 Crystal 来源的 `Sound\M86-0.wav`；没有伪造 `M85-*` 或 `M86-1.wav`。
- 已部署 `Client.dll`、`Shared.dll` 和 `M86-0.wav`，源/目标 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-taoist-summon-alignment-20260821-224455`。
- 隐藏启动观察 8 秒：进程持续运行且 `Responding=True`；测试进程已停止。

### 2026-08-21：怪物映射回滚部署与月灵根因确认

- 已完全删除怪物外观编号转换，`S.ObjectMonster.Image` 恢复 `UInt16` 原值读写；没有保留骷髅、神兽、月灵或弓箭手召唤物的隐式转换。
- 协议检查通过：130 个技能、35 个技能效果、数据包往返及序列化入口均通过。
- 完整构建成功：0 错误、24 个既有警告。
- 已部署回滚后的 `Client.dll`、`Shared.dll`，构建目录与运行目录 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-monster-mapping-rollback-20260821-231837`。
- 隐藏启动观察 8 秒：客户端持续运行且 `Responding=True`；测试进程已停止。
- 只读数据库核查：`BoneFamiliar(AI=23)`、`Shinsu(AI=18)`、`HolyDeva(AI=38)` 均只有一条正确记录，且分别由对应专用怪物类创建；`AngelName=HolyDeva` 正确。
- 测试角色 `aaaa` 的持久化宠物记录为 2 条：`Shinsu` 与 `BoneFamiliar`。Crystal 的 `SummonHolyDeva` 在现存怪物宠物达到 2 只时直接返回，因此本次“月灵召唤不出来”不是协议或模型错位，而是触发了 Crystal 原有宠物上限。
- 新增只读诊断工具：`tools\MonsterRecordAudit`，用于核查怪物记录、工厂类型及角色持久化宠物，不修改数据库。
- 待实机复测：先清除/击杀至少一只现有宠物，再单独施放月灵；若仍失败，再继续检查护身符与地图 `NoPets` 条件。

### 2026-08-21：月灵 172 素材槽方案（已证伪，待替换）

- 实机确认清除宠物上限后月灵可以生成，但显示为纯白色错误模型。
- 当时依据源码枚举推断：`HolyDeva.GetInfo()` 发送 Crystal 枚举值 `117`，Vortice 枚举名 `HolyDeva=172`。
- 骷髅和神兽来自运行数据库中的素材值，原值透传已经实机确认正确；因此不能恢复之前的批量召唤物转换。
- 曾新增严格单项语义映射 `HolyDeva 117 ↔ 172`；其余怪物编号保持原值。
- 自动检查新增月灵双向映射及骷髅/神兽恒等映射保护。
- 协议检查通过；完整构建成功，0 错误、24 个既有警告。
- 已确认客户端退出并部署 `Client.dll`、`Shared.dll`；构建目录与运行目录 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-holydeva-image-fix-20260821-233859`。
- 隐藏启动观察 8 秒：客户端持续运行且 `Responding=True`；测试进程已停止。
- 实机结果：对象进入了 `172.Lib`，但该运行素材实际是绿色投石车，不是月灵；证明“枚举名等于运行素材内容”的假设错误。
- 该错误版本不会作为最终方案保留；下面的新方案将语义分派与实际素材库编号分离。

### 2026-08-21：按官方外观改用 117.Lib 的月灵专用绘制（已部署）

- 官方参考外观是蓝绿色半透明人形，不是纯白轮廓，也不是投石车。
- 保留协议层 `117 → Vortice HolyDeva` 的语义分派，但 `BodyLibrary` 明确使用运行素材 `Monster\117.Lib`，不再使用 `172.Lib`。
- 月灵动作帧严格采用 Crystal 客户端实现：站立 `226+`、移动 `258+`、远程攻击 `306+`、受击 `354+`、死亡 `370+`、召唤出现 `418-422`；使用普通 `Draw`，不再对错误帧做绿色 `DrawBlend`。
- 已只读验证 `117.Lib` 为版本 3、共 423 帧，所需起始帧 `226/258/306/354/370/418` 均为有效非空图像。
- 月灵怪物音效基址同步保持 Crystal 的 `1170`，避免语义枚举 `172` 污染声音编号。
- 协议检查通过；Vortice 完整构建成功，0 错误、24 个既有警告。
- Crystal 服务端增加道士三召唤共存规则：骷髅、神兽、月灵各一只时允许达到 3 只；重复施放同类仍召回原宠，混入非道士怪物宠物时仍保持原上限保护。
- Crystal 服务端项目单独构建成功，0 错误、2 个既有警告；完整解决方案中的旧式网站项目不能由 `dotnet msbuild` 构建，与本次代码无关。
- 已确认客户端和服务端退出，部署新 `Client.dll`、客户端 `Shared.dll` 与服务端 `Server.Library.dll`；所有运行目录文件与构建产物 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\before-holydeva-official-render-and-three-pets-20260821-234809`。
- 客户端隐藏启动观察 8 秒：持续运行且 `Responding=True`；测试进程已停止。
- 服务端未自动启动，避免产生额外运行状态；待人工启动后实机验证月灵外观、完整动作以及三种道士召唤物共存。

### 2026-08-22：召唤物“语义与素材分离”扩展检查

- 月灵 `117` 方案已由实机确认外观正确，证明正确边界是：Crystal 协议号用于选择运行素材，Vortice 同名枚举只用于动作/特效语义分派。
- 道士召唤物确认存在同类错位：Crystal `BoneFamiliar=78`、`Shinsu=79`、`Shinsu1=80`，Vortice 语义值分别是 `36/170/171`。
- 修正后骷髅仍读取 `078.Lib`，神兽仍读取 `079.Lib/080.Lib`；同时它们会进入 DX11 的召唤、变身、消失和攻击特效分支。神兽攻击特效也固定读取 Crystal 的 `080.Lib`，不再误读 `171.Lib`。
- 弓箭手召唤物确认由 Crystal 服务端专用类固定发送 `358-362`：石化蜘蛛、吸血蜘蛛、喷毒蟾蜍、蛇图腾、魅惑蛇。DX11 语义值为 `419-423`。
- 上述五种弓箭手召唤物现保留 `358-362.Lib` 作为身体、弹道和附加特效素材，同时使用 DX11 的同名专用逻辑；未把 `419-423.Lib` 当作 Crystal 素材。
- 所有未列入显式表的怪物编号保持原值，不进行全表猜测转换。
- 协议自动检查扩展为 9 组召唤物双向映射，并保留无关编号恒等保护；完整检查通过（130 个技能、35 个技能效果）。
- Vortice 客户端构建成功，0 错误、23 个既有警告。
- 已在客户端关闭状态部署 `Client.dll`、`Shared.dll`，构建产物与运行目录 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-summon-semantic-material-alignment-20260822-000600`。
- 隐藏冒烟检查确认启动器成功拉起游戏客户端；实际客户端进入登录/选角初始化、`Responding=True`，日志无新增异常。测试子进程已关闭。
- 待实机回归：骷髅召唤/攻击/死亡；神兽显形/变身/攻击/消失；五种弓箭手召唤物的主体、出现、攻击弹道和死亡效果。

### 2026-08-22：怪物第一轮全量对齐与测试清单

- 按 Crystal 服务端协议号、Vortice 动作语义、Crystal 素材号三层分离完成怪物改造，不再把 Vortice 枚举编号直接当作运行素材编号。
- 自动覆盖 470 个双方同名项，并为 20 个 Crystal 独有/旧名项建立显式隔离或别名；15 个 `10000+` 智能宠物保持同值的独立 Pets 素材体系。
- 怪物数据包读取、写回、主体素材、专用效果素材和音效基址全部纳入统一转换。
- 协议检查通过：130 个技能、35 个技能效果、505 个 Crystal 怪物编号；Vortice 客户端构建成功，0 错误、23 个既有警告。
- 客户端关闭状态下完成部署，`Client.dll`/`Shared.dll` 与构建产物哈希一致；备份位于 `D:\Game\legend\Mir2Workspace\backups\client-before-full-monster-alignment-20260822-004601`。
- 启动烟测成功进入登录场景初始化并保持响应，未发现本轮新增异常。
- 从当前 `Server.MirDB` 提取并按“模型 + AI + Effect”去重，生成 309 条逐项召唤指令；第一批优先覆盖召唤物及最容易串模的独有/别名怪物。
- 待用户实机逐批检查站立、移动、受击、死亡和专用攻击/特效；发现问题时按指令中的怪物名回报即可定位数据库记录。

### 2026-08-22：第一批怪物实机反馈诊断

- 已逐项核对用户反馈的 32 个名称（部分名称同时存在多个问题），本轮只诊断，未部署新修改。
- 确认 FrozenDoor、GreaterWeaver、SandStorm 是数据库动作类型与素材帧表不匹配；不是正常闪烁效果。
- 确认 EliteArcher/BoneArcher 的错误弹道来自 Vortice 偏离 Crystal 的帧号与方向参数。
- 确认 HellFireHammer 被数据库 `AI=2` 创建成 Deer，DarkSpirit 被 `AI=181` 创建成初始隐藏的 WaterDragon；二者均非预期配置。
- 确认 BoulderSpirit 是 Crystal 原版一次性自爆陷阱，出现后在目标接近时死亡属于正常设计。
- 确认用户列出的 24 种无声怪物所需 `M*.wav` 均不在当前运行资源中；代码原本会播放声音，因此属于资源缺失，不是设计静音。
- 详细证据与建议顺序记录在 `docs\vortice-crystal-monster-findings-20260822.md`。

### 2026-08-22：第一批怪物反馈修复部署

- `EliteArcher/BoneArcher` 弹道恢复 Crystal 官方参数：`ZumaArcher` 第 224 帧、单帧、无错误方向偏移。
- `FrozenDoor` 对无动作表的 11 帧素材使用静态有效帧；`GreaterWeaver` 对缺失动作回退站立并按素材实际 3 个方向块取帧；`SandStorm` 缺失 Walking 时回退站立。
- 服务端数据库经严格工具改写并复核：`HellFireHammer AI 2→0`、`DarkSpirit AI 181→8`、`SandStorm AI 0→8`。工厂类型分别为普通 `MonsterObject`、`AxeSkeleton`、`AxeSkeleton`。
- `BoulderSpirit` 保持 Crystal 原版一次性自爆陷阱逻辑。
- 补查 `baidupan` 当前水晶客户端、13GB 历史水晶客户端压缩包及 `lomcn\Sound`，仍未发现目标 `M152/M358-362/M373-387/M414-417/M902-905` 音效；本轮没有猜配或伪造声音。
- Vortice 构建成功（0 错误、23 个既有警告）；协议检查通过（130 技能、35 效果、505 怪物及数据包/序列化审计）。
- 运行目录 `Client.dll`、`Shared.dll` 与构建产物 SHA-256 一致；客户端成功进入 LoginScene 初始化并保持响应。
- 服务端 PID `24340` 正常响应，端口 7000 连通；客户端 PID `24836` 已留在前台供实机复测。
- 数据库备份：`D:\Game\legend\Mir2Workspace\backups\server-db-before-monster-feedback-fix-20260822-023413\Server.MirDB`。
- 客户端备份：`D:\Game\legend\Mir2Workspace\backups\client-before-monster-feedback-fix-20260822-023413`。

### 2026-08-22：怪物配置全量审计（只读，未改运行库）

- 直接使用本地 `D:\Game\legend\Crystal.Database` 的 Jev、cjlaaa、Daneo1989 数据库和 Git 历史，不再依赖远程下载作为主基线。
- 导出并审计当前全部 564 条怪物记录；436 条被自然刷怪表引用，564 条均能创建服务端工厂，436 条启用记录的掉落文件全部存在。
- 扩展 `tools\MonsterRecordAudit`：CSV 现包含刷怪项数量、刷怪 Count、地图、Index 冲突、同号记录及服务端按编号实际会解析到哪条记录；构建成功，0 错误、0 警告。
- 发现最高风险结构问题：8 组重复 Monster Index。`HellFireHammer` 到 `HellFireAssassin` 复用了 565–572，分别与 Frozen Zuma、StoneTrap、城门/城墙、MudZombie 冲突；HellFire 地图数字刷怪引用会优先解析成原记录。
- 确认 Jev README 与实际二进制不一致：README 曾声明 GreaterWeaver 0→39、FrozenKnight 0→177，但最新版 Jev DB 两者仍为 0，不能机械复制 Jev。
- 结合 LOMCN、Crystal AI 工厂和枚举/版本记录，列出 23 个自然刷怪中的高置信度 AI/Effect 错配；ManectricClaw、CrazyManworm、MutatedManworm、CyanoGhast 等影响数量很高。
- GreaterWeaver 正确方向确认：AI 39 RootSpider、不可移动、不可推动；攻击生成 BombSpider，本体不自爆。
- FrozenZombie 被确认是代码层缺口：存在专用类但工厂没有任何 AI case 可创建，不能仅改数据库解决。
- `baidupan\韩版六职业\水晶 202601` DB 为格式 148，当前源码最高支持 117；未强行错位读取。
- 完整结论、分级修复方案和逐批顺序见 `docs\monster-configuration-audit-20260822.md`。本轮未修改或部署 `Server.MirDB`、客户端 DLL、服务端 DLL。

### 2026-08-22：怪物配置第一轮全量修复

- 新增严格数据库修改工具 `tools\MonsterAlignmentFix`；所有名称、模型、旧 AI/Effect/标志、HellFire 刷怪项数量与地图范围均需完全符合预期，否则拒绝保存。
- 写入前关闭服务端 PID 24340，避免运行进程覆盖数据库；备份为 `D:\Game\legend\Mir2Workspace\backups\server-db-before-full-monster-config-fix-20260822-125409\Server.MirDB`。
- 修复 8 组重复 Index：HellFireHammer/Bomber/Stoner/King/Spear/Mage/Scythe/Assassin 从冲突的 565–572 调整为唯一的 574–581；对应 HellFire 地图刷怪引用同步更新，数据库 MonsterIndex 更新为 581。
- 修复 32 个高置信度 AI/Effect 配置，包括 GreaterWeaver、红洞怪物、Hell 系列、Manectric 系列、死亡/冰雪区域、FrozenKnight、WingedOma、Statue 和 Weaver 系列。
- GreaterWeaver 调整为 AI 39、CanPush=false、MoveSpeed=0；读回工厂为 `RootSpider`。
- CyanoGhast 调整为 AI 28 / Effect 1；DreamDevourer 调整为 AI 67 / Effect 1；BloodBaboon 调整为 AI 112 / Effect 1。
- BoneSpearman22、BoneBlademan22、BoneArcher22 恢复 `Undead=true`；BoneBlademan22 仍是未启用的 Image 0 占位。
- 修复后重新导出 564 条记录：重复 Index 为 0、未知工厂为 0。原先 436 条“启用记录”包含重复 Index 的双重计数，唯一解析后的实际启用记录为 428 条。
- 新增修复后快照 `docs\monster-audit-after-fix-20260822.csv` 和分批测试指令 `docs\monster-fix-test-list-20260822.md`。
- `D:\Game\legend\mir2` 作为低优先级旁证，确认旧版工厂同样使用 AI 39/65/66/67/75–100 等映射；其版本较旧、后期 AI 不完整，未用来覆盖较新的 Crystal 源码。
- Crystal `Server.Library` 构建成功，0 错误、1 个既有未使用变量警告；两个数据库工具均为 0 错误、0 警告。
- 测试清单共 43 条唯一 `@mob` 指令；所有名称在修复后数据库中唯一存在，工厂均非 null。
- 服务端已重新启动为 PID 6692，端口 7000 正常监听；客户端启动验证成功，完成版本匹配、登录并进入 TestWarrior 游戏场景，随后客户端于 12:58 断开，服务端保持运行。
- 启动日志中的 DogYo 地图缺失和 `HiGreatGhoul` 掉落行错误在本次修复前的同日日志中已多次存在，不是怪物配置修复新增问题。

### 2026-08-22：第二批 Weaver 实机反馈诊断

- HellFire 第一批由用户实机确认通过。
- VenomWeaver、ArmingWeaver 的 AI 4 创建 `SpittingSpider`；源码 `InAttackRange()` 限制 X/Y 差均不超过 2，`LineAttack(..., 2)` 也固定伤害线长度为 2。因此它们是最多 2 格的短程喷毒，不是长距离远程怪；若直线相隔 2 格仍必须贴到 1 格才攻击，才属于异常。
- CrystalWeaver 的 AI 37 创建 `CrystalSpider`；服务端最多检查 3 格八方向直线，并用 Attack Type 1 发送 3 格线伤害。相邻时退回普通攻击，超过 1 格时使用 Attack2。
- Crystal 原客户端与 Vortice 当前实现一致：CrystalWeaver 创建时有持续的 Effect 600 背景光效；Attack2 的额外 272+方向帧叠加只列出 CrystalSpider，没有列出 CrystalWeaver。因此“有 Attack2 动作但没有独立投射/命中特效”符合上游现状，属于原版未提供/可能遗漏，而不是本轮 AI 映射失败。
- 若用户所说的“没有特效”是连常驻 Effect 600 都没有，则另行检查 Effect 开关与 Effect.lib 第 600 帧；截图中模型脚下已有持续光效迹象。
- 用户按 Crystal 原版行为复测后确认第二批没有问题：CrystalWeaver 的表现正常，VenomWeaver/ArmingWeaver 的短程喷毒距离正常。本批标记为实机通过。

### 2026-08-22：第三批红洞怪物实机反馈诊断

- `MutatedManworm` 的弱化传送不是每次攻击都会播放的动画。服务端仅在它受到的实际伤害高于自身一次随机 DC、再通过 50% 判定时搜索弱目标；视野内少于两个目标，或不存在 `MinDC` 严格低于当前目标的对象时均不会传送。单人测试看不到该效果符合源码条件。
- Crystal 与 Vortice 都已实现 `TeleportEffect = 4`：传出使用 MutatedManworm 272–277 帧，传入使用 278–284 帧。因此当前没有证据表明传送素材或协议映射缺失，后续需用强弱两个目标做受控测试。
- `DarkDevourer` 的目标命中特效定位正确：Crystal 和 Vortice 均把 DarkDevourer 480 起始帧绑定到 `TargetID` 对象，且没有附加坐标偏移。截图中特效覆盖人物头部来自原素材绘制范围，不属于本轮坐标映射偏移。
- `DreamDevourer` 发现明确的 Vortice 客户端漏项：Crystal 在怪物侧施法叠加之外，还把 DreamDevourer 264 起始帧绑定到目标；Vortice 目前只有怪物侧 `MirAction.远程攻击1` 叠加，没有对应的目标命中特效分支。截图中怪物一侧的效果本身正确，但完整表现缺少目标侧效果，待下一次代码修复后复测。

### 2026-08-22：DreamDevourer 目标命中特效修复与部署

- 在 Vortice 的范围攻击 Type 2 分支补齐 `Monster.DreamDevourer`：按 `TargetID` 获取受击对象，并将 DreamDevourer 怪物库 264–270 帧绑定到目标；怪物侧原有远程施法叠加保持不变。
- `MutatedManworm` 和 `DarkDevourer` 未改：前者需两个强弱目标满足条件后测试，后者当前目标锚点已与 Crystal 一致。
- Release 完整解决方案构建成功：0 错误、24 个既有警告；协议对齐检查通过（130 技能、35 技能效果、505 Crystal 怪物图像及数据包往返等）。
- 已部署 `Client.dll`，构建产物与运行目录 SHA-256 均为 `2A91CC7C3231B5264514AAF62A04AEDC2473027D23FDA564F23401F2A8B8CF18`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-dreamdevourer-hit-effect-20260822\Client.dll`。下一项实机验证：DreamDevourer 远程攻击时应同时看到怪物侧施法叠加和目标身上的命中特效。
- 用户实机确认 DreamDevourer 修复后表现正常。第三批常规表现收口；MutatedManworm 的弱化传送继续保留为双目标条件专项测试项。

### 2026-08-22：第四批 Hell 专用 AI 测试前核对

- 运行数据库映射确认：HellSlasher AI 76、HellPirate AI 77、HellCannibal AI 78、HellBolt AI 31、WitchDoctor AI 75；均能进入 Crystal 服务端对应专用行为。
- Vortice 已存在 HellBolt 的生成/命中效果、WitchDoctor 的远程投射与命中效果、HellCannibal 的次级攻击效果，以及 HellSlasher/HellPirate 的攻击叠加分支。
- 本批先实机观察，不提前修改帧步长等视觉细节；若出现方向错帧、闪烁或效果位置异常，再以 Crystal 实机表现和素材帧布局做定点修复。

### 2026-08-22：第四批 Hell 实机反馈诊断

- `HellSlasher` 截图中的大块矩形边界不正确。Crystal 与旧版 mir2 仅在 Attack1 的 FrameIndex 2–5 绘制 4 帧方向叠加，公式为 `304 + Direction * 4 + (FrameIndex - 2)`；Vortice 当前无帧区间限制且错误使用 `Direction * 6 + FrameIndex`，会跨入相邻方向或其他素材帧。
- `HellPirate` 截图中的月牙位置也不正确。Crystal 与旧版 mir2 仅从 Attack2 的 FrameIndex 3 起绘制，并使用每方向 4 帧的 `280 + Direction * 4 + (FrameIndex - 3)`；Vortice 当前使用 `Direction * 7 + FrameIndex`，造成方向帧组错位。
- `HellCannibal` 存在两个客户端漏项：Vortice 的 Attack2 初始化分支缺少 Crystal 的 `310 + Direction * 12`、12 帧范围红毒攻击效果；叠加绘制总分支也缺少 Crystal 的 Attack1 `304 + FrameIndex` 表现。当前仅在死亡动作中错误地保留了一段 HellCannibal 304 起始帧效果，不能替代攻击效果。
- 红毒状态本身不是独立爆炸动画：成功施加后目标应整体染红，并在头顶毒状态点显示红色。运行数据库中 HellCannibal 的 MinSC/MaxSC 均为 0，而专用 AI 使用随机 SC/2 作为毒持续时间上限，存在 `Random.Next(0)` 的上游潜在错误；测试角色的毒抗也可能阻止状态施加。因此修复需同时处理客户端攻击动画和服务端非零安全持续时间，不能只补一个特效。
- 本轮只完成诊断和记录，尚未修改或部署上述三项。

### 2026-08-22：第四批 Hell 动画与红毒修复部署

- HellSlasher 的攻击叠加恢复 Crystal 公式：仅 FrameIndex 2–5 生效，每方向 4 帧；消除跨帧组造成的矩形边界。
- HellPirate 的攻击叠加恢复 Crystal 公式：仅 FrameIndex 3 起生效，每方向 4 帧；修正月牙方向和位置。
- HellCannibal 补齐 Attack2 的 `310 + Direction * 12`、12 帧范围攻击效果，以及 Attack1 的 `304 + FrameIndex` 叠加；移除 Crystal 不存在的死亡动作 304 起始帧误映射。
- HellCannibal 服务端在 SC 为 0 时回退使用自身 DC 计算 1 秒以上的随机红毒持续时间；保留原有毒抗判定和全局毒规则，未修改数据库属性。
- Vortice Release 构建成功（0 错误、24 个既有警告），协议对齐检查通过；Crystal `Server.Library` 构建成功（0 错误、0 警告）。完整 Crystal 解决方案仍受既有 PatcherWebSite/.NET Framework MSBuild 限制，改为构建实际受影响的服务端项目。
- 已部署 `Client.dll`（SHA-256 `F447AD62C80A4A8BCD6F284C556FD47335237124EC6150583B1C88DE9F03752F`）与 `Server.Library.dll`（SHA-256 `8894DE933F524A35E7F4E274200A11EEBCA782251C9454DB2B1E9F748EC87A1A`）。
- 部署前发现两个运行目录服务端进程（PID 6692 与端口冲突后残留的 PID 16524），已全部关闭；当前仅启动 PID 7932，7000 端口正常监听。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\hell-animation-poison-before-deploy-20260822`。

### 2026-08-22：HellSlasher 矩形暗底二次修复

- 用户复测确认方向帧公式修正后仍能看到矩形边界。进一步直接解析运行目录 Crystal wire Image 215 的 304–335 帧，确认素材本身把整块暗红背景写成 Alpha 255；这不是再次读错方向帧。
- 对照多个 `baidupan` 客户端，Image 215 资源内容一致，替换同源 215.Lib 无法解决。
- 原素材暗底像素最大通道集中在 5–19，而有效火焰像素从 40 起，中间 20–39 无像素。新增局部 `DrawBlendBlackKey` 路径，仅在 HellSlasher 304–335 加色帧加载时将 RGB 最大通道小于 32 的像素透明化；保留火焰亮部、方向、坐标与帧数。

### 2026-08-22：HellSlasher 残余矩形暗底三次修复

- 实机复测表明阈值 32 只清除了最暗层，素材中最大通道为 40–79 的暗红像素仍连成矩形背景。
- 对正确的 Crystal 线协议资源 `Monster/215.Lib` 第 304 帧生成 32、48、64、80、96、112、128 多档离线预览；80 是能够清除矩形底色且保留火焰核心与主要渐变的最低阈值。
- HellSlasher 专用黑底过滤阈值由 32 调整为 80，作用域仍严格限制在该怪物 304–335 攻击叠加帧，不修改原始资源、全局混合模式或其他怪物。
- 用户实机确认第三版表现完美，本项标记为通过。该方案可复用于其他自带不透明暗底的加色素材，但必须逐资源、逐帧组分析色阶并选择最低安全阈值，不允许将 80 作为全局默认值。
- 未修改全局 `DrawBlend`、其他怪物纹理或 215.Lib 文件，避免改变已有正常特效。
- Vortice Release 构建成功（0 错误、24 个既有警告），协议对齐检查通过。已部署 `Client.dll`，构建与运行目录 SHA-256 均为 `3DBCF0756FCC01F2DED9131A333190ABB2F4FEB35221C1DB8B8A2A52FF06385B`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-hellslasher-black-key-20260822\Client.dll`；服务端 PID 7932 和 7000 端口保持运行，未重启服务端。

### 2026-08-22：第五批 Manectric / Ice Hell 测试前对齐

- 数据库侧五只怪物均能解析到预期工厂：ManectricClaw AI 86、ManectricStaff AI 44、ManectricBlest AI 87、ManectricKing AI 88、IcePilar AI 89；Index 唯一且有实际地图刷新引用。
- `ManectricStaff`、`ManectricClaw` 与 `IcePillar` 的客户端专用分支已与 Crystal 一致，无需修改。
- 修正 `ManectricBlest` Attack2：仅 FrameIndex 4 起绘制，方向步长由错误的 8 改为 4，帧组恢复为 Crystal 的 328 起始组。
- 修正 `ManectricBlest` Attack3：仅 FrameIndex 2 起绘制，错误的 392/方向步长 7 恢复为 Crystal 的 360/方向步长 5。
- 修正 `ManectricKing` Attack2、远程攻击与范围攻击叠加的整体 +8 错帧；死亡叠加改为动作建立时创建 `504 + Direction * 9` 的 9 帧效果，移除每帧重复绘制且方向步长错误的 `Direction * 10` 分支。
- Vortice Release 构建成功（0 错误、24 个既有警告），协议对齐检查通过。已部署 `Client.dll`，构建与运行目录 SHA-256 均为 `D245F484428BB26257DBC1ACCF84FC57105406DF339ECEE09D62624900129222`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-manectric-alignment-20260822\Client.dll`。服务端 PID 7932、7000 端口正常，未重启服务端。

### 2026-08-22：第五批 ManectricKing / IcePilar 实机反馈诊断与修复

- `ManectricKing` 常态有 3 格直线/斜线普通攻击，以及目标在 2 格内约 1/3 概率触发的推开攻击；血量低于 20% 还有 7 格范围攻击。当前三套 Crystal 参考数据库的 MC 都是 0，因为原记录仍是通用 AI 0；启用专用 AI 88 后，普通及低血量攻击使用 MC，导致伤害为 0。
- `ManectricKing` 改为优先使用 MC，仅当 MinMC/MaxMC 同为 0 时回退到现有 DC；未来数据库补充正式 MC 后会自动恢复使用 MC，不固化臆测数值。
- `IcePilar` 的受击后约 1/3 概率近身反击、每次仅损失 1 HP、死亡时 7 格爆炸均为专用类设计。突然死亡来自反击沿用本次有效攻击伤害，并非客户端错乱。
- `IcePilar` 类不可行走，但数据库 `CanPush=True`，基础推开逻辑又不检查 `CanMove`；被野蛮冲撞后客户端请求不存在的行走帧而不可见。修复为数据库 `CanPush=False`，并在专用类覆盖 `Pushed()` 永远返回 0，形成双重保护。
- Crystal `Server.Library` 与定点数据库工具构建成功，均为 0 错误、0 警告。数据库读回确认 IcePilar Image 231 / AI 89 / CanPush=False，ManectricKing Image 229 / AI 88 保持不变。
- 已部署 `Server.Library.dll`，构建与运行目录 SHA-256 均为 `FFE5E3425B26C6D85D8F2EC1B74FB34BE62AEB412AAE0FDE35E492FF4AF8A0BE`；修改后数据库 SHA-256 为 `612080A4BE4A071D3693924D114887CA7511B584DAF88B759CDCC7D89689843F`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\server-before-icepillar-manectric-fix-20260822`，其中数据库与 DLL 均为修改前版本。部署前清理 PID 7932 与额外未监听的 PID 28732；当前仅运行服务端 PID 26512，7000 端口正常。
- 用户实机确认 ManectricKing 伤害回退与 IcePilar 禁止推动修复正常，第五批标记为通过。

### 2026-08-22：第六批死亡与冰雪区域测试前对齐

- 数据库九只测试怪物均能解析到预期专用工厂；WhiteMammoth 与 HardenRhino 客户端表现已和 Crystal 一致，无需修改。
- `DemonWolf` Attack1 从错误的 376/9 帧恢复为 Crystal 的 336/6 帧；Attack2 改为动作第 4 帧创建 312 + Direction*3 的 3 帧效果，移除错误的逐帧 Direction*8 叠加。
- `DarkBeast`、`LightBeast`、`BloodBaboon` 的 Attack2 恢复为动作建立时一次性创建 Crystal 对应方向帧组，移除 Vortice 旧版逐帧错步长叠加。
- `DeathCrawler` Attack1 恢复 248 + Direction*3 的 3 帧效果；死亡恢复 313 起始 11 帧本体效果及延迟 304 起始 9 帧地面效果，移除 Attack2 和死亡错帧叠加。
- `BurningZombie` 恢复 Attack1 第 3 帧方向效果、AttackRange1 的 352 逐帧叠加、目标命中 361 起始 12 帧及死亡 373 起始 10 帧；移除错误的 368/378/390 等偏移。
- `FrozenKnight` 恢复 Attack1 第 3 帧方向效果、AttackRange1 的 384 + Direction*9 施法效果及目标 456 起始命中效果；移除错误的 440/520 等偏移和逐帧叠加。
- Vortice Release 完整解决方案构建成功：0 错误、24 个既有警告；协议对齐检查通过（130 技能、35 技能效果、505 Crystal 怪物图像及数据包往返等）。
- 已部署 `Client.dll`，构建产物与运行目录 SHA-256 均为 `FB0B5ACD566DF0B2861B36A6322239E75D4018899225CDEBE86D25EA05D61B0E`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-sixth-batch-monster-effects-20260822\Client.dll`（SHA-256 `D245F484428BB26257DBC1ACCF84FC57105406DF339ECEE09D62624900129222`）。本批仅部署客户端，服务端 PID 26512 与数据库均未改动。

### 2026-08-22：DeathCrawler / DemonWolf 实机反馈修复

- 用户复测未看到 `DeathCrawler` 的方向毒息。普通 Attack1 的 248–271 三帧方向组、动作第 3 帧触发点及运行资源均正常；进一步发现 `SpellEffect.DeathCrawlerBreath` 仍被 Vortice 错画为 `304 + Direction * 9` 的死亡/地面帧。已恢复 Crystal 的 `272 + Direction * 4`、4 帧、400ms 加色方向毒息。
- `DeathCrawlerBreath` 不是每次普通攻击固定触发：服务端仅在玩家攻击它并通过约 1/3 随机判定时广播，同时尝试给攻击者施加绿毒。复测需要持续普通攻击它，而不是只观察它主动攻击玩家。
- `DemonWolf` 运行数据库原为 AI 110 / Effect 0。专用类在 Effect 0 下只发送 Attack1；Attack2、直线攻击/位移和流血分支均明确受 Effect 1 控制。此前只对齐 AI、遗漏配套 Effect，现已改为 AI 110 / Effect 1，并同步修正可重复执行的对齐工具配置。
- Vortice Release 构建成功：0 错误、24 个既有警告；`DemonWolfConfigFix` 构建成功：0 错误、0 警告；协议对齐检查通过。
- 已部署 `Client.dll`，构建与运行目录 SHA-256 均为 `6C9AF6383FA64FAB7BC275346527B7D5EFA2179F5A3B2AD4482E9040A052D39C`；数据库 SHA-256 为 `9D02B234E59EC649B66904771A0CE9DAE0B66DB9397B52DBD037920FA22D9ECA`。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\deathcrawler-demonwolf-before-fix-20260822`。部署前发现两个服务端进程 PID 20332/26512，已统一关闭；当前仅运行 PID 23388，7000 端口正常。

## 刺客与弓箭手检查清单

- [x] 核对刺客 17 个、弓箭手 21 个技能协议编号。
- [x] 比较 Crystal/Vortice 客户端技能分支覆盖。
- [x] 检查 Crystal 服务端主动、被动和状态处理入口。
- [x] 核查运行数据库中的技能和弓箭手召唤怪物记录。
- [x] 核查 `Magic2`/`Magic3` 相关动画索引范围。
- [x] 撤销未经实机证实的弓箭手召唤物编号转换；保持外观编号原值透传。
- [x] 定位刺客缺失音效及可追溯原始资源。
- [x] 修正 `CatTongue`、`SummonSnakes` 的不存在音效后缀。
- [x] 构建并部署刺客、弓箭手检查版本。
- [ ] 完成刺客、弓箭手游戏内技能回归。

### 2026-08-21：刺客与弓箭手检查版本部署

- 协议检查：成功；弓箭手召唤怪物仅记录枚举差异，不做编号转换。
- 完整解决方案构建：成功，0 错误、23 个既有警告。
- 已部署：`Client.dll`、`Shared.dll`、`M94-0/1.wav`、`M106-0.wav`、`M107-0/2.wav`。
- 构建目录和运行目录 DLL 的 SHA-256 一致。
- 回滚备份：`D:\Game\legend\Mir2Workspace\backups\client-before-assassin-archer-audit-20260821-231358`。
- 隐藏启动观察 8 秒：进程持续运行且 `Responding=True`；测试进程已停止。
