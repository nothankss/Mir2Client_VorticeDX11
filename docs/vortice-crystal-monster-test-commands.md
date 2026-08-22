# Vortice DX11 怪物逐项测试指令

> 生成依据：当前 runtime/Server/Server.MirDB。按“模型编号 + AI + Effect”去重，避免同模型同动作的重复记录。
> 每次只召唤 1 只，扩散范围为 0。清场：`@clearmob`。

## 2026-08-22 第一批反馈修复复测

```text
@mob FrozenDoor 1 0
@mob GreaterWeaver 1 0
@mob SandStorm 1 0
@mob EliteArcher 1 0
@mob BoneArcher 1 0
@mob HellFireHammer 1 0
@mob DarkSpirit 1 0
@mob BoulderSpirit 1 0
@clearmob
```

检查重点：前三种在移动、转向和攻击时不再闪烁/隐身；两种弓箭手发射的应为箭矢；`HellFireHammer` 应主动攻击；`DarkSpirit` 应持续显示并攻击；`BoulderSpirit` 接近目标后自爆消失属于原版设计。

共 309 条可召唤的独立外观/行为组合。优先检查前 13 条高风险映射。

## 第 1 批（1-25）

```text
@mob BoneFamiliar 1 0
@mob Shinsu 1 0
@mob Shinsu1 1 0
@mob HolyDeva 1 0
@mob Pig 1 0
@mob SpiderBarbarian 1 0
@mob FrozenDoor 1 0
@mob HornedCommander 1 0
@mob FrozenAxeman 1 0
@mob WarriorScroll 1 0
@mob TaoistScroll 1 0
@mob WizardScroll 1 0
@mob AssassinScroll 1 0
@mob BoneBlademan22 1 0
@mob Guard 1 0
@mob GameShop_Guard 1 0
@mob Clone 1 0
@mob AssassinClone 1 0
@mob Royal_Lieutenant 1 0
@mob Guard1 1 0
@mob Sentry 1 0
@mob Minion_Warrior 1 0
@mob Hen 1 0
@mob Deer 1 0
@mob Scarecrow 1 0
@clearmob
```

## 第 2 批（26-50）

```text
@mob HookingCat 1 0
@mob RakingCat 1 0
@mob Yob 1 0
@mob Oma 1 0
@mob CannibalPlant 1 0
@mob ForestYeti 1 0
@mob SpittingSpider 1 0
@mob ChestnutTree 1 0
@mob EbonyTree 1 0
@mob LargeMushroom 1 0
@mob CherryTree 1 0
@mob OmaFighter 1 0
@mob OmaWarrior 1 0
@mob CaveBat 1 0
@mob CaveMaggot 1 0
@mob Scorpion 1 0
@mob Skeleton 1 0
@mob BoneFighter 1 0
@mob AxeSkeleton 1 0
@mob BoneWarrior 1 0
@mob BoneElite 1 0
@mob Dung 1 0
@mob Dark 1 0
@mob WoomaSoldier 1 0
@mob WoomaFighter 1 0
@clearmob
```

## 第 3 批（51-75）

```text
@mob WoomaWarrior 1 0
@mob FlamingWooma 1 0
@mob WoomaGuardian 1 0
@mob WoomaTaurus 1 0
@mob WhimperingBee 1 0
@mob GiantWorm 1 0
@mob Centipede 1 0
@mob BlackMaggot 1 0
@mob Tongs 1 0
@mob EvilTongs 1 0
@mob EvilCentipede 1 0
@mob BugBat 1 0
@mob BugBatMaggot 1 0
@mob WedgeMoth 1 0
@mob RedBoar 1 0
@mob BlackBoar 1 0
@mob SnakeScorpion 1 0
@mob WhiteBoar 1 0
@mob EvilSnake 1 0
@mob BombSpider 1 0
@mob RootSpider 1 0
@mob SpiderBat 1 0
@mob VenomSpider 1 0
@mob GangSpider 1 0
@mob GreatSpider 1 0
@clearmob
```

## 第 4 批（76-100）

