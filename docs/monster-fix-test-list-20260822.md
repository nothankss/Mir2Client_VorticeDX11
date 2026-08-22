# 2026-08-22 怪物配置修复测试列表

> 本清单只包含本轮配置发生变化的怪物，以及 HellFire 唯一编号链路需要一起验证的 Queen。
>
> 每次建议只召唤一只。观察站立、转向、移动、近战/远程攻击、受击、死亡和附加状态。每批结束使用 `@clearmob`。

## 第一批：HellFire 编号与自然刷怪

本批重点验证不再出现 Frozen Zuma、StoneTrap、Sabuk 城门/城墙或 MudZombie 串入 HellFire 怪物。召唤测试后，还需要进入 `HellFire_1F/2F/2F_East/3F/YamaPalace` 检查自然刷怪。

```text
@mob HellFireHammer 1 0
@mob HellFireBomber 1 0
@mob HellFireStoner 1 0
@mob HellFireKing 1 0
@mob HellFireSpear 1 0
@mob HellFireMage 1 0
@mob HellFireScythe 1 0
@mob HellFireAssassin 1 0
@mob HellFireQueen 1 0
@clearmob
```

预期：Hammer 使用普通攻击；Bomber、King、Spear、Mage、Scythe、Assassin、Queen 分别进入自己的专用 AI。自然刷怪与上述模型一致。

## 第二批：织网蛛和相关蜘蛛

```text
@mob GreaterWeaver 1 0
@mob ValeBat 1 0
@mob VenomWeaver 1 0
@mob ArmingWeaver 1 0
@mob CrystalWeaver 1 0
@clearmob
```

预期：GreaterWeaver 固定不移动、不可推动，发现目标后生成 BombSpider；爆炸和绿毒来自生成的小蜘蛛，本体不自爆。VenomWeaver/ArmingWeaver 使用 Crystal 原版 AI 4，最大攻击距离只有 2 格，并且需要满足直线、对角线或 AI 允许的奇偶格线路径；不是远距离射手。CrystalWeaver 的 AI 37 最大为 3 格八方向线攻击，原 Crystal 客户端只有 Attack2 身体动作，没有为 CrystalWeaver 增加独立攻击投射物/命中特效。

## 第三批：红洞怪物

```text
@mob CyanoGhast 1 0
@mob MutatedManworm 1 0
@mob CrazyManworm 1 0
@mob DarkDevourer 1 0
@mob DreamDevourer 1 0
@clearmob
```

预期：MutatedManworm 使用两类近身攻击；“弱化传送”不是常规攻击特效，必须同时存在至少两个可攻击目标，当前目标以高伤害命中它，且视野内存在 `MinDC` 更低的目标，再通过 50% 随机判定后才会传送到弱目标身后。单人单目标测试不会触发。CrazyManworm 使用专用双攻击；CyanoGhast 使用 ToxicGhoul AI 和 Effect 1。

DarkDevourer 的远程命中特效应绑定在目标身上；当前 Vortice 与 Crystal 均使用 DarkDevourer 480 起始帧且未额外设置坐标偏移，画面覆盖人物头部属于素材自身范围。DreamDevourer 应同时显示怪物侧施法叠加和目标侧 264 起始帧命中特效；Vortice 的漏映射已补齐并部署，待实机复测。

## 第四批：Hell 系列

```text
@mob HellSlasher 1 0
@mob HellPirate 1 0
@mob HellCannibal 1 0
@mob HellBolt 1 0
@mob WitchDoctor 1 0
@clearmob
```

预期：Slasher 有普通/半月攻击，Pirate 有普通/全月攻击；HellBolt 和 WitchDoctor 应出现近远程或法术攻击，不再只有通用近战动作。

实机反馈已修复并部署：HellSlasher 方向叠加恢复每方向 4 帧和正确帧区间；HellPirate 恢复每方向 4 帧及正确起始帧；HellCannibal 补齐两段 Crystal 攻击效果，并为零 SC 增加仅限该怪物的 DC 持续时间回退。请重新测试这三只；HellBolt、WitchDoctor 尚待本批反馈。红毒状态仍遵守毒抗判定，成功后表现为目标染红及红色毒状态点。

