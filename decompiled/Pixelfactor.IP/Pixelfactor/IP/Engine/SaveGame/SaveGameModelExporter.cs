// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1705
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public class SaveGameModelExporter : ISaveGameExporter
    {
        // ---- Fields ----
        private SavedGame savedGame; // 0x10
        private EngineASX engine; // 0x18
        private List<FleetOrder> fleetOrderCache; // 0x20
        private Dictionary<int, ModelFleet> fleetsById; // 0x28
        private Dictionary<int, ModelUnit> unitsById; // 0x30
        private Dictionary<int, ModelSector> sectorsById; // 0x38
        private Dictionary<int, ModelFaction> factionsById; // 0x40
        private Dictionary<int, ModelPerson> peopleById; // 0x48
        private Dictionary<int, ModelPassengerGroup> passengerGroupsById; // 0x50
        private Dictionary<int, ModelTriggerGroup> triggerGroupsById; // 0x58
        private Dictionary<int, ModelMissionObjective> missionObjectivesById; // 0x60
        private Dictionary<int, ModelDialog> dialogById; // 0x68
        private Dictionary<int, ModelDialogStage> dialogStagesById; // 0x70
        private Dictionary<int, ModelDialogOption> dialogOptionsById; // 0x78

        // ---- Methods ----

        // RVA: 0x202B138 Offset: 0x202B138
        public ModelHeader ExportHeader(EngineASX engine, Version saveVersion, bool isAutosave)
        {
            if ((*(0x3B0B555) & 1) != 0) {
                x1 = engine;
                x19 = engine;
                x2 = saveVersion;
                x21 = isAutosave;
                x22 = saveVersion;
                x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
                x3 = isAutosave;
                goto L_202B19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Versioning));
            *(0x3B0B555) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelHeader));
            L_202B19C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_202B45C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelHeader.ctor(x0);
            MEM64(x0 + 0x10) = saveVersion;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), saveVersion);
            if (MEM32(typeof(Pixelfactor.IP.Versioning) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Versioning);
                x20 = x0;
                goto L_202B1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Versioning));
            x0 = typeof(Pixelfactor.IP.Versioning);
            x20 = x0;
            L_202B1E0:
            MEM64(x20 + 0x18) = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((x20 + 0x18), MEM64(MEM64(x0 + 0xB8)));
            if (engine == 0) goto L_202B45C;
            if (MEM64(engine + 0x678) == 0) goto L_202B45C;
            MEM64(x20 + 0x20) = MEM64(MEM64(engine + 0x678) + 0x60);
            IL2CPP_WRITE_BARRIER((x20 + 0x20), MEM64(MEM64(engine + 0x678) + 0x60));
            MEM8((x20 + 0x20) + 0x8) = (isAutosave & 1);
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) goto L_202B234;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            L_202B234:
            t1 = System.DateTime.get_Now();
            MEM64(x20 + 0x30) = t1;
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                goto L_202B45C;
            }
            if (MEM64(MEM64(engine + 0x678) + 0x130) == 0) {
                x0 = MEM64(engine + 0x678);
                goto L_202B45C;
            }
            MEM32(x20 + 0x38) = MEM32(MEM64(MEM64(engine + 0x678) + 0x130) + 0x90);
            t2 = Pixelfactor.IP.Engine.WorldBase.GetScenarioStartDateTime(MEM64(engine + 0x678));
            MEM64(x20 + 0x78) = t2;
            MEM32(x20 + 0x3C) = -1;
            if (MEM64(engine + 0x678) == 0) {
                x0 = MEM64(engine + 0x678);
                goto L_202B45C;
            }
            MEM32(x20 + 0x40) = MEM32(MEM64(engine + 0x678) + 0x12C);
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(engine + 0x678));
            if (t3 == 0) {
                x0 = t3;
                goto L_202B45C;
            }
            MEM8(x20 + 0x70) = MEM8(t3 + 0x24);
            MEM64(x20 + 0x80) = MEM64(engine + 0x600);
            if (MEM64(engine + 0x678) == 0) {
                x0 = t3;
                goto L_202B45C;
            }
            MEM64(x20 + 0x88) = MEM64(MEM64(engine + 0x678) + 0x20);
            IL2CPP_WRITE_BARRIER((x20 + 0x88), MEM64(MEM64(engine + 0x678) + 0x20));
            if (MEM64(engine + 0x678) == 0) goto L_202B45C;
            MEM64(x20 + 0x90) = MEM64(MEM64(engine + 0x678) + 0x28);
            IL2CPP_WRITE_BARRIER((x20 + 0x90), MEM64(MEM64(engine + 0x678) + 0x28));
            if (MEM64(engine + 0x678) == 0) goto L_202B45C;
            MEM64(x20 + 0x98) = MEM64(MEM64(engine + 0x678) + 0x30);
            IL2CPP_WRITE_BARRIER((x20 + 0x98), MEM64(MEM64(engine + 0x678) + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_202B2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(engine + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_202B2FC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            MEM8(x20 + 0x44) = (t4 & 1);
            t5 = UnityEngine.Object.op_Inequality(MEM64(engine + 0x4B0), 0);
            if ((t5 & 1) == 0) goto L_202B448;
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(engine);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t6;
                goto L_202B34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t6;
            L_202B34C:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x1 = 0;
                goto L_202B378;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(engine);
            if (t8 == 0) {
                x0 = t8;
                goto L_202B45C;
            }
            x1 = MEM64(t8 + 0xB0);
            L_202B378:
            MEM64(x20 + 0x48) = x1;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), x1);
            if (MEM64(engine + 0x4B0) == 0) goto L_202B45C;
            if (MEM64(MEM64(engine + 0x4B0) + 0x48) == 0) goto L_202B45C;
            MEM64(x20 + 0x50) = MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0xA0);
            IL2CPP_WRITE_BARRIER((x20 + 0x50), MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0xA0));
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_202B45C;
            }
            t9 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(engine + 0x4B0));
            MEM64(x20 + 0x58) = (int)(t9);
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_202B45C;
            }
            t10 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t10;
                goto L_202B3E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t10;
            L_202B3E4:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_202B448;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_202B45C;
            }
            t12 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (t12 == 0) {
                x0 = t12;
                goto L_202B45C;
            }
            t13 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(t12);
            MEM64(x20 + 0x60) = t13;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_202B45C;
            }
            t14 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (t14 == 0) {
                x0 = t14;
                goto L_202B45C;
            }
            t15 = Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(t14, 0);
            MEM64(x20 + 0x68) = t15;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), t15);
            L_202B448:
            return x20;
            L_202B45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202A6E0 Offset: 0x202A6E0
        public ISavedGame Export(EngineASX engine)
        {
            if ((*(0x3B0B556) & 1) != 0) {
                x1 = engine;
                x20 = engine;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0));
                goto L_202A8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__10()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__11()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__12()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__13()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__14()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__15()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__16()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__17()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__18()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__19()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__20()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__21()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__22()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__23()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__24()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__25()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__26()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__27()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__28()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__29()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__30()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__31()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__32()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__6()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__7()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__8()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__9()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0));
            *(0x3B0B556) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0));
            L_202A8E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_202B134;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = engine;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), engine);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.SavedGame));
            if (x0 == 0) goto L_202B134;
            Pixelfactor.IP.SavedGames.V2.Model.SavedGame.ctor(x0);
            this.savedGame = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            this.engine = MEM64((x0 + 0x18));
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64((x0 + 0x18)));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = (this + 0x10);
                x22 = (x0 + 0x18);
                x23 = MEM64((this + 0x10));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202A97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = (this + 0x10);
            x22 = (x0 + 0x18);
            x23 = MEM64((this + 0x10));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202A97C:
            if (*(0x3B067FB) != 0) goto L_202A99C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202A99C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_202A9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_202A9B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202B134;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202B134;
            if (x23 == 0) goto L_202B134;
            MEM64(x23 + 0x18) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x40);
            IL2CPP_WRITE_BARRIER((x23 + 0x18), MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x40));
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__0()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x1);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__1()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x65);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__2()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0xc9);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__3()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x12d);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__4()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x191);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__5()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x1f5);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__6()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x259);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__7()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x2bd);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__8()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x321);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__9()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x385);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__10()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x3e9);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__11()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x44d);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__12()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x4b1);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__13()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x515);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__14()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x547);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__15()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x579);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__16()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x5dd);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__17()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x641);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__18()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x6a5);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__19()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x709);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__20()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x76d);
            il2cpp_helper_0xB0EBB0(typeof(System.Action));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__21()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, 0x7d1);
            if (MEM64(x19 + 0x18) == 0) goto L_202B134;
            if (MEM64(MEM64(x19 + 0x18) + 0x480) == 0) goto L_202B134;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(x20);
                x24 = MEM64(MEM64(MEM64(x19 + 0x18) + 0x480) + 0x178);
                x25 = 0x1;
                x26 = &slot(typeof(System.Action));
                goto L_202AE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(x20);
            x24 = MEM64(MEM64(MEM64(x19 + 0x18) + 0x480) + 0x178);
            x25 = 0x1;
            x26 = &slot(typeof(System.Action));
            L_202AE94:
            t1 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t1 & 1) == 0) {
                x1 = 0;
                goto L_202AEC0;
            }
            if (MEM64(x22) == 0) {
                x0 = t1;
                x1 = 0;
                goto L_202B134;
            }
            if (MEM64(MEM64(x22) + 0x480) == 0) {
                x0 = t1;
                x1 = 0;
                goto L_202B134;
            }
            x1 = MEM64(MEM64(MEM64(x22) + 0x480) + 0x178);
            L_202AEC0:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x1);
            if (x23 == 0) {
                x0 = t2;
                goto L_202B134;
            }
            MEM64(x23 + 0x68) = t2;
            IL2CPP_WRITE_BARRIER((x23 + 0x68), t2);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__22()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0x834));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__23()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0x898));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__24()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0x8fc));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__25()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0x960));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__26()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0x9c4));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__27()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xa28));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__28()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xa8c));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__29()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xaf0));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__30()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xb54));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__31()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xbb8));
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_202B134;
            System.Action.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass15_0.<Export>b__32()));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow(x0, x0, (x25 + 0xc1c));
            return MEM64(x20);
            L_202B134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202CFDC Offset: 0x202CFDC
        private void TryExportWithRethrow(Action action, SaveGameErrorCode errorCode)
        {
            if (action == 0) {
                x0 = this;
                x1 = action;
                x19 = errorCode;
                x2 = errorCode;
                goto L_202D008;
            }
            t1 = INDIRECT_CALL(MEM64(action + 0x18))(MEM64(action + 0x40), MEM64(action + 0x28), errorCode, x3, x4, x5, x6, x7);
            return;
            L_202D008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            if (x1 != 1) {
                x20 = x0;
                goto L_202D0C0;
            }
            t2 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t2;
                goto L_202D098;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameExportException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("An error occured while exporting the game" /* string literal */);
            Pixelfactor.IP.Engine.SaveGame.SaveGameExportException.ctor(x0, x0, errorCode, MEM64(t2));
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.TryExportWithRethrow()));
            il2cpp_helper_0xB0EA70(x0);
            x20 = MEM64(t2);
            L_202D098:
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x20);
            t4 = __cxa_throw(t3);
            __cxa_end_catch(t4);
            x20 = t4;
            L_202D0C0:
            t5 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x202D180 Offset: 0x202D180
        private void ExportClaims()
        {
            if ((*(0x3B0B557) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_202D254;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ClaimingFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Claim>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Claim>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaim>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B557) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202D254:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_202D264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_202D264:
            if (*(0x3B067FB) != 0) goto L_202D284;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202D284:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_202D298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_202D298:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202D8F4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_202D8F4;
            }
            t1 = Pixelfactor.IP.Engine.Claiming.ClaimController.get_Claims(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28));
            if (t1 == 0) {
                x0 = t1;
                goto L_202D8F4;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Claim>);
                x19 = t1;
                goto L_202D2F4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Claim>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_202D2DC:
            if (MEM64(x10 - 0x8) == x1) goto L_202D304;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D2DC;
            }
            L_202D2F4:
            il2cpp_helper_0xB00148(x19);
            goto L_202D310;
            L_202D304:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D310:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_202D8F8;
            }
            x0 = t2;
            x19 = t2;
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelClaimFaction>.Add()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_202D34C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_202D37C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202D364:
            if (MEM64(x10 - 0x8) == x1) goto L_202D38C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D364;
            }
            L_202D37C:
            il2cpp_helper_0xB00148(x19);
            goto L_202D398;
            L_202D38C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D398:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_202D7D0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Claim>);
                goto L_202D3E0;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerator<Claim>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202D3C8:
            if (MEM64(x10 - 0x8) == x1) goto L_202D3F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D3C8;
            }
            L_202D3E0:
            il2cpp_helper_0xB00148(x19);
            goto L_202D3FC;
            L_202D3F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D3FC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_202D8D4;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(t4 + 0x20);
                x22 = t4;
                goto L_202D424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(t4 + 0x20);
            x22 = t4;
            L_202D424:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_202D34C;
            }
            t6 = System.Linq.Enumerable.Any<object>(MEM64(x22 + 0x18));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_202D34C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelClaim));
            if (x0 == 0) goto L_202D8D8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaim.ctor(x0);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x22 + 0x20));
            MEM64(x0 + 0x18) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t7);
            if (MEM64(x22 + 0x18) == 0) goto L_202D8DC;
            if (MEM16(MEM64(MEM64(x22 + 0x18)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
                x21 = x0;
                x22 = MEM64(x22 + 0x18);
                goto L_202D4D0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
            x10 = (MEM64(MEM64(MEM64(x22 + 0x18)) + 0xB0) + 8);
            x21 = x0;
            x22 = MEM64(x22 + 0x18);
            x8 = MEM64(MEM64(x22 + 0x18));
            x9 = MEM16(MEM64(MEM64(x22 + 0x18)) + 0x12A);
            L_202D4B8:
            if (MEM64(x10 - 0x8) == x1) goto L_202D4E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D4B8;
            }
            L_202D4D0:
            il2cpp_helper_0xB00148(x22);
            goto L_202D4EC;
            L_202D4E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D4EC:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_202D780;
            }
            x0 = t8;
            x22 = t8;
            L_202D500:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_202D530;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_202D518:
            if (MEM64(x10 - 0x8) == x1) goto L_202D540;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D518;
            }
            L_202D530:
            il2cpp_helper_0xB00148(x22);
            goto L_202D54C;
            L_202D540:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D54C:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_202D66C;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_202D58C;
            }
            x0 = t9;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_202D574:
            if (MEM64(x10 - 0x8) == x1) goto L_202D59C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D574;
            }
            L_202D58C:
            il2cpp_helper_0xB00148(x22);
            goto L_202D5A8;
            L_202D59C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D5A8:
            t10 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) {
                x24 = t10;
                goto L_202D760;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelClaimFaction.ctor(x0);
            if (t10 == 0) {
                x24 = t10;
                goto L_202D768;
            }
            MEM32(x0 + 0x14) = MEM32(t10 + 0x20);
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(t10 + 0x18));
            MEM64(x0 + 0x18) = t11;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t11);
            MEM32(x0 + 0x10) = MEM32(t10 + 0x10);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x24 = t10;
                goto L_202D770;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                x24 = t10;
                goto L_202D778;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x23 = x0;
                x9 = MEM64(x27);
                goto L_202D654;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), x0);
            goto L_202D500;
            L_202D654:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            goto L_202D500;
            L_202D66C:
            if (x22 == 0) {
                x23 = 6;
                x24 = 0;
                goto L_202D6D8;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x23 = 6;
                x24 = 0;
                goto L_202D6B0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x23 = 6;
            x24 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_202D698:
            if (MEM64(x10 - 0x8) == x1) goto L_202D6C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D698;
            }
            L_202D6B0:
            il2cpp_helper_0xB00148(x22);
            goto L_202D6CC;
            L_202D6C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D6CC:
            t12 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t12;
            L_202D6D8:
            if (x24 != 0) goto L_202D8EC;
            if (x23 == 6) goto L_202D6E8;
            if (x23 != 0) goto L_202D7D0;
            L_202D6E8:
            if (this.savedGame == 0) goto L_202D8E0;
            if (MEM64(this.savedGame + 0xB8) == 0) {
                x0 = MEM64(this.savedGame + 0xB8);
                goto L_202D8E4;
            }
            MEM32(MEM64(this.savedGame + 0xB8) + 0x1C) = (MEM32(MEM64(this.savedGame + 0xB8) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0xB8) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0xB8);
                goto L_202D8E8;
            }
            if (MEM64(MEM64(this.savedGame + 0xB8) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0xB8) + 0x10) + 0x18)) {
                x0 = MEM64(this.savedGame + 0xB8);
                x9 = methodof(System.Collections.Generic.List<ModelClaim>.Add());
                goto L_202D748;
            }
            MEM32(MEM64(this.savedGame + 0xB8) + 0x18) = (MEM64(MEM64(this.savedGame + 0xB8) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0xB8) + 0x10) + MEM64(MEM64(this.savedGame + 0xB8) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0xB8) + 0x10) + MEM64(MEM64(this.savedGame + 0xB8) + 0x18)) + 0x20), x21);
            goto L_202D34C;
            L_202D748:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_202D34C;
            L_202D760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202D8D4;
            L_202D768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202D8D4;
            L_202D770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202D8D4;
            L_202D778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202D8D4;
            L_202D780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202D8EC;
            L_202D7D0:
            x20 = 0;
            L_202D7D4:
            if (x19 == 0) goto L_202D838;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_202D810;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202D7F8:
            if (MEM64(x10 - 0x8) == x1) goto L_202D820;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D7F8;
            }
            L_202D810:
            il2cpp_helper_0xB00148(x19);
            goto L_202D82C;
            L_202D820:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D82C:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_202D838:
            if (x20 != 0) goto L_202D8FC;
            return;
            L_202D8D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8EC:
            il2cpp_helper_0xAF5570(x24);
            L_202D8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202D8FC:
            il2cpp_helper_0xAF5570(x20);
            goto L_202D954;
            L_202D954:
            if (x1 != 1) {
                x23 = x0;
                goto L_202D974;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            x0 = t15;
            x20 = MEM64(t14);
            goto L_202D7D4;
            L_202D974:
            if (x19 == 0) {
                x20 = 0;
                goto L_202D9DC;
            }
            x20 = 0;
            L_202D97C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_202D9B4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202D99C:
            if (MEM64(x10 - 0x8) == x1) goto L_202D9C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202D99C;
            }
            L_202D9B4:
            il2cpp_helper_0xB00148(x19);
            goto L_202D9D0;
            L_202D9C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202D9D0:
            t16 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_202D9DC:
            if (x20 != 0) goto L_202D9E8;
            _Unwind_Resume(x23);
            L_202D9E8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_202D97C;
            }
            x23 = x0;
            goto L_202D9DC;
        }

        // RVA: 0x202DAB4 Offset: 0x202DAB4
        private void ExportTractoringUnits()
        {
            if ((*(0x3B0B558) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202DB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B558) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202DB80:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_202DBA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_202DBA0:
            if (*(0x3B067FB) != 0) goto L_202DBC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202DBC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202DBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202DBD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202DEB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_202DEB8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List<ModelTractorerDataItem>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(typeof(UnityEngine.Object));
            L_202DC44:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_202DE4C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_202DEAC;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_202DC44;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_202DC88:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_202DDB0;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_202DDC8;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x20 = MEM64(x22 + 0xD0);
                goto L_202DCB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x20 = MEM64(x22 + 0xD0);
            L_202DCB4:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_202DC88;
            }
            if (MEM64(x22 + 0xD0) == 0) {
                x0 = MEM64(x22 + 0xD0);
                goto L_202DDD0;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(MEM64(x22 + 0xD0));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_202DC88;
            }
            if (this.savedGame == 0) {
                x0 = t7;
                goto L_202DDD8;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) {
                x20 = MEM64(this.savedGame + 0xB0);
                goto L_202DDE0;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelTractorerDataItem.ctor(x0);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x22);
            MEM64(x0 + 0x10) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            if (MEM64(x22 + 0xD0) == 0) {
                x0 = MEM64(x22 + 0xD0);
                x20 = MEM64(this.savedGame + 0xB0);
                goto L_202DDE8;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(x22 + 0xD0));
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, t9);
            MEM64(x0 + 0x18) = t10;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t10);
            if (MEM64(this.savedGame + 0xB0) == 0) {
                x20 = MEM64(this.savedGame + 0xB0);
                goto L_202DDF0;
            }
            MEM32(MEM64(this.savedGame + 0xB0) + 0x1C) = (MEM32(MEM64(this.savedGame + 0xB0) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0xB0) + 0x10) == 0) {
                x20 = MEM64(this.savedGame + 0xB0);
                goto L_202DDF8;
            }
            if (MEM64(MEM64(this.savedGame + 0xB0) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0xB0) + 0x10) + 0x18)) {
                x20 = MEM64(this.savedGame + 0xB0);
                x21 = x0;
                x9 = MEM64(x23);
                goto L_202DD94;
            }
            MEM32(MEM64(this.savedGame + 0xB0) + 0x18) = (MEM64(MEM64(this.savedGame + 0xB0) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0xB0) + 0x10) + MEM64(MEM64(this.savedGame + 0xB0) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0xB0) + 0x10) + MEM64(MEM64(this.savedGame + 0xB0) + 0x18)) + 0x20), x0);
            x20 = MEM64(this.savedGame + 0xB0);
            goto L_202DC88;
            L_202DD94:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_202DC88;
            L_202DDB0:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_202DC44;
            }
            x20 = 0;
            goto L_202DEB0;
            L_202DDC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DDF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEAC;
            L_202DE4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_202DE60:
            return;
            L_202DEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202DEB0:
            il2cpp_helper_0xAF5570(x20);
            L_202DEB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202DEDC;
            L_202DEDC:
            if (x1 != 1) goto L_202DF10;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_202DE60;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_202DF10:
            x19 = 0;
            x20 = x0;
            goto L_202DF20;
            L_202DF20:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_202DF40;
            _Unwind_Resume(x20);
            L_202DF40:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x202DF4C Offset: 0x202DF4C
        private void ExportPlayerDefaultFleetSettings()
        {
            if ((*(0x3B0B559) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202DF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            *(0x3B0B559) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202DF90:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_202DFA0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_202DFA0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_202DFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_202DFC0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_202DFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_202DFD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_202E15C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_202E16C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.savedGame;
                x21 = x0;
                goto L_202E024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.savedGame;
            x21 = x0;
            L_202E024:
            if (MEM8(x23 + 0x7FB) != 0) goto L_202E040;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_202E040:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_202E054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_202E054:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_202E16C;
            MEM64(x21 + 0x18) = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) + 0x10);
            IL2CPP_WRITE_BARRIER((x21 + 0x18), MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) goto L_202E09C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_202E09C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_202E0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_202E0B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_202E16C;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSectorTarget(this, MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) + 0x18));
            MEM64(x21 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t1);
            if (MEM8(x23 + 0x7FB) != 0) goto L_202E104;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_202E104:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_202E118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_202E118:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_202E16C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) == 0) goto L_202E16C;
            MEM32(x21 + 0x20) = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x18) + 0x20);
            if (x20 == 0) goto L_202E16C;
            MEM64(x20 + 0xA8) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), x21); // tail call
            return;
            L_202E15C:
            return;
            L_202E16C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202E24C Offset: 0x202E24C
        private void ExportPlayerUnitFleetSettings()
        {
            if ((*(0x3B0B55A) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202E308;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<KeyValuePair<int, CachedFleetSettingsItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<KeyValuePair<int, CachedFleetSettingsItem>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, CachedFleetSettingsItem>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, CachedFleetSettingsItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B55A) = 1;
            x19 = 0x3b0b000;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202E308:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202E318;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202E318:
            if (*(0x3B067FB) != 0) {
                x27 = 0x3b06000;
                goto L_202E338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x27 = 0x3b06000;
            L_202E338:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202E34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202E34C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202E724;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) == 0) goto L_202E724;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10) == 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10);
                goto L_202E724;
            }
            if (MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<int, CachedFleetSettingsItem>>);
                x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10);
                goto L_202E3A0;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<KeyValuePair<int, CachedFleetSettingsItem>>);
            x10 = (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10)) + 0xB0) + 8);
            x19 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10);
            x8 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10));
            x9 = MEM16(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x50) + 0x10)) + 0x12A);
            L_202E388:
            if (MEM64(x10 - 0x8) == x1) goto L_202E3B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202E388;
            }
            L_202E3A0:
            il2cpp_helper_0xB00148(x19);
            goto L_202E3BC;
            L_202E3B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202E3BC:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_202E728;
            }
            x0 = t1;
            x19 = t1;
            x26 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_202E3E8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_202E418;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202E400:
            if (MEM64(x10 - 0x8) == x1) goto L_202E428;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202E400;
            }
            L_202E418:
            il2cpp_helper_0xB00148(x19);
            goto L_202E434;
            L_202E428:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202E434:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_202E670;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_202E474;
            }
            x0 = t2;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202E45C:
            if (MEM64(x10 - 0x8) == x1) goto L_202E484;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202E45C;
            }
            L_202E474:
            il2cpp_helper_0xB00148(x19);
            goto L_202E490;
            L_202E484:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202E490:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = x1;
                x23 = t3;
                goto L_202E4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = x1;
            x23 = t3;
            L_202E4B4:
            if (MEM8(x27 + 0x7FB) != 0) goto L_202E4CC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x27 + 0x7FB) = 1;
            L_202E4CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202E4E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202E4E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_202E6F8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x23);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t4;
                goto L_202E50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t4;
            L_202E50C:
            t5 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_202E3E8;
            }
            if (x24 == 0) {
                x0 = t5;
                goto L_202E6FC;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x24);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_202E3E8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings));
            if (x0 == 0) goto L_202E700;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerUnitFleetSettings.ctor(x0);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x24);
            MEM64(x0 + 0x10) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined));
            if (x0 == 0) goto L_202E704;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettingsCombined.ctor(x0);
            MEM64(x0 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x0);
            if (x22 == 0) goto L_202E708;
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = MEM64((x0 + 0x18));
                goto L_202E70C;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x18) = MEM64(x22 + 0x10);
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x18), MEM64(x22 + 0x10));
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSectorTarget(this, MEM64(x22 + 0x18));
            if (MEM64((x0 + 0x18)) == 0) {
                x0 = t8;
                x1 = t8;
                goto L_202E710;
            }
            MEM64(MEM64((x0 + 0x18)) + 0x10) = t8;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x18)) + 0x10), t8);
            if (MEM64((x0 + 0x18)) == 0) goto L_202E714;
            MEM32(MEM64((x0 + 0x18)) + 0x20) = MEM32(x22 + 0x20);
            if (this.savedGame == 0) goto L_202E718;
            if (MEM64(this.savedGame + 0xA0) == 0) {
                x0 = MEM64(this.savedGame + 0xA0);
                goto L_202E71C;
            }
            MEM32(MEM64(this.savedGame + 0xA0) + 0x1C) = (MEM32(MEM64(this.savedGame + 0xA0) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0xA0) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0xA0);
                goto L_202E720;
            }
            if (MEM64(MEM64(this.savedGame + 0xA0) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0xA0) + 0x10) + 0x18)) {
                x0 = MEM64(this.savedGame + 0xA0);
                x23 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelPlayerUnitFleetSettings>.Add());
                goto L_202E658;
            }
            MEM32(MEM64(this.savedGame + 0xA0) + 0x18) = (MEM64(MEM64(this.savedGame + 0xA0) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0xA0) + 0x10) + MEM64(MEM64(this.savedGame + 0xA0) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0xA0) + 0x10) + MEM64(MEM64(this.savedGame + 0xA0) + 0x18)) + 0x20), x0);
            goto L_202E3E8;
            L_202E658:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            goto L_202E3E8;
            L_202E670:
            x21 = 0;
            L_202E674:
            if (x19 == 0) goto L_202E6D8;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_202E6B0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202E698:
            if (MEM64(x10 - 0x8) == x1) goto L_202E6C0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202E698;
            }
            L_202E6B0:
            il2cpp_helper_0xB00148(x19);
            goto L_202E6CC;
            L_202E6C0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202E6CC:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_202E6D8:
            if (x21 != 0) goto L_202E72C;
            return;
            L_202E6F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E6FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E70C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E720:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202E72C:
            il2cpp_helper_0xAF5570(x21);
            goto L_202E794;
            L_202E794:
            if (x1 != 1) {
                x20 = x0;
                goto L_202E7B4;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_202E674;
            L_202E7B4:
            if (x19 == 0) {
                x21 = 0;
                goto L_202E81C;
            }
            x21 = 0;
            L_202E7BC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_202E7F4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_202E7DC:
            if (MEM64(x10 - 0x8) == x1) goto L_202E804;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202E7DC;
            }
            L_202E7F4:
            il2cpp_helper_0xB00148(x19);
            goto L_202E810;
            L_202E804:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202E810:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_202E81C:
            if (x21 != 0) goto L_202E828;
            _Unwind_Resume(x20);
            L_202E828:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_202E7BC;
            }
            x20 = x0;
            goto L_202E81C;
        }

        // RVA: 0x202E840 Offset: 0x202E840
        private void ExportDitchedUnits()
        {
            if ((*(0x3B0B55B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202E8D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            *(0x3B0B55B) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202E8D4:
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_202E8EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_202E8EC:
            if (*(0x3B067FB) != 0) goto L_202E90C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202E90C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202E920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202E920:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EA98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) == 0) goto L_202EA98;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10);
                goto L_202EA98;
            }
            t1 = System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x120) + 0x10));
            local_20 = local_0;
            local_28 = local_8;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelDitchedUnit>.Add()));
            x27 = 0x7ff0000000000000;
            x28 = -0x80000000;
            L_202E980:
            t2 = System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_202EA58;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, local_30);
            if (t3 == 0) {
                x0 = t3;
                goto L_202E980;
            }
            if (this.savedGame == 0) {
                x0 = t3;
                goto L_202EA90;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_202EA94;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDitchedUnit.ctor(x0);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            MEM32(x0 + 0x18) = (f8 == x27 ? x28 : ((int)(f8)));
            if (MEM64(this.savedGame + 0x98) == 0) goto L_202EA88;
            MEM32(MEM64(this.savedGame + 0x98) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x98) + 0x10) == 0) goto L_202EA8C;
            if (MEM64(MEM64(this.savedGame + 0x98) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x98) + 0x10) + 0x18)) {
                x20 = MEM64(this.savedGame + 0x98);
                x21 = x0;
                x9 = MEM64(x26);
                goto L_202EA3C;
            }
            MEM32(MEM64(this.savedGame + 0x98) + 0x18) = (MEM64(MEM64(this.savedGame + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x98) + 0x10) + MEM64(MEM64(this.savedGame + 0x98) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x98) + 0x10) + MEM64(MEM64(this.savedGame + 0x98) + 0x18)) + 0x20), x0);
            goto L_202E980;
            L_202EA3C:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            goto L_202E980;
            L_202EA58:
            System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Dispose((sp + 0x20));
            L_202EA64:
            return;
            L_202EA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202EA8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202EA90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202EA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202EA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202EAB8;
            L_202EAB8:
            if (x1 != 1) {
                x19 = x0;
                goto L_202EAEC;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_202EA64;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_202EAEC:
            x20 = 0;
            goto L_202EAF8;
            L_202EAF8:
            System.Collections.Generic.List.Enumerator<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_202EB10;
            _Unwind_Resume(x19);
            L_202EB10:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x202EB1C Offset: 0x202EB1C
        private ModelEngineData ExportEngineData()
        {
            if ((*(0x3B0B55C) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
                goto L_202EB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            *(0x3B0B55C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData));
            L_202EB58:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_202EEA0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelEngineData.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202EB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202EB88:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_202EBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_202EBA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202EBBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202EBBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x10) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x70);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EBEC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EBEC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EBFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EBFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x14) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x74);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EC2C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EC2C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EC3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EC3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x18) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x78);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EC6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EC6C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EC7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EC7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x1C) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x7C);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202ECAC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202ECAC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202ECBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202ECBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x20) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x80);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202ECEC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202ECEC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202ECFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202ECFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x24) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x84);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202ED2C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202ED2C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202ED3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202ED3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x28) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x88);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202ED6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202ED6C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202ED7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202ED7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x2C) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x8C);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EDAC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EDAC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EDBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EDBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x30) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x90);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EDEC;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EDEC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EDFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EDFC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x34) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x94);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EE2C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EE2C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EE3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EE3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x38) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x98);
            if (MEM8(x21 + 0x7FB) != 0) goto L_202EE6C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_202EE6C:
            if (MEM32(x0 + 0xE0) != 0) goto L_202EE7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_202EE7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202EEA0;
            MEM32(x19 + 0x3C) = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x9C);
            return x19;
            L_202EEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202EEA4 Offset: 0x202EEA4
        private void ExportSeedOptions()
        {
            if ((*(0x3B0B55D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_202EEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B55D) = 1;
            L_202EEDC:
            if (this.engine == 0) goto L_202F058;
            if (MEM64(this.engine + 0x678) == 0) goto L_202F058;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.engine + 0x678) + 0x70);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_202EF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.engine + 0x678) + 0x70);
            x21 = &slot(typeof(UnityEngine.Object));
            L_202EF08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_202F04C;
            if (this.engine == 0) {
                x0 = t1;
                goto L_202F058;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t1;
                goto L_202F058;
            }
            if (MEM64(MEM64(this.engine + 0x678) + 0x70) == 0) {
                x0 = t1;
                goto L_202F058;
            }
            if (MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) == 0) {
                x0 = t1;
                goto L_202F058;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0);
                goto L_202EF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0);
            L_202EF50:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_202F04C;
            if (this.engine == 0) {
                x0 = t2;
                goto L_202F058;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t2;
                goto L_202F058;
            }
            if (MEM64(MEM64(this.engine + 0x678) + 0x70) == 0) {
                x0 = t2;
                goto L_202F058;
            }
            if (MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) == 0) {
                x0 = t2;
                goto L_202F058;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions));
            if (x0 == 0) goto L_202F058;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSeedOptions.ctor(x0);
            if (MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) == 0) goto L_202F058;
            MEM8(x0 + 0x10) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x18);
            MEM64(x0 + 0x11) = MEM64(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x1B);
            MEM8(x0 + 0x19) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x23);
            MEM8(x0 + 0x1A) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x24);
            MEM8(x0 + 0x1B) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x25);
            MEM8(x0 + 0x1D) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x27);
            MEM8(x0 + 0x1C) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x26);
            MEM8(x0 + 0x1E) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x28);
            MEM8(x0 + 0x1F) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2B);
            MEM8(x0 + 0x20) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2C);
            MEM8(x0 + 0x21) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x29);
            MEM8(x0 + 0x22) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2A);
            MEM8(x0 + 0x23) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2D);
            MEM8(x0 + 0x25) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2F);
            MEM8(x0 + 0x24) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x2E);
            MEM8(x0 + 0x26) = MEM8(MEM64(MEM64(MEM64(MEM64(this.engine + 0x678) + 0x70) + 0x18) + 0xD0) + 0x30);
            if (this.savedGame == 0) goto L_202F058;
            MEM64(this.savedGame + 0x80) = x0;
            IL2CPP_WRITE_BARRIER((this.savedGame + 0x80), x0); // tail call
            return;
            L_202F04C:
            return;
            L_202F058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202F05C Offset: 0x202F05C
        private void ExportMoons()
        {
            if ((*(0x3B0B55E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202F0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportMoons>b__24_0()));
            *(0x3B0B55E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202F0A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_202F0B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_202F0B8:
            if (*(0x3B067FB) != 0) goto L_202F0D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_202F0D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_202F0F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_202F0F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202F144;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportMoons>b__24_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202F144;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsOfType(MEM64(MEM64(x0 + 0xB8) + 0x10), 0x100, x0); // tail call
            return;
            L_202F144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202F148 Offset: 0x202F148
        private ModelScenarioData ExportScenarioData()
        {
            if ((*(0x3B0B55F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
                x21 = 0x3b0b000;
                x24 = this;
                goto L_202F224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld));
            *(0x3B0B55F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData));
            x21 = 0x3b0b000;
            L_202F224:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_202FD70;
            Pixelfactor.IP.SavedGames.V2.Model.ModelScenarioData.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_202F25C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_202F25C:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_202F27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_202F27C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_202FD70;
            }
            if (MEM8(t1 + 0x18) == 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_202F6D8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner));
            if (x0 == 0) {
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_202FD70;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionSpawner.ctor(x0);
            MEM64(x20 + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = (x20 + 0x20);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_202F304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = (x20 + 0x20);
            x26 = &slot(typeof(UnityEngine.Object));
            L_202F304:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F320:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
                goto L_202F354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180);
            L_202F354:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_202F420;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = MEM64(x22);
                goto L_202F37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = MEM64(x22);
            L_202F37C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F398:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_202FD70;
            if (x23 == 0) goto L_202FD70;
            MEM64(x23 + 0x10) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x20);
            if (MEM8(x25 + 0x7FB) != 0) {
                x23 = MEM64(x22);
                goto L_202F3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x23 = MEM64(x22);
            L_202F3EC:
            if (MEM32(x0 + 0xE0) != 0) goto L_202F3FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_202F3FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) == 0) goto L_202FD70;
            if (x23 == 0) goto L_202FD70;
            MEM64(x23 + 0x18) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x180) + 0x28);
            goto L_202F424;
            L_202F420:
            x0 = MEM64(x21);
            L_202F424:
            if (MEM32(x0 + 0xE0) != 0) goto L_202F430;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202F430:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F44C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F44C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD70;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160);
                goto L_202F488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160);
            L_202F488:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_202F6D8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202F4AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202F4AC:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F4C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F4C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F4DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F4DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) == 0) goto L_202F6D8;
            if (MEM32(x0 + 0xE0) != 0) goto L_202F50C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202F50C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F528;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F528:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F53C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) == 0) goto L_202FD70;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) + 0x18) < 1) goto L_202F6D8;
            if (MEM32(x0 + 0xE0) != 0) goto L_202F578;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_202F578:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F594;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F594:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F5A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) == 0) goto L_202FD70;
            local_0 = this;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18);
                goto L_202FD70;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x160) + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x27 = &slot(methodof(System.Collections.Generic.List<ModelFactionTypeSpawnSetting>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionTypeSpawnSetting>.MoveNext()));
            L_202F60C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_202F6C0;
            }
            if (MEM64(x22) == 0) {
                x0 = t5;
                goto L_202FD80;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_202FD84;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionTypeSpawnSetting.ctor(x0);
            if (x19 == 0) goto L_202FD74;
            MEM64(x0 + 0x10) = MEM64(x19 + 0x10);
            MEM8(x0 + 0x18) = MEM8(x19 + 0x18);
            if (MEM64(MEM64(x22) + 0x20) == 0) goto L_202FD78;
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) = (MEM32(MEM64(MEM64(x22) + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) == 0) goto L_202FD7C;
            if (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + 0x18)) {
                x23 = MEM64(MEM64(x22) + 0x20);
                x24 = x0;
                x9 = MEM64(x27);
                goto L_202F6A4;
            }
            MEM32(MEM64(MEM64(x22) + 0x20) + 0x18) = (MEM64(MEM64(MEM64(x22) + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22) + 0x20) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x20) + 0x18)) + 0x20), x0);
            goto L_202F60C;
            L_202F6A4:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            goto L_202F60C;
            L_202F6C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_202F6D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202F6E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202F6E8:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F704;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F704:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F718:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t6 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t6 == 0) {
                x0 = t6;
                goto L_202FD70;
            }
            MEM32(x20 + 0x30) = MEM32(t6 + 0x20);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F75C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F75C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F770:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t7 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t7 == 0) {
                x0 = t7;
                goto L_202FD70;
            }
            MEM8(x20 + 0x35) = MEM8(t7 + 0x25);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F7B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F7B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F7C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t8 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t8 == 0) {
                x0 = t8;
                goto L_202FD70;
            }
            MEM8(x20 + 0x34) = MEM8(t8 + 0x24);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F80C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F80C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F820:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t9 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t9 == 0) {
                x0 = t9;
                goto L_202FD70;
            }
            MEM8(x20 + 0x36) = MEM8(t9 + 0x19);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F864;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F864:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F878:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t10 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t10 == 0) {
                x0 = t10;
                goto L_202FD70;
            }
            MEM32(x20 + 0x38) = MEM32(t10 + 0x1C);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F8BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F8BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F8D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F8D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t11 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t11 == 0) {
                x0 = t11;
                goto L_202FD70;
            }
            MEM8(x20 + 0x40) = MEM8(t11 + 0x27);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F914;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F914:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F928;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F928:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t12 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t12 == 0) {
                x0 = t12;
                goto L_202FD70;
            }
            MEM8(x20 + 0x41) = MEM8(t12 + 0x28);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F96C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F96C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t13 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t13 == 0) {
                x0 = t13;
                goto L_202FD70;
            }
            MEM8(x20 + 0x42) = MEM8(t13 + 0x29);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202F9C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202F9C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202F9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202F9D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_202FD70;
            }
            t14 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t14 == 0) {
                x0 = t14;
                goto L_202FD70;
            }
            MEM8(x20 + 0x43) = MEM8(t14 + 0x26);
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FA1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FA1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FA30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            t15 = UnityEngine.Random.Range(0, x1);
            if (MEM8(x25 + 0x7FB) != 0) {
                f8 = t15;
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_202FA70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            f8 = t15;
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            L_202FA70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x8 = MEM64(x21);
                goto L_202FA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x8 = MEM64(x21);
            L_202FA88:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD70;
            if (MEM8(MEM64(MEM64(MEM64(x8 + 0xB8) + 0x10) + 0x678) + 0x5E) == 0) goto L_202FB14;
            if (MEM32(x8 + 0xE0) != 0) goto L_202FAB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            L_202FAB4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FAD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FAD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FAE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            t16 = UnityEngine.Random.Range(0, x1);
            f0 = (t16 + ((int)(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600))));
            x8 = MEM64(x21);
            goto L_202FB1C;
            L_202FB14:
            f0 = (f8 + ((int)(f9)));
            L_202FB1C:
            MEM32(x20 + 0x3C) = f0;
            if (MEM32(x8 + 0xE0) != 0) goto L_202FB30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            L_202FB30:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FB4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FB4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FB60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188);
                goto L_202FB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188);
            L_202FB80:
            t17 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t17 & 1) == 0) goto L_202FC64;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202FBA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202FBA4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FBC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FBC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FBD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188);
                goto L_202FD70;
            }
            t18 = UnityEngine.Component.get_gameObject(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188));
            if (t18 == 0) {
                x0 = t18;
                goto L_202FD70;
            }
            t19 = UnityEngine.GameObject.get_activeSelf(t18);
            if ((t19 & 1) == 0) goto L_202FC64;
            MEM8(x20 + 0x18) = 1;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202FC18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202FC18:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FC34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FC34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FC48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) == 0) goto L_202FD70;
            MEM64(x20 + 0x10) = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x188) + 0x20);
            L_202FC64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202FC74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202FC74:
            if (MEM8(x25 + 0x7FB) != 0) goto L_202FC90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_202FC90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_202FCA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_202FCA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202FD70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_202FD48;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) goto L_202FD48;
            if (MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld)) goto L_202FD48;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData));
            if (x0 == 0) goto L_202FD70;
            Pixelfactor.IP.SavedGames.V2.Model.Scenarios.ModelTradeRouteScenarioData.ctor(x0);
            if ((MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) ? MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) : 0) == 0) {
                x21 = x0;
                goto L_202FD70;
            }
            MEM32(x0 + 0x10) = MEM32((MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) ? MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) : 0) + 0x1AC);
            t20 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(x24, MEM64((MEM64((MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Scenarios.TradeRouteScenarioWorld) ? MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) : 0) + 0x1B0));
            MEM64(x0 + 0x18) = t20;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t20);
            MEM64(x20 + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x0);
            L_202FD48:
            return x20;
            L_202FD70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202FD74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202FD78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202FD7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202FD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_202FD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_202FDA0;
            L_202FDA0:
            if (x1 != 1) {
                x22 = x0;
                goto L_202FDE0;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t21) == 0) goto L_202F6D8;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x22 = x0;
            L_202FDE0:
            x23 = 0;
            goto L_202FDEC;
            L_202FDEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_202FE0C;
            _Unwind_Resume(x22);
            L_202FE0C:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x202FE18 Offset: 0x202FE18
        private void ExportFactionTransactions()
        {
            if ((*(0x3B0B560) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_202FEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<FactionTransaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FactionTransaction, ModelFactionTransaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFactionTransaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionTransaction, ModelFactionTransaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionTransactions>b__26_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionTransactions>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B560) = 1;
            x19 = 0x3b0b000;
            L_202FEE8:
            if (this.engine == 0) goto L_2030200;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x19 = MEM64(this.engine + 0x458);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_202FF10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x19 = MEM64(this.engine + 0x458);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_202FF10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_202FF78;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Faction, bool>));
                goto L_202FF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Faction, bool>));
            L_202FF34:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2030200;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionTransactions>b__26_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_202FF78:
            t1 = System.Linq.Enumerable.Where<object>(x19, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_2030200;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
                x19 = t1;
                goto L_202FFD0;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Faction>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_202FFB8:
            if (MEM64(x10 - 0x8) == x1) goto L_202FFE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_202FFB8;
            }
            L_202FFD0:
            il2cpp_helper_0xB00148(x19);
            goto L_202FFEC;
            L_202FFE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_202FFEC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_2030204;
            }
            x0 = t2;
            x19 = t2;
            x24 = &slot(methodof(System.Linq.Enumerable.Select<FactionTransaction, ModelFactionTransaction>()));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFactionTransaction>()));
            x27 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<FactionTransaction>()));
            x28 = &slot(typeof(System.Func<FactionTransaction, ModelFactionTransaction>));
            L_2030030:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2030060;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2030048:
            if (MEM64(x10 - 0x8) == x1) goto L_2030070;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2030048;
            }
            L_2030060:
            il2cpp_helper_0xB00148(x19);
            goto L_203007C;
            L_2030070:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203007C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2030168;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Faction>);
                goto L_20300C4;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerator<Faction>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20300AC:
            if (MEM64(x10 - 0x8) == x1) goto L_20300D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20300AC;
            }
            L_20300C4:
            il2cpp_helper_0xB00148(x19);
            goto L_20300E0;
            L_20300D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20300E0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_20301F4;
            }
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(t4 + 0x120));
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, t4);
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_20301F8;
            System.Func<object, object>.ctor(x0, this, local_b0);
            t6 = System.Linq.Enumerable.Select<object, object>(MEM64(t4 + 0x120), x0);
            t7 = System.Linq.Enumerable.ToList<object>(t6);
            if (t5 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_20301FC;
            }
            MEM64(t5 + 0xF0) = t7;
            IL2CPP_WRITE_BARRIER((t5 + 0xF0), t7);
            goto L_2030030;
            L_2030168:
            x20 = 0;
            L_203016C:
            if (x19 == 0) goto L_20301D0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20301A8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2030190:
            if (MEM64(x10 - 0x8) == x1) goto L_20301B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2030190;
            }
            L_20301A8:
            il2cpp_helper_0xB00148(x19);
            goto L_20301C4;
            L_20301B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20301C4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20301D0:
            if (x20 != 0) goto L_2030208;
            return;
            L_20301F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20301F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20301FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2030200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2030204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2030208:
            il2cpp_helper_0xAF5570(x20);
            goto L_2030238;
            L_2030238:
            if (x1 != 1) goto L_2030250;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_203016C;
            L_2030250:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_20302BC;
            }
            x20 = 0;
            L_203025C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2030294;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203027C:
            if (MEM64(x10 - 0x8) == x1) goto L_20302A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203027C;
            }
            L_2030294:
            il2cpp_helper_0xB00148(x19);
            goto L_20302B0;
            L_20302A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20302B0:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20302BC:
            if (x20 != 0) goto L_20302C8;
            _Unwind_Resume(x0);
            L_20302C8:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_203025C;
            goto L_20302BC;
        }

        // RVA: 0x20302E0 Offset: 0x20302E0
        private ModelPlayer ExportPlayer(GamePlayer player)
        {
            if ((*(0x3B0B561) & 1) != 0) {
                x1 = player;
                x19 = player;
                x20 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2030424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<PlayerActiveMessage, ModelPlayerMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Unit, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<GamePlayer.delayedMessage, ModelPlayerDelayedMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelPlayerDelayedMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelPlayerMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PlayerActiveMessage, ModelPlayerMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<GamePlayer.delayedMessage, ModelPlayerDelayedMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportPlayer>b__27_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B561) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2030424:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2030434;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2030434:
            t1 = UnityEngine.Object.op_Inequality(player, 0);
            if ((t1 & 1) == 0) {
                x21 = 0;
                goto L_20307C0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer));
            if (x0 == 0) goto L_20307E0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayer.ctor(x0);
            if (player == 0) goto L_20307E0;
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_VisitedUnits(player);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, ModelUnit>));
            if (x0 == 0) goto L_20307E0;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_1()));
            t3 = System.Linq.Enumerable.Select<object, object>(t2, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x21 = x0;
                x22 = t3;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_20304F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x21 = x0;
            x22 = t3;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_20304F0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_203055C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_2030518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<ModelUnit, bool>));
            x8 = MEM64(x26);
            L_2030518:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20307E0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportPlayer>b__27_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x10), x0);
            x23 = x0;
            L_203055C:
            t4 = System.Linq.Enumerable.Where<object>(x22, x23);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            MEM64(x21 + 0x10) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t5);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMission(this, MEM64(player + 0x20));
            MEM64(x21 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t6);
            t7 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(player);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<PlayerActiveMessage, ModelPlayerMessage>));
            if (x0 == 0) goto L_20307E0;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_3()));
            t8 = System.Linq.Enumerable.Select<object, object>(t7, x0);
            t9 = System.Linq.Enumerable.ToList<object>(t8);
            MEM64(x21 + 0x18) = t9;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t9);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<GamePlayer.delayedMessage, ModelPlayerDelayedMessage>));
            if (x0 == 0) goto L_20307E0;
            System.Func<GamePlayer.delayedMessage, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_4()));
            t10 = System.Linq.Enumerable.Select<GamePlayer.delayedMessage, object>(MEM64(player + 0x28), x0);
            t11 = System.Linq.Enumerable.ToList<object>(t10);
            MEM64(x21 + 0x20) = t11;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t11);
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, MEM64(player + 0x48));
            MEM64(x21 + 0x38) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), t12);
            t13 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(player);
            if (t13 == 0) {
                x0 = t13;
                goto L_20307E0;
            }
            Pixelfactor.IP.Engine.PlayerWaypointController.get_CustomPathWaypoint(t13);
            local_0 = local_30;
            local_8 = local_38;
            local_20 = local_50;
            t14 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportCustomWaypoint(this, sp);
            MEM64(x21 + 0x30) = t14;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), t14);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(player + 0x18);
                goto L_2030710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(player + 0x18);
            L_2030710:
            t15 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t15 & 1) == 0) goto L_20307C0;
            if (MEM64(player + 0x18) == 0) {
                x0 = t15;
                goto L_20307E0;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<int, ModelSector>));
            if (x0 == 0) goto L_20307E0;
            System.Func<int, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportPlayer>b__27_0()));
            t16 = System.Linq.Enumerable.Select<int, object>(MEM64(MEM64(player + 0x18) + 0x18), x0);
            t17 = System.Linq.Enumerable.ToList<object>(t16);
            if (MEM64(x21 + 0x40) == 0) {
                x0 = t17;
                goto L_20307E0;
            }
            MEM64(MEM64(x21 + 0x40) + 0x10) = t17;
            IL2CPP_WRITE_BARRIER((MEM64(x21 + 0x40) + 0x10), t17);
            if (MEM64(player + 0x18) == 0) goto L_20307E0;
            if (MEM64(x21 + 0x40) == 0) goto L_20307E0;
            MEM64(MEM64(x21 + 0x40) + 0x18) = MEM64(MEM64(player + 0x18) + 0x20);
            MEM32(MEM64(x21 + 0x40) + 0x20) = MEM32(MEM64(player + 0x18) + 0x28);
            L_20307C0:
            return x21;
            L_20307E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030A88 Offset: 0x2030A88
        private ModelPlayerWaypoint ExportCustomWaypoint(object customPathWaypoint)
        {
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportCustomWaypoint()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x203094C Offset: 0x203094C
        private ModelPlayerWaypoint ExportCustomWaypoint(Nullable<PlayerWaypoint> playerWaypoint)
        {
            if ((*(0x3B0B562) & 1) != 0) {
                x1 = playerWaypoint;
                x19 = this;
                x20 = playerWaypoint;
                goto L_203099C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            *(0x3B0B562) = 1;
            L_203099C:
            if (MEM8(playerWaypoint) == 0) goto L_2030A68;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint));
            if (x0 == 0) goto L_2030A84;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerWaypoint.ctor(x0);
            System.Nullable<PlayerWaypoint>.get_Value(playerWaypoint);
            MEM8(x0 + 0x30) = (local_8 != 0 ? 1 : 0);
            System.Nullable<PlayerWaypoint>.get_Value(playerWaypoint);
            MEM64(x0 + 0x10) = local_18;
            MEM32(x0 + 0x18) = local_20;
            System.Nullable<PlayerWaypoint>.get_Value(playerWaypoint);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, local_10);
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            System.Nullable<PlayerWaypoint>.get_Value(playerWaypoint);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, local_28);
            MEM64(x0 + 0x28) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t2);
            x21 = x0;
            goto L_2030A6C;
            L_2030A68:
            x21 = 0;
            L_2030A6C:
            return x21;
            L_2030A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030B7C Offset: 0x2030B7C
        private ModelPlayerMessage ExportPlayerMessage(PlayerActiveMessage activeMessage)
        {
            if ((*(0x3B0B563) & 1) != 0) {
                x1 = activeMessage;
                x19 = this;
                x20 = activeMessage;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
                goto L_2030BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B563) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage));
            L_2030BC4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2030D4C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerMessage.ctor(x0);
            if (activeMessage == 0) goto L_2030D4C;
            MEM32(x0 + 0x10) = MEM32(activeMessage + 0x98);
            MEM64(x0 + 0x18) = MEM64(activeMessage + 0x18);
            MEM8(x0 + 0x20) = MEM8(activeMessage + 0x10);
            MEM8(x0 + 0x21) = MEM8(activeMessage + 0x38);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(activeMessage + 0x40));
            MEM64(x0 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(activeMessage + 0x48));
            MEM64(x0 + 0x60) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t2);
            MEM64(x0 + 0x68) = MEM64(activeMessage + 0x50);
            MEM32(x0 + 0x70) = MEM32(activeMessage + 0x58);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(activeMessage + 0x68));
            MEM64(x0 + 0x30) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t3);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(activeMessage + 0x70));
            MEM64(x0 + 0x78) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), t4);
            MEM64((x0 + 0x78) + 0x8) = MEM64(activeMessage + 0x80);
            MEM32((x0 + 0x78) + 0x10) = MEM32(activeMessage + 0x88);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(activeMessage + 0x28);
                goto L_2030CB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = MEM64(activeMessage + 0x28);
            L_2030CB0:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_2030CD4;
            if (MEM64(activeMessage + 0x28) == 0) {
                x0 = t5;
                goto L_2030D4C;
            }
            x8 = MEM32(MEM64(activeMessage + 0x28) + 0x38);
            goto L_2030CD8;
            L_2030CD4:
            x8 = -1;
            L_2030CD8:
            MEM32(x21 + 0x38) = x8;
            MEM64(x21 + 0x48) = MEM64(activeMessage + 0x20);
            IL2CPP_WRITE_BARRIER((x21 + 0x48), MEM64(activeMessage + 0x20));
            MEM64(x21 + 0x40) = MEM64(activeMessage + 0x90);
            IL2CPP_WRITE_BARRIER((x21 + 0x40), MEM64(activeMessage + 0x90));
            MEM64(x21 + 0x50) = MEM64(activeMessage + 0x30);
            IL2CPP_WRITE_BARRIER((x21 + 0x50), MEM64(activeMessage + 0x30));
            MEM64(x21 + 0x58) = MEM64(activeMessage + 0x60);
            IL2CPP_WRITE_BARRIER((x21 + 0x58), MEM64(activeMessage + 0x60));
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, MEM64(activeMessage + 0x78));
            MEM64(x21 + 0x90) = t6;
            IL2CPP_WRITE_BARRIER((x21 + 0x90), t6);
            return x21;
            L_2030D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030D50 Offset: 0x2030D50
        private ModelPlayerDelayedMessage ExportPlayerDelayedMessage(GamePlayer.delayedMessage delayedMessage)
        {
            if ((*(0x3B0B564) & 1) != 0) {
                x1 = delayedMessage;
                x19 = delayedMessage;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
                goto L_2030D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            *(0x3B0B564) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage));
            L_2030D8C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2030DF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerDelayedMessage.ctor(x0);
            MEM64(x0 + 0x18) = MEM64(delayedMessage + 0x8);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerMessage(this, MEM64(delayedMessage));
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            MEM8(x0 + 0x20) = (MEM8(delayedMessage + 0x10) & 1);
            MEM8(x0 + 0x21) = (MEM8(delayedMessage + 0x11) & 1);
            return x0;
            L_2030DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20307E4 Offset: 0x20307E4
        private ModelMission GetModelMission(Mission activeMission)
        {
            if ((*(0x3B0B565) & 1) != 0) {
                x1 = activeMission;
                x19 = this;
                x20 = activeMission;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_203082C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B565) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_203082C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_203083C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_203083C:
            t1 = UnityEngine.Object.op_Equality(activeMission, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2030884;
            }
            if (activeMission == 0) {
                x0 = 0;
                goto L_2030894;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(activeMission + 0x84));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelActiveJob(this, 0);
            x0 = t2;
            L_2030884:
            return x0;
            L_2030894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030DF8 Offset: 0x2030DF8
        private ModelMission GetModelActiveJob(Nullable<int> uniqueId)
        {
            if ((*(0x3B0B566) & 1) != 0) {
                x1 = uniqueId;
                x19 = this;
                x20 = uniqueId;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0));
                goto L_2030E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModelMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelMission, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0.<GetModelActiveJob>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0));
            *(0x3B0B566) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0));
            L_2030E58:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2030ED4;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0.ctor(x0);
            MEM64(x0 + 0x10) = uniqueId;
            if (this.savedGame == 0) goto L_2030ED4;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelMission, bool>));
            if (x0 == 0) goto L_2030ED4;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass33_0.<GetModelActiveJob>b__0()));
            return System.Linq.Enumerable.FirstOrDefault<object>(MEM64(this.savedGame + 0x60), x0); // tail call
            L_2030ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030ED8 Offset: 0x2030ED8
        private ModelMissionObjective GetModelMissionObjective(MissionObjective objective)
        {
            if ((*(0x3B0B567) & 1) != 0) {
                x1 = objective;
                x19 = this;
                x20 = objective;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2030F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B567) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2030F20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2030F30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2030F30:
            t1 = UnityEngine.Object.op_Equality(objective, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2030F78;
            }
            if (objective == 0) {
                x0 = 0;
                goto L_2030F88;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(objective + 0x18));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMissionObjective(this, 0);
            x0 = t2;
            L_2030F78:
            return x0;
            L_2030F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2031004 Offset: 0x2031004
        public ModelTriggerGroup GetModelTriggerGroup(TriggerGroup triggerGroup)
        {
            if ((*(0x3B0B568) & 1) != 0) {
                x1 = triggerGroup;
                x19 = triggerGroup;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_203104C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelTriggerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B568) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_203104C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_203105C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_203105C:
            t1 = UnityEngine.Object.op_Equality(triggerGroup, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2031084;
            }
            return 0;
            L_2031084:
            if (triggerGroup == 0) goto L_20310AC;
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.triggerGroupsById, MEM32(triggerGroup + 0x40)); // tail call
            L_20310AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030F8C Offset: 0x2030F8C
        private ModelMissionObjective GetModelMissionObjective(Nullable<int> uniqueId)
        {
            if ((*(0x3B0B569) & 1) != 0) {
                x19 = uniqueId;
                x20 = this;
                x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMissionObjective>()));
                goto L_2030FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMissionObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            *(0x3B0B569) = 1;
            x21 = &slot(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelMissionObjective>()));
            L_2030FE0:
            return System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.missionObjectivesById, ((uniqueId & 0xff) != 0 ? (uniqueId >> 32) : ~0)); // tail call
        }

        // RVA: 0x20310B0 Offset: 0x20310B0
        private void ExportMissions()
        {
            if ((*(0x3B0B56A) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_2031148;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Mission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Mission, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMission>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportMissions>b__37_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B56A) = 1;
            x19 = 0x3b0b000;
            L_2031148:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2031444;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Missions(this.engine);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x19 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203117C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x19 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203117C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_20311E8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Mission, bool>));
                goto L_20311A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Mission, bool>));
            x8 = MEM64(x23);
            L_20311A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x8 + 0xB8));
                goto L_2031444;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportMissions>b__37_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x8 + 0xB8));
            L_20311E8:
            t2 = System.Linq.Enumerable.Where<object>(x19, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_2031444;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
                x19 = t2;
                goto L_2031240;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_2031228:
            if (MEM64(x10 - 0x8) == x1) goto L_2031250;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2031228;
            }
            L_2031240:
            il2cpp_helper_0xB00148(x19);
            goto L_203125C;
            L_2031250:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203125C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x22 = &slot(typeof(System.IDisposable));
                goto L_2031448;
            }
            x0 = t3;
            x19 = t3;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<Mission>));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelMission>.Add()));
            L_2031290:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20312C0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20312A8:
            if (MEM64(x10 - 0x8) == x1) goto L_20312D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20312A8;
            }
            L_20312C0:
            il2cpp_helper_0xB00148(x19);
            goto L_20312DC;
            L_20312D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20312DC:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20313BC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_203131C;
            }
            x0 = t4;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2031304:
            if (MEM64(x10 - 0x8) == x1) goto L_203132C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2031304;
            }
            L_203131C:
            il2cpp_helper_0xB00148(x19);
            goto L_2031338;
            L_203132C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2031338:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (this.savedGame == 0) {
                x0 = t5;
                x1 = t5;
                goto L_2031438;
            }
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportMission(this, t5);
            if (MEM64(this.savedGame + 0x60) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_203143C;
            }
            MEM32(MEM64(this.savedGame + 0x60) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x60) + 0x10) == 0) {
                x0 = t6;
                x1 = t6;
                goto L_2031440;
            }
            if (MEM64(MEM64(this.savedGame + 0x60) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x60) + 0x10) + 0x18)) {
                x1 = t6;
                x21 = MEM64(this.savedGame + 0x60);
                x9 = MEM64(x25);
                goto L_20313A4;
            }
            MEM32(MEM64(this.savedGame + 0x60) + 0x18) = (MEM64(MEM64(this.savedGame + 0x60) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x60) + 0x10) + MEM64(MEM64(this.savedGame + 0x60) + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x60) + 0x10) + MEM64(MEM64(this.savedGame + 0x60) + 0x18)) + 0x20), t6);
            goto L_2031290;
            L_20313A4:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            goto L_2031290;
            L_20313BC:
            x20 = 0;
            L_20313C0:
            if (x19 == 0) goto L_203141C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_20313F4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20313DC:
            if (MEM64(x10 - 0x8) == x1) goto L_2031404;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20313DC;
            }
            L_20313F4:
            il2cpp_helper_0xB00148(x19);
            goto L_2031410;
            L_2031404:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2031410:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203141C:
            if (x20 != 0) goto L_203144C;
            return;
            L_2031438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203143C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203144C:
            il2cpp_helper_0xAF5570(x20);
            goto L_2031468;
            L_2031468:
            if (x1 != 1) goto L_2031480;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_20313C0;
            L_2031480:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_20314E4;
            }
            x20 = 0;
            L_203148C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_20314BC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20314A4:
            if (MEM64(x10 - 0x8) == x1) goto L_20314CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20314A4;
            }
            L_20314BC:
            il2cpp_helper_0xB00148(x19);
            goto L_20314D8;
            L_20314CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20314D8:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20314E4:
            if (x20 != 0) goto L_20314F0;
            _Unwind_Resume(x0);
            L_20314F0:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_203148C;
            goto L_20314E4;
        }

        // RVA: 0x2031508 Offset: 0x2031508
        private ModelMission ExportMission(Mission mission)
        {
            if ((*(0x3B0B56B) & 1) != 0) {
                x1 = mission;
                x19 = mission;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0));
                x22 = 0x3b0b000;
                goto L_20316A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.CourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<MissionObjective, ModelMissionObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<MissionStage, ModelMissionStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Unit, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelMissionObjective>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelMissionStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionStage, ModelMissionStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionObjective, ModelMissionObjective>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportMission>b__38_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0.<ExportMission>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0.<ExportMission>b__2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B56B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0));
            x22 = 0x3b0b000;
            L_20316A4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2031D28;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (mission == 0) {
                x22 = x0;
                goto L_2031D28;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(mission) + 0x198))(mission, MEM64(MEM64(mission) + 0x1A0), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateMissionFromMissionType.Create(t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = MEM64((x0 + 0x10));
                x21 = (x0 + 0x10);
                x22 = x0;
                goto L_2031D28;
            }
            MEM32(MEM64((x0 + 0x10)) + 0x14) = MEM32(mission + 0x84);
            MEM64(MEM64((x0 + 0x10)) + 0x18) = MEM64(mission + 0x20);
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x10)) + 0x18), MEM64(mission + 0x20));
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            MEM8(MEM64((x0 + 0x10)) + 0x20) = MEM8(mission + 0x19);
            MEM8(MEM64((x0 + 0x10)) + 0x21) = MEM8(mission + 0x18);
            t3 = UnityEngine.Component.get_gameObject(mission);
            if (t3 == 0) {
                x0 = t3;
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            t4 = UnityEngine.GameObject.get_activeSelf(t3);
            MEM8(MEM64((x0 + 0x10)) + 0x28) = (t4 & 1);
            if (MEM64(mission + 0x68) == 0) {
                x0 = MEM64(mission + 0x68);
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            t5 = System.Collections.Generic.List<object>.IndexOf(MEM64(mission + 0x68), MEM64(mission + 0x30));
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t5;
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            MEM32(MEM64((x0 + 0x10)) + 0x24) = t5;
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t5;
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            MEM8(MEM64((x0 + 0x10)) + 0x29) = MEM8(mission + 0x54);
            MEM8(MEM64((x0 + 0x10)) + 0x2A) = MEM8(mission + 0x2C);
            MEM8(MEM64((x0 + 0x10)) + 0x2B) = MEM8(mission + 0x70);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(mission + 0x48));
            MEM64(MEM64((x0 + 0x10)) + 0x30) = t6;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x10)) + 0x30), t6);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(mission + 0x40));
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t7;
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            MEM64(MEM64((x0 + 0x10)) + 0x38) = t7;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x10)) + 0x38), t7);
            if (MEM64((x0 + 0x10)) == 0) {
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                goto L_2031D28;
            }
            MEM32(MEM64((x0 + 0x10)) + 0x40) = MEM32(mission + 0x28);
            MEM32(MEM64((x0 + 0x10)) + 0x44) = MEM32(mission + 0x50);
            MEM64(MEM64((x0 + 0x10)) + 0x48) = MEM64(mission + 0x78);
            MEM64(MEM64((x0 + 0x10)) + 0x50) = MEM64(mission + 0x58);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<MissionStage, ModelMissionStage>));
            if (x0 == 0) {
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64((x0 + 0x10));
                x24 = MEM64(mission + 0x68);
                goto L_2031D28;
            }
            System.Func<object, object>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0.<ExportMission>b__0()));
            t8 = System.Linq.Enumerable.Select<object, object>(MEM64(mission + 0x68), x0);
            t9 = System.Linq.Enumerable.ToList<object>(t8);
            MEM64(MEM64((x0 + 0x10)) + 0x60) = t9;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x10)) + 0x60), t9);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x21 = (x0 + 0x10);
                x22 = x0;
                x23 = MEM64(x0 + 0x10);
                x24 = MEM64(mission + 0x60);
                x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x28 = &slot(methodof(System.Linq.Enumerable.ToList<ModelMissionStage>()));
                goto L_2031898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x21 = (x0 + 0x10);
            x22 = x0;
            x23 = MEM64(x0 + 0x10);
            x24 = MEM64(mission + 0x60);
            x27 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x28 = &slot(methodof(System.Linq.Enumerable.ToList<ModelMissionStage>()));
            L_2031898:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x25 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_2031900;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x25 = &slot(typeof(System.Func<MissionObjective, ModelMissionObjective>));
                goto L_20318BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x27);
            x25 = &slot(typeof(System.Func<MissionObjective, ModelMissionObjective>));
            L_20318BC:
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) {
                x26 = MEM64(MEM64(x0 + 0xB8));
                goto L_2031D28;
            }
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportMission>b__38_1()));
            MEM64(MEM64(MEM64(x27) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x27) + 0xB8) + 0x20), x0);
            x25 = x0;
            L_2031900:
            t10 = System.Linq.Enumerable.Select<object, object>(x24, x25);
            t11 = System.Linq.Enumerable.ToList<object>(t10);
            if (x23 == 0) {
                x0 = t11;
                x26 = &slot(methodof(System.Linq.Enumerable.ToList<ModelMissionObjective>()));
                goto L_2031D28;
            }
            MEM64(x23 + 0x58) = t11;
            IL2CPP_WRITE_BARRIER((x23 + 0x58), t11);
            if (MEM64(x21) == 0) {
                x23 = (x23 + 0x58);
                x26 = &slot(methodof(System.Linq.Enumerable.ToList<ModelMissionObjective>()));
                goto L_2031D28;
            }
            if (MEM64(MEM64(x21) + 0x58) == 0) {
                x0 = MEM64(MEM64(x21) + 0x58);
                x23 = (x23 + 0x58);
                x26 = &slot(methodof(System.Linq.Enumerable.ToList<ModelMissionObjective>()));
                goto L_2031D28;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x21) + 0x58));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.Dispose()));
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelMissionObjective>.MoveNext()));
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            x28 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            L_20319A8:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_20319D8;
            }
            if (local_18 == 0) {
                x0 = t13;
                x2 = local_18;
                goto L_2031D20;
            }
            if (this.missionObjectivesById == 0) {
                x0 = this.missionObjectivesById;
                x2 = local_18;
                goto L_2031D24;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.missionObjectivesById, MEM32(local_18 + 0x10), local_18);
            goto L_20319A8;
            L_20319D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20319E4:
            if (MEM64(x21) == 0) goto L_2031CFC;
            if (MEM8(MEM64(MEM64(x21)) + 0x12C) < MEM8(MEM64(x24) + 0x12C)) {
                x23 = MEM64(x21);
                x8 = MEM64(MEM64(x21));
                x9 = MEM8(MEM64(MEM64(x21)) + 0x12C);
                goto L_2031A18;
            }
            if (MEM64((MEM64(MEM64(MEM64(x21)) + 0xC8) + MEM8(MEM64(x24) + 0x12C)) - 0x8) == MEM64(x24)) {
                x23 = MEM64(x21);
                goto L_2031ADC;
            }
            x23 = MEM64(x21);
            x8 = MEM64(MEM64(x21));
            x9 = MEM8(MEM64(MEM64(x21)) + 0x12C);
            L_2031A18:
            if (x9 < MEM8(MEM64(x26) + 0x12C)) goto L_2031A3C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) == MEM64(x26)) goto L_2031BA8;
            L_2031A3C:
            if (x9 < MEM8(MEM64(x28) + 0x12C)) goto L_2031A60;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) == MEM64(x28)) goto L_2031CA0;
            L_2031A60:
            if (x9 < MEM8(MEM64(x27) + 0x12C)) goto L_2031CFC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) goto L_2031CFC;
            if (MEM8(MEM64(mission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission);
                goto L_2031D2C;
            }
            if (MEM64((MEM64(MEM64(mission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.BreakdownMission);
                goto L_2031D2C;
            }
            t14 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(mission + 0xA0));
            MEM64(x23 + 0x68) = t14;
            IL2CPP_WRITE_BARRIER((x23 + 0x68), t14);
            x1 = MEM64(mission + 0x98);
            goto L_2031CE4;
            L_2031ADC:
            if (MEM8(MEM64(mission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Missions.CourierMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.CourierMission);
                goto L_2031D2C;
            }
            if (MEM64((MEM64(MEM64(mission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.CourierMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Missions.CourierMission)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.CourierMission);
                goto L_2031D2C;
            }
            t15 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(mission + 0xB0));
            MEM64(x23 + 0x68) = t15;
            IL2CPP_WRITE_BARRIER((x23 + 0x68), t15);
            t16 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(mission + 0x98));
            MEM64(x23 + 0x70) = t16;
            IL2CPP_WRITE_BARRIER((x23 + 0x70), t16);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            if (x0 == 0) goto L_2031D28;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem.ctor(x0);
            if (MEM64(mission + 0x88) == 0) {
                x20 = x0;
                goto L_2031D28;
            }
            t17 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(MEM64(mission + 0x88) + 0x10));
            MEM32(x0 + 0x10) = t17;
            if (MEM64(mission + 0x88) == 0) {
                x0 = t17;
                x20 = x0;
                goto L_2031D28;
            }
            MEM32(x0 + 0x14) = MEM32(MEM64(mission + 0x88) + 0x18);
            MEM64(x23 + 0x78) = x0;
            IL2CPP_WRITE_BARRIER((x23 + 0x78), x0);
            MEM8((x23 + 0x78) + 0x8) = MEM8(mission + 0xA0);
            goto L_2031CFC;
            L_2031BA8:
            if (MEM8(MEM64(mission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission);
                goto L_2031D2C;
            }
            if (MEM64((MEM64(MEM64(mission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.DestroyUnitsMission);
                goto L_2031D2C;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, ModelUnit>));
            if (x0 == 0) {
                x24 = MEM64(mission + 0xC0);
                goto L_2031D28;
            }
            System.Func<object, object>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass38_0.<ExportMission>b__2()));
            t18 = System.Linq.Enumerable.Select<object, object>(MEM64(mission + 0xC0), x0);
            t19 = System.Linq.Enumerable.ToList<object>(t18);
            MEM64(x23 + 0x68) = t19;
            IL2CPP_WRITE_BARRIER((x23 + 0x68), t19);
            MEM8(x23 + 0x70) = MEM8(mission + 0x90);
            t20 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(x20, MEM64(mission + 0xA8));
            MEM64(x23 + 0x78) = t20;
            IL2CPP_WRITE_BARRIER((x23 + 0x78), t20);
            t21 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x20, MEM64(mission + 0xB8));
            MEM64(x23 + 0x80) = t21;
            IL2CPP_WRITE_BARRIER((x23 + 0x80), t21);
            t22 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(x20, MEM64(mission + 0xB0));
            MEM64(x23 + 0x88) = t22;
            x1 = t22;
            x23 = (x23 + 0x88);
            goto L_2031CF4;
            L_2031CA0:
            if (MEM8(MEM64(mission) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission);
                goto L_2031D2C;
            }
            if (MEM64((MEM64(MEM64(mission) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission)) {
                x1 = typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission);
                goto L_2031D2C;
            }
            t23 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(mission + 0x98));
            MEM32(x23 + 0x68) = t23;
            x1 = MEM64(mission + 0x90);
            L_2031CE4:
            t24 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x20, x1);
            MEM64(x23 + 0x70) = t24;
            x1 = t24;
            x23 = (x23 + 0x70);
            L_2031CF4:
            IL2CPP_WRITE_BARRIER(x23, x1);
            L_2031CFC:
            return MEM64(x21);
            L_2031D20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031D24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2031D2C:
            il2cpp_helper_0xB0EE7C(mission);
            goto L_2031D40;
            L_2031D40:
            if (x1 != 1) {
                x25 = x0;
                goto L_2031D74;
            }
            t25 = __cxa_begin_catch(x0);
            t26 = __cxa_end_catch(t25);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x29 == 0) goto L_20319E4;
            il2cpp_helper_0xAF5570(x29);
            x25 = x0;
            L_2031D74:
            goto L_2031D80;
            L_2031D80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x29 != 0) goto L_2031D98;
            _Unwind_Resume(x25);
            L_2031D98:
            il2cpp_helper_0xAF5570(x29);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2031F48 Offset: 0x2031F48
        private void ExportFleetSpawners()
        {
            if ((*(0x3B0B56C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2031FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<FleetSpawner>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawner>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawner>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawner>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawner>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawner>.GetEnumerator()));
            *(0x3B0B56C) = 1;
            L_2031FB8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_20320DC;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(this.engine + 0x468));
            if (this.engine == 0) goto L_20320DC;
            if (MEM64(this.engine + 0x468) == 0) {
                x0 = MEM64(this.engine + 0x468);
                goto L_20320DC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x468));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawner>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawner>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<ModelFleetSpawner>.Add()));
            L_2032028:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20320B0;
            }
            if (this.savedGame == 0) {
                x0 = t2;
                goto L_20320D0;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetSpawner(this, local_18);
            if (MEM64(this.savedGame + 0x50) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_20320D4;
            }
            MEM32(MEM64(this.savedGame + 0x50) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x50) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x50) + 0x10) == 0) {
                x0 = t3;
                x1 = t3;
                goto L_20320D8;
            }
            if (MEM64(MEM64(this.savedGame + 0x50) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x50) + 0x10) + 0x18)) {
                x1 = t3;
                x20 = MEM64(this.savedGame + 0x50);
                x9 = MEM64(x23);
                goto L_2032098;
            }
            MEM32(MEM64(this.savedGame + 0x50) + 0x18) = (MEM64(MEM64(this.savedGame + 0x50) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x50) + 0x10) + MEM64(MEM64(this.savedGame + 0x50) + 0x18)) + 0x20) = t3;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x50) + 0x10) + MEM64(MEM64(this.savedGame + 0x50) + 0x18)) + 0x20), t3);
            goto L_2032028;
            L_2032098:
            System.Collections.Generic.List<object>.AddWithResize(x20, x1);
            goto L_2032028;
            L_20320B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20320BC:
            return;
            L_20320D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20320D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20320D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20320DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20320EC;
            L_20320EC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2032120;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_20320BC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2032120:
            x20 = 0;
            goto L_203212C;
            L_203212C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2032144;
            _Unwind_Resume(x19);
            L_2032144:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2032150 Offset: 0x2032150
        private ModelFleetSpawner ExportFleetSpawner(FleetSpawner groupSpawner)
        {
            if ((*(0x3B0B56D) & 1) != 0) {
                x1 = groupSpawner;
                x19 = this;
                x20 = groupSpawner;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
                goto L_203223C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetOrder, ModelFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Person, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitClass, ModelUnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Person, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, ModelUnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, ModelFleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawner>b__40_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawner>b__40_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetSpawner>b__40_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B56D) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner));
            L_203223C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20325D8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawner.ctor(x0);
            if (groupSpawner == 0) goto L_20325D8;
            t1 = UnityEngine.Object.get_name(groupSpawner);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = UnityEngine.Component.get_transform(groupSpawner);
            if (t2 == 0) {
                x0 = t2;
                goto L_20325D8;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (MEM64(groupSpawner + 0x90) == 0) {
                x0 = t3;
                goto L_20325D8;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(groupSpawner + 0x90), 0);
            MEM64(x0 + 0x18) = f0;
            MEM64(x0 + 0x20) = f1;
            MEM32(x0 + 0x20) = f2;
            t4 = UnityEngine.Component.get_transform(groupSpawner);
            if (t4 == 0) {
                x0 = t4;
                goto L_20325D8;
            }
            UnityEngine.Transform.get_rotation(t4);
            MEM64(x0 + 0x24) = f0;
            MEM64(x0 + 0x2C) = f1;
            MEM64(x0 + 0x2C) = f2;
            MEM64(x0 + 0x34) = f3;
            MEM32(x0 + 0x34) = MEM32(groupSpawner + 0x4C);
            MEM32(x0 + 0x38) = MEM32(groupSpawner + 0xC0);
            MEM64(x0 + 0x40) = MEM64(groupSpawner + 0x98);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(groupSpawner + 0x98));
            MEM64(x0 + 0x48) = MEM64(groupSpawner + 0xA0);
            IL2CPP_WRITE_BARRIER((x0 + 0x48), MEM64(groupSpawner + 0xA0));
            MEM64(x0 + 0x50) = MEM64(groupSpawner + 0x60);
            IL2CPP_WRITE_BARRIER((x0 + 0x50), MEM64(groupSpawner + 0x60));
            MEM32(x0 + 0x58) = MEM32(groupSpawner + 0xA8);
            MEM8(x0 + 0x5C) = MEM8(groupSpawner + 0x88);
            MEM8(x0 + 0x5D) = MEM8(groupSpawner + 0x89);
            MEM8(x0 + 0x5E) = MEM8(groupSpawner + 0x18);
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(groupSpawner + 0x30));
            MEM64(x0 + 0x60) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), t5);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(groupSpawner + 0x38));
            MEM64(x0 + 0x68) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x68), t6);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(groupSpawner + 0x90));
            MEM64(x0 + 0x78) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x78), t7);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(groupSpawner + 0xB0));
            MEM64(x0 + 0x80) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x80), t8);
            MEM64(x0 + 0x88) = MEM64(groupSpawner + 0x70);
            MEM64(x0 + 0x90) = MEM64(groupSpawner + 0x50);
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, MEM64(groupSpawner + 0xB8));
            MEM64(x0 + 0xA0) = t9;
            IL2CPP_WRITE_BARRIER((x0 + 0xA0), t9);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, ModelUnitClass>));
            if (x0 == 0) goto L_20325D8;
            System.Func<object, Int32Enum>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawner>b__40_0()));
            t10 = System.Linq.Enumerable.Select<object, Int32Enum>(MEM64(groupSpawner + 0xC8), x0);
            t11 = System.Linq.Enumerable.ToList<Int32Enum>(t10);
            MEM64(x0 + 0xA8) = t11;
            IL2CPP_WRITE_BARRIER((x0 + 0xA8), t11);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x21 = x0;
                x22 = MEM64(groupSpawner + 0x80);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_203245C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x21 = x0;
            x22 = MEM64(groupSpawner + 0x80);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_203245C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_20324C4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<Person, string>));
                goto L_2032480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<Person, string>));
            L_2032480:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20325D8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetSpawner>b__40_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x28), x0);
            x23 = x0;
            L_20324C4:
            t12 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            t13 = System.Linq.Enumerable.ToList<object>(t12);
            MEM64(x21 + 0xB0) = t13;
            IL2CPP_WRITE_BARRIER((x21 + 0xB0), t13);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(groupSpawner + 0x40);
                goto L_2032518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(groupSpawner + 0x40);
            L_2032518:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) {
                x1 = 0;
                goto L_2032544;
            }
            if (MEM64(groupSpawner + 0x40) == 0) {
                x0 = MEM64(groupSpawner + 0x40);
                x1 = 0;
                goto L_20325D8;
            }
            t15 = UnityEngine.Object.get_name(MEM64(groupSpawner + 0x40));
            x1 = t15;
            L_2032544:
            MEM64(x21 + 0xB8) = x1;
            IL2CPP_WRITE_BARRIER((x21 + 0xB8), x1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FleetOrder, ModelFleetOrder>));
            if (x0 == 0) goto L_20325D8;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawner>b__40_2()));
            t16 = System.Linq.Enumerable.Select<object, object>(MEM64(groupSpawner + 0x78), x0);
            t17 = System.Linq.Enumerable.ToList<object>(t16);
            MEM64(x21 + 0xC0) = t17;
            IL2CPP_WRITE_BARRIER((x21 + 0xC0), t17);
            return x21;
            L_20325D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20325DC Offset: 0x20325DC
        private void ExportBountyBoards()
        {
            if ((*(0x3B0B56E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20326C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FactionBountyItem, ModelFactionBountyBoardItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFactionBountyBoardItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FactionBountyItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionBountyItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FactionBountyItem, ModelFactionBountyBoardItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportBountyBoards>b__41_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportBountyBoards>b__41_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B56E) = 1;
            L_20326C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_2032940;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_2032940;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<ModelFactionBountyBoardItem>()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Linq.Enumerable.Any<FactionBountyItem>()));
            x28 = &slot(methodof(System.Linq.Enumerable.Select<FactionBountyItem, ModelFactionBountyBoardItem>()));
            L_2032738:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20328F0;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_2032924;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x21 = *(0x3B0B108);
                goto L_2032764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = 0x3b0b000;
            x21 = *(0x3B0B108);
            L_2032764:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2032738;
            }
            if (MEM64(x20 + 0x108) == 0) {
                x0 = t3;
                goto L_2032928;
            }
            t4 = System.Linq.Enumerable.Any<object>(MEM64(MEM64(x20 + 0x108) + 0x28));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2032738;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, x20);
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_203292C;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard.ctor(x0);
            if (t5 == 0) goto L_2032938;
            MEM64(t5 + 0xE8) = x0;
            IL2CPP_WRITE_BARRIER((t5 + 0xE8), x0);
            if (MEM64(x20 + 0x108) == 0) goto L_2032930;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x20 = MEM64((t5 + 0xE8));
                x21 = MEM64(MEM64(x20 + 0x108) + 0x28);
                x8 = local_b0;
                goto L_20327F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x20 = MEM64((t5 + 0xE8));
            x21 = MEM64(MEM64(x20 + 0x108) + 0x28);
            x8 = local_b0;
            L_20327F8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_2032870;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_2032818;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = local_b0;
            L_2032818:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FactionBountyItem, bool>));
            if (x0 == 0) goto L_2032944;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportBountyBoards>b__41_0()));
            MEM64(MEM64(local_b0 + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(local_b0 + 0xB8) + 0x30), x0);
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoard));
            L_2032870:
            t6 = System.Linq.Enumerable.Where<object>(x21, x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FactionBountyItem, ModelFactionBountyBoardItem>));
            if (x0 == 0) goto L_2032934;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportBountyBoards>b__41_1()));
            t7 = System.Linq.Enumerable.Select<object, object>(t6, x0);
            t8 = System.Linq.Enumerable.ToList<object>(t7);
            if (x20 == 0) {
                x0 = t8;
                x1 = t8;
                goto L_203293C;
            }
            MEM64(x20 + 0x10) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t8);
            goto L_2032738;
            L_20328F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2032904:
            return;
            L_2032924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203292C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203293C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2032998;
            L_2032998:
            if (x1 != 1) {
                x19 = x0;
                goto L_20329D4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_2032904;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_20329D4:
            x20 = 0;
            goto L_20329E0;
            L_20329E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2032A00;
            _Unwind_Resume(x19);
            L_2032A00:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2032A0C Offset: 0x2032A0C
        private void ExportFactionAIs()
        {
            if ((*(0x3B0B56F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2032A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B56F) = 1;
            L_2032A80:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_2032B90;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(this.engine + 0x458));
            if (this.engine == 0) goto L_2032B90;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_2032B90;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_2032AF0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2032B64;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_2032B88;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x21 = *(0x3B0B1A0);
                goto L_2032B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            x21 = *(0x3B0B1A0);
            L_2032B1C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2032AF0;
            }
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, x20);
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionAI(this, MEM64(x20 + 0x1A0));
            if (t4 == 0) {
                x0 = t5;
                x1 = t5;
                goto L_2032B8C;
            }
            MEM64(t4 + 0xE0) = t5;
            IL2CPP_WRITE_BARRIER((t4 + 0xE0), t5);
            goto L_2032AF0;
            L_2032B64:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2032B70:
            return;
            L_2032B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2032B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2032BAC;
            L_2032BAC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2032BE0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_2032B70;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_2032BE0:
            x20 = 0;
            goto L_2032BEC;
            L_2032BEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2032C04;
            _Unwind_Resume(x19);
            L_2032C04:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2032C10 Offset: 0x2032C10
        private ModelFactionAI ExportFactionAI(FactionAIBase factionAI)
        {
            if ((*(0x3B0B570) & 1) != 0) {
                x0 = this;
                x1 = factionAI;
                x19 = this;
                x20 = factionAI;
                goto L_2032D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, ModelCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, ModelCargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelSector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionAI>b__43_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionAI>b__43_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B570) = 1;
            L_2032D60:
            if (factionAI == 0) goto L_20331D4;
            t1 = INDIRECT_CALL(MEM64(MEM64(factionAI) + 0x238))(factionAI, MEM64(MEM64(factionAI) + 0x240), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateFactionAIFromType.Create(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_20331D4;
            }
            MEM64(t2 + 0x10) = MEM64(factionAI + 0xB0);
            MEM64(t2 + 0x18) = MEM64(factionAI + 0xB8);
            MEM8(t2 + 0x20) = MEM8(factionAI + 0xC4);
            MEM64(t2 + 0x28) = MEM64(factionAI + 0x88);
            MEM32(t2 + 0x38) = MEM32(factionAI + 0xC0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, ModelSector>));
            if (x0 == 0) goto L_20331D4;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionAI>b__43_0()));
            t3 = System.Linq.Enumerable.Select<object, object>(MEM64(factionAI + 0xC8), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x21 = t2;
                x22 = t3;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_2032E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x21 = t2;
            x22 = t3;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_2032E24:
            if (MEM64(MEM64(x8 + 0xB8) + 0x38) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x38);
                goto L_2032E90;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<ModelSector, bool>));
                goto L_2032E4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<ModelSector, bool>));
            x8 = MEM64(x25);
            L_2032E4C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20331D4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x38), x0);
            x23 = x0;
            L_2032E90:
            t4 = System.Linq.Enumerable.Where<object>(x22, x23);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            MEM64(x21 + 0x40) = t5;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), t5);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(factionAI + 0xE0);
                goto L_2032EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(factionAI + 0xE0);
            L_2032EE4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_203302C;
            if (MEM64(factionAI + 0xE0) == 0) {
                x0 = t6;
                goto L_20331D4;
            }
            t7 = System.Linq.Enumerable.Any<int>(MEM64(MEM64(factionAI + 0xE0) + 0x20));
            if ((t7 & 1) == 0) goto L_203302C;
            if (MEM64(factionAI + 0xE0) == 0) {
                x0 = t7;
                goto L_20331D4;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<int, ModelUnit>));
            if (x0 == 0) goto L_20331D4;
            System.Func<int, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionAI>b__43_2()));
            t8 = System.Linq.Enumerable.Select<int, object>(MEM64(MEM64(factionAI + 0xE0) + 0x20), x0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t8;
                x8 = MEM64(x25);
                goto L_2032F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t8;
            x8 = MEM64(x25);
            L_2032F88:
            if (MEM64(MEM64(x8 + 0xB8) + 0x40) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x40);
                goto L_2032FF4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<ModelUnit, bool>));
                goto L_2032FB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<ModelUnit, bool>));
            x8 = MEM64(x25);
            L_2032FB0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20331D4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_3()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x40), x0);
            x23 = x0;
            L_2032FF4:
            t9 = System.Linq.Enumerable.Where<object>(x22, x23);
            t10 = System.Linq.Enumerable.ToList<object>(t9);
            MEM64(x21 + 0x48) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), t10);
            L_203302C:
            if (MEM8(MEM64(x21) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) goto L_2033154;
            if (MEM64((MEM64(MEM64(x21) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader)) goto L_2033154;
            if (MEM8(MEM64(factionAI) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader);
                goto L_20331D8;
            }
            if (MEM64((MEM64(MEM64(factionAI) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader)) {
                x1 = typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader);
                goto L_20331D8;
            }
            MEM8(x21 + 0x58) = MEM8(factionAI + 0x114);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x1 = typeof(Pixelfactor.IP.Engine.Factions.FactionAITrader);
                x22 = MEM64(factionAI + 0x118);
                goto L_20330B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = MEM64(factionAI + 0x118);
            L_20330B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x48);
                goto L_203311C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<CargoClass, ModelCargoClass>));
                goto L_20330D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<CargoClass, ModelCargoClass>));
            L_20330D8:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20331D4;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionAI>b__43_4()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x48), x0);
            x23 = x0;
            L_203311C:
            t11 = System.Linq.Enumerable.Select<object, Int32Enum>(x22, x23);
            t12 = System.Linq.Enumerable.ToList<Int32Enum>(t11);
            MEM64(x21 + 0x60) = t12;
            IL2CPP_WRITE_BARRIER((x21 + 0x60), t12);
            L_2033154:
            if (MEM64(factionAI + 0x60) == 0) goto L_20331B8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo));
            if (x0 == 0) goto L_20331D4;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionMercenaryHireInfo.ctor(x0);
            if (MEM64(factionAI + 0x60) == 0) goto L_20331D4;
            MEM64(x0 + 0x18) = MEM64(MEM64(factionAI + 0x60) + 0x18);
            t13 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(MEM64(factionAI + 0x60) + 0x10));
            MEM64(x0 + 0x10) = t13;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t13);
            MEM64(x21 + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), x0);
            L_20331B8:
            return x21;
            L_20331D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20331D8:
            il2cpp_helper_0xB0EE7C(factionAI);
        }

        // RVA: 0x20331E0 Offset: 0x20331E0
        private void ExportJobs()
        {
            if ((*(0x3B0B571) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_2033278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<MissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<MissionSpec, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportJobs>b__44_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B571) = 1;
            x19 = 0x3b0b000;
            L_2033278:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2033584;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Jobs(this.engine);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x19 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_20332AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x19 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_20332AC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x50) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x50);
                goto L_2033318;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<MissionSpec, bool>));
                goto L_20332D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<MissionSpec, bool>));
            x8 = MEM64(x23);
            L_20332D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2033584;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportJobs>b__44_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x50), x0);
            x21 = x0;
            L_2033318:
            t2 = System.Linq.Enumerable.Where<object>(x19, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_2033584;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
                x19 = t2;
                goto L_2033370;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_2033358:
            if (MEM64(x10 - 0x8) == x1) goto L_2033380;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033358;
            }
            L_2033370:
            il2cpp_helper_0xB00148(x19);
            goto L_203338C;
            L_2033380:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203338C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2033588;
            }
            x0 = t3;
            x19 = t3;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelJob>.Add()));
            L_20333C0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20333F0;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20333D8:
            if (MEM64(x10 - 0x8) == x1) goto L_2033400;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20333D8;
            }
            L_20333F0:
            il2cpp_helper_0xB00148(x19);
            goto L_203340C;
            L_2033400:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203340C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20334FC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_203344C;
            }
            x0 = t4;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2033434:
            if (MEM64(x10 - 0x8) == x1) goto L_203345C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033434;
            }
            L_203344C:
            il2cpp_helper_0xB00148(x19);
            goto L_2033468;
            L_203345C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033468:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_2033578;
            }
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(t5 + 0x50));
            if (t6 == 0) {
                x0 = t6;
                goto L_20333C0;
            }
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportJob(this, t5);
            if (MEM64(t6 + 0xA8) == 0) {
                x0 = t7;
                x1 = t7;
                goto L_203357C;
            }
            MEM32(MEM64(t6 + 0xA8) + 0x1C) = (MEM32(MEM64(t6 + 0xA8) + 0x1C) + 1);
            if (MEM64(MEM64(t6 + 0xA8) + 0x10) == 0) {
                x0 = t7;
                x1 = t7;
                goto L_2033580;
            }
            if (MEM64(MEM64(t6 + 0xA8) + 0x18) >= MEM32(MEM64(MEM64(t6 + 0xA8) + 0x10) + 0x18)) {
                x1 = t7;
                x21 = MEM64(t6 + 0xA8);
                x9 = MEM64(x26);
                goto L_20334E4;
            }
            MEM32(MEM64(t6 + 0xA8) + 0x18) = (MEM64(MEM64(t6 + 0xA8) + 0x18) + 1);
            MEM64((MEM64(MEM64(t6 + 0xA8) + 0x10) + MEM64(MEM64(t6 + 0xA8) + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(t6 + 0xA8) + 0x10) + MEM64(MEM64(t6 + 0xA8) + 0x18)) + 0x20), t7);
            goto L_20333C0;
            L_20334E4:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            goto L_20333C0;
            L_20334FC:
            x20 = 0;
            L_2033500:
            if (x19 == 0) goto L_203355C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2033534;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203351C:
            if (MEM64(x10 - 0x8) == x1) goto L_2033544;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203351C;
            }
            L_2033534:
            il2cpp_helper_0xB00148(x19);
            goto L_2033550;
            L_2033544:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033550:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203355C:
            if (x20 != 0) goto L_203358C;
            return;
            L_2033578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203357C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203358C:
            il2cpp_helper_0xAF5570(x20);
            goto L_20335AC;
            L_20335AC:
            if (x1 != 1) goto L_20335C4;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_2033500;
            L_20335C4:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_2033628;
            }
            x20 = 0;
            L_20335D0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2033600;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20335E8:
            if (MEM64(x10 - 0x8) == x1) goto L_2033610;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20335E8;
            }
            L_2033600:
            il2cpp_helper_0xB00148(x19);
            goto L_203361C;
            L_2033610:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203361C:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2033628:
            if (x20 != 0) goto L_2033634;
            _Unwind_Resume(x0);
            L_2033634:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_20335D0;
            goto L_2033628;
        }

        // RVA: 0x203364C Offset: 0x203364C
        private ModelJob ExportJob(MissionSpec missionSpec)
        {
            if ((*(0x3B0B572) & 1) != 0) {
                x0 = this;
                x1 = missionSpec;
                x19 = missionSpec;
                x21 = this;
                goto L_20336E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob));
            *(0x3B0B572) = 1;
            L_20336E0:
            if (missionSpec == 0) goto L_2033A18;
            t1 = INDIRECT_CALL(MEM64(MEM64(missionSpec) + 0x228))(missionSpec, MEM64(MEM64(missionSpec) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.CreateJobFromJobType.CreateJob(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2033A18;
            }
            MEM32(t2 + 0x10) = MEM32(missionSpec + 0x48);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(missionSpec + 0x18));
            MEM64(t2 + 0x28) = t3;
            IL2CPP_WRITE_BARRIER((t2 + 0x28), t3);
            MEM64(t2 + 0x18) = MEM64(missionSpec + 0x28);
            MEM64(t2 + 0x20) = MEM64(missionSpec + 0x40);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(missionSpec + 0x50));
            MEM64(t2 + 0x30) = t4;
            IL2CPP_WRITE_BARRIER((t2 + 0x30), t4);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob) + 0x12C)) {
                x20 = t2;
                x8 = MEM64(t2);
                x9 = MEM8(MEM64(t2) + 0x12C);
                goto L_2033790;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob)) {
                x20 = t2;
                goto L_203386C;
            }
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM8(MEM64(t2) + 0x12C);
            L_2033790:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob) + 0x12C)) goto L_20337BC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob)) goto L_2033908;
            L_20337BC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob) + 0x12C)) goto L_20337E8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob)) goto L_2033964;
            L_20337E8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) + 0x12C)) goto L_2033A04;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob)) goto L_2033A04;
            if (MEM8(MEM64(missionSpec) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec);
                goto L_2033A1C;
            }
            if (MEM64((MEM64(MEM64(missionSpec) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec);
                goto L_2033A1C;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetSpawnParams(this, MEM64(missionSpec + 0x60));
            if ((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) ? x20 : 0) == 0) {
                x0 = t5;
                goto L_2033A18;
            }
            MEM64((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) ? x20 : 0) + 0x38) = t5;
            x0 = ((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob) ? x20 : 0) + 0x38);
            x1 = t5;
            goto L_2033A00;
            L_203386C:
            if (MEM8(MEM64(missionSpec) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec);
                goto L_2033A1C;
            }
            if (MEM64((MEM64(MEM64(missionSpec) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec);
                goto L_2033A1C;
            }
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(missionSpec + 0x70));
            MEM64(x20 + 0x38) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t6);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(missionSpec + 0x68));
            MEM64(x20 + 0x40) = t7;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t7);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            if (x0 == 0) goto L_2033A18;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem.ctor(x0);
            if (MEM64(missionSpec + 0x60) == 0) {
                x21 = x0;
                goto L_20339D8;
            }
            x0 = MEM64(MEM64(missionSpec + 0x60) + 0x10);
            x21 = x0;
            goto L_20339DC;
            L_2033908:
            if (MEM8(MEM64(missionSpec) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec);
                goto L_2033A1C;
            }
            if (MEM64((MEM64(MEM64(missionSpec) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec);
                goto L_2033A1C;
            }
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(missionSpec + 0x68));
            MEM32(x20 + 0x38) = t8;
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(missionSpec + 0x60));
            MEM64(x20 + 0x40) = t9;
            x0 = (x20 + 0x40);
            x1 = t9;
            goto L_2033A00;
            L_2033964:
            if (MEM8(MEM64(missionSpec) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec);
                goto L_2033A1C;
            }
            if (MEM64((MEM64(MEM64(missionSpec) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec)) {
                x1 = typeof(Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec);
                goto L_2033A1C;
            }
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(missionSpec + 0x60));
            MEM32(x20 + 0x4C) = t10;
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(missionSpec + 0x68));
            MEM64(x20 + 0x38) = t11;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t11);
            MEM64((x20 + 0x38) + 0x8) = MEM64(missionSpec + 0x70);
            MEM32((x20 + 0x38) + 0x10) = MEM32(missionSpec + 0x78);
            goto L_2033A04;
            L_20339D8:
            x0 = 0;
            L_20339DC:
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(x0);
            MEM32(x21 + 0x10) = t12;
            if (MEM64(missionSpec + 0x60) == 0) {
                x8 = MEM64(missionSpec + 0x60);
                goto L_20339F0;
            }
            x8 = MEM32(MEM64(missionSpec + 0x60) + 0x18);
            L_20339F0:
            MEM32(x21 + 0x14) = x8;
            MEM64(x20 + 0x48) = x21;
            x0 = (x20 + 0x48);
            x1 = x21;
            L_2033A00:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_2033A04:
            return x20;
            L_2033A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033A1C:
            il2cpp_helper_0xB0EE7C(missionSpec);
        }

        // RVA: 0x2033A24 Offset: 0x2033A24
        private ModelFleetSpawnParams ExportFleetSpawnParams(FleetSpawnParams targetGroupParams)
        {
            if ((*(0x3B0B573) & 1) != 0) {
                x1 = targetGroupParams;
                x19 = this;
                x21 = targetGroupParams;
                goto L_2033A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetSpawnShipParams, ModelFleetSpawnParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFleetSpawnParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetSpawnShipParams, ModelFleetSpawnParamsItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawnParams>b__46_0()));
            *(0x3B0B573) = 1;
            L_2033A98:
            if (targetGroupParams == 0) goto L_2033C2C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams));
            if (x0 == 0) goto L_2033C48;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams.ctor(x0);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(targetGroupParams + 0x58));
            MEM64(x0 + 0x58) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x58), t1);
            MEM64(x0 + 0x48) = MEM64(targetGroupParams + 0x48);
            MEM32(x0 + 0x50) = MEM32(targetGroupParams + 0x50);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(targetGroupParams + 0x40));
            MEM64(x0 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x22 = MEM64(targetGroupParams + 0x18);
                goto L_2033B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x22 = MEM64(targetGroupParams + 0x18);
            L_2033B20:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x1 = 0;
                goto L_2033B4C;
            }
            if (MEM64(targetGroupParams + 0x18) == 0) {
                x0 = MEM64(targetGroupParams + 0x18);
                x1 = 0;
                goto L_2033C48;
            }
            t4 = UnityEngine.Object.get_name(MEM64(targetGroupParams + 0x18));
            x1 = t4;
            L_2033B4C:
            MEM64(x20 + 0x18) = x1;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), x1);
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(targetGroupParams + 0x10));
            MEM64(x20 + 0x10) = t5;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t5);
            MEM64(x20 + 0x30) = MEM64(targetGroupParams + 0x30);
            IL2CPP_WRITE_BARRIER((x20 + 0x30), MEM64(targetGroupParams + 0x30));
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(targetGroupParams + 0x28));
            MEM64(x20 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t6);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(targetGroupParams + 0x20));
            MEM64(x20 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t7);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FleetSpawnShipParams, ModelFleetSpawnParamsItem>));
            if (x0 == 0) goto L_2033C48;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetSpawnParams>b__46_0()));
            t8 = System.Linq.Enumerable.Select<object, object>(MEM64(targetGroupParams + 0x38), x0);
            t9 = System.Linq.Enumerable.ToList<object>(t8);
            MEM64(x20 + 0x38) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t9);
            goto L_2033C30;
            L_2033C2C:
            x20 = 0;
            L_2033C30:
            return x20;
            L_2033C48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2033C4C Offset: 0x2033C4C
        private void ExportPeople()
        {
            if ((*(0x3B0B574) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_2033CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B574) = 1;
            x19 = 0x3b0b000;
            L_2033CC4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2033F84;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_People(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_2033F84;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
                x19 = t1;
                goto L_2033D14;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<Person>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2033CFC:
            if (MEM64(x10 - 0x8) == x1) goto L_2033D24;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033CFC;
            }
            L_2033D14:
            il2cpp_helper_0xB00148(x19);
            goto L_2033D30;
            L_2033D24:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033D30:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_2033F88;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Person>));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x3b07000;
            L_2033D74:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2033DA4;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2033D8C:
            if (MEM64(x10 - 0x8) == x1) goto L_2033DB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033D8C;
            }
            L_2033DA4:
            il2cpp_helper_0xB00148(x19);
            goto L_2033DC0;
            L_2033DB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033DC0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2033EF4;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2033E00;
            }
            x0 = t3;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2033DE8:
            if (MEM64(x10 - 0x8) == x1) goto L_2033E10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033DE8;
            }
            L_2033E00:
            il2cpp_helper_0xB00148(x19);
            goto L_2033E1C;
            L_2033E10:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033E1C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t4;
                goto L_2033E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t4;
            L_2033E3C:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2033D74;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_2033F74;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x88);
                goto L_2033E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(x22 + 0x88);
            L_2033E68:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) != 0) goto L_2033ED8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2033E8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2033E8C:
            if (MEM8(x28 + 0xB16) != 0) goto L_2033EA0;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x29;
            L_2033EA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2033EB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2033EB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2033F78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2033F80;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A8) == 0) goto L_2033F7C;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A8) + 0x19) == 0) goto L_2033D74;
            L_2033ED8:
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPerson(this, x22);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelPerson(this, t7);
            goto L_2033D74;
            L_2033EF4:
            x21 = 0;
            L_2033EF8:
            if (x19 == 0) goto L_2033F54;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2033F2C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2033F14:
            if (MEM64(x10 - 0x8) == x1) goto L_2033F3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2033F14;
            }
            L_2033F2C:
            il2cpp_helper_0xB00148(x19);
            goto L_2033F48;
            L_2033F3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2033F48:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2033F54:
            if (x21 != 0) goto L_2033F8C;
            return;
            L_2033F74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2033F8C:
            il2cpp_helper_0xAF5570(x21);
            goto L_2033FCC;
            L_2033FCC:
            if (x1 != 1) {
                x20 = x0;
                goto L_2033FEC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x21 = MEM64(t9);
            goto L_2033EF8;
            L_2033FEC:
            if (x19 == 0) {
                x21 = 0;
                goto L_203404C;
            }
            x21 = 0;
            L_2033FF4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2034024;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203400C:
            if (MEM64(x10 - 0x8) == x1) goto L_2034034;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203400C;
            }
            L_2034024:
            il2cpp_helper_0xB00148(x19);
            goto L_2034040;
            L_2034034:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2034040:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203404C:
            if (x21 != 0) goto L_2034058;
            _Unwind_Resume(x20);
            L_2034058:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_2033FF4;
            }
            x20 = x0;
            goto L_203404C;
        }

        // RVA: 0x203452C Offset: 0x203452C
        private void ExportDialogOwners()
        {
            if ((*(0x3B0B575) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20345AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogBase>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection<int, DialogBase>.GetEnumerator()));
            *(0x3B0B575) = 1;
            L_20345AC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_203471C;
            if (MEM64(this.engine + 0x678) == 0) goto L_203471C;
            if (MEM64(MEM64(this.engine + 0x678) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x678) + 0xC8);
                goto L_203471C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.get_Values(MEM64(MEM64(this.engine + 0x678) + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_203471C;
            }
            t2 = System.Collections.Generic.Dictionary.ValueCollection<int, object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2034624:
            t3 = System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20346EC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_2034648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = 0x3b0b000;
            L_2034648:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2034624;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2034710;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x30);
                goto L_2034674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x30);
            L_2034674:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_2034624;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(x20 + 0x38));
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialog(this, 0);
            if (MEM64(x20 + 0x30) == 0) {
                x0 = t6;
                goto L_2034714;
            }
            local_0 = 0;
            System.Nullable<int>.ctor(sp, MEM32(MEM64(x20 + 0x30) + 0xBC));
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, 0);
            if (t6 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_2034718;
            }
            MEM64(t6 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((t6 + 0x30), t7);
            goto L_2034624;
            L_20346EC:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x20));
            L_20346F8:
            return;
            L_2034710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2034714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2034718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203471C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203474C;
            L_203474C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2034784;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20346F8;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_2034784:
            x20 = 0;
            goto L_2034790;
            L_2034790:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20347A8;
            _Unwind_Resume(x19);
            L_20347A8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2034448 Offset: 0x2034448
        private void AddModelPerson(ModelPerson modelPerson)
        {
            if ((*(0x3B0B576) & 1) != 0) {
                x0 = this;
                x1 = modelPerson;
                x19 = modelPerson;
                x20 = this;
                goto L_2034484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPerson>.Add()));
            *(0x3B0B576) = 1;
            L_2034484:
            if (modelPerson == 0) goto L_2034528;
            if (this.peopleById == 0) {
                x0 = this.peopleById;
                goto L_2034528;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.peopleById, MEM32(modelPerson + 0x20), modelPerson);
            if (this.savedGame == 0) goto L_2034528;
            if (MEM64(this.savedGame + 0x20) == 0) {
                x0 = MEM64(this.savedGame + 0x20);
                goto L_2034528;
            }
            MEM32(MEM64(this.savedGame + 0x20) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x20) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x20);
                goto L_2034528;
            }
            if (MEM64(MEM64(this.savedGame + 0x20) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x20) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelPerson>.Add());
                goto L_203450C;
            }
            MEM32(MEM64(this.savedGame + 0x20) + 0x18) = (MEM64(MEM64(this.savedGame + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x20) + 0x10) + MEM64(MEM64(this.savedGame + 0x20) + 0x18)) + 0x20) = modelPerson;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x20) + 0x10) + MEM64(MEM64(this.savedGame + 0x20) + 0x18)) + 0x20), modelPerson); // tail call
            return;
            L_203450C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x20) + 0x10) + MEM64(MEM64(this.savedGame + 0x20) + 0x18)) + 0x20), modelPerson); // tail call
            return;
            L_2034528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20348F4 Offset: 0x20348F4
        private void AddModelDialog(ModelDialog modelDialog)
        {
            if ((*(0x3B0B577) & 1) != 0) {
                x0 = this;
                x1 = modelDialog;
                x19 = modelDialog;
                x20 = this;
                goto L_2034930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialog>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialog>.Add()));
            *(0x3B0B577) = 1;
            L_2034930:
            if (modelDialog == 0) goto L_20349D4;
            if (this.dialogById == 0) {
                x0 = this.dialogById;
                goto L_20349D4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogById, MEM32(modelDialog + 0x20), modelDialog);
            if (this.savedGame == 0) goto L_20349D4;
            if (MEM64(this.savedGame + 0xC0) == 0) {
                x0 = MEM64(this.savedGame + 0xC0);
                goto L_20349D4;
            }
            MEM32(MEM64(this.savedGame + 0xC0) + 0x1C) = (MEM32(MEM64(this.savedGame + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0xC0) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0xC0);
                goto L_20349D4;
            }
            if (MEM64(MEM64(this.savedGame + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0xC0) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelDialog>.Add());
                goto L_20349B8;
            }
            MEM32(MEM64(this.savedGame + 0xC0) + 0x18) = (MEM64(MEM64(this.savedGame + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0xC0) + 0x10) + MEM64(MEM64(this.savedGame + 0xC0) + 0x18)) + 0x20) = modelDialog;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0xC0) + 0x10) + MEM64(MEM64(this.savedGame + 0xC0) + 0x18)) + 0x20), modelDialog); // tail call
            return;
            L_20349B8:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0xC0) + 0x10) + MEM64(MEM64(this.savedGame + 0xC0) + 0x18)) + 0x20), modelDialog); // tail call
            return;
            L_20349D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20349D8 Offset: 0x20349D8
        private void ExportTriggerGroups()
        {
            if ((*(0x3B0B578) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2034A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, TriggerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, TriggerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, TriggerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.Enumerator<int, TriggerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<int, TriggerGroup>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B578) = 1;
            L_2034A80:
            local_60 = 0;
            local_30 = 0;
            local_38 = 0;
            local_40 = f0;
            local_48 = f0;
            local_28 = 0;
            if (this.engine == 0) goto L_2034BF4;
            if (MEM64(this.engine + 0xA8) == 0) {
                x0 = MEM64(this.engine + 0xA8);
                goto L_2034BF4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.GetEnumerator(MEM64(this.engine + 0xA8));
            local_40 = local_0;
            local_48 = local_8;
            local_60 = local_20;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, TriggerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelTriggerGroup>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelTriggerGroup>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary.Enumerator<int, TriggerGroup>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_2034AF8:
            t2 = System.Collections.Generic.Dictionary.Enumerator<int, object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2034B48;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_2034B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x20 = 0x3b0b000;
            L_2034B1C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2034AF8;
            }
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTriggerGroup(t3, x20);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelTriggerGroup(this, t4);
            goto L_2034AF8;
            L_2034B48:
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x40));
            L_2034B54:
            if (this.savedGame == 0) goto L_2034BF4;
            if (MEM64(this.savedGame + 0x88) == 0) {
                x0 = MEM64(this.savedGame + 0x88);
                goto L_2034BF4;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.savedGame + 0x88));
            x0 = t5;
            L_2034B70:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x28));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2034BC4;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_2034BEC;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2034BF0;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetTriggerGroupById(this.engine, MEM32(x20 + 0x10));
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTriggerGroupTriggers(this, t7, x20);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTriggerGroupActions(this, t7, x20);
            x21 = t7;
            goto L_2034B70;
            L_2034BC4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x28));
            L_2034BD0:
            return;
            L_2034BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2034BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2034BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2034C1C;
            L_2034C1C:
            if (x1 != 1) {
                x20 = x0;
                goto L_2034C50;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x28));
            if (MEM64(t8) == 0) goto L_2034BD0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_2034C50:
            x19 = 0;
            goto L_2034C5C;
            L_2034C5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x28));
            if (x19 == 0) goto L_2034CC8;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x20 = x0;
                x25 = x21;
                goto L_2034CAC;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) {
                x21 = MEM64(t10);
                goto L_2034B54;
            }
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            x25 = x21;
            L_2034CAC:
            x21 = 0;
            goto L_2034CB8;
            L_2034CB8:
            System.Collections.Generic.Dictionary.Enumerator<int, object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_2034CD0;
            L_2034CC8:
            _Unwind_Resume(x20);
            L_2034CD0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2034D90 Offset: 0x2034D90
        private void AddModelTriggerGroup(ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B579) & 1) != 0) {
                x0 = this;
                x1 = modelTriggerGroup;
                x19 = modelTriggerGroup;
                x20 = this;
                goto L_2034DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add()));
            *(0x3B0B579) = 1;
            L_2034DCC:
            if (modelTriggerGroup == 0) goto L_2034E70;
            if (this.triggerGroupsById == 0) {
                x0 = this.triggerGroupsById;
                goto L_2034E70;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.triggerGroupsById, MEM32(modelTriggerGroup + 0x10), modelTriggerGroup);
            if (this.savedGame == 0) goto L_2034E70;
            if (MEM64(this.savedGame + 0x88) == 0) {
                x0 = MEM64(this.savedGame + 0x88);
                goto L_2034E70;
            }
            MEM32(MEM64(this.savedGame + 0x88) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x88) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x88) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x88);
                goto L_2034E70;
            }
            if (MEM64(MEM64(this.savedGame + 0x88) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x88) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelTriggerGroup>.Add());
                goto L_2034E54;
            }
            MEM32(MEM64(this.savedGame + 0x88) + 0x18) = (MEM64(MEM64(this.savedGame + 0x88) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x88) + 0x10) + MEM64(MEM64(this.savedGame + 0x88) + 0x18)) + 0x20) = modelTriggerGroup;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x88) + 0x10) + MEM64(MEM64(this.savedGame + 0x88) + 0x18)) + 0x20), modelTriggerGroup); // tail call
            return;
            L_2034E54:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x88) + 0x10) + MEM64(MEM64(this.savedGame + 0x88) + 0x18)) + 0x20), modelTriggerGroup); // tail call
            return;
            L_2034E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2034CDC Offset: 0x2034CDC
        private ModelTriggerGroup ExportTriggerGroup(TriggerGroup triggerGroup)
        {
            if ((*(0x3B0B57A) & 1) != 0) {
                x1 = triggerGroup;
                x19 = triggerGroup;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
                goto L_2034D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            *(0x3B0B57A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup));
            L_2034D10:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2034D8C;
            Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTriggerGroup.ctor(x0);
            if (triggerGroup == 0) goto L_2034D8C;
            MEM32(x0 + 0x10) = MEM32(triggerGroup + 0x40);
            MEM32(x0 + 0x14) = MEM32(triggerGroup + 0x28);
            MEM8(x0 + 0x18) = MEM8(triggerGroup + 0x2C);
            t1 = UnityEngine.Component.get_gameObject(triggerGroup);
            if (t1 == 0) {
                x0 = t1;
                goto L_2034D8C;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            MEM8(x0 + 0x19) = (t2 & 1);
            MEM64(x0 + 0x20) = MEM64(triggerGroup + 0x30);
            MEM64(x0 + 0x28) = MEM64(triggerGroup + 0x48);
            MEM32(x0 + 0x30) = MEM32(triggerGroup + 0x50);
            return x0;
            L_2034D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2034E74 Offset: 0x2034E74
        private void ExportTriggerGroupTriggers(TriggerGroup triggerGroup, ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B57B) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = triggerGroup;
                x2 = modelTriggerGroup;
                x20 = modelTriggerGroup;
                x21 = this;
                goto L_2034EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<TriggerBase>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<TriggerBase>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            *(0x3B0B57B) = 1;
            L_2034EEC:
            if (triggerGroup == 0) goto L_2035200;
            if (MEM64(triggerGroup + 0x38) == 0) {
                x19 = MEM64(triggerGroup + 0x38);
                goto L_2035200;
            }
            if (MEM16(MEM64(MEM64(triggerGroup + 0x38)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<TriggerBase>);
                x19 = MEM64(triggerGroup + 0x38);
                goto L_2034F30;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<TriggerBase>);
            x10 = (MEM64(MEM64(MEM64(triggerGroup + 0x38)) + 0xB0) + 8);
            x19 = MEM64(triggerGroup + 0x38);
            x8 = MEM64(MEM64(triggerGroup + 0x38));
            x9 = MEM16(MEM64(MEM64(triggerGroup + 0x38)) + 0x12A);
            L_2034F18:
            if (MEM64(x10 - 0x8) == x1) goto L_2034F40;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2034F18;
            }
            L_2034F30:
            il2cpp_helper_0xB00148(x19);
            goto L_2034F4C;
            L_2034F40:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2034F4C:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x27 = &slot(typeof(System.IDisposable));
                goto L_203522C;
            }
            x0 = t1;
            x19 = t1;
            x26 = &slot(methodof(System.Collections.Generic.List<ModelTrigger>.Add()));
            x27 = &slot(typeof(System.IDisposable));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_2034FA0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_2034FD0;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2034FB8:
            if (MEM64(x10 - 0x8) == x1) goto L_2034FE0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2034FB8;
            }
            L_2034FD0:
            il2cpp_helper_0xB00148(x19);
            goto L_2034FEC;
            L_2034FE0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2034FEC:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_203517C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_203502C;
            }
            x0 = t2;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2035014:
            if (MEM64(x10 - 0x8) == x1) goto L_203503C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2035014;
            }
            L_203502C:
            il2cpp_helper_0xB00148(x19);
            goto L_2035048;
            L_203503C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2035048:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTrigger(this, t3);
            if (modelTriggerGroup == 0) {
                x0 = t4;
                x1 = t4;
                goto L_20350C8;
            }
            if (MEM64(modelTriggerGroup + 0x38) == 0) {
                x0 = MEM64(modelTriggerGroup + 0x38);
                x1 = t4;
                goto L_20350D0;
            }
            MEM32(MEM64(modelTriggerGroup + 0x38) + 0x1C) = (MEM32(MEM64(modelTriggerGroup + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(modelTriggerGroup + 0x38) + 0x10) == 0) {
                x0 = MEM64(modelTriggerGroup + 0x38);
                x1 = t4;
                goto L_20350D8;
            }
            if (MEM64(MEM64(modelTriggerGroup + 0x38) + 0x18) >= MEM32(MEM64(MEM64(modelTriggerGroup + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(modelTriggerGroup + 0x38);
                x1 = t4;
                x9 = MEM64(x26);
                goto L_20350B4;
            }
            MEM32(MEM64(modelTriggerGroup + 0x38) + 0x18) = (MEM64(MEM64(modelTriggerGroup + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(modelTriggerGroup + 0x38) + 0x10) + MEM64(MEM64(modelTriggerGroup + 0x38) + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(modelTriggerGroup + 0x38) + 0x10) + MEM64(MEM64(modelTriggerGroup + 0x38) + 0x18)) + 0x20), t4);
            goto L_2034FA0;
            L_20350B4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_2034FA0;
            L_20350C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035200;
            L_20350D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035200;
            L_20350D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035200;
            L_203517C:
            x20 = 0;
            L_2035180:
            if (x19 == 0) goto L_20351DC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20351B4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203519C:
            if (MEM64(x10 - 0x8) == x1) goto L_20351C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203519C;
            }
            L_20351B4:
            il2cpp_helper_0xB00148(x19);
            goto L_20351D0;
            L_20351C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20351D0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20351DC:
            if (x20 != 0) goto L_2035230;
            return;
            L_2035200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t6 = __cxa_allocate_exception(8);
            MEM64(t6) = MEM64(local_0);
            t7 = __cxa_throw(t6);
            IL2CPP_THROW_NULL_REFERENCE(t7);
            L_203522C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2035230:
            il2cpp_helper_0xAF5570(x20);
            goto L_2035268;
            L_2035268:
            local_0 = x0;
            if (x1 != 1) goto L_2035288;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_2035180;
            L_2035288:
            if (x19 == 0) {
                x20 = 0;
                goto L_20352E8;
            }
            x20 = 0;
            L_2035290:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_20352C0;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_20352A8:
            if (MEM64(x10 - 0x8) == x1) goto L_20352D0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20352A8;
            }
            L_20352C0:
            il2cpp_helper_0xB00148(x19);
            goto L_20352DC;
            L_20352D0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20352DC:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20352E8:
            if (x20 != 0) goto L_20352F4;
            _Unwind_Resume(x0);
            L_20352F4:
            il2cpp_helper_0xAF5570(x20);
            local_0 = x0;
            if (x19 != 0) goto L_2035290;
            goto L_20352E8;
        }

        // RVA: 0x203530C Offset: 0x203530C
        private void ExportTriggerGroupActions(TriggerGroup triggerGroup, ModelTriggerGroup modelTriggerGroup)
        {
            if ((*(0x3B0B57C) & 1) != 0) {
                x0 = this;
                x1 = triggerGroup;
                x19 = modelTriggerGroup;
                x2 = modelTriggerGroup;
                x20 = this;
                x21 = triggerGroup;
                goto L_2035354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            *(0x3B0B57C) = 1;
            L_2035354:
            if (triggerGroup == 0) goto L_2035504;
            t1 = Pixelfactor.IP.Engine.Triggers.TriggerGroup.GetActions(triggerGroup);
            if (t1 == 0) {
                x0 = t1;
                goto L_2035504;
            }
            if (MEM64(t1 + 0x18) < 1) goto L_20354E0;
            x0 = t1;
            x21 = t1;
            x27 = 0;
            x28 = &slot(methodof(System.Collections.Generic.List<ModelAction>.Add()));
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_20353A8:
            if (x27 >= x8) goto L_2035500;
            if (modelTriggerGroup == 0) goto L_2035434;
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportAction(this, MEM64(x29[x27]));
            if (MEM64(modelTriggerGroup + 0x40) == 0) {
                x0 = t2;
                x1 = t2;
                x26 = MEM64(modelTriggerGroup + 0x40);
                goto L_203543C;
            }
            MEM32(MEM64(modelTriggerGroup + 0x40) + 0x1C) = (MEM32(MEM64(modelTriggerGroup + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(modelTriggerGroup + 0x40) + 0x10) == 0) {
                x0 = t2;
                x1 = t2;
                x26 = MEM64(modelTriggerGroup + 0x40);
                goto L_2035444;
            }
            if (MEM64(MEM64(modelTriggerGroup + 0x40) + 0x18) >= MEM32(MEM64(MEM64(modelTriggerGroup + 0x40) + 0x10) + 0x18)) {
                x1 = t2;
                x26 = MEM64(modelTriggerGroup + 0x40);
                x9 = MEM64(x28);
                goto L_203540C;
            }
            MEM32(MEM64(modelTriggerGroup + 0x40) + 0x18) = (MEM64(MEM64(modelTriggerGroup + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(modelTriggerGroup + 0x40) + 0x10) + MEM64(MEM64(modelTriggerGroup + 0x40) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(modelTriggerGroup + 0x40) + 0x10) + MEM64(MEM64(modelTriggerGroup + 0x40) + 0x18)) + 0x20), t2);
            x26 = MEM64(modelTriggerGroup + 0x40);
            goto L_2035420;
            L_203540C:
            System.Collections.Generic.List<object>.AddWithResize(x26, x1);
            L_2035420:
            if ((x27 + 1) < MEM32(x21 + 0x18)) {
                x27 = (x27 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_20353A8;
            }
            goto L_20354E0;
            L_2035434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035504;
            L_203543C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035504;
            L_2035444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035504;
            L_20354E0:
            return;
            L_2035500:
            il2cpp_helper_0xB0EBC8(x0);
            L_2035504:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t3 = __cxa_allocate_exception(8);
            MEM64(t3) = MEM64(x26);
            t4 = __cxa_throw(t3);
            L_203552C:
            __cxa_end_catch(x0);
            t5 = _Unwind_Resume(x0);
            il2cpp_helper_0x8B290C(t5);
        }

        // RVA: 0x2035540 Offset: 0x2035540
        private ModelTrigger ExportTrigger(TriggerBase trigger)
        {
            if (trigger == 0) {
                x0 = this;
                x1 = trigger;
                goto L_203559C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(trigger) + 0x178))(trigger, MEM64(MEM64(trigger) + 0x180), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Triggers.TriggerUtils.CreateModelTrigger(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_203559C;
            }
            MEM8(t2 + 0x10) = MEM8(trigger + 0x18);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTriggerData(this, trigger, t2);
            return t2;
            L_203559C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20355F4 Offset: 0x20355F4
        private void ExportTriggerData(TriggerBase triggerBase, ModelTrigger modelTrigger)
        {
            if ((*(0x3B0B57D) & 1) != 0) {
                x0 = this;
                x1 = triggerBase;
                x19 = modelTrigger;
                x2 = modelTrigger;
                x20 = triggerBase;
                x21 = this;
                goto L_2035698;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_OptionConfirmed));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_CurrentHudTarget));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_IsPilotting));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Scenario_TimeElapsed));
            IL2CPP_RUNTIME_CLASS_INIT("Unknown trigger type - trigger data will not be exported: " /* string literal */);
            *(0x3B0B57D) = 1;
            L_2035698:
            if (triggerBase == 0) {
                x8 = &slot("Unknown trigger type - trigger data will not be exported: " /* string literal */);
                goto L_2035774;
            }
            if (MEM8(MEM64(triggerBase) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_IsPilotting) + 0x12C)) {
                x10 = MEM8(MEM64(triggerBase) + 0x12C);
                x8 = &slot("Unknown trigger type - trigger data will not be exported: " /* string literal */);
                x9 = MEM64(triggerBase);
                goto L_20356D8;
            }
            if (MEM64((MEM64(MEM64(triggerBase) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_IsPilotting) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_IsPilotting)) goto L_20357C0;
            x10 = MEM8(MEM64(triggerBase) + 0x12C);
            x8 = &slot("Unknown trigger type - trigger data will not be exported: " /* string literal */);
            x9 = MEM64(triggerBase);
            L_20356D8:
            if (x10 < MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_CurrentHudTarget) + 0x12C)) goto L_2035704;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_CurrentHudTarget) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Player_CurrentHudTarget)) goto L_2035804;
            L_2035704:
            if (x10 < MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Scenario_TimeElapsed) + 0x12C)) goto L_2035730;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Scenario_TimeElapsed)) goto L_2035820;
            L_2035730:
            if (x10 < MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_OptionConfirmed) + 0x12C)) goto L_203575C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_OptionConfirmed) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Triggers.Trigger_Dialog_OptionConfirmed)) goto L_2035870;
            L_203575C:
            t1 = INDIRECT_CALL(MEM64(x9 + 0x168))(triggerBase, MEM64(x9 + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t1;
            x19 = MEM64(x8);
            goto L_203577C;
            L_2035774:
            x1 = 0;
            x19 = MEM64(x8);
            L_203577C:
            t2 = System.String.Concat(x19, x1);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t2;
                goto L_20357A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t2;
            L_20357A8:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_20357C0:
            if (x19 == 0) goto L_20358DC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_20358D4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_IsPilotting);
                goto L_20358D4;
            }
            MEM8(x19 + 0x11) = MEM8(x20 + 0x28);
            goto L_2035860;
            L_2035804:
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x20 + 0x28));
            if (x19 == 0) {
                x0 = t3;
                goto L_20358DC;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Player_CurrentHudTarget));
            goto L_2035888;
            L_2035820:
            if (x19 == 0) goto L_20358DC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_20358D4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Scenario_TimeElapsed);
                goto L_20358D4;
            }
            MEM32(x19 + 0x14) = MEM32(x20 + 0x38);
            L_2035860:
            return;
            L_2035870:
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialogOption(this, MEM64(x20 + 0x30));
            if (x19 == 0) {
                x0 = t4;
                goto L_20358DC;
            }
            x0 = t4;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Triggers.ModelTrigger_Dialog_OptionConfirmed));
            L_2035888:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_20358D4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_20358D4;
            }
            MEM64(x19 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), x0); // tail call
            return;
            L_20358D4:
            il2cpp_helper_0xB0EE7C(x19);
            L_20358DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20355A0 Offset: 0x20355A0
        private ModelAction ExportAction(EngineAction action)
        {
            if (action == 0) {
                x0 = this;
                x1 = action;
                goto L_20355F0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(action) + 0x178))(action, MEM64(MEM64(action) + 0x180), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.Actions.ActionUtils.CreateModelAction(t1);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportActionData(this, action, t2);
            return t2;
            L_20355F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2035960 Offset: 0x2035960
        private void ExportActionData(EngineAction engineAction, ModelAction modelAction)
        {
            if ((*(0x3B0B57E) & 1) != 0) {
                x0 = this;
                x1 = engineAction;
                x19 = modelAction;
                x2 = modelAction;
                x20 = engineAction;
                x21 = this;
                goto L_2035A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionObjective>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionStage>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMissionStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B57E) = 1;
            L_2035A9C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (engineAction == 0) goto L_2035CFC;
            if (MEM8(MEM64(engineAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessageSimple) + 0x12C)) {
                x8 = MEM64(engineAction);
                x9 = MEM8(MEM64(engineAction) + 0x12C);
                goto L_2035ADC;
            }
            if (MEM64((MEM64(MEM64(engineAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessageSimple) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessageSimple)) goto L_2035C08;
            x8 = MEM64(engineAction);
            x9 = MEM8(MEM64(engineAction) + 0x12C);
            L_2035ADC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessage) + 0x12C)) goto L_2035B08;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessage) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Player_NewMessage)) goto L_2035C88;
            L_2035B08:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_Activate) + 0x12C)) goto L_2035B34;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_Activate)) goto L_2035CA4;
            L_2035B34:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ChangeStage) + 0x12C)) goto L_2035B60;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ChangeStage) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ChangeStage)) goto L_2035D14;
            L_2035B60:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ActivateObjective) + 0x12C)) goto L_2035B8C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ActivateObjective) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_ActivateObjective)) goto L_2035DB4;
            L_2035B8C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_CompleteObjective) + 0x12C)) goto L_2035BB8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_CompleteObjective) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_Mission_CompleteObjective)) goto L_2035F54;
            L_2035BB8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) + 0x12C)) goto L_2035CFC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate)) goto L_2035CFC;
            if ((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) ? engineAction : 0) == 0) goto L_2035FE8;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelTriggerGroup(this, MEM64((MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.EngineActions.Action_TriggerGroup_Activate) ? engineAction : 0) + 0x20));
            if (modelAction == 0) {
                x0 = t1;
                goto L_2035FE8;
            }
            x0 = t1;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_TriggerGroup_Activate));
            goto L_2035CBC;
            L_2035C08:
            if (modelAction == 0) goto L_2035FE8;
            if (MEM8(MEM64(modelAction) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_2035FC8;
            }
            if (MEM64((MEM64(MEM64(modelAction) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessageSimple);
                goto L_2035FC8;
            }
            MEM8(modelAction + 0x10) = MEM8(engineAction + 0x18);
            MEM64(modelAction + 0x18) = MEM64(engineAction + 0x20);
            IL2CPP_WRITE_BARRIER((modelAction + 0x18), MEM64(engineAction + 0x20));
            MEM64(modelAction + 0x30) = MEM64(engineAction + 0x38);
            IL2CPP_WRITE_BARRIER((modelAction + 0x30), MEM64(engineAction + 0x38));
            MEM64(modelAction + 0x28) = MEM64(engineAction + 0x30);
            IL2CPP_WRITE_BARRIER((modelAction + 0x28), MEM64(engineAction + 0x30));
            MEM64(modelAction + 0x20) = MEM64(engineAction + 0x28);
            x1 = MEM64(engineAction + 0x28);
            x19 = (modelAction + 0x20);
            L_2035C80:
            x0 = x19;
            goto L_2035CF8;
            L_2035C88:
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerMessage(this, MEM64(engineAction + 0x20));
            if (x19 == 0) {
                x0 = t2;
                goto L_2035FE8;
            }
            x0 = t2;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Player_NewMessage));
            goto L_2035CBC;
            L_2035CA4:
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMission(this, MEM64(engineAction + 0x18));
            if (x19 == 0) {
                x0 = t3;
                goto L_2035FE8;
            }
            x0 = t3;
            x10 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_Activate));
            L_2035CBC:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x10) + 0x12C)) {
                x1 = MEM64(x10);
                goto L_2035FC8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x10) + 0x12C)) - 0x8) != MEM64(x10)) {
                x1 = MEM64(x10);
                goto L_2035FC8;
            }
            MEM64(x19 + 0x10) = x0;
            x0 = (x19 + 0x10);
            x1 = x0;
            L_2035CF8:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_2035CFC:
            return;
            L_2035D14:
            if (x19 == 0) goto L_2035D4C;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_2035FC8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ChangeStage);
                goto L_2035FC8;
            }
            L_2035D4C:
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMission(this, MEM64(engineAction + 0x18));
            if (t4 == 0) goto L_2035CFC;
            if (MEM64(engineAction + 0x18) == 0) {
                x0 = t4;
                goto L_2035FE8;
            }
            if (MEM64(MEM64(engineAction + 0x18) + 0x68) == 0) {
                x0 = MEM64(MEM64(engineAction + 0x18) + 0x68);
                x21 = t4;
                goto L_2035FE8;
            }
            t5 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(engineAction + 0x18) + 0x68), MEM64(engineAction + 0x20));
            if (((t5 >> 31) & 1) != 0) goto L_2035CFC;
            if (MEM64(t4 + 0x60) == 0) {
                x0 = MEM64(t4 + 0x60);
                x1 = t5;
                x21 = t4;
                goto L_2035FE8;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(t4 + 0x60), t5);
            if (x19 == 0) {
                x0 = t6;
                x21 = t4;
                goto L_2035FE8;
            }
            MEM64(x19 + 0x10) = t6;
            x1 = t6;
            x19 = (x19 + 0x10);
            goto L_2035C80;
            L_2035DB4:
            if (x19 == 0) goto L_2035DEC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_2035FC8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
                goto L_2035FC8;
            }
            x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_ActivateObjective);
            L_2035DEC:
            if (MEM64(engineAction + 0x20) == 0) {
                x0 = MEM64(engineAction + 0x20);
                goto L_2035FE8;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engineAction + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t7;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissionObjective>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelMissionObjective>.Add()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2035E38:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2035EC0;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMissionObjective(x21, local_18);
            if (t9 == 0) {
                x0 = t9;
                goto L_2035E38;
            }
            if (x19 == 0) {
                x0 = t9;
                x1 = t9;
                goto L_2035FD4;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t9;
                goto L_2035FD8;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t9;
                goto L_2035FD0;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t9;
                x9 = MEM64(x24);
                goto L_2035EAC;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20), t9);
            goto L_2035E38;
            L_2035EAC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_2035E38;
            L_2035EC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2035ECC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(engineAction + 0x18);
                goto L_2035EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(engineAction + 0x18);
            L_2035EE0:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_2035CFC;
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMissionObjective(x21, MEM64(engineAction + 0x18));
            if (t11 == 0) goto L_2035CFC;
            if (x19 == 0) {
                x0 = t11;
                goto L_2035FE8;
            }
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t11;
                goto L_2035FE8;
            }
            MEM32(MEM64(x19 + 0x10) + 0x1C) = (MEM32(MEM64(x19 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                x1 = t11;
                goto L_2035FE8;
            }
            if (MEM64(MEM64(x19 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x10);
                x1 = t11;
                x9 = MEM64(x24);
                goto L_2035FB4;
            }
            MEM32(MEM64(x19 + 0x10) + 0x18) = (MEM64(MEM64(x19 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20) = t11;
            x0 = ((MEM64(MEM64(x19 + 0x10) + 0x10) + MEM64(MEM64(x19 + 0x10) + 0x18)) + 0x20);
            x1 = t11;
            goto L_2035CF8;
            L_2035F54:
            if (x19 == 0) goto L_2035FDC;
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_2035FC8;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Actions.ModelAction_Mission_CompleteObjective);
                goto L_2035FC8;
            }
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMissionObjective(x21, MEM64(engineAction + 0x18));
            MEM64(x19 + 0x10) = t12;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t12);
            MEM8((x19 + 0x10) + 0x8) = MEM8(engineAction + 0x20);
            goto L_2035CFC;
            L_2035FB4:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_2035CFC;
            L_2035FC8:
            il2cpp_helper_0xB0EE7C(x19);
            L_2035FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2035FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2035FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2035FDC:
            t13 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelMissionObjective(x21, MEM64(engineAction + 0x18));
            x0 = t13;
            L_2035FE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2035FFC;
            L_2035FFC:
            if (x1 != 1) {
                x22 = x0;
                goto L_2036038;
            }
            t14 = __cxa_begin_catch(x0);
            t15 = __cxa_end_catch(t14);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t14) == 0) goto L_2035ECC;
            il2cpp_helper_0xAF5570(MEM64(t14));
            x22 = x0;
            L_2036038:
            x23 = 0;
            goto L_2036044;
            L_2036044:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_2036064;
            _Unwind_Resume(x22);
            L_2036064:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2034070 Offset: 0x2034070
        private ModelPerson ExportPerson(Person person)
        {
            if ((*(0x3B0B57F) & 1) != 0) {
                x1 = person;
                x19 = this;
                x21 = person;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
                goto L_20340E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilotSettings>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B57F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPerson));
            L_20340E0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2034444;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPerson.ctor(x0);
            if (person == 0) goto L_2034444;
            MEM32(x0 + 0x20) = MEM32(person + 0xBC);
            MEM64(x0 + 0x24) = MEM64(person + 0xB4);
            MEM32(x0 + 0x10) = MEM32(person + 0x20);
            MEM64(x0 + 0x30) = MEM64(person + 0xA0);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), MEM64(person + 0xA0));
            MEM64(x0 + 0x38) = MEM64(person + 0xA8);
            IL2CPP_WRITE_BARRIER((x0 + 0x38), MEM64(person + 0xA8));
            MEM64(x0 + 0x40) = MEM64(person + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(person + 0x18));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x22 = MEM64(person + 0x60);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2034160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x22 = MEM64(person + 0x60);
            x24 = &slot(typeof(UnityEngine.Object));
            L_2034160:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2034184;
            }
            if (MEM64(person + 0x60) == 0) {
                x0 = t1;
                goto L_2034444;
            }
            x0 = t1;
            x1 = MEM32(MEM64(person + 0x60) + 0x38);
            goto L_2034188;
            L_2034184:
            x1 = -1;
            L_2034188:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), x1);
            if (this == 0) goto L_2034444;
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialog(this, 0);
            MEM64(x20 + 0x48) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(person + 0x88));
            MEM64(x20 + 0x50) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), t3);
            MEM8(x20 + 0x58) = MEM8(person + 0x70);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(person + 0x68));
            MEM64(x20 + 0x68) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), t4);
            t5 = Pixelfactor.IP.Engine.Person.get_IsPilot(person);
            MEM8((x20 + 0x68) + 0x8) = (t5 & 1);
            MEM8((x20 + 0x68) - 0x54) = MEM8(person + 0x91);
            MEM8((x20 + 0x68) - 0x53) = MEM8(person + 0xC0);
            MEM32((x20 + 0x68) - 0xC) = MEM32(person + 0x50);
            MEM32((x20 + 0x68) - 0x8) = MEM32(person + 0x40);
            MEM64((x20 + 0x68) + 0x18) = MEM64(person + 0x94);
            MEM32((x20 + 0x68) + 0x20) = MEM32(person + 0x9C);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = (x20 + 0x50);
                x23 = MEM64(person + 0x38);
                goto L_2034260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = (x20 + 0x50);
            x23 = MEM64(person + 0x38);
            L_2034260:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) goto L_2034284;
            if (MEM64(person + 0x38) == 0) {
                x0 = t6;
                goto L_2034444;
            }
            x8 = MEM32(MEM64(person + 0x38) + 0x18);
            goto L_2034288;
            L_2034284:
            x8 = -1;
            L_2034288:
            MEM32(x20 + 0x8C) = x8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(person + 0x28);
                goto L_20342A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(person + 0x28);
            L_20342A0:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_20342C4;
            if (MEM64(person + 0x28) == 0) {
                x0 = t7;
                goto L_2034444;
            }
            x8 = MEM32(MEM64(person + 0x28) + 0x18);
            goto L_20342C8;
            L_20342C4:
            x8 = -1;
            L_20342C8:
            MEM32(x20 + 0x90) = x8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(person + 0x78);
                goto L_20342E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(person + 0x78);
            L_20342E0:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_2034304;
            if (MEM64(person + 0x78) == 0) {
                x0 = t8;
                goto L_2034444;
            }
            x8 = MEM32(MEM64(person + 0x78) + 0x28);
            goto L_2034308;
            L_2034304:
            x8 = 0xff;
            L_2034308:
            MEM8(x20 + 0x94) = x8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(person + 0x88);
                goto L_2034320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(person + 0x88);
            L_2034320:
            t9 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t9 & 1) == 0) goto L_2034378;
            if (MEM64(person + 0x88) == 0) {
                x0 = t9;
                goto L_2034444;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(person + 0x88) + 0x88);
                goto L_2034350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(person + 0x88) + 0x88);
            L_2034350:
            t10 = UnityEngine.Object.op_Equality(x23, person);
            if ((t10 & 1) == 0) goto L_2034378;
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_2034444;
            }
            MEM64(MEM64(x22) + 0xD8) = x20;
            IL2CPP_WRITE_BARRIER((MEM64(x22) + 0xD8), x20);
            L_2034378:
            t11 = UnityEngine.Component.GetComponent<object>(person);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t11;
                goto L_20343A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t11;
            L_20343A4:
            t12 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t12 & 1) == 0) {
                x23 = &slot(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
                goto L_20343D8;
            }
            t13 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportNpcPilotSettings(t12, x22);
            MEM64(x20 + 0x18) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t13);
            x23 = &slot(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            L_20343D8:
            t14 = UnityEngine.Component.GetComponent<object>(person);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t14;
                goto L_20343FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t14;
            L_20343FC:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_203442C;
            t16 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportNpcPilot(this, x21);
            MEM64(x20 + 0x78) = t16;
            IL2CPP_WRITE_BARRIER((x20 + 0x78), t16);
            L_203442C:
            return x20;
            L_2034444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20360F0 Offset: 0x20360F0
        private ModelNpcPilot ExportNpcPilot(NpcPilot aiUnitController)
        {
            if ((*(0x3B0B580) & 1) != 0) {
                x1 = aiUnitController;
                x20 = this;
                x21 = aiUnitController;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
                goto L_2036138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelNpcPilot>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            *(0x3B0B580) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot));
            L_2036138:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2036208;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilot.ctor(x0);
            if (aiUnitController == 0) goto L_2036208;
            MEM8(x0 + 0x18) = MEM8(aiUnitController + 0x45);
            MEM8(x0 + 0x19) = MEM8(aiUnitController + 0x44);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, MEM64(aiUnitController + 0x98));
            if (t1 == 0) {
                x19 = x0;
                goto L_20361F4;
            }
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            if (MEM64(t1 + 0x78) == 0) {
                x0 = MEM64(t1 + 0x78);
                goto L_2036208;
            }
            MEM32(MEM64(t1 + 0x78) + 0x1C) = (MEM32(MEM64(t1 + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(t1 + 0x78) + 0x10) == 0) {
                x0 = MEM64(t1 + 0x78);
                goto L_2036208;
            }
            if (MEM64(MEM64(t1 + 0x78) + 0x18) >= MEM32(MEM64(MEM64(t1 + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(t1 + 0x78);
                x19 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelNpcPilot>.Add());
                goto L_20361E0;
            }
            MEM32(MEM64(t1 + 0x78) + 0x18) = (MEM64(MEM64(t1 + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(t1 + 0x78) + 0x10) + MEM64(MEM64(t1 + 0x78) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(t1 + 0x78) + 0x10) + MEM64(MEM64(t1 + 0x78) + 0x18)) + 0x20), x0);
            x19 = x0;
            goto L_20361F4;
            L_20361E0:
            System.Collections.Generic.List<object>.AddWithResize(x0, x19);
            L_20361F4:
            return x19;
            L_2036208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036070 Offset: 0x2036070
        private ModelNpcPilotSettings ExportNpcPilotSettings(NpcPilotSettings unitControllerProfile)
        {
            if ((*(0x3B0B581) & 1) != 0) {
                x1 = unitControllerProfile;
                x19 = unitControllerProfile;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
                goto L_20360A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            *(0x3B0B581) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings));
            L_20360A4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20360EC;
            Pixelfactor.IP.SavedGames.V2.Model.ModelNpcPilotSettings.ctor(x0);
            if (unitControllerProfile == 0) goto L_20360EC;
            MEM64(x0 + 0x10) = MEM64(unitControllerProfile + 0x18);
            MEM8(x0 + 0x18) = MEM8(unitControllerProfile + 0x25);
            MEM8(x0 + 0x19) = MEM8(unitControllerProfile + 0x26);
            return x0;
            L_20360EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203620C Offset: 0x203620C
        private void ExportFleetOrders()
        {
            if ((*(0x3B0B582) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2036264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0B582) = 1;
            L_2036264:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_20362FC;
            if (MEM64(this.engine + 0x2E0) == 0) {
                x0 = MEM64(this.engine + 0x2E0);
                goto L_20362FC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x2E0));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_20362A0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20362D8;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, 0x3b0b000);
            if (t3 == 0) {
                x0 = t3;
                goto L_20362F8;
            }
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetOrders(this, 0x3b0b000, MEM64(t3 + 0x68));
            goto L_20362A0;
            L_20362D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20362E4:
            return;
            L_20362F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20362FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203630C;
            L_203630C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2036340;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_20362E4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2036340:
            x20 = 0;
            goto L_203634C;
            L_203634C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2036364;
            _Unwind_Resume(x19);
            L_2036364:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20369F0 Offset: 0x20369F0
        private void ExportFleets()
        {
            if ((*(0x3B0B583) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2036A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0B583) = 1;
            L_2036A50:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_2036AF0;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(this.engine + 0x2E0));
            if (this.engine == 0) goto L_2036AF0;
            if (MEM64(this.engine + 0x2E0) == 0) {
                x0 = MEM64(this.engine + 0x2E0);
                goto L_2036AF0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x2E0));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            L_2036AA8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2036AD4;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleet(this, 0);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelFleet(this, t3);
            goto L_2036AA8;
            L_2036AD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2036AE0:
            return;
            L_2036AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2036AFC;
            L_2036AFC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2036B38;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_2036AE0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2036B38:
            x20 = 0;
            goto L_2036B44;
            L_2036B44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2036B64;
            _Unwind_Resume(x19);
            L_2036B64:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2036E40 Offset: 0x2036E40
        public static ModelPlayerFleetSettings ExportPlayerFleetSettings(Fleet fleet)
        {
            if ((*(0x3B0B584) & 1) != 0) {
                x19 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
                goto L_2036E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            *(0x3B0B584) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings));
            L_2036E74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2036EC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPlayerFleetSettings.ctor(x0);
            if (fleet == 0) goto L_2036EC8;
            if (MEM64(fleet + 0xC8) == 0) goto L_2036EC8;
            MEM8(x0 + 0x10) = MEM8(MEM64(fleet + 0xC8) + 0x18);
            MEM8(x0 + 0x11) = MEM8(MEM64(fleet + 0xC8) + 0x19);
            MEM8(x0 + 0x12) = MEM8(MEM64(fleet + 0xC8) + 0x1A);
            MEM8(x0 + 0x13) = MEM8(MEM64(fleet + 0xC8) + 0x1B);
            return x0;
            L_2036EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036D5C Offset: 0x2036D5C
        private void AddModelFleet(ModelFleet modelFleet)
        {
            if ((*(0x3B0B585) & 1) != 0) {
                x0 = this;
                x1 = modelFleet;
                x19 = modelFleet;
                x20 = this;
                goto L_2036D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleet>.Add()));
            *(0x3B0B585) = 1;
            L_2036D98:
            if (modelFleet == 0) goto L_2036E3C;
            if (this.fleetsById == 0) {
                x0 = this.fleetsById;
                goto L_2036E3C;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.fleetsById, MEM32(modelFleet + 0x10), modelFleet);
            if (this.savedGame == 0) goto L_2036E3C;
            if (MEM64(this.savedGame + 0x48) == 0) {
                x0 = MEM64(this.savedGame + 0x48);
                goto L_2036E3C;
            }
            MEM32(MEM64(this.savedGame + 0x48) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x48) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x48) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x48);
                goto L_2036E3C;
            }
            if (MEM64(MEM64(this.savedGame + 0x48) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x48) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelFleet>.Add());
                goto L_2036E20;
            }
            MEM32(MEM64(this.savedGame + 0x48) + 0x18) = (MEM64(MEM64(this.savedGame + 0x48) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x48) + 0x10) + MEM64(MEM64(this.savedGame + 0x48) + 0x18)) + 0x20) = modelFleet;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x48) + 0x10) + MEM64(MEM64(this.savedGame + 0x48) + 0x18)) + 0x20), modelFleet); // tail call
            return;
            L_2036E20:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x48) + 0x10) + MEM64(MEM64(this.savedGame + 0x48) + 0x18)) + 0x20), modelFleet); // tail call
            return;
            L_2036E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036ECC Offset: 0x2036ECC
        public static int ExportFleetFormationId(Fleet fleet)
        {
            if (fleet == 0) {
                x0 = fleet;
                goto L_2036EF8;
            }
            if (MEM64(fleet + 0x30) == 0) goto L_2036EEC;
            if (MEM64(MEM64(fleet + 0x30) + 0x10) == 0) goto L_2036EF8;
            x0 = MEM32(MEM64(MEM64(fleet + 0x30) + 0x10) + 0x18);
            goto L_2036EF0;
            L_2036EEC:
            x0 = -1;
            L_2036EF0:
            return x0;
            L_2036EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036B70 Offset: 0x2036B70
        private ModelFleet ExportFleet(Fleet fleet)
        {
            if ((*(0x3B0B586) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
                goto L_2036BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B586) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleet));
            L_2036BB8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2036D58;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleet.ctor(x0);
            if (fleet == 0) goto L_2036D58;
            MEM32(x0 + 0x10) = MEM32(fleet + 0x198);
            MEM64(x0 + 0x18) = MEM64(fleet + 0x88);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(fleet + 0x88));
            t1 = UnityEngine.Component.get_gameObject(fleet);
            if (t1 == 0) {
                x0 = t1;
                goto L_2036D58;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            MEM8(x0 + 0x70) = (t2 & 1);
            t3 = UnityEngine.Component.get_transform(fleet);
            if (t3 == 0) {
                x0 = t3;
                goto L_2036D58;
            }
            UnityEngine.Transform.get_localPosition(t3);
            MEM64(x0 + 0x20) = f0;
            MEM64(x0 + 0x28) = f1;
            MEM32(x0 + 0x28) = f2;
            t4 = UnityEngine.Component.get_transform(fleet);
            if (t4 == 0) {
                x0 = t4;
                goto L_2036D58;
            }
            UnityEngine.Transform.get_localRotation(t4);
            MEM64(x0 + 0x2C) = f0;
            MEM64(x0 + 0x34) = f1;
            MEM64(x0 + 0x34) = f2;
            MEM64(x0 + 0x3C) = f3;
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(fleet + 0x20));
            MEM64(x0 + 0x40) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t5);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(fleet + 0x148));
            MEM64(x0 + 0x48) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x48), t6);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSectorTarget(this, MEM64(fleet + 0x158));
            MEM64(x0 + 0x50) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x50), t7);
            MEM8((x0 + 0x50) + 0x8) = MEM8(fleet + 0xB8);
            MEM32((x0 + 0x50) + 0x30) = MEM32(fleet + 0x90);
            MEM32((x0 + 0x50) + 0x34) = MEM32(fleet + 0x40);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetFormationId(fleet);
            MEM32((x0 + 0x50) + 0x38) = t8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(fleet + 0xC8);
                goto L_2036CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(fleet + 0xC8);
            L_2036CE4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_2036D44;
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetSettings(MEM64(fleet + 0xC8));
            MEM64(x20 + 0x60) = t10;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), t10);
            t11 = Pixelfactor.IP.Engine.Fleet.get_IsOwnedByPlayer(fleet);
            if ((t11 & 1) == 0) goto L_2036D44;
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerFleetSettings(fleet);
            if (MEM64((x20 + 0x60)) == 0) {
                x0 = t12;
                goto L_2036D58;
            }
            MEM64(MEM64((x20 + 0x60)) + 0x38) = t12;
            IL2CPP_WRITE_BARRIER((MEM64((x20 + 0x60)) + 0x38), t12);
            L_2036D44:
            return x20;
            L_2036D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036370 Offset: 0x2036370
        private void ExportFleetOrders(Fleet fleet, ModelFleetOrderCollection modelFleetOrders)
        {
            if ((*(0x3B0B587) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = modelFleetOrders;
                x2 = modelFleetOrders;
                x20 = fleet;
                x21 = this;
                goto L_20364CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetOrder, ModelFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<FleetOrder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, ModelFleetOrder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetOrder, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetOrders>b__69_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrders>b__69_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} has an order that is invalid. Ensure orders are cleaned up properly when destroying" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} has a queued order that is null. Ensure orders are cleaned up properly when destroying" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fleet {0} has an order in the queue that isn't a child of the fleet" /* string literal */);
            *(0x3B0B587) = 1;
            L_20364CC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.fleetOrderCache == 0) goto L_2036930;
            MEM32(this.fleetOrderCache + 0x18) = 0;
            MEM32(this.fleetOrderCache + 0x1C) = (MEM32(this.fleetOrderCache + 0x1C) + 1);
            if (MEM32(this.fleetOrderCache + 0x18) < 1) {
                x2 = MEM32(this.fleetOrderCache + 0x18);
                x22 = this.fleetOrderCache;
                goto L_2036504;
            }
            System.Array.Clear(MEM64(this.fleetOrderCache + 0x10), 0, MEM32(this.fleetOrderCache + 0x18));
            x22 = this.fleetOrderCache;
            L_2036504:
            if (fleet == 0) goto L_2036930;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(fleet, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x23 = t1;
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_2036544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x23 = t1;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_2036544:
            if (MEM64(MEM64(x8 + 0xB8) + 0x58) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x58);
                goto L_20365B0;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x24 = &slot(typeof(System.Func<FleetOrder, bool>));
                goto L_203656C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x24 = &slot(typeof(System.Func<FleetOrder, bool>));
            x8 = MEM64(x26);
            L_203656C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_2036930;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrders>b__69_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x58), x0);
            x24 = x0;
            L_20365B0:
            t2 = System.Linq.Enumerable.Where<object>(x23, x24);
            if (x22 == 0) {
                x0 = t2;
                goto L_2036930;
            }
            System.Collections.Generic.List<object>.AddRange(x22, t2);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<FleetOrder, ModelFleetOrder>));
            if (x0 == 0) goto L_2036930;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetOrders>b__69_1()));
            t3 = System.Linq.Enumerable.Select<object, object>(this.fleetOrderCache, x0);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            if (modelFleetOrders == 0) {
                x0 = t4;
                goto L_2036930;
            }
            MEM64(modelFleetOrders + 0x10) = t4;
            local_0 = (modelFleetOrders + 0x10);
            IL2CPP_WRITE_BARRIER((modelFleetOrders + 0x10), t4);
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(fleet + 0x180));
            if (MEM64(fleet + 0x180) == 0) {
                x0 = MEM64(fleet + 0x180);
                goto L_2036930;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x180));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.Add()));
            x25 = &slot(typeof(UnityEngine.Debug));
            x26 = &slot("Fleet {0} has an order that is invalid. Ensure orders are cleaned up properly when destroying" /* string literal */);
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot("Fleet {0} has a queued order that is null. Ensure orders are cleaned up properly when destroying" /* string literal */);
            L_20366C8:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2036864;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = x0;
                goto L_20366EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = x0;
            L_20366EC:
            t7 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2036738;
            }
            t8 = System.String.Format(MEM64(x28), fleet);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t8;
                goto L_2036724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t8;
            L_2036724:
            UnityEngine.Debug.LogError(x24, x23);
            goto L_20366C8;
            L_2036738:
            if (x23 == 0) goto L_2036928;
            t9 = Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.get_IsValid(x23);
            if ((t9 & 1) == 0) goto L_20367D4;
            if (this.fleetOrderCache == 0) {
                x0 = this.fleetOrderCache;
                goto L_203692C;
            }
            t10 = System.Collections.Generic.List<object>.IndexOf(this.fleetOrderCache, x23);
            if (((t10 >> 31) & 1) != 0) goto L_203680C;
            if (MEM64(modelFleetOrders + 0x10) == 0) {
                x0 = MEM64(modelFleetOrders + 0x10);
                x1 = t10;
                goto L_203693C;
            }
            t11 = System.Collections.Generic.List<object>.get_Item(MEM64(modelFleetOrders + 0x10), t10);
            if (MEM64(modelFleetOrders + 0x18) == 0) {
                x0 = t11;
                x1 = t11;
                goto L_2036938;
            }
            MEM32(MEM64(modelFleetOrders + 0x18) + 0x1C) = (MEM32(MEM64(modelFleetOrders + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(modelFleetOrders + 0x18) + 0x10) == 0) {
                x0 = t11;
                x1 = t11;
                goto L_2036934;
            }
            if (MEM64(MEM64(modelFleetOrders + 0x18) + 0x18) >= MEM32(MEM64(MEM64(modelFleetOrders + 0x18) + 0x10) + 0x18)) {
                x1 = t11;
                x23 = MEM64(modelFleetOrders + 0x18);
                x9 = MEM64(x22);
                goto L_203684C;
            }
            MEM32(MEM64(modelFleetOrders + 0x18) + 0x18) = (MEM64(MEM64(modelFleetOrders + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(modelFleetOrders + 0x18) + 0x10) + MEM64(MEM64(modelFleetOrders + 0x18) + 0x18)) + 0x20) = t11;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(modelFleetOrders + 0x18) + 0x10) + MEM64(MEM64(modelFleetOrders + 0x18) + 0x18)) + 0x20), t11);
            goto L_20366C8;
            L_20367D4:
            t12 = System.String.Format(MEM64(x26), fleet);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t12;
                goto L_20367F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t12;
            L_20367F8:
            UnityEngine.Debug.LogError(x24, x23);
            goto L_20366C8;
            L_203680C:
            t13 = System.String.Format("Fleet {0} has an order in the queue that isn't a child of the fleet" /* string literal */, fleet);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t13;
                goto L_2036838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t13;
            L_2036838:
            UnityEngine.Debug.LogError(x24, x23);
            goto L_20366C8;
            L_203684C:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            goto L_20366C8;
            L_2036864:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2036878:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(fleet + 0x110);
                goto L_203688C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(fleet + 0x110);
            L_203688C:
            t14 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t14 & 1) == 0) goto L_2036908;
            if (MEM64(fleet + 0x110) == 0) {
                x0 = t14;
                goto L_2036930;
            }
            if (this.fleetOrderCache == 0) {
                x0 = this.fleetOrderCache;
                goto L_2036930;
            }
            t15 = System.Collections.Generic.List<object>.IndexOf(this.fleetOrderCache, MEM64(MEM64(fleet + 0x110) + 0x40));
            if (MEM64((modelFleetOrders + 0x10)) == 0) {
                x0 = t15;
                goto L_2036930;
            }
            t16 = System.Collections.Generic.List<object>.get_Item(MEM64((modelFleetOrders + 0x10)), t15);
            t17 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportActiveFleetOrder(this, MEM64(fleet + 0x110), t16);
            MEM64(modelFleetOrders + 0x20) = t17;
            IL2CPP_WRITE_BARRIER((modelFleetOrders + 0x20), t17);
            L_2036908:
            return;
            L_2036928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203692C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2036930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2036934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2036938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203693C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203697C;
            L_203697C:
            if (x1 != 1) {
                x23 = x0;
                goto L_20369B8;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t18) == 0) goto L_2036878;
            il2cpp_helper_0xAF5570(MEM64(t18));
            x23 = x0;
            L_20369B8:
            x24 = 0;
            goto L_20369C4;
            L_20369C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x24 != 0) goto L_20369E4;
            _Unwind_Resume(x23);
            L_20369E4:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2036FA0 Offset: 0x2036FA0
        private ModelActiveFleetOrder ExportActiveFleetOrder(ActiveFleetOrder activeObjective, ModelFleetOrder fleetOrder)
        {
            if ((*(0x3B0B588) & 1) != 0) {
                x0 = this;
                x1 = activeObjective;
                x19 = activeObjective;
                x2 = fleetOrder;
                x20 = 0x3b0b000;
                x21 = this;
                x22 = fleetOrder;
                goto L_20372A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Vec3>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDisposeCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveReturnToBaseOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUndockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>.GetEnumerator()));
            *(0x3B0B588) = 1;
            x20 = 0x3b0b000;
            L_20372A8:
            local_40 = 0;
            local_48 = 0;
            local_20 = f0;
            local_28 = f0;
            if (activeObjective == 0) goto L_2038030;
            if (MEM64(activeObjective + 0x40) == 0) {
                x0 = MEM64(activeObjective + 0x40);
                goto L_2038030;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(activeObjective + 0x40)) + 0x198))(MEM64(activeObjective + 0x40), MEM64(MEM64(MEM64(activeObjective + 0x40)) + 0x1A0), x2, x3, x4, x5, x6, x7);
            t2 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateActiveFleetOrderFromType.Create(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2038030;
            }
            MEM64(t2 + 0x10) = MEM64(activeObjective + 0x18);
            MEM64(t2 + 0x20) = fleetOrder;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), fleetOrder);
            if (MEM8(MEM64(t2) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder) + 0x12C)) {
                x20 = t2;
                x8 = MEM8(MEM64(t2) + 0x12C);
                x9 = MEM64(t2);
                goto L_2037328;
            }
            if (MEM64((MEM64(MEM64(t2) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackFleetOrder)) {
                x20 = t2;
                goto L_2037874;
            }
            x20 = t2;
            x8 = MEM8(MEM64(t2) + 0x12C);
            x9 = MEM64(t2);
            L_2037328:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder) + 0x12C)) goto L_2037354;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveAttackTargetOrder)) goto L_20378B8;
            L_2037354:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder) + 0x12C)) goto L_2037380;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseBountyHunterOrder)) goto L_2037924;
            L_2037380:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder) + 0x12C)) goto L_20373AC;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseRoamOrder)) goto L_2037A04;
            L_20373AC:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder) + 0x12C)) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20373E0;
            }
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreOrder)) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2037A6C;
            }
            x23 = &slot(typeof(UnityEngine.Object));
            L_20373E0:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseTradeOrder) + 0x12C)) goto L_203740C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniverseTradeOrder)) {
                x10 = MEM64(x9 + 0xC8);
                goto L_2037978;
            }
            L_203740C:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualTradeOrder) + 0x12C)) goto L_2037438;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveManualTradeOrder)) {
                x10 = MEM64(x9 + 0xC8);
                goto L_2037978;
            }
            L_2037438:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder) + 0x12C)) goto L_2037464;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUniversePassengerTransportOrder)) goto L_2037B1C;
            L_2037464:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder) + 0x12C)) {
                x10 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                x22 = &slot(methodof(System.Nullable<Vec3>..ctor()));
                goto L_20374A0;
            }
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveScavengeOrder)) {
                x10 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                x22 = &slot(methodof(System.Nullable<Vec3>..ctor()));
                goto L_2037BA0;
            }
            x10 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x22 = &slot(methodof(System.Nullable<Vec3>..ctor()));
            L_20374A0:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder) + 0x12C)) goto L_20374CC;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMineOrder)) goto L_2037C0C;
            L_20374CC:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDockOrder) + 0x12C)) goto L_20374F8;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDockOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDockOrder)) goto L_2037B80;
            L_20374F8:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDisposeCargoOrder) + 0x12C)) goto L_2037524;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDisposeCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveDisposeCargoOrder)) goto L_2037B80;
            L_2037524:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveJoinFleetOrder) + 0x12C)) goto L_2037550;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveJoinFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveJoinFleetOrder)) goto L_2037B80;
            L_2037550:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToOrder) + 0x12C)) goto L_203757C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToOrder)) goto L_2037B80;
            L_203757C:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveProtectOrder) + 0x12C)) goto L_20375A8;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveProtectOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveProtectOrder)) goto L_2037B80;
            L_20375A8:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveReturnToBaseOrder) + 0x12C)) goto L_20375D4;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveReturnToBaseOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveReturnToBaseOrder)) goto L_2037B80;
            L_20375D4:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUndockOrder) + 0x12C)) goto L_2037600;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUndockOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveUndockOrder)) goto L_2037B80;
            L_2037600:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveCollectCargoOrder) + 0x12C)) goto L_203762C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveCollectCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveCollectCargoOrder)) goto L_2037B80;
            L_203762C:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitForAutoRepairOrder) + 0x12C)) goto L_2037658;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitForAutoRepairOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitForAutoRepairOrder)) goto L_2037B80;
            L_2037658:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveBuildStationOrder) + 0x12C)) goto L_2037684;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveBuildStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveBuildStationOrder)) goto L_2037B80;
            L_2037684:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveClaimUnitOrder) + 0x12C)) goto L_20376B0;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveClaimUnitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveClaimUnitOrder)) goto L_2037B80;
            L_20376B0:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder) + 0x12C)) goto L_20376DC;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActivePatrolOrder)) goto L_2037C84;
            L_20376DC:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder) + 0x12C)) goto L_2037708;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRepairFleetOrder)) goto L_2037CCC;
            L_2037708:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder) + 0x12C)) goto L_2037734;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveRearmFleetOrder)) goto L_2037CD8;
            L_2037734:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder) + 0x12C)) goto L_2037760;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveWaitOrder)) goto L_2037D24;
            L_2037760:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder) + 0x12C)) goto L_203778C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellCargoOrder)) goto L_2037D64;
            L_203778C:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder) + 0x12C)) goto L_20377B8;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveMoveToNearestFriendlyStationOrder)) goto L_2037E0C;
            L_20377B8:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder) + 0x12C)) goto L_20377E4;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveEnterWormholeOrder)) goto L_2037E50;
            L_20377E4:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder) + 0x12C)) goto L_2037810;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveExploreSectorOrder)) goto L_2037E90;
            L_2037810:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest) + 0x12C)) goto L_203783C;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveSellShipAtNearest)) goto L_2037EFC;
            L_203783C:
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder) + 0x12C)) goto L_2037B80;
            if (MEM64((MEM64(x9 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTowOrder)) goto L_2037B80;
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveTowOrder));
            goto L_2037E14;
            L_2037874:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackFleetOrder);
                goto L_2038034;
            }
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, MEM64(activeObjective + 0x58));
            x0 = t3;
            goto L_2037964;
            L_20378B8:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveAttackTargetOrder);
                goto L_2038034;
            }
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(activeObjective + 0x58));
            MEM64(x20 + 0x28) = t4;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t4);
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(activeObjective + 0x70));
            x0 = t5;
            L_2037914:
            MEM64(x20 + 0x30) = x0;
            x0 = (x20 + 0x30);
            x1 = x0;
            goto L_2037970;
            L_2037924:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder);
                goto L_2038034;
            }
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, MEM64(activeObjective + 0x50));
            x0 = t6;
            L_2037964:
            MEM64(x20 + 0x28) = x0;
            x0 = (x20 + 0x28);
            x1 = x0;
            L_2037970:
            IL2CPP_WRITE_BARRIER(x0, x1);
            goto L_2037B80;
            L_2037978:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTradeOrder);
                goto L_2038034;
            }
            if (x8 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder);
                goto L_203803C;
            }
            if (MEM64((x10 + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.ActiveOrderTypes.ModelActiveTradeOrder);
                goto L_203803C;
            }
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCustomTradeRoute(this, MEM64(activeObjective + 0x68));
            MEM64(x20 + 0x28) = t7;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t7);
            MEM64((x20 + 0x28) + 0x8) = MEM64(activeObjective + 0x50);
            x21 = (x20 + 0x28);
            x8 = MEM32(activeObjective + 0x4C);
            goto L_2037B7C;
            L_2037A04:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder);
                goto L_2038034;
            }
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(activeObjective + 0x68));
            MEM64(x20 + 0x28) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t8);
            MEM64((x20 + 0x28) + 0x8) = MEM64(activeObjective + 0x58);
            MEM32((x20 + 0x28) + 0x10) = MEM32(activeObjective + 0x60);
            goto L_2037B80;
            L_2037A6C:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreOrder);
                goto L_2038034;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(activeObjective + 0x68));
            MEM64(x20 + 0x28) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t9);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(activeObjective + 0x70);
                goto L_2037AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(activeObjective + 0x70);
            L_2037AD0:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_2037B08;
            if (MEM64(activeObjective + 0x70) == 0) {
                x0 = t10;
                goto L_2038030;
            }
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(MEM64(activeObjective + 0x70) + 0x68));
            MEM64(x20 + 0x40) = t11;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t11);
            L_2037B08:
            MEM64(x20 + 0x30) = MEM64(activeObjective + 0x58);
            MEM32(x20 + 0x38) = MEM32(activeObjective + 0x60);
            goto L_2037B80;
            L_2037B1C:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveTransportPassengersOrder);
                goto L_2038034;
            }
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPassengerGroup(x21, MEM64(activeObjective + 0x80));
            MEM64(x20 + 0x28) = t12;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t12);
            MEM64((x20 + 0x28) + 0x8) = MEM64(activeObjective + 0x60);
            x21 = (x20 + 0x28);
            x8 = MEM32(activeObjective + 0x58);
            L_2037B7C:
            MEM32(x21 + 0x18) = x8;
            L_2037B80:
            return x20;
            L_2037BA0:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder);
                goto L_2038034;
            }
            local_40 = MEM64(activeObjective + 0x50);
            local_48 = MEM64(activeObjective + 0x58);
            if ((MEM64(activeObjective + 0x50) & 0xff) == 0) goto L_2037C74;
            local_40 = MEM64(activeObjective + 0x50);
            local_48 = MEM64(activeObjective + 0x58);
            System.Nullable<Vector3>.get_Value((sp + 0x40));
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, MEM64(x22));
            x8 = 0;
            x9 = 0;
            goto L_2037C7C;
            L_2037C0C:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder);
                goto L_2038034;
            }
            t13 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(activeObjective + 0x60));
            MEM64(x20 + 0x28) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t13);
            MEM32((x20 + 0x28) + 0x8) = MEM32(activeObjective + 0x70);
            MEM64((x20 + 0x28) + 0xC) = MEM64(activeObjective + 0x68);
            goto L_2037B80;
            L_2037C74:
            x8 = 0;
            x9 = 0;
            L_2037C7C:
            MEM64(x20 + 0x28) = x9;
            MEM64(x20 + 0x30) = x8;
            goto L_2037B80;
            L_2037C84:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActivePatrolOrder);
                goto L_2038034;
            }
            MEM32(x20 + 0x28) = MEM32(activeObjective + 0x54);
            MEM64(x20 + 0x2C) = MEM64(activeObjective + 0x4C);
            goto L_2037B80;
            L_2037CCC:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRepairFleetOrder));
            goto L_2037CE0;
            L_2037CD8:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder));
            L_2037CE0:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_2038034;
            }
            MEM32(x20 + 0x28) = MEM32(activeObjective + 0x60);
            t14 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(activeObjective + 0x50));
            x0 = t14;
            goto L_2037914;
            L_2037D24:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder);
                goto L_2038034;
            }
            MEM64(x20 + 0x28) = MEM64(activeObjective + 0x50);
            goto L_2037B80;
            L_2037D64:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveSellCargoOrder);
                goto L_2038034;
            }
            MEM64(x20 + 0x28) = MEM64(activeObjective + 0x70);
            t15 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(activeObjective + 0x50));
            MEM32(x20 + 0x30) = t15;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(activeObjective + 0x58);
                goto L_2037DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(activeObjective + 0x58);
            L_2037DC0:
            t16 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t16 & 1) == 0) goto L_2037E00;
            if (MEM64(activeObjective + 0x58) == 0) {
                x0 = MEM64(activeObjective + 0x58);
                goto L_2038030;
            }
            t17 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(activeObjective + 0x58));
            t18 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, t17);
            MEM64(x20 + 0x38) = t18;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), t18);
            L_2037E00:
            MEM32(x20 + 0x34) = MEM32(activeObjective + 0x78);
            goto L_2037B80;
            L_2037E0C:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder));
            L_2037E14:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_2038034;
            }
            t19 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(activeObjective + 0x58));
            x0 = t19;
            goto L_2037964;
            L_2037E50:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveEnterWormholeOrder);
                goto L_2038034;
            }
            MEM32(x20 + 0x28) = MEM32(activeObjective + 0x58);
            goto L_2037B80;
            L_2037E90:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder);
                goto L_2038034;
            }
            local_40 = MEM64(activeObjective + 0x58);
            local_48 = MEM64(activeObjective + 0x60);
            if ((MEM64(activeObjective + 0x58) & 0xff) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder);
                goto L_2037F54;
            }
            local_40 = MEM64(activeObjective + 0x58);
            local_48 = MEM64(activeObjective + 0x60);
            System.Nullable<Vector3>.get_Value((sp + 0x40));
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, MEM64(x22));
            x8 = 0;
            x9 = 0;
            goto L_2037F5C;
            L_2037EFC:
            x22 = x20;
            L_2037F00:
            if (MEM8(MEM64(activeObjective) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder);
                goto L_2038034;
            }
            if (MEM64((MEM64(MEM64(activeObjective) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveSellShipAtNearestOrder);
                goto L_2038034;
            }
            t20 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(activeObjective + 0x50));
            if (x22 == 0) {
                x0 = t20;
                goto L_2038030;
            }
            MEM64(x22 + 0x28) = t20;
            x0 = (x22 + 0x28);
            x1 = t20;
            goto L_2037970;
            L_2037F54:
            x8 = 0;
            x9 = 0;
            L_2037F5C:
            MEM64(x20 + 0x28) = x9;
            MEM64(x20 + 0x30) = x8;
            if (MEM64(activeObjective + 0x68) == 0) {
                x0 = MEM64(activeObjective + 0x68);
                goto L_2038030;
            }
            t21 = System.Collections.Generic.Queue<Vector3>.GetEnumerator(MEM64(activeObjective + 0x68));
            local_20 = 0;
            local_28 = 0;
            x0 = t21;
            x22 = &slot(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.Queue.Enumerator<Vector3>.get_Current()));
            x25 = &slot(methodof(System.Collections.Generic.List<Vec3>.Add()));
            x26 = 12;
            L_2037FA8:
            t22 = System.Collections.Generic.Queue.Enumerator<Vector3>.MoveNext((sp + 0x20));
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_2038020;
            }
            System.Collections.Generic.Queue.Enumerator<Vector3>.get_Current((sp + 0x20));
            if (MEM64(x20 + 0x38) == 0) {
                x0 = MEM64(x20 + 0x38);
                goto L_2038044;
            }
            MEM32(MEM64(x20 + 0x38) + 0x1C) = (MEM32(MEM64(x20 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x38) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x38);
                goto L_203804C;
            }
            if (MEM64(MEM64(x20 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x38);
                x8 = MEM64(x25);
                goto L_203800C;
            }
            MEM32(MEM64(x20 + 0x38) + 0x18) = (MEM64(MEM64(x20 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x38) + 0x10) + (MEM64(MEM64(x20 + 0x38) + 0x18) * x26)) + 0x20) = f0;
            MEM64((MEM64(MEM64(x20 + 0x38) + 0x10) + (MEM64(MEM64(x20 + 0x38) + 0x18) * x26)) + 0x28) = f1;
            MEM32((MEM64(MEM64(x20 + 0x38) + 0x10) + (MEM64(MEM64(x20 + 0x38) + 0x18) * x26)) + 0x28) = f2;
            x0 = MEM64(x20 + 0x38);
            goto L_2037FA8;
            L_203800C:
            System.Collections.Generic.List<Vec3>.AddWithResize(x0, MEM64(MEM64(MEM64(x8 + 0x20) + 0xC0) + 0x70));
            goto L_2037FA8;
            L_2038020:
            System.Collections.Generic.Queue.Enumerator<Vector3>.Dispose((sp + 0x20));
            goto L_2037B80;
            L_2038030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2038034:
            il2cpp_helper_0xB0EE7C(activeObjective);
            L_203803C:
            il2cpp_helper_0xB0EE7C(x20);
            L_2038044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203804C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = x22;
            goto L_2038064;
            L_2038064:
            if (x1 != 1) {
                x22 = x0;
                goto L_2038098;
            }
            t23 = __cxa_begin_catch(x0);
            t24 = __cxa_end_catch(t23);
            System.Collections.Generic.Queue.Enumerator<Vector3>.Dispose((sp + 0x20));
            if (MEM64(t23) != 0) {
                x23 = MEM64(t23);
                goto L_20380A0;
            }
            x22 = 0;
            goto L_2037F00;
            L_2038098:
            x23 = 0;
            goto L_20380AC;
            L_20380A0:
            il2cpp_helper_0xAF5570(x23);
            x22 = x0;
            L_20380AC:
            System.Collections.Generic.Queue.Enumerator<Vector3>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_20380C4;
            _Unwind_Resume(x22);
            L_20380C4:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20382CC Offset: 0x20382CC
        private ModelFleetOrder ExportFleetOrder(FleetOrder fleetOrder)
        {
            if ((*(0x3B0B589) & 1) != 0) {
                x0 = this;
                x1 = fleetOrder;
                x19 = fleetOrder;
                x21 = this;
                goto L_20386E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.CollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.DockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AIPatrolPathNode, ModelPatrolPathNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoClass, ModelCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelCargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelPatrolPathNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, ModelCargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AIPatrolPathNode, ModelPatrolPathNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDisposeCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelReturnToBaseOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellShipAtNearest));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUndockOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseBountyHunterOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniversePassengerTransportOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseRoamOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairAtNearestStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetOrder>b__71_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrder>b__71_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrder>b__71_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT("Unable to save data for objective of type {0}. Does it have any data" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unknown objective type: " /* string literal */);
            *(0x3B0B589) = 1;
            L_20386E4:
            if (fleetOrder == 0) goto L_20398F0;
            t1 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x198))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (t1 != 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2038754;
            }
            t2 = UnityEngine.Object.get_name(fleetOrder);
            t3 = System.String.Concat("Unknown objective type: " /* string literal */, t2);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t3;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2038744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t3;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2038744:
            UnityEngine.Debug.LogWarning(x20, fleetOrder);
            L_2038754:
            t4 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x198))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x1A0), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.CreateFleetOrderFromType.Create(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_20398F0;
            }
            MEM32(t5 + 0x18) = MEM32(fleetOrder + 0x50);
            MEM32(t5 + 0x1C) = MEM32(fleetOrder + 0x38);
            MEM8(t5 + 0x20) = MEM8(fleetOrder + 0x34);
            MEM64(t5 + 0x24) = MEM64(fleetOrder + 0x48);
            MEM8(t5 + 0x2C) = MEM8(fleetOrder + 0x28);
            MEM64(t5 + 0x30) = MEM64(fleetOrder + 0x2C);
            MEM32(t5 + 0x14) = MEM32(fleetOrder + 0x24);
            if (MEM8(fleetOrder + 0x20) == 0) {
                x20 = t5;
                x9 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
                goto L_20387C8;
            }
            x20 = t5;
            x8 = -1;
            x9 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackFleetOrder));
            goto L_20387CC;
            L_20387C8:
            x8 = MEM32(fleetOrder + 0x1C);
            L_20387CC:
            MEM32(x20 + 0x10) = x8;
            MEM8(x20 + 0x38) = MEM8(fleetOrder + 0x18);
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x8 = MEM64(x20);
                x9 = MEM8(MEM64(x20) + 0x12C);
                goto L_2038804;
            }
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) == MEM64(x9)) goto L_2038EE0;
            x8 = MEM64(x20);
            x9 = MEM8(MEM64(x20) + 0x12C);
            L_2038804:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder) + 0x12C)) goto L_2038830;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelCollectCargoOrder)) goto L_2038F40;
            L_2038830:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder) + 0x12C)) goto L_203885C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelScavengeOrder)) goto L_2038F4C;
            L_203885C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder) + 0x12C)) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2038890;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMineOrder)) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2038FAC;
            }
            x23 = &slot(typeof(UnityEngine.Object));
            L_2038890:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder) + 0x12C)) goto L_20388BC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDockOrder)) goto L_2039054;
            L_20388BC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder) + 0x12C)) goto L_20388E8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolOrder)) goto L_20390A4;
            L_20388E8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder) + 0x12C)) goto L_2038914;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelPatrolPathOrder)) goto L_2039150;
            L_2038914:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder) + 0x12C)) goto L_2038940;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitOrder)) goto L_20391A4;
            L_2038940:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder) + 0x12C)) goto L_203896C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelAttackTargetOrder)) goto L_20391E4;
            L_203896C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder) + 0x12C)) {
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<ModelCargoClass>()));
                x25 = &slot(methodof(System.Linq.Enumerable.Select<CargoClass, ModelCargoClass>()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x27 = &slot(typeof(System.Func<CargoClass, ModelCargoClass>));
                goto L_20389B8;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseTradeOrder)) {
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<ModelCargoClass>()));
                x25 = &slot(methodof(System.Linq.Enumerable.Select<CargoClass, ModelCargoClass>()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x27 = &slot(typeof(System.Func<CargoClass, ModelCargoClass>));
                goto L_2039228;
            }
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<ModelCargoClass>()));
            x25 = &slot(methodof(System.Linq.Enumerable.Select<CargoClass, ModelCargoClass>()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x27 = &slot(typeof(System.Func<CargoClass, ModelCargoClass>));
            L_20389B8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder) + 0x12C)) goto L_20389E4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelJoinFleetOrder)) goto L_2039304;
            L_20389E4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder) + 0x12C)) goto L_2038A10;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualTradeOrder)) goto L_2039348;
            L_2038A10:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder) + 0x12C)) {
                x10 = &slot(methodof(System.Nullable<Vec3>..ctor()));
                goto L_2038A44;
            }
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelProtectOrder)) {
                x10 = &slot(methodof(System.Nullable<Vec3>..ctor()));
                goto L_2039398;
            }
            x10 = &slot(methodof(System.Nullable<Vec3>..ctor()));
            L_2038A44:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder) + 0x12C)) goto L_2038A70;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellCargoOrder)) goto L_2039418;
            L_2038A70:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelReturnToBaseOrder) + 0x12C)) goto L_2038A9C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelReturnToBaseOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelReturnToBaseOrder)) goto L_20395A8;
            L_2038A9C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDisposeCargoOrder) + 0x12C)) goto L_2038AC8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDisposeCargoOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelDisposeCargoOrder)) goto L_20395A8;
            L_2038AC8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniversePassengerTransportOrder) + 0x12C)) goto L_2038AF4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniversePassengerTransportOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniversePassengerTransportOrder)) goto L_20395A8;
            L_2038AF4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseRoamOrder) + 0x12C)) goto L_2038B20;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseRoamOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseRoamOrder)) goto L_20395A8;
            L_2038B20:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseBountyHunterOrder) + 0x12C)) goto L_2038B4C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseBountyHunterOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUniverseBountyHunterOrder)) goto L_20395A8;
            L_2038B4C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreOrder) + 0x12C)) goto L_2038B78;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreOrder)) goto L_20395A8;
            L_2038B78:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUndockOrder) + 0x12C)) goto L_2038BA4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUndockOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelUndockOrder)) goto L_20395A8;
            L_2038BA4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellShipAtNearest) + 0x12C)) goto L_2038BD0;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellShipAtNearest) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelSellShipAtNearest)) goto L_20395A8;
            L_2038BD0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder) + 0x12C)) goto L_2038BFC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRepairFleetOrder)) goto L_20395C8;
            L_2038BFC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder) + 0x12C)) goto L_2038C28;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualRearmFleetOrder)) goto L_2039608;
            L_2038C28:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder) + 0x12C)) goto L_2038C54;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRearmAtNearestFleetOrder)) goto L_2039654;
            L_2038C54:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder) + 0x12C)) goto L_2038C80;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelRepairAtNearestStationOrder)) goto L_2039694;
            L_2038C80:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder) + 0x12C)) goto L_2038CAC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToNearestFriendlyStationOrder)) goto L_20396A0;
            L_2038CAC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder) + 0x12C)) goto L_2038CD8;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelEnterWormholeOrder)) goto L_20396E0;
            L_2038CD8:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder) + 0x12C)) goto L_2038D04;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelExploreSectorOrder)) goto L_203974C;
            L_2038D04:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder) + 0x12C)) goto L_2038D30;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToOrder)) goto L_2039758;
            L_2038D30:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder) + 0x12C)) goto L_2038D5C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelMoveToSectorOrder)) goto L_2039764;
            L_2038D5C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder) + 0x12C)) goto L_2038D88;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelWaitForAutoRepairOrder)) goto L_20397A8;
            L_2038D88:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder) + 0x12C)) goto L_2038DB4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelBuildStationOrder)) goto L_20397E8;
            L_2038DB4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder) + 0x12C)) goto L_2038DE0;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelClaimUnitOrder)) goto L_2039880;
            L_2038DE0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder) + 0x12C)) goto L_2038E0C;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelManualSellShipOrder)) goto L_203988C;
            L_2038E0C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder) + 0x12C)) goto L_2038E38;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.OrderTypes.ModelTowOrder)) goto L_2039898;
            L_2038E38:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t6 = INDIRECT_CALL(MEM64(MEM64(fleetOrder) + 0x198))(fleetOrder, MEM64(MEM64(fleetOrder) + 0x1A0), x2, x3, x4, x5, x6, x7);
            local_0 = t6;
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.Common.FleetOrders.FleetOrderType));
            if (x0 == 0) goto L_20398F0;
            if (x0 == 0) {
                x19 = x0;
                x21 = x0;
                goto L_2038E9C;
            }
            il2cpp_helper_0xB0EA84(x0);
            if (x0 == 0) goto L_2039900;
            x19 = x0;
            x21 = x0;
            L_2038E9C:
            if (MEM32(x21 + 0x18) == 0) goto L_20398FC;
            MEM64(x21 + 0x20) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x19);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot("Unable to save data for objective of type {0}. Does it have any data" /* string literal */);
                goto L_2038ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot("Unable to save data for objective of type {0}. Does it have any data" /* string literal */);
            L_2038ECC:
            UnityEngine.Debug.LogErrorFormat(MEM64(x23), x21);
            goto L_20395A8;
            L_2038EE0:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackFleetOrder);
                goto L_20398F4;
            }
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(x21, MEM64(x19 + 0x58));
            x0 = t7;
            L_2038F20:
            MEM64(x20 + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x0);
            MEM32((x20 + 0x40) + 0x8) = MEM32(x19 + 0x54);
            goto L_20395A8;
            L_2038F40:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.CollectCargoOrder));
            goto L_203905C;
            L_2038F4C:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ScavengeOrder);
                goto L_20398F4;
            }
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(x19 + 0x60));
            MEM64(x20 + 0x40) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t8);
            MEM32((x20 + 0x40) - 0x4) = MEM32(x19 + 0x54);
            goto L_20395A8;
            L_2038FAC:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MineOrder);
                goto L_20398F4;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(x19 + 0x68));
            MEM64(x20 + 0x40) = t9;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t9);
            MEM32((x20 + 0x40) + 0x8) = MEM32(x19 + 0x70);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x58);
                goto L_203901C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x58);
            L_203901C:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_20395A8;
            if (MEM64(x19 + 0x58) == 0) {
                x0 = t10;
                goto L_20398F0;
            }
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(MEM64(x19 + 0x58) + 0x28));
            MEM64(x20 + 0x50) = t11;
            x0 = (x20 + 0x50);
            x1 = t11;
            goto L_20395A4;
            L_2039054:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.DockOrder));
            L_203905C:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            L_2039088:
            x1 = MEM64(x19 + 0x58);
            L_203908C:
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, x1);
            x0 = t12;
            L_2039094:
            MEM64(x20 + 0x40) = x0;
            x0 = (x20 + 0x40);
            x1 = x0;
            goto L_20395A4;
            L_20390A4:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x58);
            MEM8(x20 + 0x40) = MEM8(x19 + 0x54);
            MEM8(x20 + 0x50) = MEM8(x19 + 0x5C);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AIPatrolPathNode, ModelPatrolPathNode>));
            if (x0 == 0) {
                x19 = MEM64(x19 + 0x60);
                goto L_20398F0;
            }
            System.Func<object, object>.ctor(x0, x21, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFleetOrder>b__71_0()));
            t13 = System.Linq.Enumerable.Select<object, object>(MEM64(x19 + 0x60), x0);
            t14 = System.Linq.Enumerable.ToList<object>(t13);
            x0 = t14;
            goto L_2039598;
            L_2039150:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.PatrolPathOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x58);
            MEM8(x20 + 0x40) = MEM8(x19 + 0x54);
            t15 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPatrolPath(x21, MEM64(x19 + 0x60));
            x0 = t15;
            goto L_2039598;
            L_20391A4:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitOrder));
            L_20391AC:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x54);
            goto L_20395A8;
            L_20391E4:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AttackTargetOrder);
                goto L_20398F4;
            }
            t16 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(x19 + 0x60));
            x0 = t16;
            goto L_2038F20;
            L_2039228:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder);
                goto L_20398F4;
            }
            MEM64(x20 + 0x3C) = MEM64(x19 + 0x54);
            MEM8(x20 + 0x44) = MEM8(x19 + 0x5C);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.AutonomousTradeOrder);
                x19 = MEM64(x19 + 0x60);
                goto L_2039288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x19 = MEM64(x19 + 0x60);
            L_2039288:
            if (MEM64(MEM64(x0 + 0xB8) + 0x60) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x60);
                goto L_20392E8;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_20392A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            L_20392A4:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_20398F0;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrder>b__71_1()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x60), x0);
            x21 = x0;
            L_20392E8:
            t17 = System.Linq.Enumerable.Select<object, Int32Enum>(x19, x21);
            t18 = System.Linq.Enumerable.ToList<Int32Enum>(t17);
            x0 = t18;
            goto L_2039598;
            L_2039304:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.JoinFleetOrder);
                goto L_20398F4;
            }
            t19 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(x21, MEM64(x19 + 0x58));
            x0 = t19;
            goto L_2039094;
            L_2039348:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualTradeOrder);
                goto L_20398F4;
            }
            MEM64(x20 + 0x3C) = MEM64(x19 + 0x54);
            t20 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCustomTradeRoute(x21, MEM64(x19 + 0x60));
            x0 = t20;
            goto L_2039598;
            L_2039398:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ProtectOrder));
            L_20393A0:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            MEM8(x20 + 0x39) = MEM8(x19 + 0x58);
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x54);
            MEM8(x20 + 0x40) = MEM8(x19 + 0x59);
            if (MEM8(x19 + 0x5C) == 0) goto L_2039580;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, MEM64(x10));
            x8 = 0;
            x9 = 0;
            goto L_2039588;
            L_2039418:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.SellCargoOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x5C);
            MEM32(x20 + 0x40) = MEM32(x19 + 0x68);
            MEM8(x20 + 0x44) = MEM8(x19 + 0x79);
            MEM8(x20 + 0x45) = MEM8(x19 + 0x54);
            MEM8(x20 + 0x46) = MEM8(x19 + 0x55);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x60);
                goto L_2039488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x60);
            L_2039488:
            t21 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t21 & 1) == 0) goto L_20394C8;
            if (MEM64(x19 + 0x60) == 0) {
                x0 = MEM64(x19 + 0x60);
                goto L_20398F0;
            }
            t22 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(x19 + 0x60));
            t23 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, t22);
            MEM64(x20 + 0x48) = t23;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), t23);
            L_20394C8:
            MEM32(x20 + 0x50) = MEM32(x19 + 0x58);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                x21 = MEM64(x19 + 0x70);
                goto L_20394E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            x21 = MEM64(x19 + 0x70);
            L_20394E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x68) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x68);
                goto L_2039548;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2039504;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            L_2039504:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_20398F0;
            System.Func<object, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFleetOrder>b__71_2()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x68) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x68), x0);
            x22 = x0;
            L_2039548:
            t24 = System.Linq.Enumerable.Select<object, Int32Enum>(x21, x22);
            t25 = System.Linq.Enumerable.ToList<Int32Enum>(t24);
            MEM64(x20 + 0x58) = t25;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), t25);
            MEM8((x20 + 0x58) + 0x8) = MEM8(x19 + 0x78);
            goto L_20395A8;
            L_2039580:
            x8 = 0;
            x9 = 0;
            L_2039588:
            MEM64(x20 + 0x50) = x9;
            MEM64(x20 + 0x58) = x8;
            x1 = MEM64(x19 + 0x70);
            L_2039590:
            t26 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSectorTarget(x21, x1);
            x0 = t26;
            L_2039598:
            MEM64(x20 + 0x48) = x0;
            x0 = (x20 + 0x48);
            x1 = x0;
            L_20395A4:
            IL2CPP_WRITE_BARRIER(x0, x1);
            L_20395A8:
            return x20;
            L_20395C8:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRepairFleetOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x54);
            goto L_2039088;
            L_2039608:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualRearmOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x48) = MEM32(x19 + 0x58);
            MEM32(x20 + 0x3C) = MEM32(x19 + 0x54);
            x1 = MEM64(x19 + 0x60);
            goto L_203908C;
            L_2039654:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RearmAtNearestOrder);
                goto L_20398F4;
            }
            L_2039688:
            MEM64(x20 + 0x3C) = MEM64(x19 + 0x54);
            goto L_20395A8;
            L_2039694:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.RepairAtNearestStationOrder));
            goto L_20391AC;
            L_20396A0:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToNearestFriendlyStationOrder);
                goto L_20398F4;
            }
            MEM8(x20 + 0x39) = MEM8(x19 + 0x54);
            goto L_20395A8;
            L_20396E0:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.EnterWormholeOrder);
                goto L_20398F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x19 + 0x58);
                goto L_2039728;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x19 + 0x58);
            L_2039728:
            t27 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t27 & 1) == 0) goto L_20395A8;
            if (MEM64(x19 + 0x58) == 0) {
                x0 = t27;
                goto L_20398F0;
            }
            x1 = MEM64(MEM64(x19 + 0x58) + 0x68);
            goto L_203908C;
            L_203974C:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ExploreSectorOrder));
            goto L_203976C;
            L_2039758:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToOrder));
            goto L_20393A0;
            L_2039764:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.MoveToSectorOrder));
            L_203976C:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(MEM64(x9) + 0x12C)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(MEM64(x9) + 0x12C)) - 0x8) != MEM64(x9)) {
                x1 = MEM64(x9);
                goto L_20398F4;
            }
            t28 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(x19 + 0x58));
            x0 = t28;
            goto L_2039094;
            L_20397A8:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.WaitForAutoRepairOrder);
                goto L_20398F4;
            }
            MEM32(x20 + 0x44) = MEM32(x19 + 0x5C);
            goto L_2039688;
            L_20397E8:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.BuildStationOrder);
                goto L_20398F4;
            }
            t29 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCustomVariant(x21, MEM64(x19 + 0x60));
            MEM64(x20 + 0x40) = t29;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t29);
            t30 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(x19 + 0x58));
            MEM32(x20 + 0x48) = t30;
            t31 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(x21, MEM64(x19 + 0x68));
            MEM64(x20 + 0x50) = t31;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), t31);
            MEM64((x20 + 0x50) + 0x8) = MEM64(x19 + 0x70);
            MEM32((x20 + 0x50) + 0x10) = MEM32(x19 + 0x78);
            MEM32((x20 + 0x50) + 0x14) = MEM32(x19 + 0x54);
            goto L_20395A8;
            L_2039880:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ClaimUnitOrder));
            goto L_203905C;
            L_203988C:
            x9 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.ManualSellShipOrder));
            goto L_203905C;
            L_2039898:
            if (MEM8(MEM64(x19) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder);
                goto L_20398F4;
            }
            if (MEM64((MEM64(MEM64(x19) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder)) {
                x1 = typeof(Pixelfactor.IP.Engine.Fleets.FleetOrders.TowOrder);
                goto L_20398F4;
            }
            t32 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(x21, MEM64(x19 + 0x58));
            MEM64(x20 + 0x40) = t32;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t32);
            x1 = MEM64(x19 + 0x60);
            goto L_2039590;
            L_20398F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20398F4:
            il2cpp_helper_0xB0EE7C(x19);
            L_20398FC:
            il2cpp_helper_0xB0EBC8(x0);
            L_2039900:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20399C0 Offset: 0x20399C0
        private ModelCustomUnitVariant GetModelCustomVariant(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0B58A) & 1) != 0) {
                x1 = customUnitVariant;
                x20 = customUnitVariant;
                goto L_2039AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CustomUnitVariantBayMod>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant));
            *(0x3B0B58A) = 1;
            L_2039AC0:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (customUnitVariant == 0) goto L_2039DC8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant));
            if (x0 == 0) goto L_2039E04;
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariant.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(customUnitVariant + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(customUnitVariant + 0x10));
            MEM64(x0 + 0x18) = MEM64(customUnitVariant + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(customUnitVariant + 0x18));
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(customUnitVariant + 0x20));
            MEM32((x0 + 0x28) - 0x8) = t1;
            if (MEM64(x0 + 0x28) != 0) {
                x19 = x0;
                x22 = (x0 + 0x28);
                goto L_2039B64;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>));
            if (x0 == 0) goto L_2039E04;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((x0 + 0x28)) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), x0);
            x19 = x0;
            x22 = (x0 + 0x28);
            L_2039B64:
            if (MEM64(x19 + 0x30) != 0) {
                x21 = (x19 + 0x30);
                goto L_2039BA8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>));
            if (x0 == 0) {
                x21 = (x19 + 0x30);
                goto L_2039E04;
            }
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((x19 + 0x30)) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x0);
            x21 = (x19 + 0x30);
            x23 = x0;
            L_2039BA8:
            local_8 = customUnitVariant;
            local_10 = x19;
            if (MEM64(customUnitVariant + 0x28) == 0) {
                x0 = MEM64(customUnitVariant + 0x28);
                goto L_2039E04;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(customUnitVariant + 0x28));
            local_50 = local_18;
            local_60 = local_28;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantBayMod>.Add()));
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoBayItem>.MoveNext()));
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelCustomUnitVariantCargoBayItem>.Add()));
            L_2039C08:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2039CB8;
            }
            if (customUnitVariant == 0) {
                x0 = t3;
                goto L_2039C08;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) {
                x23 = MEM64(x22);
                goto L_2039DEC;
            }
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantBayMod.ctor(x0);
            MEM32(x0 + 0x10) = MEM32(customUnitVariant + 0x10);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelComponentClass(x0, MEM64(customUnitVariant + 0x18));
            MEM32(x0 + 0x14) = t4;
            if (MEM64(x22) == 0) {
                x0 = t4;
                x23 = MEM64(x22);
                goto L_2039DF0;
            }
            MEM32(MEM64(x22) + 0x1C) = (MEM32(MEM64(x22) + 0x1C) + 1);
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t4;
                x23 = MEM64(x22);
                goto L_2039DF4;
            }
            if (MEM64(MEM64(x22) + 0x18) >= MEM32(MEM64(MEM64(x22) + 0x10) + 0x18)) {
                x23 = MEM64(x22);
                x24 = x0;
                x9 = MEM64(x19);
                goto L_2039C9C;
            }
            MEM32(MEM64(x22) + 0x18) = (MEM64(MEM64(x22) + 0x18) + 1);
            MEM64((MEM64(MEM64(x22) + 0x10) + MEM64(MEM64(x22) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x22) + 0x10) + MEM64(MEM64(x22) + 0x18)) + 0x20), x0);
            x23 = MEM64(x22);
            goto L_2039C08;
            L_2039C9C:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            goto L_2039C08;
            L_2039CB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_2039CCC:
            if (MEM64(customUnitVariant + 0x30) == 0) {
                x0 = MEM64(customUnitVariant + 0x30);
                goto L_2039E04;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(customUnitVariant + 0x30));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t5;
            L_2039CFC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2039DAC;
            }
            if (x19 == 0) {
                x0 = t6;
                goto L_2039CFC;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_2039DF8;
            Pixelfactor.IP.SavedGames.V2.Model.CustomVariants.ModelCustomUnitVariantCargoBayItem.ctor(x0);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(x19 + 0x10));
            MEM32(x0 + 0x10) = t7;
            MEM32(x0 + 0x14) = MEM32(x19 + 0x18);
            if (MEM64(x21) == 0) {
                x0 = t7;
                goto L_2039DFC;
            }
            MEM32(MEM64(x21) + 0x1C) = (MEM32(MEM64(x21) + 0x1C) + 1);
            if (MEM64(MEM64(x21) + 0x10) == 0) {
                x0 = t7;
                goto L_2039E00;
            }
            if (MEM64(MEM64(x21) + 0x18) >= MEM32(MEM64(MEM64(x21) + 0x10) + 0x18)) {
                x20 = MEM64(x21);
                x22 = x0;
                x9 = MEM64(x28);
                goto L_2039D90;
            }
            MEM32(MEM64(x21) + 0x18) = (MEM64(MEM64(x21) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21) + 0x10) + MEM64(MEM64(x21) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21) + 0x10) + MEM64(MEM64(x21) + 0x18)) + 0x20), x0);
            goto L_2039CFC;
            L_2039D90:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_2039CFC;
            L_2039DAC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            x0 = x19;
            goto L_2039DCC;
            L_2039DC8:
            x0 = 0;
            L_2039DCC:
            return x0;
            L_2039DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039DFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2039E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2039E2C;
            L_2039E2C:
            if (x1 != 1) {
                x22 = x0;
                goto L_2039E6C;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) {
                x0 = x19;
                goto L_2039DCC;
            }
            il2cpp_helper_0xAF5570(MEM64(t8));
            x22 = x0;
            L_2039E6C:
            x20 = 0;
            goto L_2039E78;
            L_2039E78:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 == 0) goto L_2039EF8;
            il2cpp_helper_0xAF5570(x20);
            if (x1 != 1) {
                x22 = x0;
                goto L_2039ED4;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t10) == 0) {
                x23 = MEM64(t10);
                goto L_2039CCC;
            }
            il2cpp_helper_0xAF5570(MEM64(t10));
            x22 = x0;
            L_2039ED4:
            x23 = 0;
            goto L_2039EE0;
            L_2039EE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x23 != 0) goto L_2039F00;
            L_2039EF8:
            _Unwind_Resume(x22);
            L_2039F00:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x202E170 Offset: 0x202E170
        public ModelSectorTarget GetModelSectorTarget(SectorTarget sceneTarget)
        {
            if ((*(0x3B0B58B) & 1) != 0) {
                x1 = sceneTarget;
                x19 = sceneTarget;
                x20 = this;
                goto L_202E1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget));
            *(0x3B0B58B) = 1;
            L_202E1A0:
            if (sceneTarget == 0) goto L_202E234;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget));
            if (x0 == 0) goto L_202E248;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget.ctor(x0);
            MEM8(x0 + 0x38) = MEM8(sceneTarget + 0x10);
            MEM64(x0 + 0x10) = MEM64(sceneTarget + 0x14);
            MEM32(x0 + 0x18) = MEM32(sceneTarget + 0x1C);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(sceneTarget + 0x30));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, MEM64(sceneTarget + 0x38));
            MEM64(x0 + 0x30) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(sceneTarget + 0x40));
            MEM64(x0 + 0x28) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t3);
            x21 = x0;
            goto L_202E238;
            L_202E234:
            x21 = 0;
            L_202E238:
            return x21;
            L_202E248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20380D0 Offset: 0x20380D0
        private ModelCustomTradeRoute GetModelCustomTradeRoute(AITradeRoute tradeRoute)
        {
            if ((*(0x3B0B58C) & 1) != 0) {
                x1 = tradeRoute;
                x19 = this;
                x20 = tradeRoute;
                goto L_2038110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B58C) = 1;
            L_2038110:
            if (tradeRoute == 0) goto L_2038238;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(tradeRoute + 0x20);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2038130;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(tradeRoute + 0x20);
            x23 = &slot(typeof(UnityEngine.Object));
            L_2038130:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x21 = 0;
                goto L_203823C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute));
            if (x0 == 0) goto L_2038250;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute.ctor(x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(tradeRoute + 0x10);
                goto L_203817C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = x0;
            x22 = MEM64(tradeRoute + 0x10);
            L_203817C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_20381A8;
            }
            if (MEM64(tradeRoute + 0x10) == 0) {
                x0 = MEM64(tradeRoute + 0x10);
                x1 = 0;
                goto L_2038250;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(tradeRoute + 0x10));
            x0 = t3;
            x1 = t3;
            L_20381A8:
            if (this == 0) goto L_2038250;
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x1);
            MEM64(x21 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((x21 + 0x18), t4);
            MEM32((x21 + 0x18) + 0x10) = MEM32(tradeRoute + 0x18);
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(tradeRoute + 0x20));
            MEM32((x21 + 0x18) - 0x8) = t5;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(tradeRoute + 0x28);
                goto L_20381F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(tradeRoute + 0x28);
            L_20381F0:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x1 = 0;
                goto L_203821C;
            }
            if (MEM64(tradeRoute + 0x28) == 0) {
                x0 = MEM64(tradeRoute + 0x28);
                x1 = 0;
                goto L_2038250;
            }
            t7 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(MEM64(tradeRoute + 0x28));
            x1 = t7;
            L_203821C:
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x1);
            MEM64(x21 + 0x20) = t8;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t8);
            goto L_203823C;
            L_2038238:
            x21 = 0;
            L_203823C:
            return x21;
            L_2038250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2036EFC Offset: 0x2036EFC
        public static ModelFleetSettings ExportFleetSettings(FleetSettings settings)
        {
            if ((*(0x3B0B58D) & 1) != 0) {
                x19 = settings;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
                goto L_2036F30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            *(0x3B0B58D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings));
            L_2036F30:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2036F9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.ctor(x0);
            if (settings == 0) goto L_2036F9C;
            MEM8(x0 + 0x20) = MEM8(settings + 0x2C);
            MEM8(x0 + 0x11) = MEM8(settings + 0x1D);
            MEM64(x0 + 0x14) = MEM64(settings + 0x20);
            MEM32(x0 + 0x1C) = MEM32(settings + 0x28);
            MEM64(x0 + 0x24) = MEM64(settings + 0x30);
            MEM8(x0 + 0x10) = MEM8(settings + 0x1C);
            MEM8(x0 + 0x2C) = MEM8(settings + 0x38);
            MEM64(x0 + 0x30) = MEM64(settings + 0x3C);
            return x0;
            L_2036F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2039F84 Offset: 0x2039F84
        private void ExportDockedUnits()
        {
            if ((*(0x3B0B58E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2039FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDockedUnits>b__76_0()));
            *(0x3B0B58E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2039FD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2039FE0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2039FE0:
            if (*(0x3B067FB) != 0) goto L_203A000;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_203A000:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_203A01C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_203A01C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203A068;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDockedUnits>b__76_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_203A068;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_203A068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203A06C Offset: 0x203A06C
        private void ExportWormholes()
        {
            if ((*(0x3B0B58F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_203A0B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportWormholes>b__77_0()));
            *(0x3B0B58F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_203A0B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_203A0C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_203A0C8:
            if (*(0x3B067FB) != 0) goto L_203A0E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_203A0E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_203A104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_203A104:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203A154;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportWormholes>b__77_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_203A154;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsOfType(MEM64(MEM64(x0 + 0xB8) + 0x10), 8, x0); // tail call
            return;
            L_203A154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203A158 Offset: 0x203A158
        private void ExportPassengerGroups()
        {
            if ((*(0x3B0B590) & 1) != 0) {
                x19 = this;
                goto L_203A1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<PassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<PassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<PassengerGroup, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportPassengerGroups>b__78_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B590) = 1;
            L_203A1F0:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_203A3F0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PassengerGroups(this.engine);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203A224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203A224:
            if (MEM64(MEM64(x8 + 0xB8) + 0x70) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x70);
                goto L_203A290;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<PassengerGroup, bool>));
                goto L_203A24C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<PassengerGroup, bool>));
            x8 = MEM64(x23);
            L_203A24C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203A3F0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportPassengerGroups>b__78_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x70), x0);
            x21 = x0;
            L_203A290:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            t3 = System.Linq.Enumerable.ToArray<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_203A3F0;
            }
            if (MEM32(t3 + 0x18) < 1) goto L_203A3D8;
            x0 = t3;
            x20 = t3;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup));
            x8 = MEM32(t3 + 0x18);
            L_203A2E0:
            if (x23 >= x8) goto L_203A3F4;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_203A3F0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64((x20 + x23) + 0x20) + 0x18);
                x26 = MEM64((x20 + x23) + 0x20);
                goto L_203A308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64((x20 + x23) + 0x20) + 0x18);
            x26 = MEM64((x20 + x23) + 0x20);
            L_203A308:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_203A3C8;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x26 + 0x18));
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) goto L_203A3F0;
            Pixelfactor.IP.SavedGames.V2.Model.ModelPassengerGroup.ctor(x0);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x26 + 0x20));
            MEM64(x0 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t6);
            MEM64(x0 + 0x38) = MEM64(x26 + 0x30);
            MEM32(x0 + 0x10) = MEM32(x26 + 0x48);
            MEM32(x0 + 0x30) = MEM32(x26 + 0x3C);
            MEM32(x0 + 0x40) = ((MEM32(x26 + 0x10) & 0xff) != 0 ? MEM32(x26 + 0x14) : ~0);
            t7 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x26 + 0x40));
            MEM64(x0 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t7);
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelPassengerGroup(this, t5, x0);
            L_203A3C8:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_203A2E0;
            }
            L_203A3D8:
            return;
            L_203A3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203A3F4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x203A3F8 Offset: 0x203A3F8
        private void AddModelPassengerGroup(ModelUnit modelUnit, ModelPassengerGroup modelPassengerGroup)
        {
            if ((*(0x3B0B591) & 1) != 0) {
                x0 = this;
                x1 = modelUnit;
                x19 = modelPassengerGroup;
                x2 = modelPassengerGroup;
                x20 = modelUnit;
                x21 = this;
                goto L_203A43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add()));
            *(0x3B0B591) = 1;
            L_203A43C:
            if (modelPassengerGroup == 0) goto L_203A4E4;
            if (this.passengerGroupsById == 0) {
                x0 = this.passengerGroupsById;
                goto L_203A4E4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.passengerGroupsById, MEM32(modelPassengerGroup + 0x10), modelPassengerGroup);
            if (modelUnit == 0) goto L_203A4E4;
            if (MEM64(modelUnit + 0x98) == 0) {
                x0 = MEM64(modelUnit + 0x98);
                goto L_203A4E4;
            }
            MEM32(MEM64(modelUnit + 0x98) + 0x1C) = (MEM32(MEM64(modelUnit + 0x98) + 0x1C) + 1);
            if (MEM64(MEM64(modelUnit + 0x98) + 0x10) == 0) {
                x0 = MEM64(modelUnit + 0x98);
                goto L_203A4E4;
            }
            if (MEM64(MEM64(modelUnit + 0x98) + 0x18) >= MEM32(MEM64(MEM64(modelUnit + 0x98) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelPassengerGroup>.Add());
                goto L_203A4C4;
            }
            MEM32(MEM64(modelUnit + 0x98) + 0x18) = (MEM64(MEM64(modelUnit + 0x98) + 0x18) + 1);
            MEM64((MEM64(MEM64(modelUnit + 0x98) + 0x10) + MEM64(MEM64(modelUnit + 0x98) + 0x18)) + 0x20) = modelPassengerGroup;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(modelUnit + 0x98) + 0x10) + MEM64(MEM64(modelUnit + 0x98) + 0x18)) + 0x20), modelPassengerGroup); // tail call
            return;
            L_203A4C4:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(modelUnit + 0x98) + 0x10) + MEM64(MEM64(modelUnit + 0x98) + 0x18)) + 0x20), modelPassengerGroup); // tail call
            return;
            L_203A4E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203A4E8 Offset: 0x203A4E8
        private void ExportFactionIntel()
        {
            if ((*(0x3B0B592) & 1) != 0) {
                x0 = this;
                x21 = this;
                goto L_203A6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Unit, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelSector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelUnit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionShipIntel>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_5()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_4()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_6()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B592) = 1;
            L_203A6D0:
            local_c8 = 0;
            local_d0 = 0;
            local_c0 = 0;
            local_b0 = 0;
            local_90 = f0;
            local_98 = f0;
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            if (this.engine == 0) goto L_203B1AC;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_203B1AC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_10 = ((sp + 0x60) | 8);
            local_18 = this;
            local_c0 = local_20;
            local_d0 = local_30;
            x0 = t1;
            x19 = 0x3b06000;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_203A748:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0xc0));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_203B0B4;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_203B160;
            }
            if (MEM64(x22 + 0xA0) == 0) {
                x0 = MEM64(x22 + 0xA0);
                goto L_203B164;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.TrimInvalidDiscoveredUnits(MEM64(x22 + 0xA0));
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_203B168;
            }
            if (MEM64(x22 + 0xA0) == 0) {
                x0 = MEM64(x22 + 0xA0);
                goto L_203B16C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.get_AllDiscoveredUnitsExcludingOwned(MEM64(x22 + 0xA0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x23 = t3;
                x24 = MEM64(t3 + 0xB8);
                x25 = t4;
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203A7CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x23 = t3;
            x24 = MEM64(t3 + 0xB8);
            x25 = t4;
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203A7CC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x78) != 0) {
                x26 = MEM64(MEM64(x8 + 0xB8) + 0x78);
                goto L_203A84C;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_203A7F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203A7F4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_203B19C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_0()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x78) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x78), x0);
            x26 = x0;
            L_203A84C:
            t5 = System.Linq.Enumerable.Where<object>(x25, x26);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, ModelUnit>));
            if (x0 == 0) {
                x25 = t5;
                goto L_203B170;
            }
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_1()));
            t6 = System.Linq.Enumerable.Select<object, object>(t5, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x25 = t6;
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203A8E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x25 = t6;
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203A8E0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x80) != 0) {
                x26 = MEM64(MEM64(x8 + 0xB8) + 0x80);
                goto L_203A960;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_203A908;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203A908:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelUnit, bool>));
            if (x0 == 0) goto L_203B1A0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_2()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x80) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x80), x0);
            x26 = x0;
            L_203A960:
            t7 = System.Linq.Enumerable.Where<object>(x25, x26);
            t8 = System.Linq.Enumerable.ToList<object>(t7);
            if (x24 == 0) {
                x0 = t8;
                x1 = t8;
                goto L_203B174;
            }
            MEM64(x24 + 0x18) = t8;
            IL2CPP_WRITE_BARRIER((x24 + 0x18), t8);
            if (MEM64(x22 + 0xA0) == 0) {
                x0 = MEM64(x22 + 0xA0);
                goto L_203B178;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetCopyOfDiscoveredSectors(MEM64(x22 + 0xA0));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, ModelSector>));
            if (x0 == 0) {
                x25 = t9;
                goto L_203B17C;
            }
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_3()));
            t10 = System.Linq.Enumerable.Select<object, object>(t9, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xB8);
                x25 = t10;
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203AA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x24 = MEM64(x23 + 0xB8);
            x25 = t10;
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203AA2C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x88) != 0) {
                x26 = MEM64(MEM64(x8 + 0xB8) + 0x88);
                goto L_203AAAC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_203AA54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203AA54:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSector, bool>));
            if (x0 == 0) goto L_203B1A4;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_4()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x88) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x88), x0);
            x26 = x0;
            L_203AAAC:
            t11 = System.Linq.Enumerable.Where<object>(x25, x26);
            t12 = System.Linq.Enumerable.ToList<object>(t11);
            if (x24 == 0) {
                x0 = t12;
                x1 = t12;
                goto L_203B180;
            }
            MEM64(x24 + 0x10) = t12;
            IL2CPP_WRITE_BARRIER((x24 + 0x10), t12);
            if (MEM64(x22 + 0xA0) == 0) goto L_203B184;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<int, ModelUnit>));
            if (x0 == 0) {
                x25 = MEM64(MEM64(x22 + 0xA0) + 0x40);
                goto L_203B188;
            }
            System.Func<int, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactionIntel>b__80_5()));
            t13 = System.Linq.Enumerable.Select<int, object>(MEM64(MEM64(x22 + 0xA0) + 0x40), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0xB8);
                x25 = t13;
                x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                goto L_203AB70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x24 = MEM64(x23 + 0xB8);
            x25 = t13;
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203AB70:
            if (MEM64(MEM64(x8 + 0xB8) + 0x90) != 0) {
                x26 = MEM64(MEM64(x8 + 0xB8) + 0x90);
                goto L_203ABF0;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_203AB98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            L_203AB98:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelUnit, bool>));
            if (x0 == 0) goto L_203B1A8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionIntel>b__80_6()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x90) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xB8) + 0x90), x0);
            x26 = x0;
            L_203ABF0:
            t14 = System.Linq.Enumerable.Where<object>(x25, x26);
            t15 = System.Linq.Enumerable.ToList<object>(t14);
            if (x24 == 0) {
                x0 = t15;
                x1 = t15;
                goto L_203B18C;
            }
            MEM64(x24 + 0x20) = t15;
            IL2CPP_WRITE_BARRIER((x24 + 0x20), t15);
            if (MEM64(x22 + 0xA0) == 0) {
                x0 = MEM64(x22 + 0xA0);
                goto L_203B190;
            }
            t16 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetAllDiscoveredUnitIdsOfType(MEM64(x22 + 0xA0), 1);
            if (t16 == 0) {
                x0 = t16;
                goto L_203A748;
            }
            if (MEM16(MEM64(t16) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<int>);
                x24 = t16;
                goto L_203AC80;
            }
            x0 = t16;
            x1 = typeof(System.Collections.Generic.IEnumerable<int>);
            x10 = (MEM64(MEM64(t16) + 0xB0) + 8);
            x24 = t16;
            x8 = MEM64(t16);
            x9 = MEM16(MEM64(t16) + 0x12A);
            L_203AC68:
            if (MEM64(x10 - 0x8) == x1) goto L_203AC90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203AC68;
            }
            L_203AC80:
            il2cpp_helper_0xB00148(x24);
            goto L_203AC9C;
            L_203AC90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203AC9C:
            t17 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t17 == 0) {
                x0 = t17;
                goto L_203B038;
            }
            x0 = t17;
            x24 = t17;
            L_203ACB0:
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_203ACE0;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_203ACC8:
            if (MEM64(x10 - 0x8) == x1) goto L_203ACF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203ACC8;
            }
            L_203ACE0:
            il2cpp_helper_0xB00148(x24);
            goto L_203ACFC;
            L_203ACF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203ACFC:
            t18 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_203AF98;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<int>);
                goto L_203AD44;
            }
            x0 = t18;
            x1 = typeof(System.Collections.Generic.IEnumerator<int>);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_203AD2C:
            if (MEM64(x10 - 0x8) == x1) goto L_203AD54;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203AD2C;
            }
            L_203AD44:
            il2cpp_helper_0xB00148(x24);
            goto L_203AD60;
            L_203AD54:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203AD60:
            t19 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x26 = t19;
                goto L_203AD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x26 = t19;
            L_203AD80:
            if (MEM8(x19 + 0x7FB) != 0) goto L_203AD98;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x19 + 0x7FB) = 1;
            L_203AD98:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_203ADAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_203ADAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_203B008;
            }
            t20 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x26);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x25 = t20;
                goto L_203ADD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x25 = t20;
            L_203ADD8:
            t21 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_203ACB0;
            }
            if (x25 == 0) {
                x0 = t21;
                goto L_203B010;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x27 = MEM64(x25 + 0xA8);
                goto L_203AE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x27 = MEM64(x25 + 0xA8);
            L_203AE04:
            t22 = UnityEngine.Object.op_Inequality(x27, x22);
            if ((t22 & 1) == 0) {
                x0 = t22;
                goto L_203ACB0;
            }
            local_128 = 0;
            System.Nullable<float>.ctor((sp + 0x128), methodof(System.Nullable<float>..ctor()));
            if (MEM64(x22 + 0xA0) == 0) goto L_203B018;
            t23 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveryData(MEM64(x22 + 0xA0), x26, 0);
            local_80 = local_20;
            local_88 = local_28;
            local_a0 = local_40;
            local_b0 = local_50;
            if (local_20 == 0) {
                x0 = t23;
                goto L_203ACB0;
            }
            t24 = System.Nullable<FactionIntel.DiscoveredUnitData>.get_Value((sp + 0x80));
            if (MEM64(x23 + 0xB8) == 0) {
                x0 = t24;
                goto L_203B020;
            }
            local_60 = f0;
            local_68 = f0;
            t25 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, local_28);
            local_68 = t25;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) | 8), t25);
            local_70 = local_30;
            local_78 = this;
            t26 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x25);
            local_60 = t26;
            IL2CPP_WRITE_BARRIER((sp + 0x60), t26);
            local_7c = (f8 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f8)));
            local_20 = t26;
            local_28 = t25;
            if (MEM64(MEM64(x23 + 0xB8) + 0x28) == 0) goto L_203B028;
            local_e0 = t26;
            local_e8 = t25;
            MEM32(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x1C) = (MEM32(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x10) == 0) goto L_203B030;
            if (MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<ModelFactionShipIntel>.Add());
                x26 = MEM64(MEM64(x23 + 0xB8) + 0x28);
                goto L_203AF74;
            }
            MEM32(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18) = (MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x10) + MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18)) + 0x20) = t26;
            MEM64((MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x10) + MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18)) + 0x28) = t25;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x10) + MEM64(MEM64(MEM64(x23 + 0xB8) + 0x28) + 0x18)) + 0x20), 0);
            goto L_203ACB0;
            L_203AF74:
            local_100 = t26;
            local_108 = t25;
            System.Collections.Generic.List<ModelFactionShipIntel>.AddWithResize(x26, (sp + 0x100));
            goto L_203ACB0;
            L_203AF98:
            if (x24 == 0) {
                x25 = 0;
                goto L_203B000;
            }
            if (MEM16(MEM64(x24) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_203AFD8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x24) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x24);
            x9 = MEM16(MEM64(x24) + 0x12A);
            L_203AFC0:
            if (MEM64(x10 - 0x8) == x1) goto L_203AFE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203AFC0;
            }
            L_203AFD8:
            il2cpp_helper_0xB00148(x24);
            goto L_203AFF4;
            L_203AFE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203AFF4:
            t27 = INDIRECT_CALL(MEM64(x0))(x24, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t27;
            L_203B000:
            if (x25 == 0) goto L_203A748;
            goto L_203B194;
            L_203B008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B018:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B160;
            L_203B038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B194;
            L_203B0B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xc0));
            L_203B0C8:
            return;
            L_203B160:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B16C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B194:
            il2cpp_helper_0xAF5570(x25);
            L_203B19C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203B1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203B27C;
            L_203B27C:
            if (x1 != 1) {
                x23 = x0;
                goto L_203B2BC;
            }
            t28 = __cxa_begin_catch(x0);
            t29 = __cxa_end_catch(t28);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xc0));
            if (MEM64(t28) == 0) goto L_203B0C8;
            il2cpp_helper_0xAF5570(MEM64(t28));
            x23 = x0;
            L_203B2BC:
            x19 = 0;
            goto L_203B2C8;
            L_203B2C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0xc0));
            if (x19 != 0) goto L_203B2E8;
            _Unwind_Resume(x23);
            L_203B2E8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203B2F4 Offset: 0x203B2F4
        private void ExportUnits()
        {
            if ((*(0x3B0B593) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_203B340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnits>b__81_0()));
            *(0x3B0B593) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_203B340:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_203B350;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_203B350:
            if (*(0x3B067FB) != 0) goto L_203B370;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_203B370:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_203B38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(System.Action<Unit>));
            L_203B38C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203B3D8;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnits>b__81_0()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_203B3D8;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnits(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_203B3D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203B3DC Offset: 0x203B3DC
        private void AddModelUnit(ModelUnit modelUnit)
        {
            if ((*(0x3B0B594) & 1) != 0) {
                x0 = this;
                x1 = modelUnit;
                x19 = modelUnit;
                x20 = this;
                goto L_203B418;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.Add()));
            *(0x3B0B594) = 1;
            L_203B418:
            if (modelUnit == 0) goto L_203B4BC;
            if (this.unitsById == 0) {
                x0 = this.unitsById;
                goto L_203B4BC;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.unitsById, MEM32(modelUnit + 0x10), modelUnit);
            if (this.savedGame == 0) goto L_203B4BC;
            if (MEM64(this.savedGame + 0x40) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_203B4BC;
            }
            MEM32(MEM64(this.savedGame + 0x40) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x40) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x40);
                goto L_203B4BC;
            }
            if (MEM64(MEM64(this.savedGame + 0x40) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x40) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelUnit>.Add());
                goto L_203B4A0;
            }
            MEM32(MEM64(this.savedGame + 0x40) + 0x18) = (MEM64(MEM64(this.savedGame + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x40) + 0x10) + MEM64(MEM64(this.savedGame + 0x40) + 0x18)) + 0x20) = modelUnit;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x40) + 0x10) + MEM64(MEM64(this.savedGame + 0x40) + 0x18)) + 0x20), modelUnit); // tail call
            return;
            L_203B4A0:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x40) + 0x10) + MEM64(MEM64(this.savedGame + 0x40) + 0x18)) + 0x20), modelUnit); // tail call
            return;
            L_203B4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203B4C0 Offset: 0x203B4C0
        private ModelUnit ExportUnit(Unit unit)
        {
            if ((*(0x3B0B595) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
                goto L_203B5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitShipTraderItem, ModelUnitShipTraderItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelUnitShipTraderItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitShipTraderItem, ModelUnitShipTraderItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnit>b__83_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B595) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnit));
            L_203B5DC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnit.ctor(x0);
            if (unit == 0) goto L_203BDF4;
            MEM32(x0 + 0x10) = MEM32(unit + 0xD8);
            if (MEM64(unit + 0xE0) == 0) goto L_203BDF4;
            if (MEM64(MEM64(unit + 0xE0) + 0xC8) == 0) goto L_203BDF4;
            if (MEM32(unit + 0x60) != MEM32(MEM64(MEM64(unit + 0xE0) + 0xC8) + 0x60)) {
                x20 = x0;
                x25 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_203B630;
            }
            x20 = x0;
            x25 = &slot(methodof(System.Nullable<float>..ctor()));
            x8 = 0;
            goto L_203B644;
            L_203B630:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x25));
            x8 = 0;
            L_203B644:
            MEM64(x20 + 0xB8) = x8;
            if (MEM64(unit + 0xE0) == 0) goto L_203BDF4;
            if (MEM64(MEM64(unit + 0xE0) + 0xC8) == 0) goto L_203BDF4;
            if (MEM32(unit + 0x38) != MEM32(MEM64(MEM64(unit + 0xE0) + 0xC8) + 0x38)) goto L_203B670;
            x8 = 0;
            goto L_203B684;
            L_203B670:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x25));
            x8 = 0;
            L_203B684:
            MEM64(x20 + 0xC0) = x8;
            MEM32(x20 + 0x14) = MEM32(unit + 0x48);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(unit + 0xE0));
            MEM32(x20 + 0x18) = t1;
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(unit + 0x20));
            MEM64(x20 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t2);
            t3 = UnityEngine.Component.get_transform(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_203BDF4;
            }
            UnityEngine.Transform.get_localPosition(t3);
            MEM64(x20 + 0x28) = f0;
            MEM64(x20 + 0x30) = f1;
            MEM32(x20 + 0x30) = f2;
            t4 = UnityEngine.Component.get_transform(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_203BDF4;
            }
            UnityEngine.Transform.get_localRotation(t4);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            MEM64(x20 + 0x34) = f0;
            MEM64(x20 + 0x3C) = f1;
            MEM32(x20 + 0x3C) = f2;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t5 != 0x100) {
                f8 = *(0x2ADDC48);
                goto L_203B758;
            }
            t6 = UnityEngine.Component.GetComponent<object>(unit);
            if (t6 == 0) {
                x0 = t6;
                goto L_203BDF4;
            }
            MEM64(x20 + 0x34) = MEM64(t6 + 0x18);
            f2 = MEM32(t6 + 0x20);
            goto L_203B790;
            L_203B758:
            t7 = UnityEngine.Component.get_transform(unit);
            if (t7 == 0) {
                x0 = t7;
                goto L_203BDF4;
            }
            UnityEngine.Transform.get_localRotation(t7);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            MEM64(x20 + 0x34) = f0;
            MEM64(x20 + 0x3C) = f1;
            L_203B790:
            MEM32(x20 + 0x3C) = f2;
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(unit + 0xA8));
            MEM64(x20 + 0x40) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), t8);
            MEM64(x20 + 0x70) = MEM64(unit + 0xE8);
            IL2CPP_WRITE_BARRIER((x20 + 0x70), MEM64(unit + 0xE8));
            MEM64(x20 + 0x78) = MEM64(unit + 0xF0);
            IL2CPP_WRITE_BARRIER((x20 + 0x78), MEM64(unit + 0xF0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x80);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_203B7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0x80);
            x26 = &slot(typeof(UnityEngine.Object));
            L_203B7EC:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_203B864;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitCargoData.ctor(x0);
            if (MEM64(unit + 0x80) == 0) goto L_203BDF4;
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(MEM64(unit + 0x80) + 0x18));
            MEM32(x0 + 0x10) = t10;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t10;
                goto L_203BDF4;
            }
            MEM32(x0 + 0x14) = MEM32(MEM64(unit + 0x80) + 0x38);
            MEM8(x0 + 0x18) = MEM8(MEM64(unit + 0x80) + 0x28);
            MEM64(x0 + 0x20) = MEM64(MEM64(unit + 0x80) + 0x30);
            MEM64(x20 + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), x0);
            L_203B864:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x98);
                goto L_203B878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(unit + 0x98);
            L_203B878:
            t11 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t11 & 1) == 0) goto L_203B8E8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitDebrisData.ctor(x0);
            if (MEM64(unit + 0x98) == 0) goto L_203BDF4;
            MEM32(x0 + 0x10) = MEM32(MEM64(unit + 0x98) + 0x38);
            MEM64(x0 + 0x18) = MEM64(MEM64(unit + 0x98) + 0x28);
            MEM8(x0 + 0x14) = MEM8(MEM64(unit + 0x98) + 0x20);
            t12 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(MEM64(unit + 0x98) + 0x30));
            MEM32(x0 + 0x20) = t12;
            MEM64(x20 + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), x0);
            L_203B8E8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x78);
                goto L_203B8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(unit + 0x78);
            L_203B8FC:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_203B950;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitAsteroidData.ctor(x0);
            if (MEM64(unit + 0x78) == 0) goto L_203BDF4;
            MEM32(x0 + 0x10) = MEM32(MEM64(unit + 0x78) + 0x18);
            MEM64(x20 + 0x68) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x68), x0);
            L_203B950:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x88);
                goto L_203B964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(unit + 0x88);
            L_203B964:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) goto L_203BA54;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_203BDF4;
            }
            t15 = Pixelfactor.IP.Engine.UnitComponentHolder.get_CustomShipTrader(MEM64(unit + 0x88));
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t15;
                goto L_203B9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t15;
            L_203B9A0:
            t16 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t16 & 1) == 0) goto L_203BA54;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderData.ctor(x0);
            if (x23 == 0) goto L_203BDF4;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitShipTraderItem, ModelUnitShipTraderItem>));
            if (x0 == 0) goto L_203BDF4;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnit>b__83_0()));
            t17 = System.Linq.Enumerable.Select<object, object>(MEM64(x23 + 0x20), x0);
            t18 = System.Linq.Enumerable.ToList<object>(t17);
            MEM64(x0 + 0x10) = t18;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t18);
            MEM64(x20 + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x58), x0);
            L_203BA54:
            t19 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t19 != 0x80) goto L_203BB4C;
            t20 = UnityEngine.Component.GetComponent<object>(unit);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitProjectileData.ctor(x0);
            if (t20 == 0) goto L_203BDF4;
            t21 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(t20 + 0x50));
            MEM64(x0 + 0x10) = t21;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t21);
            t22 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(t20 + 0x58));
            MEM64(x0 + 0x18) = t22;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t22);
            MEM64((x0 + 0x18) + 0x8) = MEM64(t20 + 0x30);
            MEM32((x0 + 0x18) + 0x10) = MEM32(t20 + 0x48);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelDamageType.ctor(x0);
            if (MEM64(t20 + 0x20) == 0) goto L_203BDF4;
            MEM64(x0 + 0x10) = MEM64(MEM64(t20 + 0x20) + 0x10);
            MEM32(x0 + 0x18) = MEM32(MEM64(t20 + 0x20) + 0x18);
            MEM64(x0 + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), x0);
            MEM64(x20 + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x60), x0);
            L_203BB4C:
            if (MEM8(unit + 0x18) == 0) goto L_203BC74;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x70);
                goto L_203BB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(unit + 0x70);
            L_203BB68:
            t23 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t23 & 1) == 0) goto L_203BC74;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitActiveData.ctor(x0);
            MEM64(x20 + 0xB0) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0xB0), x0);
            if (MEM64(unit + 0x70) == 0) goto L_203BDF4;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = (x20 + 0xB0);
                x22 = MEM64(MEM64(unit + 0x70) + 0xC8);
                goto L_203BBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = (x20 + 0xB0);
            x22 = MEM64(MEM64(unit + 0x70) + 0xC8);
            L_203BBCC:
            t24 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t24 & 1) == 0) {
                x0 = t24;
                x8 = MEM64(unit + 0x70);
                goto L_203BC0C;
            }
            if (MEM64(unit + 0x70) == 0) {
                x0 = t24;
                goto L_203BDF4;
            }
            if (MEM64(MEM64(unit + 0x70) + 0xC8) == 0) {
                x0 = t24;
                goto L_203BDF4;
            }
            if (MEM32(MEM64(MEM64(unit + 0x70) + 0xC8) + 0x18) == 0) {
                x8 = MEM64(unit + 0x70);
                goto L_203BC10;
            }
            if (MEM64(x21) == 0) {
                x0 = t24;
                goto L_203BDF4;
            }
            MEM32(MEM64(x21) + 0x1C) = MEM32(MEM64(MEM64(unit + 0x70) + 0xC8) + 0x18);
            x8 = MEM64(unit + 0x70);
            goto L_203BC10;
            L_203BC0C:
            if (x8 == 0) goto L_203BDF4;
            L_203BC10:
            t25 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(x8);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t25;
                goto L_203BC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t25;
            L_203BC34:
            t26 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t26 & 1) == 0) goto L_203BC74;
            if (MEM64(unit + 0x70) == 0) {
                x0 = MEM64(unit + 0x70);
                goto L_203BDF4;
            }
            t27 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(MEM64(unit + 0x70));
            if (t27 == 0) {
                x0 = t27;
                goto L_203BDF4;
            }
            t28 = UnityEngine.Rigidbody.get_velocity(t27);
            if (MEM64(x21) == 0) {
                x0 = t28;
                goto L_203BDF4;
            }
            MEM64(MEM64(x21) + 0x10) = f0;
            MEM64(MEM64(x21) + 0x18) = f1;
            MEM32(MEM64(x21) + 0x18) = f2;
            L_203BC74:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x90);
                goto L_203BC88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(unit + 0x90);
            L_203BC88:
            t29 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t29 & 1) == 0) {
                x0 = t29;
                goto L_203BD88;
            }
            t30 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.UnitDestructableNeedsSaving(t29, MEM64(unit + 0x90));
            if ((t30 & 1) == 0) goto L_203BD34;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData));
            if (x0 == 0) goto L_203BDF4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitHealthData.ctor(x0);
            if (MEM64(unit + 0x90) == 0) goto L_203BDF4;
            MEM8(x0 + 0x10) = MEM8(MEM64(unit + 0x90) + 0x2D);
            MEM32(x0 + 0x14) = MEM32(MEM64(unit + 0x90) + 0x38);
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_203BDF4;
            }
            t31 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(MEM64(unit + 0xE0));
            if (MEM32(MEM64(unit + 0x90) + 0x3C) == t31) {
                x21 = x0;
                x8 = 0;
                goto L_203BD20;
            }
            if (MEM64(unit + 0x90) == 0) goto L_203BDF4;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x25));
            x21 = x0;
            x8 = 0;
            L_203BD20:
            MEM64(x21 + 0x18) = x8;
            MEM64(x20 + 0x88) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x88), x21);
            L_203BD34:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_203BD4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_203BD4C:
            t32 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t32 & 1) == 0) {
                x0 = t32;
                x8 = MEM64(unit + 0x90);
                goto L_203BD70;
            }
            if (MEM64(unit + 0x90) == 0) {
                x0 = t32;
                goto L_203BDF4;
            }
            MEM32(x20 + 0x94) = MEM32(MEM64(unit + 0x90) + 0x28);
            x0 = t32;
            x8 = MEM64(unit + 0x90);
            goto L_203BD74;
            L_203BD70:
            if (x8 == 0) goto L_203BDF4;
            L_203BD74:
            MEM8(x20 + 0x91) = (MEM8(x8 + 0x18) ^ 1);
            MEM8(x20 + 0x90) = MEM8(x8 + 0x2C);
            L_203BD88:
            if (MEM64(unit + 0xE0) == 0) goto L_203BDF4;
            if (MEM64(MEM64(unit + 0xE0) + 0xC8) == 0) goto L_203BDF4;
            t33 = System.String.op_Inequality(MEM64(unit + 0x28), MEM64(MEM64(MEM64(unit + 0xE0) + 0xC8) + 0x28));
            if ((t33 & 1) == 0) goto L_203BDCC;
            t34 = System.String.IsNullOrWhiteSpace(MEM64(unit + 0x28));
            if ((t34 & 1) != 0) goto L_203BDCC;
            MEM64(x20 + 0xC8) = MEM64(unit + 0x28);
            IL2CPP_WRITE_BARRIER((x20 + 0xC8), MEM64(unit + 0x28));
            L_203BDCC:
            return x20;
            L_203BDF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203BDF8 Offset: 0x203BDF8
        private bool UnitDestructableNeedsSaving(DestructableUnit destructableUnit)
        {
            if ((*(0x3B0B596) & 1) != 0) {
                x0 = this;
                x1 = destructableUnit;
                x19 = destructableUnit;
                goto L_203BE28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B596) = 1;
            L_203BE28:
            if (destructableUnit == 0) goto L_203BED4;
            if (MEM8(destructableUnit + 0x2D) == 0) goto L_203BE3C;
            L_203BE34:
            x0 = 1;
            goto L_203BEC4;
            L_203BE3C:
            if (MEM64(destructableUnit + 0x20) == 0) goto L_203BED4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(destructableUnit + 0x20) + 0x80);
                goto L_203BE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(destructableUnit + 0x20) + 0x80);
            L_203BE60:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                f8 = MEM32(destructableUnit + 0x38);
                x0 = t1;
                goto L_203BE98;
            }
            if (MEM64(destructableUnit + 0x20) == 0) {
                x0 = t1;
                goto L_203BED4;
            }
            if (MEM64(MEM64(destructableUnit + 0x20) + 0x80) == 0) {
                x0 = MEM64(MEM64(destructableUnit + 0x20) + 0x80);
                goto L_203BED4;
            }
            t2 = Pixelfactor.IP.Engine.Cargo.GetHealthBasedOnVolume(MEM64(MEM64(destructableUnit + 0x20) + 0x80));
            goto L_203BEC0;
            L_203BE98:
            if (f8 != MEM32(destructableUnit + 0x3C)) goto L_203BE34;
            if (MEM64(destructableUnit + 0x20) == 0) goto L_203BED4;
            if (MEM64(MEM64(destructableUnit + 0x20) + 0xE0) == 0) {
                x0 = MEM64(MEM64(destructableUnit + 0x20) + 0xE0);
                goto L_203BED4;
            }
            t3 = Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(MEM64(MEM64(destructableUnit + 0x20) + 0xE0));
            L_203BEC0:
            x0 = (MEM32(destructableUnit + 0x3C) != t3 ? 1 : 0);
            L_203BEC4:
            return x0;
            L_203BED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203BED8 Offset: 0x203BED8
        private void ExportUnitComponents()
        {
            if ((*(0x3B0B597) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_203BF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnitComponents>b__85_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportUnitComponents>b__85_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B597) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_203BF4C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_203BF5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_203BF5C:
            if (*(0x3B067FB) != 0) goto L_203BF7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_203BF7C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                x21 = &slot(typeof(System.Action<Unit>));
                goto L_203BF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            x21 = &slot(typeof(System.Action<Unit>));
            L_203BF98:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203C070;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportUnitComponents>b__85_0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x21 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_203BFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x21 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_203BFE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x98) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x98);
                goto L_203C04C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_203C008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_203C008:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_203C070;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportUnitComponents>b__85_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x98), x0);
            x20 = x0;
            L_203C04C:
            if (x19 == 0) goto L_203C070;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x19, x21, x20); // tail call
            return;
            L_203C070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203C074 Offset: 0x203C074
        private ModelComponentUnitData ExportUnitComponentData(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0B598) & 1) != 0) {
                x1 = unitComponents;
                x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
                x20 = unitComponents;
                goto L_203C27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoFactoryItem, ModelComponentUnitFactoryItemData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelComponentUnitFactoryItemData>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoFactoryItem, ModelComponentUnitFactoryItemData>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportUnitComponentData>b__86_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B598) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData));
            L_203C27C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitData.ctor(x0);
            if (unitComponents == 0) {
                x19 = x0;
                goto L_203CE9C;
            }
            MEM32(x0 + 0xB8) = MEM32(unitComponents + 0x170);
            MEM64(x0 + 0x20) = MEM64(unitComponents + 0x168);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(unitComponents + 0x168));
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(unitComponents);
            if (t1 == 0) {
                x0 = t1;
                x19 = x0;
                goto L_203CE9C;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetTurnRate(t1);
            if (MEM32(unitComponents + 0x1C) == t2) {
                x19 = x0;
                x27 = &slot(methodof(System.Nullable<float>..ctor()));
                x8 = 0;
                goto L_203C308;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x19 = x0;
            x27 = &slot(methodof(System.Nullable<float>..ctor()));
            x8 = 0;
            L_203C308:
            MEM64(x19 + 0x30) = x8;
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(unitComponents);
            if (t3 == 0) {
                x0 = t3;
                goto L_203CE9C;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.GetTurnAcceleration(t3);
            if (MEM32(unitComponents + 0x18) == t4) {
                x8 = 0;
                goto L_203C34C;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x27));
            x8 = 0;
            L_203C34C:
            MEM64(x19 + 0x38) = x8;
            t5 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(unitComponents);
            if (t5 == 0) {
                x0 = t5;
                goto L_203CE9C;
            }
            if (MEM64(t5 + 0xC8) == 0) {
                x0 = MEM64(t5 + 0xC8);
                goto L_203CE9C;
            }
            t6 = UnityEngine.Component.GetComponent<object>(MEM64(t5 + 0xC8));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t6;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_203C398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t6;
            x25 = &slot(typeof(UnityEngine.Object));
            L_203C398:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_203C420;
            if (x21 == 0) {
                x0 = t7;
                goto L_203CE9C;
            }
            if (MEM32(unitComponents + 0xD0) == MEM32(x21 + 0xD0)) {
                x0 = t7;
                goto L_203C3D8;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x27));
            MEM64(x19 + 0x28) = 0;
            L_203C3D8:
            if (MEM32(unitComponents + 0x150) == MEM32(x21 + 0x150)) goto L_203C420;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (MEM32(unitComponents + 0x150) == 0x7f800000 ? -0x80000000 : ((int)(MEM32(unitComponents + 0x150)))));
            MEM64(x19 + 0x40) = 0;
            L_203C420:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0x108);
                goto L_203C434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(unitComponents + 0x108);
            L_203C434:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_203C540;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryData.ctor(x0);
            if (MEM64(unitComponents + 0x108) == 0) goto L_203CE9C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x21 = x0;
                x22 = MEM64(MEM64(unitComponents + 0x108) + 0x48);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_203C490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x21 = x0;
            x22 = MEM64(MEM64(unitComponents + 0x108) + 0x48);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_203C490:
            if (MEM64(MEM64(x0 + 0xB8) + 0xA0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0xA0);
                goto L_203C4F8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<CargoFactoryItem, ModelComponentUnitFactoryItemData>));
                goto L_203C4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x23 = &slot(typeof(System.Func<CargoFactoryItem, ModelComponentUnitFactoryItemData>));
            L_203C4B4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_203CE9C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportUnitComponentData>b__86_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0xA0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0xA0), x0);
            x23 = x0;
            L_203C4F8:
            t9 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            t10 = System.Linq.Enumerable.ToList<object>(t9);
            MEM64(x21 + 0x10) = t10;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t10);
            MEM64(x19 + 0x48) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x48), x21);
            L_203C540:
            MEM64(x19 + 0x50) = MEM64(unitComponents + 0xA4);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM64(unitComponents + 0x60);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_203C568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM64(unitComponents + 0x60);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_203C568:
            if (*(0x3B067FB) != 0) goto L_203C588;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_203C588:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_203C59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_203C59C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_203CE9C;
            if (f8 <= MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600)) goto L_203C5D8;
            local_8 = 0;
            local_10 = 0;
            System.Nullable<double>.ctor((sp + 8), methodof(System.Nullable<double>..ctor()));
            x8 = 0;
            x9 = 0;
            goto L_203C5E0;
            L_203C5D8:
            x8 = 0;
            x9 = 0;
            L_203C5E0:
            MEM64(x19 + 0x10) = x9;
            MEM64(x19 + 0x18) = x8;
            Pixelfactor.IP.Engine.UnitComponentHolder.RefreshIsModded(unitComponents);
            if (MEM8(unitComponents + 0xA0) == 0) goto L_203C610;
            t11 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportUnitComponentsModData(x0, unitComponents);
            MEM64(x19 + 0x58) = t11;
            IL2CPP_WRITE_BARRIER((x19 + 0x58), t11);
            L_203C610:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0xC0);
                goto L_203C624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(unitComponents + 0xC0);
            L_203C624:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_203C674;
            if (MEM64(unitComponents + 0xC0) == 0) {
                x0 = MEM64(unitComponents + 0xC0);
                goto L_203CE9C;
            }
            t13 = Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_IsFullyCharged(MEM64(unitComponents + 0xC0));
            if ((t13 & 1) != 0) goto L_203C674;
            if (MEM64(unitComponents + 0xC0) == 0) {
                x0 = MEM64(unitComponents + 0xC0);
                goto L_203CE9C;
            }
            Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(MEM64(unitComponents + 0xC0));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x27));
            MEM64(x19 + 0x60) = 0;
            L_203C674:
            t14 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsCloaked(unitComponents);
            MEM8(x19 + 0x68) = (t14 & 1);
            if (MEM64(unitComponents + 0x190) == 0) {
                x0 = MEM64(unitComponents + 0x190);
                goto L_203CE9C;
            }
            t15 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponents + 0x190));
            local_40 = 0;
            local_50 = local_18;
            x0 = t15;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretComponent));
            x24 = &slot(methodof(System.Collections.Generic.List<int>.Add()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            L_203C6E4:
            t16 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_203C844;
            }
            if (x21 == 0) {
                x0 = t16;
                goto L_203CEA0;
            }
            if (MEM8(x21 + 0x48) != 0) {
                x0 = t16;
                goto L_203C764;
            }
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t16;
                goto L_203CEB4;
            }
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_203CEB8;
            }
            MEM32(MEM64(x19 + 0x70) + 0x1C) = (MEM32(MEM64(x19 + 0x70) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x70) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x70);
                x1 = MEM32(MEM64(x21 + 0x28) + 0x2C);
                goto L_203CEBC;
            }
            if (MEM64(MEM64(x19 + 0x70) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x70) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x70);
                x1 = MEM32(MEM64(x21 + 0x28) + 0x2C);
                x9 = MEM64(x24);
                goto L_203C754;
            }
            MEM32(MEM64(x19 + 0x70) + 0x18) = (MEM64(MEM64(x19 + 0x70) + 0x18) + 1);
            MEM32((MEM64(MEM64(x19 + 0x70) + 0x10) + MEM64(MEM64(x19 + 0x70) + 0x18)) + 0x20) = MEM32(MEM64(x21 + 0x28) + 0x2C);
            x0 = MEM64(x19 + 0x70);
            goto L_203C764;
            L_203C754:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            L_203C764:
            if (MEM8(MEM64(x21) + 0x12C) < MEM8(MEM64(x23) + 0x12C)) goto L_203C6E4;
            if (MEM64((MEM64(MEM64(x21) + 0xC8) + MEM8(MEM64(x23) + 0x12C)) - 0x8) != MEM64(x23)) goto L_203C6E4;
            t17 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.get_IsAlwaysAutoFire(x21);
            if ((t17 & 1) != 0) {
                x0 = t17;
                goto L_203C6E4;
            }
            if (MEM8(x21 + 0x58) == 0) {
                x0 = t17;
                goto L_203C6E4;
            }
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = MEM64(unitComponents + 0x188);
                goto L_203CEDC;
            }
            t18 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(unitComponents + 0x188));
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_203C6E4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(unitComponents + 0x188);
                goto L_203C7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(unitComponents + 0x188);
            L_203C7D0:
            t19 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(x22);
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_203C6E4;
            }
            if (MEM64(x21 + 0x28) == 0) {
                x0 = t19;
                goto L_203CEE0;
            }
            if (MEM64(x19 + 0x78) == 0) {
                x0 = MEM64(x19 + 0x78);
                goto L_203CEE4;
            }
            MEM32(MEM64(x19 + 0x78) + 0x1C) = (MEM32(MEM64(x19 + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x78) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x78);
                x1 = MEM32(MEM64(x21 + 0x28) + 0x2C);
                goto L_203CEE8;
            }
            if (MEM64(MEM64(x19 + 0x78) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x78) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x78);
                x1 = MEM32(MEM64(x21 + 0x28) + 0x2C);
                x9 = MEM64(x24);
                goto L_203C830;
            }
            MEM32(MEM64(x19 + 0x78) + 0x18) = (MEM64(MEM64(x19 + 0x78) + 0x18) + 1);
            MEM32((MEM64(MEM64(x19 + 0x78) + 0x10) + MEM64(MEM64(x19 + 0x78) + 0x18)) + 0x20) = MEM32(MEM64(x21 + 0x28) + 0x2C);
            x0 = MEM64(x19 + 0x78);
            goto L_203C6E4;
            L_203C830:
            System.Collections.Generic.List<int>.AddWithResize(x0, x1);
            goto L_203C6E4;
            L_203C844:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_203C850:
            if (MEM64(unitComponents + 0x188) == 0) goto L_203CE9C;
            if (MEM8(MEM64(unitComponents + 0x188) + 0x18) == 0) goto L_203C8D0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0x100);
                goto L_203C874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(unitComponents + 0x100);
            L_203C874:
            t20 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t20 & 1) == 0) goto L_203C8D0;
            if (MEM64(unitComponents + 0x100) == 0) {
                x0 = MEM64(unitComponents + 0x100);
                goto L_203CE9C;
            }
            t21 = Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(MEM64(unitComponents + 0x100));
            if (t21 == 0) goto L_203C8D0;
            if (MEM64(unitComponents + 0x100) == 0) {
                x0 = MEM64(unitComponents + 0x100);
                goto L_203CE9C;
            }
            Pixelfactor.IP.Engine.UnitComponents.UnitEngineComponent.get_EngineThrottle(MEM64(unitComponents + 0x100));
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            MEM64(x19 + 0x80) = 0;
            L_203C8D0:
            if (MEM64(unitComponents + 0xC8) == 0) {
                x0 = MEM64(unitComponents + 0xC8);
                goto L_203CE9C;
            }
            t22 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCargoItems(MEM64(unitComponents + 0xC8));
            t23 = System.Linq.Enumerable.Any<object>(t22);
            if ((t23 & 1) == 0) goto L_203CA0C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoData.ctor(x0);
            MEM64(x19 + 0x88) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x88), x0);
            if (t22 == 0) goto L_203CE9C;
            if (MEM32(t22 + 0x18) < 1) goto L_203CA0C;
            x21 = t22;
            x22 = (x19 + 0x88);
            x8 = MEM32(t22 + 0x18);
            L_203C940:
            if (x29 >= x8) goto L_203CEC0;
            if (MEM64(x22) == 0) goto L_203CE9C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitCargoDataItem.ctor(x0);
            if (MEM64((x21 + x29) + 0x20) == 0) goto L_203CE9C;
            t24 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(MEM64((x21 + x29) + 0x20) + 0x10));
            MEM32(x0 + 0x10) = t24;
            MEM32(x0 + 0x14) = MEM32(MEM64((x21 + x29) + 0x20) + 0x18);
            if (MEM64(MEM64(x22) + 0x10) == 0) {
                x0 = t24;
                goto L_203CE9C;
            }
            MEM32(MEM64(MEM64(x22) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x22) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x10) == 0) {
                x0 = t24;
                goto L_203CE9C;
            }
            if (MEM64(MEM64(MEM64(x22) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x22) + 0x10) + 0x10) + 0x18)) {
                x23 = MEM64(MEM64(x22) + 0x10);
                x24 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitCargoDataItem>.Add());
                goto L_203C9E4;
            }
            MEM32(MEM64(MEM64(x22) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x22) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x22) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x22) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x22) + 0x10) + 0x18)) + 0x20), x0);
            goto L_203C9FC;
            L_203C9E4:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_203C9FC:
            if (x29 < MEM32(x21 + 0x18)) {
                x8 = MEM32(x21 + 0x18);
                goto L_203C940;
            }
            L_203CA0C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0x158);
                goto L_203CA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(unitComponents + 0x158);
            L_203CA20:
            t25 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t25 & 1) == 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_203CB5C;
            }
            if (MEM64(unitComponents + 0x158) == 0) {
                x0 = MEM64(unitComponents + 0x158);
                goto L_203CE9C;
            }
            t26 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.get_IsFullyCharged(MEM64(unitComponents + 0x158));
            if ((t26 & 1) != 0) {
                x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_203CB5C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthData.ctor(x0);
            MEM64(x19 + 0x90) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x90), x0);
            x21 = (x19 + 0x90);
            x22 = 0;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_203CA90:
            if (MEM64(unitComponents + 0x158) == 0) {
                x0 = MEM64(unitComponents + 0x158);
                goto L_203CE9C;
            }
            t27 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDamaged(MEM64(unitComponents + 0x158), x22);
            if ((t27 & 1) == 0) goto L_203CB50;
            if (MEM64(x21) == 0) {
                x0 = t27;
                goto L_203CE9C;
            }
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitShieldHealthDataItem.ctor(x0);
            if (MEM64(unitComponents + 0x158) == 0) {
                x0 = MEM64(unitComponents + 0x158);
                goto L_203CE9C;
            }
            t28 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(MEM64(unitComponents + 0x158), x22);
            MEM32(x0 + 0x14) = t28;
            MEM32(x0 + 0x10) = x22;
            if (MEM64(MEM64(x21) + 0x10) == 0) goto L_203CE9C;
            MEM32(MEM64(MEM64(x21) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x21) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) == 0) goto L_203CE9C;
            if (MEM64(MEM64(MEM64(x21) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + 0x18)) {
                x23 = MEM64(MEM64(x21) + 0x10);
                x24 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.Add());
                goto L_203CB38;
            }
            MEM32(MEM64(MEM64(x21) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x21) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x10) + 0x18)) + 0x20), x0);
            goto L_203CB50;
            L_203CB38:
            System.Collections.Generic.List<object>.AddWithResize(x23, x24);
            L_203CB50:
            if ((x22 + 1) != 6) {
                x22 = (x22 + 1);
                goto L_203CA90;
            }
            L_203CB5C:
            t29 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.AnyComponentDamaged(unitComponents);
            if ((t29 & 1) == 0) goto L_203CCC4;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData));
            if (x0 == 0) goto L_203CE9C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthData.ctor(x0);
            MEM64(x19 + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((x19 + 0x98), x0);
            if (MEM64(unitComponents + 0x190) == 0) {
                x0 = MEM64(unitComponents + 0x190);
                goto L_203CE9C;
            }
            t30 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponents + 0x190));
            local_40 = 0;
            local_50 = local_18;
            x0 = t30;
            x21 = (x19 + 0x98);
            L_203CBD4:
            t31 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t31 & 1) == 0) {
                x0 = t31;
                goto L_203CCB8;
            }
            if (x24 == 0) {
                x0 = t31;
                goto L_203CEB0;
            }
            t32 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsDamaged(x24);
            if ((t32 & 1) == 0) {
                x0 = t32;
                goto L_203CBD4;
            }
            if (MEM64(x21) == 0) {
                x0 = t32;
                goto L_203CEC4;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem));
            if (x0 == 0) goto L_203CEC8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitComponentHealthDataItem.ctor(x0);
            if (MEM64(x24 + 0x28) == 0) goto L_203CECC;
            MEM32(x0 + 0x10) = MEM32(MEM64(x24 + 0x28) + 0x2C);
            t33 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(x24);
            MEM32(x0 + 0x14) = t33;
            if (MEM64(MEM64(x21) + 0x10) == 0) goto L_203CED0;
            MEM32(MEM64(MEM64(x21) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x21) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) == 0) goto L_203CED4;
            if (MEM64(MEM64(MEM64(x21) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x21) + 0x10);
                x23 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.Add());
                goto L_203CC9C;
            }
            MEM32(MEM64(MEM64(x21) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x21) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x21) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x10) + 0x18)) + 0x20), x0);
            goto L_203CBD4;
            L_203CC9C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            goto L_203CBD4;
            L_203CCB8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_203CCC4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = MEM64(unitComponents + 0x188);
                goto L_203CCD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = MEM64(unitComponents + 0x188);
            L_203CCD8:
            t34 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(x21);
            if ((t34 & 1) == 0) {
                x23 = &slot(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
                x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
                x26 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
                goto L_203CD48;
            }
            if (MEM64(unitComponents + 0x188) == 0) {
                x0 = MEM64(unitComponents + 0x188);
                goto L_203CE9C;
            }
            t35 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(unitComponents + 0x188));
            if ((t35 & 1) == 0) {
                x23 = &slot(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
                x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
                x26 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
                goto L_203CD48;
            }
            if (MEM64(unitComponents + 0x1A0) == 0) {
                x23 = &slot(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
                x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
                x26 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
                goto L_203CD48;
            }
            if (MEM32(MEM64(unitComponents + 0x1A0) + 0x10) == 2) {
                x1 = MEM32(MEM64(unitComponents + 0x1A0) + 0x10);
                x23 = &slot(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
                x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
                x26 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
                goto L_203CD48;
            }
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), MEM32(MEM64(unitComponents + 0x1A0) + 0x10));
            MEM64(x19 + 0xBC) = 0;
            x23 = &slot(typeof(System.Collections.Generic.List<ModelComponentBayUpgrade>));
            x24 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>..ctor()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelComponentBayUpgrade>.Add()));
            L_203CD48:
            if (MEM64(unitComponents + 0xB8) == 0) {
                x0 = MEM64(unitComponents + 0xB8);
                goto L_203CE9C;
            }
            t36 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponents + 0xB8));
            local_20 = 0;
            local_30 = local_18;
            x0 = t36;
            x20 = (x19 + 0xc8);
            L_203CD78:
            t37 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t37 & 1) == 0) {
                x0 = t37;
                goto L_203CE60;
            }
            if (x21 == 0) {
                x0 = t37;
                goto L_203CEA4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x20);
                goto L_203CDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x20);
            L_203CDA4:
            t38 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t38 & 1) == 0) {
                x0 = t38;
                goto L_203CD78;
            }
            if (MEM64(x20) != 0) {
                x0 = t38;
                x22 = MEM64(x20);
                goto L_203CDF4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_203CED8;
            System.Collections.Generic.List<object>.ctor(x0, 4);
            MEM64(x20) = x0;
            IL2CPP_WRITE_BARRIER(x20, x0);
            x22 = MEM64(x20);
            L_203CDF4:
            t39 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportComponentBayUpgrade(x0, x21, MEM64(x21 + 0x20));
            if (x22 == 0) {
                x0 = t39;
                x1 = t39;
                goto L_203CEAC;
            }
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t39;
                x1 = t39;
                goto L_203CEA8;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t39;
                x9 = MEM64(x26);
                goto L_203CE48;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t39;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t39);
            goto L_203CD78;
            L_203CE48:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            goto L_203CD78;
            L_203CE60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            return x19;
            L_203CE9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEC0:
            il2cpp_helper_0xB0EBC8(x0);
            L_203CEC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203CEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203D02C;
            L_203D02C:
            if (x1 != 1) {
                x21 = x0;
                goto L_203D068;
            }
            t40 = __cxa_begin_catch(x0);
            t41 = __cxa_end_catch(t40);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t40) == 0) goto L_203C850;
            il2cpp_helper_0xAF5570(MEM64(t40));
            x21 = x0;
            L_203D068:
            x22 = 0;
            goto L_203D074;
            L_203D074:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_203D094;
            _Unwind_Resume(x21);
            L_203D094:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203D434 Offset: 0x203D434
        private ModelComponentBayUpgrade ExportComponentBayUpgrade(ComponentBay bay, ComponentBayUpgrade upgrade)
        {
            if ((*(0x3B0B599) & 1) != 0) {
                x1 = bay;
                x19 = upgrade;
                x2 = upgrade;
                x20 = bay;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
                goto L_203D470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            *(0x3B0B599) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade));
            L_203D470:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_203D4C8;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentBayUpgrade.ctor(x0);
            if (bay == 0) goto L_203D4C8;
            MEM32(x0 + 0x10) = MEM32(bay + 0x2C);
            if (upgrade == 0) goto L_203D4C8;
            MEM64(x0 + 0x1C) = MEM64(upgrade + 0x34);
            MEM32(x0 + 0x18) = MEM32(upgrade + 0x20);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelComponentClass(x0, MEM64(upgrade + 0x18));
            MEM32(x0 + 0x14) = t1;
            return x0;
            L_203D4C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203D0A0 Offset: 0x203D0A0
        private ModelComponentUnitModData ExportUnitComponentsModData(UnitComponentHolder unitComponents)
        {
            if ((*(0x3B0B59A) & 1) != 0) {
                x1 = unitComponents;
                x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
                x20 = unitComponents;
                goto L_203D13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B59A) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData));
            L_203D13C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_203D384;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModData.ctor(x0);
            if (unitComponents == 0) {
                x19 = x0;
                goto L_203D384;
            }
            if (MEM64(unitComponents + 0xB8) == 0) {
                x0 = MEM64(unitComponents + 0xB8);
                x19 = x0;
                goto L_203D384;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(unitComponents + 0xB8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = x0;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.Add()));
            L_203D1B4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_203D334;
            }
            if (x28 == 0) {
                x0 = t2;
                goto L_203D364;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(x28 + 0x38);
                goto L_203D1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(x28 + 0x38);
            L_203D1E0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_203D214;
            if (MEM64(x28 + 0x38) == 0) {
                x0 = MEM64(x28 + 0x38);
                goto L_203D368;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x28 + 0x38)) + 0x178))(MEM64(x28 + 0x38), MEM64(MEM64(MEM64(x28 + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_203D36C;
            }
            x22 = MEM32(t4 + 0x84);
            goto L_203D218;
            L_203D214:
            x22 = -1;
            L_203D218:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x28 + 0x30);
                goto L_203D22C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x28 + 0x30);
            L_203D22C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_203D250;
            }
            if (MEM64(x28 + 0x30) == 0) {
                x0 = t5;
                goto L_203D370;
            }
            x0 = t5;
            x8 = MEM32(MEM64(x28 + 0x30) + 0x84);
            goto L_203D254;
            L_203D250:
            x8 = -1;
            L_203D254:
            if (x22 == x8) goto L_203D1B4;
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_203D374;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitModDataItem.ctor(x0);
            MEM32(x0 + 0x10) = MEM32(x28 + 0x2C);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x10);
                x22 = x0;
                goto L_203D294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x19 + 0x10);
            x22 = x0;
            L_203D294:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_203D2C8;
            if (x20 == 0) {
                x0 = t6;
                goto L_203D380;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelComponentClass(t7, t7);
            x0 = t8;
            goto L_203D2CC;
            L_203D2C8:
            x0 = -1;
            L_203D2CC:
            MEM32(x22 + 0x14) = x0;
            if (x21 == 0) goto L_203D378;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_203D37C;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x9 = MEM64(x27);
                goto L_203D318;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), x22);
            goto L_203D1B4;
            L_203D318:
            System.Collections.Generic.List<object>.AddWithResize(x21, x22);
            goto L_203D1B4;
            L_203D334:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_203D340:
            return x19;
            L_203D364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D37C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203D3D0;
            L_203D3D0:
            if (x1 != 1) {
                x20 = x0;
                goto L_203D404;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_203D340;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_203D404:
            x21 = 0;
            goto L_203D410;
            L_203D410:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_203D428;
            _Unwind_Resume(x20);
            L_203D428:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2031ED0 Offset: 0x2031ED0
        private ModelUnitClass GetModelUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B0B59B) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2031F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B59B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2031F04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2031F14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2031F14:
            t1 = UnityEngine.Object.op_Inequality(unitClass, 0);
            if ((t1 & 1) == 0) goto L_2031F34;
            if (unitClass == 0) {
                x0 = t1;
                goto L_2031F44;
            }
            x0 = MEM32(unitClass + 0xC4);
            goto L_2031F38;
            L_2031F34:
            x0 = -1;
            L_2031F38:
            return x0;
            L_2031F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2031DA4 Offset: 0x2031DA4
        private static ModelCargoClass GetModelCargoClass(CargoClass cargoClass)
        {
            if ((*(0x3B0B59C) & 1) != 0) {
                x19 = cargoClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2031DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B59C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2031DD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2031DE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2031DE8:
            t1 = UnityEngine.Object.op_Inequality(cargoClass, 0);
            if ((t1 & 1) == 0) goto L_2031E08;
            if (cargoClass == 0) {
                x0 = t1;
                goto L_2031E18;
            }
            x0 = MEM32(cargoClass + 0x60);
            goto L_2031E0C;
            L_2031E08:
            x0 = -1;
            L_2031E0C:
            return x0;
            L_2031E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2039F0C Offset: 0x2039F0C
        private ModelComponentClass GetModelComponentClass(ComponentClass componentClass)
        {
            if ((*(0x3B0B59D) & 1) != 0) {
                x1 = componentClass;
                x19 = componentClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2039F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B59D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2039F40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2039F50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2039F50:
            t1 = UnityEngine.Object.op_Inequality(componentClass, 0);
            if ((t1 & 1) == 0) goto L_2039F70;
            if (componentClass == 0) {
                x0 = t1;
                goto L_2039F80;
            }
            x0 = MEM32(componentClass + 0x84);
            goto L_2039F74;
            L_2039F70:
            x0 = -1;
            L_2039F74:
            return x0;
            L_2039F80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203D4CC Offset: 0x203D4CC
        private bool ShouldWriteUnit(Unit unit)
        {
            if ((*(0x3B0B59E) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_203D500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B59E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_203D500:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_203D510;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_203D510:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_203D52C;
            }
            x0 = 0;
            goto L_203D558;
            L_203D52C:
            if (unit == 0) goto L_203D564;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 0x80) {
                x0 = t2;
                goto L_203D550;
            }
            goto L_203D554;
            L_203D550:
            L_203D554:
            x0 = (x0 != 0x800 ? 1 : 0);
            L_203D558:
            return x0;
            L_203D564:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203D568 Offset: 0x203D568
        private void ExportSectors()
        {
            if ((*(0x3B0B59F) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_203D5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            *(0x3B0B59F) = 1;
            x19 = 0x3b0b000;
            L_203D5C0:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetSectors(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_203D78C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelSector>);
                x19 = t1;
                goto L_203D608;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelSector>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_203D5F0:
            if (MEM64(x10 - 0x8) == x1) goto L_203D618;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203D5F0;
            }
            L_203D608:
            il2cpp_helper_0xB00148(x19);
            goto L_203D624;
            L_203D618:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203D624:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_203D790;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelSector>));
            L_203D650:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_203D680;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203D668:
            if (MEM64(x10 - 0x8) == x1) goto L_203D690;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203D668;
            }
            L_203D680:
            il2cpp_helper_0xB00148(x19);
            goto L_203D69C;
            L_203D690:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203D69C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_203D714;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_203D6DC;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203D6C4:
            if (MEM64(x10 - 0x8) == x1) goto L_203D6EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203D6C4;
            }
            L_203D6DC:
            il2cpp_helper_0xB00148(x19);
            goto L_203D6F8;
            L_203D6EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203D6F8:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelSector(this, t4);
            goto L_203D650;
            L_203D714:
            x20 = 0;
            L_203D718:
            if (x19 == 0) goto L_203D774;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_203D74C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203D734:
            if (MEM64(x10 - 0x8) == x1) goto L_203D75C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203D734;
            }
            L_203D74C:
            il2cpp_helper_0xB00148(x19);
            goto L_203D768;
            L_203D75C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203D768:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203D774:
            if (x20 != 0) goto L_203D794;
            return;
            L_203D78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D790:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203D794:
            il2cpp_helper_0xAF5570(x20);
            goto L_203D7A8;
            L_203D7A8:
            if (x1 != 1) goto L_203D7C0;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_203D718;
            L_203D7C0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_203D824;
            }
            x20 = 0;
            L_203D7CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_203D7FC;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203D7E4:
            if (MEM64(x10 - 0x8) == x1) goto L_203D80C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203D7E4;
            }
            L_203D7FC:
            il2cpp_helper_0xB00148(x19);
            goto L_203D818;
            L_203D80C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203D818:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203D824:
            if (x20 != 0) goto L_203D830;
            _Unwind_Resume(x0);
            L_203D830:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_203D7CC;
            goto L_203D824;
        }

        // RVA: 0x203D8F4 Offset: 0x203D8F4
        private void AddModelSector(ModelSector sector)
        {
            if ((*(0x3B0B5A0) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_203D930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            *(0x3B0B5A0) = 1;
            L_203D930:
            if (sector == 0) goto L_203D9D4;
            if (this.sectorsById == 0) {
                x0 = this.sectorsById;
                goto L_203D9D4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.sectorsById, MEM32(sector + 0x10), sector);
            if (this.savedGame == 0) goto L_203D9D4;
            if (MEM64(this.savedGame + 0x28) == 0) {
                x0 = MEM64(this.savedGame + 0x28);
                goto L_203D9D4;
            }
            MEM32(MEM64(this.savedGame + 0x28) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x28) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x28);
                goto L_203D9D4;
            }
            if (MEM64(MEM64(this.savedGame + 0x28) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x28) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelSector>.Add());
                goto L_203D9B8;
            }
            MEM32(MEM64(this.savedGame + 0x28) + 0x18) = (MEM64(MEM64(this.savedGame + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x28) + 0x10) + MEM64(MEM64(this.savedGame + 0x28) + 0x18)) + 0x20) = sector;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x28) + 0x10) + MEM64(MEM64(this.savedGame + 0x28) + 0x18)) + 0x20), sector); // tail call
            return;
            L_203D9B8:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x28) + 0x10) + MEM64(MEM64(this.savedGame + 0x28) + 0x18)) + 0x20), sector); // tail call
            return;
            L_203D9D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203D9D8 Offset: 0x203D9D8
        private void ExportFactions()
        {
            if ((*(0x3B0B5A1) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_203DA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Faction, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactions>b__95_0()));
            *(0x3B0B5A1) = 1;
            x19 = 0x3b0b000;
            L_203DA60:
            if (this.engine == 0) goto L_203DC94;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(this.engine + 0x458));
            if (this.engine == 0) goto L_203DC94;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, ModelFaction>));
            if (x0 == 0) {
                x19 = MEM64(this.engine + 0x458);
                goto L_203DC94;
            }
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFactions>b__95_0()));
            t1 = System.Linq.Enumerable.Select<object, object>(MEM64(this.engine + 0x458), x0);
            if (t1 == 0) {
                x0 = t1;
                x19 = MEM64(this.engine + 0x458);
                x21 = x0;
                goto L_203DC94;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
                x19 = t1;
                goto L_203DB10;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ModelFaction>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_203DAF8:
            if (MEM64(x10 - 0x8) == x1) goto L_203DB20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203DAF8;
            }
            L_203DB10:
            il2cpp_helper_0xB00148(x19);
            goto L_203DB2C;
            L_203DB20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203DB2C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_203DC98;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<ModelFaction>));
            L_203DB58:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_203DB88;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203DB70:
            if (MEM64(x10 - 0x8) == x1) goto L_203DB98;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203DB70;
            }
            L_203DB88:
            il2cpp_helper_0xB00148(x19);
            goto L_203DBA4;
            L_203DB98:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203DBA4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_203DC1C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_203DBE4;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203DBCC:
            if (MEM64(x10 - 0x8) == x1) goto L_203DBF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203DBCC;
            }
            L_203DBE4:
            il2cpp_helper_0xB00148(x19);
            goto L_203DC00;
            L_203DBF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203DC00:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelFaction(this, t4);
            goto L_203DB58;
            L_203DC1C:
            x20 = 0;
            L_203DC20:
            if (x19 == 0) goto L_203DC7C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_203DC54;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203DC3C:
            if (MEM64(x10 - 0x8) == x1) goto L_203DC64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203DC3C;
            }
            L_203DC54:
            il2cpp_helper_0xB00148(x19);
            goto L_203DC70;
            L_203DC64:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203DC70:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203DC7C:
            if (x20 != 0) goto L_203DC9C;
            return;
            L_203DC94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203DC98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203DC9C:
            il2cpp_helper_0xAF5570(x20);
            goto L_203DCB0;
            L_203DCB0:
            if (x1 != 1) goto L_203DCC8;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_203DC20;
            L_203DCC8:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_203DD2C;
            }
            x20 = 0;
            L_203DCD4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_203DD04;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_203DCEC:
            if (MEM64(x10 - 0x8) == x1) goto L_203DD14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_203DCEC;
            }
            L_203DD04:
            il2cpp_helper_0xB00148(x19);
            goto L_203DD20;
            L_203DD14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_203DD20:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_203DD2C:
            if (x20 != 0) goto L_203DD38;
            _Unwind_Resume(x0);
            L_203DD38:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_203DCD4;
            goto L_203DD2C;
        }

        // RVA: 0x203DD50 Offset: 0x203DD50
        private void AddModelFaction(ModelFaction modelFaction)
        {
            if ((*(0x3B0B5A2) & 1) != 0) {
                x0 = this;
                x1 = modelFaction;
                x19 = modelFaction;
                x20 = this;
                goto L_203DD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFaction>.Add()));
            *(0x3B0B5A2) = 1;
            L_203DD8C:
            if (modelFaction == 0) goto L_203DE30;
            if (this.factionsById == 0) {
                x0 = this.factionsById;
                goto L_203DE30;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.factionsById, MEM32(modelFaction + 0x10), modelFaction);
            if (this.savedGame == 0) goto L_203DE30;
            if (MEM64(this.savedGame + 0x30) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_203DE30;
            }
            MEM32(MEM64(this.savedGame + 0x30) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x30) + 0x10) == 0) {
                x0 = MEM64(this.savedGame + 0x30);
                goto L_203DE30;
            }
            if (MEM64(MEM64(this.savedGame + 0x30) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x30) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ModelFaction>.Add());
                goto L_203DE14;
            }
            MEM32(MEM64(this.savedGame + 0x30) + 0x18) = (MEM64(MEM64(this.savedGame + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x30) + 0x10) + MEM64(MEM64(this.savedGame + 0x30) + 0x18)) + 0x20) = modelFaction;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x30) + 0x10) + MEM64(MEM64(this.savedGame + 0x30) + 0x18)) + 0x20), modelFaction); // tail call
            return;
            L_203DE14:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this.savedGame + 0x30) + 0x10) + MEM64(MEM64(this.savedGame + 0x30) + 0x18)) + 0x20), modelFaction); // tail call
            return;
            L_203DE30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203DE34 Offset: 0x203DE34
        private void ExportPatrolPaths()
        {
            if ((*(0x3B0B5A3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203DE60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSectorPatrolPath>.AddRange()));
            *(0x3B0B5A3) = 1;
            L_203DE60:
            if (this.savedGame == 0) goto L_203DE98;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetPatrolPaths(this);
            if (MEM64(this.savedGame + 0x38) == 0) {
                x0 = t1;
                goto L_203DE98;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(this.savedGame + 0x38), t1); // tail call
            return;
            L_203DE98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203DF54 Offset: 0x203DF54
        private bool FactionAttitudeRequiresSaving(FactionAttitude factionAttitude)
        {
            if (factionAttitude == 0) {
                x0 = this;
                x1 = factionAttitude;
                goto L_203DF88;
            }
            if (MEM8(factionAttitude + 0x20) != 0) goto L_203DF6C;
            if (MEM8(factionAttitude + 0x21) == 0) goto L_203DF78;
            L_203DF6C:
            x0 = 1;
            L_203DF70:
            return x0;
            L_203DF78:
            x0 = (MEM32(factionAttitude + 0x18) != 0 ? 1 : 0);
            goto L_203DF70;
            L_203DF88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203DF8C Offset: 0x203DF8C
        private void ExportFactionRelations()
        {
            if ((*(0x3B0B5A4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203E060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5A4) = 1;
            L_203E060:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_203E448;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_203E448;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.Add()));
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem));
            x28 = &slot(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.Add()));
            L_203E0CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_203E3DC;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_203E438;
            }
            local_68 = 0;
            System.Nullable<int>.ctor((sp + 0x68), *(0x3B0B1F4));
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, 0);
            if (*(0x3B0B170) == 0) {
                x0 = *(0x3B0B170);
                goto L_203E43C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(*(0x3B0B170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x20 = 0x3b0b000;
            x21 = t3;
            L_203E144:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_203E30C;
            }
            if (x26 == 0) {
                x0 = t5;
                goto L_203E33C;
            }
            if (MEM8(x26 + 0x20) != 0) {
                x0 = t5;
                goto L_203E174;
            }
            if (MEM8(x26 + 0x21) != 0) {
                x0 = t5;
                goto L_203E174;
            }
            if (MEM32(x26 + 0x18) == 0) {
                x0 = t5;
                goto L_203E23C;
            }
            x0 = t5;
            L_203E174:
            if (x21 == 0) goto L_203E334;
            if (MEM64(x21 + 0xC0) == 0) goto L_203E32C;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x21 + 0xC0) + 0x10);
                goto L_203E354;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRelationDataItem.ctor(x0);
            t6 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(x26 + 0x28));
            MEM64(x0 + 0x10) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t6);
            MEM8(x0 + 0x18) = MEM8(x26 + 0x20);
            MEM8(x0 + 0x19) = MEM8(x26 + 0x21);
            MEM32(x0 + 0x1C) = MEM32(x26 + 0x18);
            MEM64(x0 + 0x20) = MEM64(x26 + 0x10);
            if (MEM64(MEM64(x21 + 0xC0) + 0x10) == 0) {
                x22 = MEM64(MEM64(x21 + 0xC0) + 0x10);
                goto L_203E34C;
            }
            MEM32(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x10) == 0) {
                x22 = MEM64(MEM64(x21 + 0xC0) + 0x10);
                goto L_203E344;
            }
            if (MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x21 + 0xC0) + 0x10);
                x23 = x0;
                x9 = MEM64(x28);
                goto L_203E224;
            }
            MEM32(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21 + 0xC0) + 0x10) + 0x18)) + 0x20), x0);
            x22 = MEM64(MEM64(x21 + 0xC0) + 0x10);
            goto L_203E23C;
            L_203E224:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            L_203E23C:
            if (MEM32(x26 + 0x18) == 1) goto L_203E144;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentDamageFrom(x20, MEM64(x26 + 0x28));
            if (t7 <= 0) goto L_203E144;
            if (x21 == 0) goto L_203E35C;
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) {
                x22 = MEM64(x21 + 0xC8);
                goto L_203E364;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionRecentDamageItem.ctor(x0);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(x26 + 0x28));
            MEM64(x0 + 0x10) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            MEM32(x0 + 0x18) = t7;
            if (MEM64(x21 + 0xC8) == 0) {
                x22 = MEM64(x21 + 0xC8);
                goto L_203E36C;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x1C) = (MEM32(MEM64(x21 + 0xC8) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0xC8) + 0x10) == 0) {
                x22 = MEM64(x21 + 0xC8);
                goto L_203E374;
            }
            if (MEM64(MEM64(x21 + 0xC8) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0xC8) + 0x10) + 0x18)) {
                x22 = MEM64(x21 + 0xC8);
                x23 = x0;
                x9 = MEM64(x25);
                goto L_203E2F0;
            }
            MEM32(MEM64(x21 + 0xC8) + 0x18) = (MEM64(MEM64(x21 + 0xC8) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0xC8) + 0x10) + MEM64(MEM64(x21 + 0xC8) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0xC8) + 0x10) + MEM64(MEM64(x21 + 0xC8) + 0x18)) + 0x20), x0);
            x22 = MEM64(x21 + 0xC8);
            goto L_203E144;
            L_203E2F0:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            goto L_203E144;
            L_203E30C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_203E0CC;
            }
            x22 = 0;
            goto L_203E440;
            L_203E32C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E33C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E35C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E438;
            L_203E3DC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_203E3F0:
            return;
            L_203E438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203E43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203E440:
            il2cpp_helper_0xAF5570(x22);
            L_203E448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E474;
            L_203E474:
            if (x1 != 1) {
                x20 = x0;
                goto L_203E4B4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_203E3F0;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_203E4B4:
            x19 = 0;
            goto L_203E4C0;
            L_203E4C0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_203E4E0;
            _Unwind_Resume(x20);
            L_203E4E0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203E58C Offset: 0x203E58C
        private void ExportFactionOpinions()
        {
            if ((*(0x3B0B5A5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203E650;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5A5) = 1;
            L_203E650:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_203E954;
            if (MEM64(this.engine + 0x458) == 0) {
                x0 = MEM64(this.engine + 0x458);
                goto L_203E954;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.engine + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.Add()));
            L_203E6BC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_203E8EC;
            }
            if (0x3b0b000 == 0) {
                x0 = t2;
                goto L_203E944;
            }
            local_0 = 0;
            System.Nullable<int>.ctor(sp, *(0x3B0B1F4));
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, 0);
            if (*(0x3B0B170) == 0) {
                x0 = *(0x3B0B170);
                goto L_203E948;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(*(0x3B0B170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x20 = 0x3b0b000;
            x21 = t3;
            L_203E72C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_203E84C;
            }
            if (x28 == 0) {
                x0 = t5;
                goto L_203E86C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x28 + 0x28);
                goto L_203E758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x28 + 0x28);
            L_203E758:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_203E72C;
            }
            if (MEM32(x28 + 0x1C) != 0) {
                x0 = t6;
                goto L_203E790;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.GetRecentDamageFrom(x20, MEM64(x28 + 0x28));
            if (t7 <= 0) goto L_203E72C;
            L_203E790:
            if (x21 == 0) goto L_203E874;
            if (MEM64(x21 + 0xD0) == 0) goto L_203E87C;
            il2cpp_helper_0xB0EBB0(MEM64(x25));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x21 + 0xD0) + 0x10);
                goto L_203E884;
            }
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionOpinionDataItem.ctor(x0);
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(x28 + 0x28));
            MEM64(x0 + 0x10) = t8;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t8);
            MEM32(x0 + 0x18) = MEM32(x28 + 0x1C);
            MEM64(x0 + 0x20) = MEM64(x28 + 0x30);
            if (MEM64(MEM64(x21 + 0xD0) + 0x10) == 0) {
                x22 = MEM64(MEM64(x21 + 0xD0) + 0x10);
                goto L_203E88C;
            }
            MEM32(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x1C) = (MEM32(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x10) == 0) {
                x22 = MEM64(MEM64(x21 + 0xD0) + 0x10);
                goto L_203E894;
            }
            if (MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x10) + 0x18)) {
                x22 = MEM64(MEM64(x21 + 0xD0) + 0x10);
                x23 = x0;
                x9 = MEM64(x27);
                goto L_203E830;
            }
            MEM32(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x18) = (MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x10) + MEM64(MEM64(MEM64(x21 + 0xD0) + 0x10) + 0x18)) + 0x20), x0);
            x22 = MEM64(MEM64(x21 + 0xD0) + 0x10);
            goto L_203E72C;
            L_203E830:
            System.Collections.Generic.List<object>.AddWithResize(x22, x23);
            goto L_203E72C;
            L_203E84C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_203E6BC;
            }
            x22 = 0;
            goto L_203E94C;
            L_203E86C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E88C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E944;
            L_203E8EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_203E900:
            return;
            L_203E944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203E948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203E94C:
            il2cpp_helper_0xAF5570(x22);
            L_203E954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203E980;
            L_203E980:
            if (x1 != 1) {
                x20 = x0;
                goto L_203E9C0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_203E900;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_203E9C0:
            x19 = 0;
            goto L_203E9CC;
            L_203E9CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_203E9EC;
            _Unwind_Resume(x20);
            L_203E9EC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203E9F8 Offset: 0x203E9F8
        private void ExportDialog()
        {
            if ((*(0x3B0B5A6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203EA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogBase>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection<int, DialogBase>.GetEnumerator()));
            *(0x3B0B5A6) = 1;
            L_203EA68:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.engine == 0) goto L_203EB3C;
            if (MEM64(this.engine + 0x678) == 0) goto L_203EB3C;
            if (MEM64(MEM64(this.engine + 0x678) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x678) + 0xC8);
                goto L_203EB3C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.get_Values(MEM64(MEM64(this.engine + 0x678) + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_203EB3C;
            }
            t2 = System.Collections.Generic.Dictionary.ValueCollection<int, object>.GetEnumerator(t1);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_203EAC8:
            t3 = System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_203EB1C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_203EAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_203EAEC:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_203EAC8;
            }
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialog(this, x20);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelDialog(this, t5);
            goto L_203EAC8;
            L_203EB1C:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 8));
            L_203EB28:
            return;
            L_203EB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203EB50;
            L_203EB50:
            if (x1 != 1) {
                x19 = x0;
                goto L_203EB84;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_203EB28;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_203EB84:
            x20 = 0;
            goto L_203EB90;
            L_203EB90:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 8));
            if (x20 != 0) goto L_203EBA8;
            _Unwind_Resume(x19);
            L_203EBA8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203F19C Offset: 0x203F19C
        private void ExportDialogOptionStageLinks()
        {
            if ((*(0x3B0B5A7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203F248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, DialogBase>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DialogOption>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DialogOption>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<DialogOption>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DialogOption>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary.ValueCollection<int, DialogBase>.GetEnumerator()));
            *(0x3B0B5A7) = 1;
            L_203F248:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_203F4B4;
            if (MEM64(this.engine + 0x678) == 0) goto L_203F4B4;
            if (MEM64(MEM64(this.engine + 0x678) + 0xC8) == 0) {
                x0 = MEM64(MEM64(this.engine + 0x678) + 0xC8);
                goto L_203F4B4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.get_Values(MEM64(MEM64(this.engine + 0x678) + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_203F4B4;
            }
            t2 = System.Collections.Generic.Dictionary.ValueCollection<int, object>.GetEnumerator(t1);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<DialogOption>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, DialogBase>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<DialogOption>.GetEnumerator()));
            L_203F2D0:
            t3 = System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_203F448;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_203F2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = 0x3b0b000;
            L_203F2F4:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_203F2D0;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_203F4AC;
            }
            t5 = Pixelfactor.IP.Engine.Comms.DialogBase.FindStages(x20, 1);
            if (t5 == 0) {
                x0 = t5;
                goto L_203F4B0;
            }
            if (MEM32(t5 + 0x18) < 1) {
                x0 = t5;
                goto L_203F2D0;
            }
            x0 = t5;
            x20 = t5;
            x24 = 0;
            x8 = MEM32(t5 + 0x18);
            L_203F334:
            if (x24 >= x8) goto L_203F4A8;
            if (MEM64((x20 + x24) + 0x20) == 0) goto L_203F498;
            if (MEM64(MEM64((x20 + x24) + 0x20) + 0x50) == 0) {
                x0 = MEM64(MEM64((x20 + x24) + 0x20) + 0x50);
                goto L_203F49C;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64((x20 + x24) + 0x20) + 0x50));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_203F36C:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_203F3E0;
            }
            if (x21 == 0) {
                x0 = t7;
                goto L_203F408;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x28);
                goto L_203F398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x28);
            L_203F398:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_203F36C;
            }
            t9 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialogOption(this, x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_203F36C;
            }
            t10 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialogStage(this, MEM64(x21 + 0x28));
            MEM64(t9 + 0x18) = t10;
            IL2CPP_WRITE_BARRIER((t9 + 0x18), t10);
            goto L_203F36C;
            L_203F3E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x23 = 0;
                goto L_203F4A0;
            }
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x23 = 0;
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_203F334;
            }
            x23 = 0;
            goto L_203F2D0;
            L_203F408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203F498;
            L_203F448:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x40));
            L_203F45C:
            return;
            L_203F498:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F49C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F4A0:
            il2cpp_helper_0xAF5570(x23);
            L_203F4A8:
            il2cpp_helper_0xB0EBC8(x0);
            L_203F4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F4B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203F4EC;
            L_203F4EC:
            if (x1 != 1) {
                x21 = x0;
                goto L_203F52C;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_203F45C;
            il2cpp_helper_0xAF5570(MEM64(t11));
            x21 = x0;
            L_203F52C:
            x19 = 0;
            goto L_203F538;
            L_203F538:
            System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int, object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_203F558;
            _Unwind_Resume(x21);
            L_203F558:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203EBB4 Offset: 0x203EBB4
        private ModelDialog ExportDialog(DialogBase dialog)
        {
            if ((*(0x3B0B5A8) & 1) != 0) {
                x1 = dialog;
                x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog));
                x20 = 0x3b0b000;
                x23 = this;
                x25 = dialog;
                goto L_203ECD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<DialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogStage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<DialogStage, ModelDialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelDialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DialogStage, ModelDialogStage>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialog>b__103_0()));
            *(0x3B0B5A8) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog));
            x20 = 0x3b0b000;
            L_203ECD8:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_203F0D4;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialog.ctor(x0);
            if (dialog == 0) {
                x24 = x0;
                goto L_203F0D4;
            }
            MEM32(x0 + 0x20) = MEM32(dialog + 0x38);
            MEM8(x0 + 0x10) = MEM8(dialog + 0x18);
            t1 = Pixelfactor.IP.Engine.Comms.DialogBase.FindStages(dialog, 1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogStage, ModelDialogStage>));
            if (x0 == 0) {
                x20 = t1;
                x24 = x0;
                goto L_203F0D4;
            }
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialog>b__103_0()));
            t2 = System.Linq.Enumerable.Select<object, object>(t1, x0);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (MEM64(x0 + 0x28) == 0) {
                x0 = t3;
                x20 = t1;
                x21 = x0;
                x24 = x0;
                goto L_203F0D4;
            }
            local_8 = dialog;
            local_10 = x0;
            System.Collections.Generic.List<object>.AddRange(MEM64(x0 + 0x28), t3);
            if (t3 == 0) {
                x20 = t1;
                x21 = t3;
                x24 = x0;
                goto L_203F0D4;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(t3);
            local_50 = local_18;
            local_60 = local_28;
            x0 = t4;
            x19 = &slot(methodof(System.Collections.Generic.List<ModelDialogOption>.GetEnumerator()));
            x20 = t1;
            x21 = t3;
            x22 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelDialogStage>.Add()));
            x24 = x0;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogOption>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelDialogStage>.MoveNext()));
            L_203EE10:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_203EEE0;
            }
            if (x24 == 0) {
                x0 = t5;
                goto L_203F0D8;
            }
            if (this.dialogStagesById == 0) {
                x0 = this.dialogStagesById;
                goto L_203F0DC;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogStagesById, MEM32(x24 + 0x20), x24);
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_203F0E0;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x24 + 0x18));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t6;
            L_203EE64:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_203EE94;
            }
            if (local_28 == 0) {
                x0 = t7;
                x2 = local_28;
                goto L_203EEAC;
            }
            if (this.dialogOptionsById == 0) {
                x0 = this.dialogOptionsById;
                x2 = local_28;
                goto L_203EEB4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.dialogOptionsById, MEM32(local_28 + 0x2C), local_28);
            goto L_203EE64;
            L_203EE94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x24 = 0;
                goto L_203EE10;
            }
            x24 = 0;
            goto L_203F0E4;
            L_203EEAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203F0D4;
            L_203EEB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_203F0D4;
            L_203EEE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            x27 = &slot(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
            x28 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<DialogStage>()));
            L_203EF08:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x19 + 0x28);
                goto L_203EF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x19 + 0x28);
            L_203EF1C:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_203EF64;
            }
            t9 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(x20, MEM64(x19 + 0x28));
            if (((t9 >> 31) & 1) != 0) {
                x0 = t9;
                goto L_203EF64;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(x21, t9);
            MEM64(x26 + 0x18) = t10;
            IL2CPP_WRITE_BARRIER((x26 + 0x18), t10);
            L_203EF64:
            if (x20 == 0) goto L_203F0D4;
            if (MEM32(x20 + 0x18) < 1) goto L_203F070;
            x22 = 0;
            x8 = MEM32(x20 + 0x18);
            L_203EF78:
            if (x22 >= x8) goto L_203F0EC;
            t11 = System.Collections.Generic.List<object>.get_Item(x21, x22);
            if (MEM64((x20 + x22) + 0x20) == 0) {
                x0 = t11;
                goto L_203F0D4;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64((x20 + x22) + 0x20);
                x23 = t11;
                x24 = MEM64(MEM64((x20 + x22) + 0x20) + 0x28);
                goto L_203EFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64((x20 + x22) + 0x20);
            x23 = t11;
            x24 = MEM64(MEM64((x20 + x22) + 0x20) + 0x28);
            L_203EFB4:
            t12 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t12 & 1) == 0) goto L_203F000;
            t13 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(x20, MEM64(x19 + 0x28));
            if (((t13 >> 31) & 1) != 0) goto L_203F000;
            t14 = System.Collections.Generic.List<object>.get_Item(x21, t13);
            if (x23 == 0) {
                x0 = t14;
                goto L_203F0D4;
            }
            MEM64(x23 + 0x38) = t14;
            IL2CPP_WRITE_BARRIER((x23 + 0x38), t14);
            L_203F000:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x19 + 0x30);
                goto L_203F014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x19 + 0x30);
            L_203F014:
            t15 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_203F060;
            }
            t16 = Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<object>(x20, MEM64(x19 + 0x30));
            if (((t16 >> 31) & 1) != 0) {
                x0 = t16;
                goto L_203F060;
            }
            t17 = System.Collections.Generic.List<object>.get_Item(x21, t16);
            if (x23 == 0) {
                x0 = t17;
                goto L_203F0D4;
            }
            MEM64(x23 + 0x28) = t17;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), t17);
            L_203F060:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_203EF78;
            }
            L_203F070:
            return x26;
            L_203F0D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F0D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F0DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F0E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_203F0E4:
            il2cpp_helper_0xAF5570(x24);
            L_203F0EC:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_203F118;
            L_203F118:
            if (x1 != 1) goto L_203F160;
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t18) == 0) {
                x27 = &slot(methodof(System.Collections.Generic.List<ModelDialogStage>.get_Item()));
                x28 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.IndexOf<DialogStage>()));
                goto L_203EF08;
            }
            il2cpp_helper_0xAF5570(MEM64(t18));
            L_203F160:
            x19 = x0;
            x23 = 0;
            goto L_203F170;
            L_203F170:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x23 != 0) goto L_203F190;
            _Unwind_Resume(x19);
            L_203F190:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x203F5E4 Offset: 0x203F5E4
        private ModelDialogStage ExportDialogStage(DialogStage dialogStage)
        {
            if ((*(0x3B0B5A9) & 1) != 0) {
                x1 = dialogStage;
                x19 = this;
                x20 = dialogStage;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage));
                goto L_203F684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<DialogMessage, ModelDialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<DialogOption, ModelDialogOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DialogOption, ModelDialogOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<DialogMessage, ModelDialogMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogOption>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelDialogMessage>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialogStage>b__104_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialogStage>b__104_1()));
            *(0x3B0B5A9) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage));
            L_203F684:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_203F7A4;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogStage.ctor(x0);
            if (dialogStage == 0) goto L_203F7A4;
            MEM64(x0 + 0x20) = MEM64(dialogStage + 0x38);
            MEM8(x0 + 0x30) = MEM8(dialogStage + 0x18);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogMessage, ModelDialogMessage>));
            if (x0 == 0) goto L_203F7A4;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialogStage>b__104_0()));
            t1 = System.Linq.Enumerable.Select<object, object>(MEM64(dialogStage + 0x58), x0);
            if (MEM64(x0 + 0x10) == 0) {
                x0 = t1;
                goto L_203F7A4;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x0 + 0x10), t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<DialogOption, ModelDialogOption>));
            if (x0 == 0) goto L_203F7A4;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDialogStage>b__104_1()));
            t2 = System.Linq.Enumerable.Select<object, object>(MEM64(dialogStage + 0x50), x0);
            if (MEM64(x0 + 0x18) == 0) {
                x0 = t2;
                goto L_203F7A4;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x0 + 0x18), t2);
            return x0;
            L_203F7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203F7A8 Offset: 0x203F7A8
        private ModelDialogMessage ExportDialogMessage(DialogMessage message)
        {
            if ((*(0x3B0B5AA) & 1) != 0) {
                x1 = message;
                x19 = message;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage));
                goto L_203F7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage));
            *(0x3B0B5AA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage));
            L_203F7DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203F830;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogMessage.ctor(x0);
            if (message == 0) goto L_203F830;
            MEM64(x0 + 0x18) = MEM64(message + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(message + 0x20));
            MEM8(x0 + 0x24) = MEM8(message + 0x2C);
            MEM32(x0 + 0x10) = MEM32(message + 0x18);
            MEM32(x0 + 0x20) = MEM32(message + 0x28);
            return x0;
            L_203F830:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203F834 Offset: 0x203F834
        private ModelDialogOption ExportDialogOption(DialogOption option)
        {
            if ((*(0x3B0B5AB) & 1) != 0) {
                x1 = option;
                x19 = option;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption));
                goto L_203F868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption));
            *(0x3B0B5AB) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption));
            L_203F868:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203F8B4;
            Pixelfactor.IP.SavedGames.V2.Model.Dialog.ModelDialogOption.ctor(x0);
            if (option == 0) goto L_203F8B4;
            MEM32(x0 + 0x10) = MEM32(option + 0x18);
            MEM64(x0 + 0x28) = MEM64(option + 0x38);
            MEM64(x0 + 0x20) = MEM64(option + 0x30);
            IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(option + 0x30));
            return x0;
            L_203F8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203DE9C Offset: 0x203DE9C
        private IEnumerable<ModelSectorPatrolPath> GetPatrolPaths()
        {
            if ((*(0x3B0B5AC) & 1) != 0) {
                x19 = this;
                goto L_203DEE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AIPatrolPath, ModelSectorPatrolPath>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AIPatrolPath, ModelSectorPatrolPath>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<GetPatrolPaths>b__107_0()));
            *(0x3B0B5AC) = 1;
            L_203DEE4:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_203DF50;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PatrolPaths(this.engine);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AIPatrolPath, ModelSectorPatrolPath>));
            if (x0 == 0) goto L_203DF50;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<GetPatrolPaths>b__107_0()));
            return System.Linq.Enumerable.Select<object, object>(t1, x0); // tail call
            L_203DF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203F8B8 Offset: 0x203F8B8
        private ModelFaction ExportFaction(Faction faction)
        {
            if ((*(0x3B0B5AD) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
                x21 = this;
                goto L_203F9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AvatarProfile, byte>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<int, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AvatarProfile, byte>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<byte>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFaction>b__108_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFaction>b__108_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B5AD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFaction));
            L_203F9C8:
            local_10 = 0;
            local_18 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_203FE48;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFaction.ctor(x0);
            if (faction == 0) goto L_203FE48;
            MEM32(x0 + 0x10) = MEM32(faction + 0x1F4);
            MEM64(x0 + 0x30) = MEM64(faction + 0x218);
            if (((MEM64(faction + 0x218) >> 31) & 1) == 0) {
                x20 = x0;
                goto L_203FA20;
            }
            MEM64(x0 + 0x38) = MEM64(faction + 0x1C0);
            IL2CPP_WRITE_BARRIER((x0 + 0x38), MEM64(faction + 0x1C0));
            MEM64(x0 + 0x40) = MEM64(faction + 0x1E8);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(faction + 0x1E8));
            x20 = x0;
            L_203FA20:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(faction + 0x70));
            MEM64(x20 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t1);
            local_10 = MEM64(faction + 0x78);
            if ((MEM64(faction + 0x78) & 0xff) == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_203FA8C;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, methodof(System.Nullable<Vec3>..ctor()));
            x23 = &slot(typeof(UnityEngine.Object));
            x8 = 0;
            x9 = 0;
            goto L_203FA94;
            L_203FA8C:
            x8 = 0;
            x9 = 0;
            L_203FA94:
            MEM64(x20 + 0x20) = x9;
            MEM64(x20 + 0x28) = x8;
            MEM32(x20 + 0x48) = MEM32(faction + 0x160);
            MEM64(x20 + 0x50) = MEM64(faction + 0x188);
            IL2CPP_WRITE_BARRIER((x20 + 0x50), MEM64(faction + 0x188));
            MEM8((x20 + 0x50) + 0x8) = MEM8(faction + 0x1B0);
            MEM32((x20 + 0x50) + 0xC) = MEM32(faction + 0x1B4);
            MEM64((x20 + 0x50) + 0x10) = MEM64((faction + 0x14c));
            MEM32((x20 + 0x50) + 0x20) = MEM32(faction + 0x148);
            MEM8((x20 + 0x50) + 0x24) = MEM8(faction + 0x15C);
            MEM8((x20 + 0x50) + 0x25) = MEM8(faction + 0x1F0);
            MEM8((x20 + 0x50) + 0x26) = MEM8(faction + 0x180);
            MEM32((x20 + 0x50) + 0x28) = MEM32(faction + 0x1D8);
            MEM8((x20 + 0x50) + 0x2C) = MEM8(faction + 0x190);
            MEM64((x20 + 0x50) + 0x30) = MEM64(faction + 0xE4);
            MEM32((x20 + 0x50) + 0x38) = MEM32(faction + 0xE0);
            MEM8((x20 + 0x50) + 0x3C) = MEM8(faction + 0x1F1);
            MEM64((x20 + 0x50) + 0x40) = MEM64(faction + 0xD0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x1D0);
                goto L_203FB38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(faction + 0x1D0);
            L_203FB38:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_203FB5C;
            if (MEM64(faction + 0x1D0) == 0) {
                x0 = t2;
                goto L_203FE48;
            }
            x8 = MEM32(MEM64(faction + 0x1D0) + 0x18);
            goto L_203FB60;
            L_203FB5C:
            x8 = -1;
            L_203FB60:
            MEM32(x20 + 0xF8) = x8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x38);
                goto L_203FB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(faction + 0x38);
            L_203FB78:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_203FB9C;
            if (MEM64(faction + 0x38) == 0) {
                x0 = t3;
                goto L_203FE48;
            }
            x8 = MEM32(MEM64(faction + 0x38) + 0x18);
            goto L_203FBA0;
            L_203FB9C:
            x8 = -1;
            L_203FBA0:
            MEM32(x20 + 0xFC) = x8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x110);
                goto L_203FBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(faction + 0x110);
            L_203FBB8:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_203FBE4;
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionCustomSettings(t4, MEM64(faction + 0x110));
            MEM64(x20 + 0xA0) = t5;
            IL2CPP_WRITE_BARRIER((x20 + 0xA0), t5);
            L_203FBE4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(faction + 0x140);
                goto L_203FBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(faction + 0x140);
            L_203FBF8:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_203FCA4;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(faction);
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_203FC8C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_203FC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_203FC34:
            if (*(0x3B07B16) != 0) goto L_203FC54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_203FC54:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_203FC68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_203FC68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_203FE48;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_203FE48;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A8) == 0) goto L_203FE48;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A8) + 0x18) == 0) goto L_203FCA4;
            L_203FC8C:
            t8 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionStats(x0, MEM64(faction + 0x140));
            MEM64(x20 + 0xA8) = t8;
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), t8);
            L_203FCA4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<int, ModelSector>));
            if (x0 == 0) goto L_203FE48;
            System.Func<int, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportFaction>b__108_0()));
            t9 = System.Linq.Enumerable.Select<int, object>(MEM64(faction + 0xF0), x0);
            t10 = System.Linq.Enumerable.ToList<object>(t9);
            MEM64(x20 + 0xB0) = t10;
            IL2CPP_WRITE_BARRIER((x20 + 0xB0), t10);
            if (MEM64(faction + 0x28) == 0) goto L_203FE2C;
            if (MEM32(MEM64(faction + 0x28) + 0x18) < 1) goto L_203FE2C;
            if (MEM64(x20 + 0x100) != 0) {
                x21 = MEM64(x20 + 0x100);
                x22 = MEM64(faction + 0x28);
                goto L_203FD74;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<byte>));
            if (x0 == 0) goto L_203FE48;
            System.Collections.Generic.List<byte>.ctor(x0, 4);
            MEM64((x20 + 0x100)) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x100), x0);
            x21 = MEM64((x20 + 0x100));
            x22 = MEM64(faction + 0x28);
            L_203FD74:
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_203FD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_203FD90:
            if (MEM64(MEM64(x0 + 0xB8) + 0xB0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0xB0);
                goto L_203FDF8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<AvatarProfile, byte>));
                goto L_203FDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x19 = &slot(typeof(System.Func<AvatarProfile, byte>));
            L_203FDB4:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_203FE48;
            System.Func<object, byte>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFaction>b__108_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0xB0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0xB0), x0);
            x19 = x0;
            L_203FDF8:
            t11 = System.Linq.Enumerable.Select<object, byte>(x22, x19);
            if (x21 == 0) {
                x0 = t11;
                goto L_203FE48;
            }
            System.Collections.Generic.List<byte>.AddRange(x21, t11);
            L_203FE2C:
            return x20;
            L_203FE48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040278 Offset: 0x2040278
        private ModelSector GetModelSector(Nullable<int> sectorId)
        {
            local_8 = sectorId;
            if ((*(0x3B0B5AE) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = sectorId;
                goto L_20402C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5AE) = 1;
            L_20402C8:
            if ((sectorId & 0xff) == 0) goto L_2040304;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.sectorsById, t1);
            x0 = t2;
            goto L_2040308;
            L_2040304:
            x0 = 0;
            L_2040308:
            return x0;
        }

        // RVA: 0x202DA00 Offset: 0x202DA00
        private ModelFaction GetModelFaction(Faction faction)
        {
            if ((*(0x3B0B5AF) & 1) != 0) {
                x1 = faction;
                x19 = this;
                x20 = faction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_202DA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5AF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_202DA48:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_202DA58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_202DA58:
            t1 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_202DAA0;
            }
            if (faction == 0) {
                x0 = 0;
                goto L_202DAB0;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(faction + 0x1F4));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, 0);
            x0 = t2;
            L_202DAA0:
            return x0;
            L_202DAB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203E4EC Offset: 0x203E4EC
        private ModelFaction GetModelFaction(Nullable<int> factionId)
        {
            local_8 = factionId;
            if ((*(0x3B0B5B0) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = factionId;
                goto L_203E53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5B0) = 1;
            L_203E53C:
            if ((factionId & 0xff) == 0) goto L_203E578;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.factionsById, t1);
            x0 = t2;
            goto L_203E57C;
            L_203E578:
            x0 = 0;
            L_203E57C:
            return x0;
        }

        // RVA: 0x2030898 Offset: 0x2030898
        private ModelPerson GetModelPerson(Person person)
        {
            if ((*(0x3B0B5B1) & 1) != 0) {
                x1 = person;
                x19 = this;
                x20 = person;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20308E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5B1) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20308E0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20308F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20308F0:
            t1 = UnityEngine.Object.op_Equality(person, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2030938;
            }
            if (person == 0) {
                x0 = 0;
                goto L_2030948;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(person + 0xBC));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, 0);
            x0 = t2;
            L_2030938:
            return x0;
            L_2030948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2034854 Offset: 0x2034854
        private ModelPerson GetModelPerson(Nullable<int> personId)
        {
            local_8 = personId;
            if ((*(0x3B0B5B2) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = personId;
                goto L_20348A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPerson>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5B2) = 1;
            L_20348A4:
            if ((personId & 0xff) == 0) goto L_20348E0;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.peopleById, t1);
            x0 = t2;
            goto L_20348E4;
            L_20348E0:
            x0 = 0;
            L_20348E4:
            return x0;
        }

        // RVA: 0x202D0CC Offset: 0x202D0CC
        private ModelUnit GetModelUnit(Unit unit)
        {
            if ((*(0x3B0B5B3) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_202D114;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5B3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_202D114:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_202D124;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_202D124:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_202D16C;
            }
            if (unit == 0) {
                x0 = 0;
                goto L_202D17C;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(unit + 0xD8));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, 0);
            x0 = t2;
            L_202D16C:
            return x0;
            L_202D17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2030AC8 Offset: 0x2030AC8
        private ModelSector GetModelSector(Sector sector)
        {
            if ((*(0x3B0B5B4) & 1) != 0) {
                x1 = sector;
                x19 = this;
                x20 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2030B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5B4) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2030B10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2030B20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2030B20:
            t1 = UnityEngine.Object.op_Equality(sector, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2030B68;
            }
            if (sector == 0) {
                x0 = 0;
                goto L_2030B78;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(sector + 0x70));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, 0);
            x0 = t2;
            L_2030B68:
            return x0;
            L_2030B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2038254 Offset: 0x2038254
        private ModelPassengerGroup GetModelPassengerGroup(PassengerGroup passengerGroup)
        {
            if ((*(0x3B0B5B5) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = passengerGroup;
                goto L_2038288;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5B5) = 1;
            L_2038288:
            if (passengerGroup == 0) goto L_20382B8;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(passengerGroup + 0x48));
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPassengerGroup(this, 0);
            x0 = t1;
            goto L_20382BC;
            L_20382B8:
            x0 = 0;
            L_20382BC:
            return x0;
        }

        // RVA: 0x20403B8 Offset: 0x20403B8
        private ModelPassengerGroup GetModelPassengerGroup(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5B6) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_2040408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelPassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5B6) = 1;
            L_2040408:
            if ((uniqueId & 0xff) == 0) goto L_2040444;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.passengerGroupsById, t1);
            x0 = t2;
            goto L_2040448;
            L_2040444:
            x0 = 0;
            L_2040448:
            return x0;
        }

        // RVA: 0x2040318 Offset: 0x2040318
        private ModelUnit GetModelUnit(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5B7) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_2040368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5B7) = 1;
            L_2040368:
            if ((uniqueId & 0xff) == 0) goto L_20403A4;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.unitsById, t1);
            x0 = t2;
            goto L_20403A8;
            L_20403A4:
            x0 = 0;
            L_20403A8:
            return x0;
        }

        // RVA: 0x20347B4 Offset: 0x20347B4
        private ModelDialog GetModelDialog(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5B8) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_2034804;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialog>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5B8) = 1;
            L_2034804:
            if ((uniqueId & 0xff) == 0) goto L_2034840;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogById, t1);
            x0 = t2;
            goto L_2034844;
            L_2034840:
            x0 = 0;
            L_2034844:
            return x0;
        }

        // RVA: 0x20358E0 Offset: 0x20358E0
        private ModelDialogOption GetModelDialogOption(DialogOption dialogOption)
        {
            if ((*(0x3B0B5B9) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = dialogOption;
                goto L_2035914;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5B9) = 1;
            L_2035914:
            if (dialogOption == 0) goto L_2035954;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(dialogOption + 0x3C));
            if (this == 0) {
                x1 = 0;
                goto L_203595C;
            }
            x1 = 0;
            L_203593C:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialogOption(this, x1);
            return t1;
            L_2035954:
            if (this != 0) {
                x1 = 0;
                goto L_203593C;
            }
            x1 = 0;
            L_203595C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040458 Offset: 0x2040458
        private ModelDialogOption GetModelDialogOption(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5BA) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_20404A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialogOption>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5BA) = 1;
            L_20404A8:
            if ((uniqueId & 0xff) == 0) goto L_20404E4;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogOptionsById, t1);
            x0 = t2;
            goto L_20404E8;
            L_20404E4:
            x0 = 0;
            L_20404E8:
            return x0;
        }

        // RVA: 0x203F564 Offset: 0x203F564
        private ModelDialogStage GetModelDialogStage(DialogStage dialogStage)
        {
            if ((*(0x3B0B5BB) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = dialogStage;
                goto L_203F598;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5BB) = 1;
            L_203F598:
            if (dialogStage == 0) goto L_203F5D8;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(dialogStage + 0x3C));
            if (this == 0) {
                x1 = 0;
                goto L_203F5E0;
            }
            x1 = 0;
            L_203F5C0:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelDialogStage(this, x1);
            return t1;
            L_203F5D8:
            if (this != 0) {
                x1 = 0;
                goto L_203F5C0;
            }
            x1 = 0;
            L_203F5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20404F8 Offset: 0x20404F8
        private ModelDialogStage GetModelDialogStage(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5BC) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_2040548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelDialogStage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5BC) = 1;
            L_2040548:
            if ((uniqueId & 0xff) == 0) goto L_2040584;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.dialogStagesById, t1);
            x0 = t2;
            goto L_2040588;
            L_2040584:
            x0 = 0;
            L_2040588:
            return x0;
        }

        // RVA: 0x203990C Offset: 0x203990C
        private ModelSectorPatrolPath GetModelPatrolPath(AIPatrolPath patrolPath)
        {
            if ((*(0x3B0B5BD) & 1) != 0) {
                x1 = patrolPath;
                x19 = this;
                x20 = patrolPath;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2039954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5BD) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2039954:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2039964;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2039964:
            t1 = UnityEngine.Object.op_Equality(patrolPath, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_20399AC;
            }
            if (patrolPath == 0) {
                x0 = 0;
                goto L_20399BC;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(patrolPath + 0x38));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPatrolPath(this, 0);
            x0 = t2;
            L_20399AC:
            return x0;
            L_20399BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040598 Offset: 0x2040598
        private ModelSectorPatrolPath GetModelPatrolPath(Nullable<int> uniqueId)
        {
            if ((*(0x3B0B5BE) & 1) != 0) {
                x1 = uniqueId;
                x19 = this;
                x20 = uniqueId;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0));
                goto L_20405F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ModelSectorPatrolPath>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelSectorPatrolPath, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0.<GetModelPatrolPath>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0));
            *(0x3B0B5BE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0));
            L_20405F8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2040674;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0.ctor(x0);
            MEM64(x0 + 0x10) = uniqueId;
            if (this.savedGame == 0) goto L_2040674;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelSectorPatrolPath, bool>));
            if (x0 == 0) goto L_2040674;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c__DisplayClass125_0.<GetModelPatrolPath>b__0()));
            return System.Linq.Enumerable.FirstOrDefault<object>(MEM64(this.savedGame + 0x38), x0); // tail call
            L_2040674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2031E1C Offset: 0x2031E1C
        private ModelFleet GetModelFleet(Fleet fleet)
        {
            if ((*(0x3B0B5BF) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2031E64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5BF) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2031E64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2031E74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2031E74:
            t1 = UnityEngine.Object.op_Equality(fleet, 0);
            if ((t1 & 1) != 0) {
                x0 = 0;
                goto L_2031EBC;
            }
            if (fleet == 0) {
                x0 = 0;
                goto L_2031ECC;
            }
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), MEM32(fleet + 0x198));
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFleet(this, 0);
            x0 = t2;
            L_2031EBC:
            return x0;
            L_2031ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040678 Offset: 0x2040678
        private ModelFleet GetModelFleet(Nullable<int> uniqueId)
        {
            local_8 = uniqueId;
            if ((*(0x3B0B5C0) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = uniqueId;
                goto L_20406C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            *(0x3B0B5C0) = 1;
            L_20406C8:
            if ((uniqueId & 0xff) == 0) goto L_2040704;
            t1 = System.Nullable<int>.get_Value((sp + 8));
            t2 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(this.fleetsById, t1);
            x0 = t2;
            goto L_2040708;
            L_2040704:
            x0 = 0;
            L_2040708:
            return x0;
        }

        // RVA: 0x203FF40 Offset: 0x203FF40
        private ModelFactionStats ExportFactionStats(FactionStats stats)
        {
            if ((*(0x3B0B5C1) & 1) != 0) {
                x1 = stats;
                x19 = stats;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
                goto L_203FFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToDictionary<KeyValuePair<UnitClass, int>, ModelUnitClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<UnitClass, int>, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<UnitClass, int>, ModelUnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B5C1) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats));
            L_203FFE4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2040274;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionStats.ctor(x0);
            if (stats == 0) goto L_2040274;
            MEM32(x0 + 0x10) = MEM32(stats + 0x4C);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x20 = x0;
                x21 = MEM64(stats + 0x38);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_2040028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x20 = x0;
            x21 = MEM64(stats + 0x38);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_2040028:
            if (MEM64(MEM64(x0 + 0xB8) + 0xB8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0xB8);
                x27 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, ModelUnitClass>));
                goto L_2040094;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x27 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, ModelUnitClass>));
                goto L_204004C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x27 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, ModelUnitClass>));
            L_204004C:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_2040274;
            System.Func<KeyValuePair<object, int>, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0xB8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0xB8), x0);
            x0 = MEM64(x25);
            x22 = x0;
            L_2040094:
            if (MEM32(x0 + 0xE0) != 0) goto L_20400A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_20400A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0xC0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0xC0);
                x26 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, int>));
                goto L_204010C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x26 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, int>));
                goto L_20400C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x26 = &slot(typeof(System.Func<KeyValuePair<UnitClass, int>, int>));
            L_20400C8:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_2040274;
            System.Func<KeyValuePair<object, int>, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_1()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0xC0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0xC0), x0);
            x23 = x0;
            L_204010C:
            t1 = System.Linq.Enumerable.ToDictionary<KeyValuePair<object, int>, Int32Enum, int>(x21, x22, x23);
            MEM64(x20 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = MEM64(stats + 0x30);
                x28 = &slot(methodof(System.Linq.Enumerable.ToDictionary<KeyValuePair<UnitClass, int>, ModelUnitClass, int>()));
                goto L_2040150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = MEM64(stats + 0x30);
            x28 = &slot(methodof(System.Linq.Enumerable.ToDictionary<KeyValuePair<UnitClass, int>, ModelUnitClass, int>()));
            L_2040150:
            if (MEM64(MEM64(x0 + 0xB8) + 0xC8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0xC8);
                goto L_20401B4;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_204016C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_204016C:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_2040274;
            System.Func<KeyValuePair<object, int>, Int32Enum>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_2()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0xC8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0xC8), x0);
            x0 = MEM64(x25);
            x22 = x0;
            L_20401B4:
            if (MEM32(x0 + 0xE0) != 0) goto L_20401C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_20401C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0xD0) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0xD0);
                goto L_2040224;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_20401E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            L_20401E0:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_2040274;
            System.Func<KeyValuePair<object, int>, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<ExportFactionStats>b__128_3()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0xD0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0xD0), x0);
            x23 = x0;
            L_2040224:
            t2 = System.Linq.Enumerable.ToDictionary<KeyValuePair<object, int>, Int32Enum, int>(x21, x22, x23);
            MEM64(x20 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t2);
            MEM64(x20 + 0x28) = MEM64(stats + 0x28);
            return x20;
            L_2040274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203FE4C Offset: 0x203FE4C
        private ModelFactionCustomSettings ExportFactionCustomSettings(FactionAISettings settings)
        {
            if ((*(0x3B0B5C2) & 1) != 0) {
                x1 = settings;
                x19 = settings;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
                goto L_203FE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            *(0x3B0B5C2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings));
            L_203FE80:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_203FF3C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFactionCustomSettings.ctor(x0);
            if (settings == 0) goto L_203FF3C;
            MEM8(x0 + 0x11) = MEM8(settings + 0x35);
            MEM8(x0 + 0x10) = MEM8(settings + 0x36);
            MEM8(x0 + 0x12) = MEM8(settings + 0x32);
            MEM8(x0 + 0x13) = MEM8(settings + 0x33);
            MEM8(x0 + 0x14) = MEM8(settings + 0x34);
            MEM64(x0 + 0x18) = MEM64(settings + 0x38);
            MEM32(x0 + 0x28) = MEM32(settings + 0x48);
            MEM8(x0 + 0x2C) = MEM8(settings + 0x4C);
            MEM64(x0 + 0x30) = MEM64(settings + 0x50);
            MEM32(x0 + 0x38) = MEM32(settings + 0x58);
            MEM8(x0 + 0x3C) = MEM8(settings + 0x31);
            MEM32(x0 + 0x40) = MEM32(settings + 0x60);
            MEM32(x0 + 0x44) = MEM32(settings + 0x5C);
            MEM32(x0 + 0x60) = MEM32(settings + 0x74);
            MEM8(x0 + 0x48) = MEM8(settings + 0x30);
            MEM64(x0 + 0x4C) = MEM64(settings + 0x64);
            MEM32(x0 + 0x5C) = MEM32(settings + 0x18);
            return x0;
            L_203FF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x203D848 Offset: 0x203D848
        private IEnumerable<ModelSector> GetSectors()
        {
            if ((*(0x3B0B5C3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_203D890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<GetSectors>b__130_0()));
            *(0x3B0B5C3) = 1;
            L_203D890:
            if (this.engine == 0) goto L_203D8F0;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, ModelSector>));
            if (x0 == 0) goto L_203D8F0;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<GetSectors>b__130_0()));
            return System.Linq.Enumerable.Select<object, object>(MEM64(this.engine + 0x5A8), x0); // tail call
            L_203D8F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040718 Offset: 0x2040718
        private ModelSector ExportSector(Sector sector)
        {
            if ((*(0x3B0B5C4) & 1) != 0) {
                x1 = sector;
                x20 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
                goto L_204076C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CustomSectorAppearance>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5C4) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSector));
            L_204076C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20408E4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSector.ctor(x0);
            if (sector == 0) goto L_20408E4;
            MEM32(x0 + 0x10) = MEM32(sector + 0x70);
            MEM64(x0 + 0x18) = MEM64(sector + 0xB0);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(sector + 0xB0));
            MEM64(x0 + 0x20) = MEM64(sector + 0xA0);
            MEM32(x0 + 0x28) = MEM32(sector + 0xA8);
            MEM64(x0 + 0x30) = MEM64(sector + 0x88);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), MEM64(sector + 0x88));
            MEM32((x0 + 0x30) + 0x8) = MEM32(sector + 0x98);
            MEM32((x0 + 0x30) + 0xC) = MEM32(sector + 0x60);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            MEM64((x0 + 0x30) + 0x10) = f0;
            MEM64((x0 + 0x30) + 0x18) = f1;
            MEM32((x0 + 0x30) + 0x18) = f2;
            MEM64((x0 + 0x30) + 0x38) = MEM64(sector + 0xE4);
            MEM32((x0 + 0x30) + 0x40) = MEM32(sector + 0xEC);
            MEM64((x0 + 0x30) + 0x28) = MEM64(sector + 0xF4);
            MEM32((x0 + 0x30) + 0x30) = MEM32(sector + 0xFC);
            MEM32((x0 + 0x30) + 0x34) = MEM32(sector + 0x104);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            MEM64((x0 + 0x30) + 0x1C) = f0;
            MEM64((x0 + 0x30) + 0x24) = f1;
            MEM32((x0 + 0x30) + 0x24) = f2;
            MEM64((x0 + 0x30) + 0x48) = MEM64(sector + 0x38);
            MEM32((x0 + 0x30) + 0x50) = MEM32(sector + 0x30);
            t1 = UnityEngine.Component.GetComponent<object>(sector);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = x0;
                x20 = t1;
                goto L_20408A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = x0;
            x20 = t1;
            L_20408A0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20408CC;
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportSectorCustomAppearance(t2, x20);
            MEM64(x19 + 0x88) = t3;
            IL2CPP_WRITE_BARRIER((x19 + 0x88), t3);
            L_20408CC:
            return x19;
            L_20408E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20408E8 Offset: 0x20408E8
        private ModelSectorAppearance ExportSectorCustomAppearance(CustomSectorAppearance customSectorAppearance)
        {
            if ((*(0x3B0B5C5) & 1) != 0) {
                x1 = customSectorAppearance;
                x19 = customSectorAppearance;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
                goto L_204091C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            *(0x3B0B5C5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance));
            L_204091C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2040978;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorAppearance.ctor(x0);
            if (customSectorAppearance == 0) goto L_2040978;
            if (MEM64(customSectorAppearance + 0x18) == 0) goto L_2040978;
            MEM32(x0 + 0x20) = MEM32(MEM64(customSectorAppearance + 0x18) + 0x20);
            MEM32(x0 + 0x24) = MEM32(MEM64(customSectorAppearance + 0x18) + 0x24);
            MEM64(x0 + 0x10) = MEM64(MEM64(customSectorAppearance + 0x18) + 0x10);
            MEM32(x0 + 0x2C) = MEM32(MEM64(customSectorAppearance + 0x18) + 0x2C);
            MEM32(x0 + 0x28) = MEM32(MEM64(customSectorAppearance + 0x18) + 0x28);
            return x0;
            L_2040978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x202A2CC Offset: 0x202A2CC
        public void .ctor()
        {
            if ((*(0x3B0B5C6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
                goto L_202A414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFleet>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelFaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelPerson>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelSector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogStage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialogOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, ModelDialog>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialog>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialogOption>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelDialogStage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetOrder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FleetOrder>));
            *(0x3B0B5C6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FleetOrder>));
            L_202A414:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.fleetOrderCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFleet>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x64);
            this.fleetsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelUnit>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x3e8);
            this.unitsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelSector>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x64);
            this.sectorsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelFaction>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x3e8);
            this.factionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPerson>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x64);
            this.peopleById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelPassengerGroup>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x1f4);
            this.passengerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelTriggerGroup>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.triggerGroupsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelMissionObjective>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.missionObjectivesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialog>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialogStage>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogStagesById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, ModelDialogOption>));
            if (x0 == 0) goto L_202A6DC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.dialogOptionsById = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0);
            System.Object.ctor(this); // tail call
            return;
            L_202A6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204097C Offset: 0x204097C
        private void <ExportMoons>b__24_0(Unit unit)
        {
            if ((*(0x3B0B5C7) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_20409D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Moon>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelMoon>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelMoon));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5C7) = 1;
            L_20409D4:
            if (unit == 0) goto L_2040B28;
            t1 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t1;
                goto L_2040A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t1;
            L_2040A0C:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_2040AF4;
            if (this.savedGame == 0) {
                x0 = t2;
                goto L_2040B28;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelMoon));
            if (x0 == 0) goto L_2040B28;
            Pixelfactor.IP.SavedGames.V2.Model.ModelMoon.ctor(x0);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, unit);
            MEM64(x0 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t3);
            if (x23 == 0) goto L_2040B28;
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(x23 + 0x18));
            MEM64(x0 + 0x18) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t4);
            MEM64((x0 + 0x18) + 0x8) = MEM64(x23 + 0x20);
            MEM32((x0 + 0x18) + 0x10) = MEM32(x23 + 0x28);
            if (MEM64(this.savedGame + 0x78) == 0) goto L_2040B28;
            MEM32(MEM64(this.savedGame + 0x78) + 0x1C) = (MEM32(MEM64(this.savedGame + 0x78) + 0x1C) + 1);
            if (MEM64(MEM64(this.savedGame + 0x78) + 0x10) == 0) goto L_2040B28;
            if (MEM64(MEM64(this.savedGame + 0x78) + 0x18) >= MEM32(MEM64(MEM64(this.savedGame + 0x78) + 0x10) + 0x18)) {
                x21 = MEM64(this.savedGame + 0x78);
                x22 = x0;
                x9 = methodof(System.Collections.Generic.List<ModelMoon>.Add());
                goto L_2040B04;
            }
            MEM32(MEM64(this.savedGame + 0x78) + 0x18) = (MEM64(MEM64(this.savedGame + 0x78) + 0x18) + 1);
            MEM64((MEM64(MEM64(this.savedGame + 0x78) + 0x10) + MEM64(MEM64(this.savedGame + 0x78) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this.savedGame + 0x78) + 0x10) + MEM64(MEM64(this.savedGame + 0x78) + 0x18)) + 0x20), x0); // tail call
            return;
            L_2040AF4:
            return;
            L_2040B04:
            System.Collections.Generic.List<object>.AddWithResize(x21, x22); // tail call
            return;
            L_2040B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040B2C Offset: 0x2040B2C
        private ModelFactionTransaction <ExportFactionTransactions>b__26_1(FactionTransaction e)
        {
            if ((*(0x3B0B5C8) & 1) != 0) {
                x1 = e;
                x19 = e;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
                goto L_2040B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            *(0x3B0B5C8) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction));
            L_2040B68:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2040C18;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.ModelFactionTransaction.ctor(x0);
            if (e == 0) goto L_2040C18;
            MEM32(x0 + 0x1C) = MEM32(e + 0x20);
            MEM64(x0 + 0x38) = MEM64(e + 0x10);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(e + 0x28));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(e + 0x30));
            MEM64(x0 + 0x28) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(MEM64(e + 0x38));
            MEM32(x0 + 0x30) = t3;
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(t3, MEM64(e + 0x40));
            MEM32(x0 + 0x34) = t4;
            MEM32(x0 + 0x10) = MEM32(e + 0x18);
            MEM32(x0 + 0x14) = MEM32(e + 0x48);
            MEM32(x0 + 0x18) = MEM32(e + 0x1C);
            MEM64(x0 + 0x40) = MEM64(e + 0x4C);
            return x0;
            L_2040C18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040C1C Offset: 0x2040C1C
        private ModelUnit <ExportPlayer>b__27_1(Unit e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, e); // tail call
        }

        // RVA: 0x2040C20 Offset: 0x2040C20
        private ModelPlayerMessage <ExportPlayer>b__27_3(PlayerActiveMessage e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerMessage(this, e); // tail call
        }

        // RVA: 0x2040C24 Offset: 0x2040C24
        private ModelPlayerDelayedMessage <ExportPlayer>b__27_4(GamePlayer.delayedMessage e)
        {
            local_10 = MEM64(e + 0x10);
            local_0 = MEM64(e);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerDelayedMessage(this, sp);
            return t1;
        }

        // RVA: 0x2040C50 Offset: 0x2040C50
        private ModelSector <ExportPlayer>b__27_0(int e)
        {
            if ((*(0x3B0B5C9) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = e;
                x21 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_2040C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5C9) = 1;
            x21 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2040C8C:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), e);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, 0);
            return t1;
        }

        // RVA: 0x2040CBC Offset: 0x2040CBC
        private ModelUnitClass <ExportFleetSpawner>b__40_0(UnitClass e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(this, e); // tail call
        }

        // RVA: 0x2040CC0 Offset: 0x2040CC0
        private ModelFleetOrder <ExportFleetSpawner>b__40_2(FleetOrder e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetOrder(this, e); // tail call
        }

        // RVA: 0x2040CC4 Offset: 0x2040CC4
        private ModelFactionBountyBoardItem <ExportBountyBoards>b__41_1(FactionBountyItem e)
        {
            if ((*(0x3B0B5CA) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
                goto L_2040D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vec3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            *(0x3B0B5CA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem));
            L_2040D28:
            local_10 = 0;
            local_18 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2040E34;
            Pixelfactor.IP.SavedGames.V2.Model.Factions.Bounty.ModelFactionBountyBoardItem.ctor(x0);
            if (e == 0) goto L_2040E34;
            local_10 = MEM64(e + 0x30);
            if ((MEM64(e + 0x30) & 0xff) == 0) {
                x21 = x0;
                goto L_2040D90;
            }
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vec3>.ctor(sp, methodof(System.Nullable<Vec3>..ctor()));
            x21 = x0;
            x8 = 0;
            x9 = 0;
            goto L_2040D98;
            L_2040D90:
            x8 = 0;
            x9 = 0;
            L_2040D98:
            MEM64(x21 + 0x30) = x9;
            MEM64(x21 + 0x38) = x8;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(e + 0x28));
            MEM64(x21 + 0x28) = t1;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(e + 0x40));
            MEM64(x21 + 0x20) = t2;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), t2);
            MEM64(x21 + 0x40) = MEM64(e + 0x48);
            MEM32(x21 + 0x18) = MEM32(e + 0x20);
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelFaction(this, MEM64(e + 0x10));
            MEM64(x21 + 0x50) = t3;
            IL2CPP_WRITE_BARRIER((x21 + 0x50), t3);
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelPerson(this, MEM64(e + 0x18));
            MEM64(x21 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t4);
            return x21;
            L_2040E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040E38 Offset: 0x2040E38
        private ModelSector <ExportFactionAI>b__43_0(Sector e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, e); // tail call
        }

        // RVA: 0x2040E3C Offset: 0x2040E3C
        private ModelUnit <ExportFactionAI>b__43_2(int e)
        {
            if ((*(0x3B0B5CB) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = e;
                x21 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_2040E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5CB) = 1;
            x21 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2040E78:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), e);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, 0);
            return t1;
        }

        // RVA: 0x2040EA8 Offset: 0x2040EA8
        private ModelFleetSpawnParamsItem <ExportFleetSpawnParams>b__46_0(FleetSpawnShipParams e)
        {
            if ((*(0x3B0B5CC) & 1) != 0) {
                x1 = e;
                x19 = e;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
                goto L_2040EE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5CC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
            L_2040EE8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2040F8C;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem.ctor(x0);
            if (e == 0) goto L_2040F8C;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(e + 0x20));
            MEM32(x0 + 0x20) = t1;
            MEM8(x0 + 0x24) = MEM8(e + 0x28);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(e + 0x10);
                goto L_2040F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = MEM64(e + 0x10);
            L_2040F34:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x1 = 0;
                goto L_2040F60;
            }
            if (MEM64(e + 0x10) == 0) {
                x0 = MEM64(e + 0x10);
                x1 = 0;
                goto L_2040F8C;
            }
            t3 = UnityEngine.Object.get_name(MEM64(e + 0x10));
            x1 = t3;
            L_2040F60:
            MEM64(x20 + 0x10) = x1;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), x1);
            MEM64(x20 + 0x18) = MEM64(e + 0x18);
            IL2CPP_WRITE_BARRIER((x20 + 0x18), MEM64(e + 0x18));
            return x20;
            L_2040F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2040F90 Offset: 0x2040F90
        private ModelFleetOrder <ExportFleetOrders>b__69_1(FleetOrder e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetOrder(this, e); // tail call
        }

        // RVA: 0x2040F94 Offset: 0x2040F94
        private ModelPatrolPathNode <ExportFleetOrder>b__71_0(AIPatrolPathNode e)
        {
            if ((*(0x3B0B5CD) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelPatrolPathNode));
                goto L_2040FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelPatrolPathNode));
            *(0x3B0B5CD) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelPatrolPathNode));
            L_2040FD0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_204102C;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelPatrolPathNode.ctor(x0);
            if (e == 0) goto L_204102C;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(e + 0x20));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            MEM64(x0 + 0x10) = MEM64(e + 0x10);
            MEM32(x0 + 0x18) = MEM32(e + 0x18);
            return x0;
            L_204102C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2041030 Offset: 0x2041030
        private void <ExportDockedUnits>b__76_0(Unit unit)
        {
            if ((*(0x3B0B5CE) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20410AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitComponentHolder, ModelComponentUnitDockDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelComponentUnitDockDataItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitComponentHolder, ModelComponentUnitDockDataItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDockedUnits>b__76_1()));
            *(0x3B0B5CE) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20410AC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20410BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20410BC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_2041220;
            if (unit == 0) {
                x0 = t1;
                goto L_2041234;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_20410E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0x88);
            L_20410E8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2041220;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_2041234;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_2041118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x88) + 0x110);
            L_2041118:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2041220;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_2041234;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x110) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_2041234;
            }
            t4 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(MEM64(MEM64(unit + 0x88) + 0x110));
            if (t4 < 1) goto L_2041220;
            t5 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, unit);
            if (t5 == 0) {
                x0 = t5;
                goto L_2041234;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData));
            if (x0 == 0) goto L_2041234;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockData.ctor(x0);
            if (MEM64(unit + 0x88) == 0) goto L_2041234;
            if (MEM64(MEM64(unit + 0x88) + 0x110) == 0) goto L_2041234;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitComponentHolder, ModelComponentUnitDockDataItem>));
            if (x0 == 0) goto L_2041234;
            System.Func<object, object>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<ExportDockedUnits>b__76_1()));
            t6 = System.Linq.Enumerable.Select<object, object>(MEM64(MEM64(MEM64(unit + 0x88) + 0x110) + 0x30), x0);
            t7 = System.Linq.Enumerable.ToList<object>(t6);
            MEM64(x0 + 0x10) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t7);
            if (MEM64(t5 + 0x80) == 0) goto L_2041234;
            MEM64(MEM64(t5 + 0x80) + 0xA0) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(t5 + 0x80) + 0xA0), x0); // tail call
            return;
            L_2041220:
            return;
            L_2041234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2041238 Offset: 0x2041238
        private ModelComponentUnitDockDataItem <ExportDockedUnits>b__76_1(UnitComponentHolder e)
        {
            if ((*(0x3B0B5CF) & 1) != 0) {
                x1 = e;
                x19 = this;
                x20 = e;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
                goto L_2041280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5CF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem));
            L_2041280:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2041314;
            Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitDockDataItem.ctor(x0);
            if (e == 0) goto L_2041314;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = x0;
                x22 = MEM64(e + 0xF0);
                goto L_20412B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = x0;
            x22 = MEM64(e + 0xF0);
            L_20412B8:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_20412DC;
            if (MEM64(e + 0xF0) == 0) {
                x0 = t1;
                goto L_2041314;
            }
            x8 = MEM32(MEM64(e + 0xF0) + 0x18);
            goto L_20412E0;
            L_20412DC:
            x8 = -1;
            L_20412E0:
            MEM32(x21 + 0x18) = x8;
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, MEM64(e + 0x188));
            MEM64(x21 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t2);
            return x21;
            L_2041314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2041318 Offset: 0x2041318
        private void <ExportWormholes>b__77_0(Unit unit)
        {
            if ((*(0x3B0B5D0) & 1) != 0) {
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
                goto L_2041360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B5D0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData));
            L_2041360:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, unit);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2041480;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitWormholeData.ctor(x0);
            if (unit == 0) goto L_2041480;
            if (MEM64(unit + 0xB8) == 0) goto L_2041480;
            MEM8(x0 + 0x18) = MEM8(MEM64(unit + 0xB8) + 0x30);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = x0;
                x23 = MEM64(MEM64(unit + 0xB8) + 0x60);
                goto L_20413BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = x0;
            x23 = MEM64(MEM64(unit + 0xB8) + 0x60);
            L_20413BC:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_20413E8;
            }
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_2041480;
            }
            if (MEM64(MEM64(unit + 0xB8) + 0x60) == 0) {
                x0 = t2;
                x1 = 0;
                goto L_2041480;
            }
            x0 = t2;
            x1 = MEM64(MEM64(MEM64(unit + 0xB8) + 0x60) + 0x68);
            L_20413E8:
            if (this == 0) goto L_2041480;
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, x1);
            MEM64(x22 + 0x10) = t3;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t3);
            if (MEM64(unit + 0xB8) == 0) goto L_2041480;
            MEM64(x22 + 0x20) = MEM64(MEM64(unit + 0xB8) + 0x58);
            MEM64(x22 + 0x28) = MEM64(MEM64(unit + 0xB8) + 0x34);
            MEM32(x22 + 0x30) = MEM32(MEM64(unit + 0xB8) + 0x3C);
            if (MEM64(unit + 0xB8) == 0) goto L_2041480;
            MEM64(x22 + 0x34) = MEM64(MEM64(unit + 0xB8) + 0x40);
            MEM32(x22 + 0x3C) = MEM32(MEM64(unit + 0xB8) + 0x48);
            if (MEM64(unit + 0xB8) == 0) goto L_2041480;
            t4 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(MEM64(unit + 0xB8) + 0x50));
            MEM64(x22 + 0x40) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x40), t4);
            if (x21 == 0) goto L_2041480;
            MEM64(x21 + 0xA0) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0xA0), x22); // tail call
            return;
            L_2041480:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2041484 Offset: 0x2041484
        private ModelUnit <ExportFactionIntel>b__80_1(Unit e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, e); // tail call
        }

        // RVA: 0x2041488 Offset: 0x2041488
        private ModelSector <ExportFactionIntel>b__80_3(Sector e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, e); // tail call
        }

        // RVA: 0x204148C Offset: 0x204148C
        private ModelUnit <ExportFactionIntel>b__80_5(int e)
        {
            if ((*(0x3B0B5D1) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = e;
                x21 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_20414C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5D1) = 1;
            x21 = &slot(methodof(System.Nullable<int>..ctor()));
            L_20414C8:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), e);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, 0);
            return t1;
        }

        // RVA: 0x20414F8 Offset: 0x20414F8
        private void <ExportUnits>b__81_0(Unit unit)
        {
            if ((*(0x3B0B5D2) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2041534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Exporting unit with negative ID" /* string literal */);
            *(0x3B0B5D2) = 1;
            L_2041534:
            if (unit == 0) goto L_20415B0;
            if (((MEM32(unit + 0xD8) >> 31) & 1) != 0) goto L_204156C;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ShouldWriteUnit(x0, unit);
            if ((t1 & 1) == 0) goto L_20415A4;
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportUnit(this, unit);
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.AddModelUnit(this, t2); // tail call
            return;
            L_204156C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Exporting unit with negative ID" /* string literal */);
                goto L_204158C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Exporting unit with negative ID" /* string literal */);
            L_204158C:
            UnityEngine.Debug.LogError(MEM64(x20), unit); // tail call
            return;
            L_20415A4:
            return;
            L_20415B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20415B4 Offset: 0x20415B4
        private ModelUnitShipTraderItem <ExportUnit>b__83_0(UnitShipTraderItem e)
        {
            if ((*(0x3B0B5D3) & 1) != 0) {
                x1 = e;
                x19 = e;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
                goto L_20415E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            *(0x3B0B5D3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem));
            L_20415E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2041628;
            Pixelfactor.IP.SavedGames.V2.Model.ModelUnitShipTraderItem.ctor(x0);
            if (e == 0) goto L_2041628;
            MEM32(x0 + 0x10) = MEM32(e + 0x10);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnitClass(x0, MEM64(e + 0x18));
            MEM32(x0 + 0x14) = t1;
            return x0;
            L_2041628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204162C Offset: 0x204162C
        private void <ExportUnitComponents>b__85_0(Unit unit)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this, unit);
            if (unit == 0) {
                x0 = t1;
                goto L_2041670;
            }
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportUnitComponentData(this, MEM64(unit + 0x88));
            if (t1 == 0) {
                x0 = t2;
                goto L_2041670;
            }
            MEM64(t1 + 0x80) = t2;
            IL2CPP_WRITE_BARRIER((t1 + 0x80), t2); // tail call
            return;
            L_2041670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2041674 Offset: 0x2041674
        private ModelFaction <ExportFactions>b__95_0(Faction e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFaction(this, e); // tail call
        }

        // RVA: 0x2041678 Offset: 0x2041678
        private ModelDialogStage <ExportDialog>b__103_0(DialogStage stage)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialogStage(this, stage); // tail call
        }

        // RVA: 0x204167C Offset: 0x204167C
        private ModelDialogMessage <ExportDialogStage>b__104_0(DialogMessage message)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialogMessage(this, message); // tail call
        }

        // RVA: 0x2041680 Offset: 0x2041680
        private ModelDialogOption <ExportDialogStage>b__104_1(DialogOption option)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialogOption(this, option); // tail call
        }

        // RVA: 0x2041684 Offset: 0x2041684
        private ModelSectorPatrolPath <GetPatrolPaths>b__107_0(AIPatrolPath e)
        {
            if ((*(0x3B0B5D4) & 1) != 0) {
                x1 = e;
                x20 = e;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
                goto L_20416FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<AIPatrolPathNodeBehaviour, ModelSectorPatrolPathNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelSectorPatrolPathNode>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AIPatrolPathNodeBehaviour, ModelSectorPatrolPathNode>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<GetPatrolPaths>b__107_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            *(0x3B0B5D4) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath));
            L_20416FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2041818;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPath.ctor(x0);
            if (e == 0) goto L_2041818;
            MEM32(x0 + 0x10) = MEM32(e + 0x38);
            MEM8(x0 + 0x20) = MEM8(e + 0x20);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, MEM64(e + 0x30));
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
                x19 = x0;
                x20 = MEM64(e + 0x28);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
                goto L_2041764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c);
            x19 = x0;
            x20 = MEM64(e + 0x28);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            L_2041764:
            if (MEM64(MEM64(x0 + 0xB8) + 0xA8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0xA8);
                goto L_20417CC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<AIPatrolPathNodeBehaviour, ModelSectorPatrolPathNode>));
                goto L_2041788;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<AIPatrolPathNodeBehaviour, ModelSectorPatrolPathNode>));
            L_2041788:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2041818;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c.<GetPatrolPaths>b__107_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0xA8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0xA8), x0);
            x21 = x0;
            L_20417CC:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            MEM64(x19 + 0x28) = t3;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), t3);
            return x19;
            L_2041818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x204181C Offset: 0x204181C
        private ModelSector <ExportFaction>b__108_0(int e)
        {
            if ((*(0x3B0B5D5) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = e;
                x21 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_2041858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B5D5) = 1;
            x21 = &slot(methodof(System.Nullable<int>..ctor()));
            L_2041858:
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), e);
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelSector(this, 0);
            return t1;
        }

        // RVA: 0x2041888 Offset: 0x2041888
        private ModelSector <GetSectors>b__130_0(Sector e)
        {
            return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportSector(this, e); // tail call
        }
    }
}