```text
@mob LureSpider 1 0
@mob BigApe 1 0
@mob EvilApe 1 0
@mob GreyEvilApe 1 0
@mob RedEvilApe 1 0
@mob EvilSpider 1 0
@mob CrystalSpider 1 0
@mob RedMoonEvil 1 0
@mob GiantRat 1 0
@mob EliteArcher 1 0
@mob EliteStatue 1 0
@mob EliteGuardian 1 0
@mob RedThunderZuma 1 0
@mob ZumaTaurus 1 0
@mob IncarnatedZT 1 0
@mob Zombie2 1 0
@mob CursedZombie 1 0
@mob Zombie3 1 0
@mob HungryZombie 1 0
@mob Zombie4 1 0
@mob Zombie5 1 0
@mob Zombie1 1 0
@mob Ghoul 1 0
@mob KingScorpion 1 0
@mob EvilHog 1 0
@clearmob
```

## 第 5 批（101-125）

```text
@mob DarkDevil 1 0
@mob SpiderFrog 1 0
@mob HoroBlaster 1 0
@mob BlueHoroBlaster 1 0
@mob KekTal 1 0
@mob VioletKekTal 1 0
@mob Khazard 1 0
@mob RoninGhoul 1 0
@mob ToxicGhoul 1 0
@mob BoneCaptain 1 0
@mob BoneSpearman 1 0
@mob BoneBlademan 1 0
@mob BoneArcher 1 0
@mob BoneLord 1 0
@mob Minotaur 1 0
@mob IceMinotaur 1 0
@mob ElectricMinotaur 1 0
@mob WindMinotaur 1 0
@mob FireMinotaur 1 0
@mob RightGuard 1 0
@mob LeftGuard 1 0
@mob MinotaurKing 1 0
@mob FrostTiger 1 0
@mob Sheep 1 0
@mob Wolf 1 0
@clearmob
```

## 第 6 批（126-150）

```text
@mob ShellNipper 1 0
@mob Keratoid 1 0
@mob GiantKeratoid 1 0
@mob SkyStinger 1 0
@mob SandWorm 1 0
@mob VisceralWorm 1 0
@mob RedSnake 1 0
@mob TigerSnake 1 0
@mob Yimoogi 1 0
@mob WhiteSerpent 1 0
@mob BlueViper 1 0
@mob YellowViper 1 0
@mob AxeOma 1 0
@mob SwordOma 1 0
@mob CrossbowOma 1 0
@mob ArcherGuard1 1 0
@mob WingedOma 1 0
@mob FlailOma 1 0
@mob OmaGuard 1 0
@mob Guard2 1 0
@mob TrainingMob 1 0
@mob YinDevilNode 1 0
@mob YangDevilNode 1 0
@mob OmaKingSpirit 1 0
@mob OmaKing 1 0
@clearmob
```

## 第 7 批（151-175）

```text
@mob BlackFoxMan 1 0
@mob RedFoxMan 1 0
@mob WhiteFoxMan 1 0
@mob TrapRock 1 0
@mob GuardianRock 1 0
@mob ElectricElement 1 0
@mob CloudElement 1 0
@mob GreatFoxSpirit 1 0
@mob HedgeKekTal 1 0
@mob BigHedgeKekTal 1 0
@mob RedFrogSpider 1 0
@mob BrownFrogSpider 1 0
@mob ArcherGuard 1 0
@mob Trainer 1 0
@mob Bull 1 0
@mob Football 1 0
@mob GhastlyLeecher 1 0
@mob CyanoGhast 1 0
@mob MutatedManworm 1 0
@mob CrazyManworm 1 0
@mob DarkDevourer 1 0
@mob PoisonHugger 1 0
@mob Hugger 1 0
@mob MutatedHugger 1 0
@mob DreamDevourer 1 0
@clearmob
```

## 第 8 批（176-200）

```text
@mob TreasureBox 1 0
@mob RedTurtle 1 0
@mob GreenTurtle 1 0
@mob BlueTurtle 1 0
@mob TowerTurtle 1 0
@mob BoneWhoo 1 0
@mob StoningStatue 1 0
@mob FlyingStatue 1 0
@mob ValeBat 1 0
@mob Weaver 1 0
@mob VenomWeaver 1 0
@mob CrackingWeaver 1 0
@mob ArmingWeaver 1 0
@mob CrystalWeaver 1 0
@mob Frozen_ZumaStatue 1 0
@mob Frozen_ZumaGuardian 1 0
@mob Frozen_RedZuma 1 0
@mob GreaterWeaver 1 0
@mob SpiderWarrior 1 0
@mob HellSlasher 1 0
@mob HellPirate 1 0
@mob HellCannibal 1 0
@mob HellKeeper 1 0
@mob HellBolt 1 0
@mob WitchDoctor 1 0
@clearmob
```