HellSlasher 实机通过：确认 215.Lib 特效帧自带 Alpha 255 的暗红矩形底色；最终仅对该怪物 304–335 加色帧应用阈值 80 的暗底透明键控。用户确认矩形边界已完全消失且火焰表现正常。

## 第五批：Manectric / Ice Hell

```text
@mob ManectricClaw 1 0
@mob ManectricStaff 1 0
@mob ManectricBlest 1 0
@mob ManectricKing 1 0
@mob IcePilar 1 0
@clearmob
```

预期：Claw、Blest、King 使用专用类；Staff 使用近战/直线攻击；IcePilar 使用静态冰柱 AI，不应像普通怪物一样行走。测试前已修正 Blest 两套攻击特效的帧区间、起始帧和方向步长，以及 King 的 Attack2、远程、范围、死亡叠加错帧。实机反馈后又为 King 的零 MC 增加仅限专用 AI 的 DC 伤害回退；IcePilar 已在数据库与专用类双重禁止推动，受击概率反击和死亡范围爆炸继续保留。

实机结果：第五批通过。

## 第六批：死亡与冰雪区域

```text
@mob DeathCrawler 1 0
@mob BurningZombie 1 0
@mob DemonWolf 1 0
@mob WhiteMammoth 1 0
@mob DarkBeast 1 0
@mob LightBeast 1 0
@mob BloodBaboon 1 0
@mob HardenRhino 1 0
@mob FrozenKnight 1 0
@clearmob
```

重点观察：

- `DeathCrawler`：普通攻击应出现贴合方向的短攻击叠加；玩家持续攻击它时，约 1/3 概率触发朝当前方向播放的四帧毒息并尝试施加绿毒；死亡时先出现本体死亡效果，随后留下地面效果。实机反馈后已修复毒息误用死亡帧的问题。
- `BurningZombie`：近战、远程施法、目标命中和死亡均应有各自效果；远程攻击要同时观察怪物本体与玩家目标位置。
- `DemonWolf`：实机反馈确认数据库原先仍是 Effect 0，导致专用 AI 只发送一种攻击；现已改为 Effect 1。近身持续承受攻击时应能看到 Attack1 与 Attack2 两套动作/特效；它在非贴身位置还可使用直线攻击并移动到目标附近，Attack2 命中可附带流血。
- `WhiteMammoth`：本轮没有改动，重点回归移动、普通攻击与专用动作是否仍正常。
- `DarkBeast`、`LightBeast`：第二种攻击应一次完整播放对应方向效果，不应按帧跳到相邻方向素材。
- `BloodBaboon`：第二种攻击效果同样应稳定；命中后还可能造成流血状态。
- `HardenRhino`：本轮没有改动，重点回归行走、冲锋/快速移动和攻击动作。
- `FrozenKnight`：近战应有短方向效果；远程攻击应先在怪物侧施法，再在目标位置出现命中效果。

本批客户端已部署；如果某只怪长期不使用第二种或远程攻击，请先让它持续攻击一段时间再判断。

## 第七批：其他专用 AI

```text
@mob WingedOma 1 0
@mob StoningStatue 1 0
@mob FlyingStatue 1 0
@clearmob
```

预期：WingedOma 使用远程投射攻击；两种 Statue 使用各自专用 BOSS/飞行雕像行为。

## 第八批：Undead 标志（可选机制测试）

```text
@mob BoneSpearman22 1 0
@mob BoneArcher22 1 0
@clearmob
```

这两只的模型和 AI 未改，仅把 `Undead` 恢复为 true。请用只对亡灵有效或对亡灵有差异的技能验证。`BoneBlademan22` 同样已恢复 Undead，但它是 Image 0、AI 0 的未完成占位，不建议召唤。

## 本轮暂未修改

- FrozenZombie：存在专用类，但服务端工厂没有可创建它的 AI 编号，需要下一阶段补代码。
- FrozenDoor：Image 230 是静态占位，不等于尚未实现的正式 Image 964 门。
- IcePhantom：源码将 AI 178 标为 TODO，需要先单独核实蓝色爆炸和蛇生成逻辑。
- SandStorm：参考数据库明确从自然刷怪移除；当前保持禁用状态。
- Pig/Bull：不同参考项目对 AI 1/9 存在冲突，且没有自然刷怪，本轮不改。