## 第 9 批（201-225）

```text
@mob ManectricHammer 1 0
@mob ManectricClub 1 0
@mob ManectricClaw 1 0
@mob Chieftain_Priest 1 0
@mob ManectricStaff 1 0
@mob Chieftain_Rouge 1 0
@mob Demon1 1 0
@mob PKSpirit 1 0
@mob Demon2 1 0
@mob ManectricBlest 1 0
@mob ManectricKing 1 0
@mob Master_DragonYang 1 0
@mob IcePilar 1 0
@mob ManectricSlave 1 0
@mob HellFireHammer 1 0
@mob HellFireBomber 1 0
@mob HellFireStoner 1 0
@mob HellFireKing 1 0
@mob HellFireSpear 1 0
@mob HellFireMage 1 0
@mob HellFireScythe 1 0
@mob HellFireAssassin 1 0
@mob HellFireQueen 1 0
@mob HellKnight1 1 0
@mob HellKnight2 1 0
@clearmob
```

## 第 10 批（226-250）

```text
@mob HellKnight3 1 0
@mob HellKnight4 1 0
@mob YamaPrince 1 0
@mob DeathCrawler 1 0
@mob BurningZombie 1 0
@mob MubZombie 1 0
@mob MudZombie 1 0
@mob FrozenZombie 1 0
@mob UndeadWolf 1 0
@mob DemonWolf 1 0
@mob WhiteMammoth 1 0
@mob DarkBeast 1 0
@mob LightBeast 1 0
@mob BloodBaboon 1 0
@mob HardenRhino 1 0
@mob AncBringer 1 0
@mob FightingCat 1 0
@mob FireCat 1 0
@mob CatWidow 1 0
@mob StainHammerCat 1 0
@mob BlackHammerCat 1 0
@mob StrayCat 1 0
@mob CatShaman 1 0
@mob Jar1 1 0
@mob Jar2 1 0
@clearmob
```

## 第 11 批（251-275）

```text
@mob SeedingsGeneral 1 0
@mob RestlessJar 1 0
@mob GeneralMeowMeow 1 0
@mob Tucson 1 0
@mob TucsonFighter 1 0
@mob TucsonMage 1 0
@mob TucsonWarrior 1 0
@mob Armadillo 1 0
@mob ArmadilloElder 1 0
@mob TucsonEgg 1 0
@mob YoungTucson 1 0
@mob SandSnail 1 0
@mob CannibalTentacles 1 0
@mob TucsonGeneral 1 0
@mob TreeQueen 1 0
@mob Hydrax 1 0
@mob HornedMage 1 0
@mob HornedArcher 1 0
@mob HornedWarrior 1 0
@mob HornedSorceror 1 0
@mob BoulderSpirit 1 0
@mob TurtleGrass 1 0
@mob FineSoul 1 0
@mob Bear 1 0
@mob Leopard 1 0
@clearmob
```

## 第 12 批（276-300）

```text
@mob StoneTrap 1 0
@mob VampireSpider 1 0
@mob SpittingToad 1 0
@mob SnakeTotem 1 0
@mob FrozenSolider 1 0
@mob FrozenFighter 1 0
@mob FrozenArcher 1 0
@mob FrozenKnight 1 0
@mob FrozenGolem 1 0
@mob IcePhantom 1 0
@mob CharmedSnake 1 0
@mob SnowWolf 1 0
@mob FrozenWarewolf 1 0
@mob Hydra 1 0
@mob SmallDrake 1 0
@mob Manticore 1 0
@mob KeelWarrior 1 0
@mob KeelArcher 1 0
@mob Lamia 1 0
@mob Guard3 1 0
@mob SandStorm 1 0
@mob FrozenMiner 1 0
@mob FrozenMagician 1 0
@mob SnowYeti 1 0
@mob IceCrystalSolider 1 0
@clearmob
```

## 第 13 批（301-309）

```text
@mob DarkWraith 1 0
@mob DarkSpirit 1 0
@mob SinseokMiner 1 0
@mob EvilMir 1 0
@mob 00 1 0
@mob MirStatue 1 0
@mob HellBomb1 1 0
@mob HellBomb2 1 0
@mob HellBomb3 1 0
@clearmob
```
