// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1385
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineStats : MonoBehaviour
    {
        // ---- Fields ----
        private StatsCargo allCargoStats; // 0x18
        private Dictionary<int, StatsCargo> cargoStatLookup; // 0x20
        private List<StatsCargo> cargoStats; // 0x28
        private EngineASX engine; // 0x30
        private Dictionary<UnitType, int> destroyedUnitCountsByType; // 0x38
        private Dictionary<int, int> destroyedUnitCountsByClass; // 0x40
        private Dictionary<FactionType, int> retiredFactionsByType; // 0x48
        private double totalHullDamageReceived; // 0x50
        private double totalShieldDamageReceived; // 0x58
        private int shipsBuiltByAI; // 0x60
        private List<EngineStats.RetiredFactionInfo> retiredFactionInfos; // 0x68

        // ---- Methods ----

        // RVA: 0x1FD6A84 Offset: 0x1FD6A84
        public List<EngineStats.RetiredFactionInfo> get_RetiredFactionInfos()
        {
            return this.retiredFactionInfos;
        }

        // RVA: 0x1FD6A8C Offset: 0x1FD6A8C
        public void Init()
        {
            if ((*(0x3B0B2D3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD6B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, StatsCargo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<StatsCargo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.StatsCargo));
            *(0x3B0B2D3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD6B24:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FD6B3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FD6B3C:
            if (*(0x3B067FB) != 0) goto L_1FD6B5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD6B5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FD6B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FD6B70:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x30)) == 0) goto L_1FD6CE4;
            if (MEM64(MEM64((this + 0x30)) + 0x360) == 0) {
                x0 = MEM64(MEM64((this + 0x30)) + 0x360);
                goto L_1FD6CE4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64((this + 0x30)) + 0x360));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoClass>.MoveNext()));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.StatsCargo));
            x25 = &slot(methodof(System.Collections.Generic.List<StatsCargo>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, StatsCargo>.Add()));
            L_1FD6BE4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FD6CA8;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1FD6CD8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x30) = (this + 0x30);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), (this + 0x30));
            if (this.cargoStats == 0) {
                x0 = this.cargoStats;
                goto L_1FD6CDC;
            }
            MEM32(this.cargoStats + 0x1C) = (MEM32(this.cargoStats + 0x1C) + 1);
            if (MEM64(this.cargoStats + 0x10) == 0) {
                x0 = this.cargoStats;
                goto L_1FD6CD0;
            }
            if (MEM64(this.cargoStats + 0x18) >= MEM32(MEM64(this.cargoStats + 0x10) + 0x18)) {
                x0 = this.cargoStats;
                x20 = (this + 0x30);
                x21 = x0;
                x9 = MEM64(x25);
                goto L_1FD6C74;
            }
            MEM32(this.cargoStats + 0x18) = (MEM64(this.cargoStats + 0x18) + 1);
            MEM64((MEM64(this.cargoStats + 0x10) + MEM64(this.cargoStats + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.cargoStats + 0x10) + MEM64(this.cargoStats + 0x18)) + 0x20), x0);
            x20 = (this + 0x30);
            x21 = x0;
            goto L_1FD6C88;
            L_1FD6C74:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1FD6C88:
            if (x20 == 0) goto L_1FD6CE0;
            if (this.cargoStatLookup == 0) {
                x0 = this.cargoStatLookup;
                goto L_1FD6CD4;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.cargoStatLookup, MEM32(x20 + 0x60), x21);
            goto L_1FD6BE4;
            L_1FD6CA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FD6CB4:
            return;
            L_1FD6CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD6CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD6CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD6CDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD6CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FD6CE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FD6D08;
            L_1FD6D08:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FD6D3C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_1FD6CB4;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FD6D3C:
            x20 = 0;
            goto L_1FD6D48;
            L_1FD6D48:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FD6D60;
            _Unwind_Resume(x19);
            L_1FD6D60:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FD6D74 Offset: 0x1FD6D74
        public StatsCargo GetCargoStats(int id)
        {
            if ((*(0x3B0B2D4) & 1) != 0) {
                x1 = id;
                x19 = id;
                x20 = this;
                goto L_1FD6DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, StatsCargo>.get_Item()));
            *(0x3B0B2D4) = 1;
            L_1FD6DA4:
            if (this.cargoStatLookup == 0) {
                x0 = this.cargoStatLookup;
                goto L_1FD6DC8;
            }
            return System.Collections.Generic.Dictionary<int, object>.get_Item(this.cargoStatLookup, id); // tail call
            L_1FD6DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD6DCC Offset: 0x1FD6DCC
        public void AddCargoProduced(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD6E74;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD6E74;
            }
            MEM64(t1 + 0x58) = (MEM64(t1 + 0x58) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD6E74;
            }
            MEM64(t2 + 0x60) = (MEM64(t2 + 0x60) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD6E74;
            }
            MEM64(this.allCargoStats + 0x58) = (MEM64(this.allCargoStats + 0x58) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x60) = (MEM64(this.allCargoStats + 0x60) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD6E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD6E78 Offset: 0x1FD6E78
        public void AddCargoConsumed(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD6F20;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD6F20;
            }
            MEM64(t1 + 0x38) = (MEM64(t1 + 0x38) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD6F20;
            }
            MEM64(t2 + 0x40) = (MEM64(t2 + 0x40) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD6F20;
            }
            MEM64(this.allCargoStats + 0x38) = (MEM64(this.allCargoStats + 0x38) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x40) = (MEM64(this.allCargoStats + 0x40) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD6F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD6F24 Offset: 0x1FD6F24
        public void AddCargoBoughtByAI(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD6FCC;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD6FCC;
            }
            MEM64(t1 + 0x10) = (MEM64(t1 + 0x10) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD6FCC;
            }
            MEM64(t2 + 0x18) = (MEM64(t2 + 0x18) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD6FCC;
            }
            MEM64(this.allCargoStats + 0x10) = (MEM64(this.allCargoStats + 0x10) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x18) = (MEM64(this.allCargoStats + 0x18) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD6FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD6FD0 Offset: 0x1FD6FD0
        public void AddCargoSoldByAI(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD7078;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD7078;
            }
            MEM64(t1 + 0x20) = (MEM64(t1 + 0x20) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD7078;
            }
            MEM64(t2 + 0x28) = (MEM64(t2 + 0x28) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD7078;
            }
            MEM64(this.allCargoStats + 0x20) = (MEM64(this.allCargoStats + 0x20) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x28) = (MEM64(this.allCargoStats + 0x28) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD7078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD707C Offset: 0x1FD707C
        public void AddCargoMined(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD7124;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD7124;
            }
            MEM64(t1 + 0x48) = (MEM64(t1 + 0x48) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD7124;
            }
            MEM64(t2 + 0x50) = (MEM64(t2 + 0x50) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD7124;
            }
            MEM64(this.allCargoStats + 0x48) = (MEM64(this.allCargoStats + 0x48) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x50) = (MEM64(this.allCargoStats + 0x50) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD7124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD7128 Offset: 0x1FD7128
        public void AddCargoTrimmed(CargoClass c, int quantity)
        {
            if (c == 0) {
                x0 = this;
                x1 = c;
                x2 = quantity;
                goto L_1FD71D0;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t1 == 0) {
                x0 = t1;
                goto L_1FD71D0;
            }
            MEM64(t1 + 0x68) = (MEM64(t1 + 0x68) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            t2 = Pixelfactor.IP.Engine.EngineStats.GetCargoStats(this, MEM32(c + 0x60));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FD71D0;
            }
            MEM64(t2 + 0x70) = (MEM64(t2 + 0x70) + (MEM32(c + 0x28) * quantity));
            if (this.allCargoStats == 0) {
                x0 = t2;
                goto L_1FD71D0;
            }
            MEM64(this.allCargoStats + 0x68) = (MEM64(this.allCargoStats + 0x68) + ((int)((MEM32(c + 0x64) * (float)(quantity)))));
            MEM64(this.allCargoStats + 0x70) = (MEM64(this.allCargoStats + 0x70) + (int)((MEM32(c + 0x28) * quantity)));
            return;
            L_1FD71D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD71D4 Offset: 0x1FD71D4
        public void AddDamageInflicted(float damage)
        {
            this.totalHullDamageReceived = (this.totalHullDamageReceived + ((int)(f0)));
            return;
        }

        // RVA: 0x1FD71E8 Offset: 0x1FD71E8
        public void AddRetiredFaction(Faction faction)
        {
            if ((*(0x3B0B2D5) & 1) != 0) {
                x0 = this;
                x1 = faction;
                x19 = this;
                x20 = faction;
                goto L_1FD7244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionType, int>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineStats.RetiredFactionInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B2D5) = 1;
            L_1FD7244:
            local_20 = f0;
            local_28 = f0;
            if (faction == 0) goto L_1FD7438;
            t1 = Pixelfactor.IP.Engine.EngineStats.GetRetiredFactionCount(this, MEM32(faction + 0x1B4));
            if (this.retiredFactionsByType == 0) {
                x0 = t1;
                goto L_1FD7438;
            }
            System.Collections.Generic.Dictionary<Int32Enum, int>.set_Item(this.retiredFactionsByType, MEM32(faction + 0x1B4), (t1 + 1));
            local_20 = f0;
            local_28 = f0;
            local_28 = MEM32(faction + 0x1B4);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetLongNameElseShort(faction);
            local_20 = t2;
            IL2CPP_WRITE_BARRIER((sp + 0x20), t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.retiredFactionInfos;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FD72CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.retiredFactionInfos;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FD72CC:
            if (*(0x3B067FB) != 0) goto L_1FD72EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FD72EC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD7300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD7300:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FD7438;
            local_30 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x140);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FD7330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x140);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FD7330:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1FD7354;
            if (MEM64(faction + 0x140) == 0) {
                x0 = t3;
                goto L_1FD7438;
            }
            x21 = MEM64(faction + 0x140);
            x8 = MEM32(MEM64(faction + 0x140) + 0x90);
            goto L_1FD735C;
            L_1FD7354:
            x21 = MEM64(faction + 0x140);
            x8 = -1;
            L_1FD735C:
            local_38 = x8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FD7370;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FD7370:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FD7394;
            }
            if (MEM64(faction + 0x140) == 0) {
                x0 = t4;
                goto L_1FD7438;
            }
            x0 = t4;
            x8 = MEM32(MEM64(faction + 0x140) + 0x94);
            goto L_1FD7398;
            L_1FD7394:
            x8 = -1;
            L_1FD7398:
            local_3c = x8;
            local_0 = t2;
            local_8 = MEM32(faction + 0x1B4);
            if (x19 == 0) goto L_1FD7438;
            local_40 = t2;
            local_48 = MEM32(faction + 0x1B4);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_1FD7438;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<EngineStats.RetiredFactionInfo>.Add());
                goto L_1FD7404;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t2;
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28) = MEM32(faction + 0x1B4);
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), 0);
            goto L_1FD7424;
            L_1FD7404:
            local_60 = t2;
            local_68 = MEM32(faction + 0x1B4);
            System.Collections.Generic.List<EngineStats.RetiredFactionInfo>.AddWithResize(x19, (sp + 0x60));
            L_1FD7424:
            return;
            L_1FD7438:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD74B4 Offset: 0x1FD74B4
        public void AddDestroyedUnit(Unit unit)
        {
            if ((*(0x3B0B2D6) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1FD74F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, int>.set_Item()));
            *(0x3B0B2D6) = 1;
            L_1FD74F4:
            if (unit == 0) goto L_1FD7588;
            if (MEM64(unit + 0xE0) == 0) {
                x1 = MEM64(unit + 0xE0);
                goto L_1FD7588;
            }
            t1 = Pixelfactor.IP.Engine.EngineStats.GetDestroyedUnitCountByClass(this, MEM64(unit + 0xE0));
            if (this.destroyedUnitCountsByClass == 0) {
                x0 = t1;
                goto L_1FD7588;
            }
            System.Collections.Generic.Dictionary<int, int>.set_Item(this.destroyedUnitCountsByClass, MEM32(MEM64(unit + 0xE0) + 0xC4), (t1 + 1));
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            t4 = Pixelfactor.IP.Engine.EngineStats.GetDestroyedUnitCountByType(this, t3);
            if (this.destroyedUnitCountsByType == 0) {
                x0 = t4;
                goto L_1FD7588;
            }
            System.Collections.Generic.Dictionary<Int32Enum, int>.set_Item(this.destroyedUnitCountsByType, t2, (t4 + 1)); // tail call
            return;
            L_1FD7588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD7680 Offset: 0x1FD7680
        public double get_TotalHullDamageReceived()
        {
            return this;
        }

        // RVA: 0x1FD7688 Offset: 0x1FD7688
        public void set_TotalHullDamageReceived(double value)
        {
            this.totalHullDamageReceived = f0;
            return;
        }

        // RVA: 0x1FD7690 Offset: 0x1FD7690
        public double get_TotalShieldDamageReceived()
        {
            return this;
        }

        // RVA: 0x1FD7698 Offset: 0x1FD7698
        public void set_TotalShieldDamageReceived(double value)
        {
            this.totalShieldDamageReceived = f0;
            return;
        }

        // RVA: 0x1FD76A0 Offset: 0x1FD76A0
        public StatsCargo get_AllCargoStats()
        {
            return this.allCargoStats;
        }

        // RVA: 0x1FD743C Offset: 0x1FD743C
        public int GetRetiredFactionCount(FactionType factionType)
        {
            if ((*(0x3B0B2D7) & 1) != 0) {
                x1 = factionType;
                x19 = factionType;
                x20 = this;
                goto L_1FD7470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionType, int>.TryGetValue()));
            *(0x3B0B2D7) = 1;
            L_1FD7470:
            local_c = 0;
            if (this.retiredFactionsByType == 0) {
                x0 = this.retiredFactionsByType;
                goto L_1FD74B0;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, int>.TryGetValue(this.retiredFactionsByType, factionType, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1FD74B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD76A8 Offset: 0x1FD76A8
        public Dictionary<UnitType, int> get_DestroyedUnitsByType()
        {
            return this.destroyedUnitCountsByType;
        }

        // RVA: 0x1FD76B0 Offset: 0x1FD76B0
        public Dictionary<int, int> get_DestroyedUnitCountsByClass()
        {
            return this.destroyedUnitCountsByClass;
        }

        // RVA: 0x1FD7608 Offset: 0x1FD7608
        public int GetDestroyedUnitCountByType(UnitType unitType)
        {
            if ((*(0x3B0B2D8) & 1) != 0) {
                x1 = unitType;
                x19 = unitType;
                x20 = this;
                goto L_1FD763C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, int>.TryGetValue()));
            *(0x3B0B2D8) = 1;
            L_1FD763C:
            local_c = 0;
            if (this.destroyedUnitCountsByType == 0) {
                x0 = this.destroyedUnitCountsByType;
                goto L_1FD767C;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, int>.TryGetValue(this.destroyedUnitCountsByType, unitType, (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1FD767C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD758C Offset: 0x1FD758C
        public int GetDestroyedUnitCountByClass(UnitClass unitClass)
        {
            if ((*(0x3B0B2D9) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_1FD75C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.TryGetValue()));
            *(0x3B0B2D9) = 1;
            L_1FD75C0:
            local_c = 0;
            if (unitClass == 0) goto L_1FD7604;
            if (this.destroyedUnitCountsByClass == 0) {
                x0 = this.destroyedUnitCountsByClass;
                goto L_1FD7604;
            }
            t1 = System.Collections.Generic.Dictionary<int, int>.TryGetValue(this.destroyedUnitCountsByClass, MEM32(unitClass + 0xC4), (sp + 12));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1FD7604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD76B8 Offset: 0x1FD76B8
        public void AddShipBuildByAI(Faction faction, UnitClass ship)
        {
            this.shipsBuiltByAI = (this.shipsBuiltByAI + 1);
            return;
        }

        // RVA: 0x1FD76C8 Offset: 0x1FD76C8
        public int get_ShipsBuiltByAI()
        {
            return this.shipsBuiltByAI;
        }

        // RVA: 0x1FD76D0 Offset: 0x1FD76D0
        public void .ctor()
        {
            if ((*(0x3B0B2DA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.StatsCargo));
                goto L_1FD7794;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, StatsCargo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionType, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<UnitType, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<FactionType, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, StatsCargo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<UnitType, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<EngineStats.RetiredFactionInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<StatsCargo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<EngineStats.RetiredFactionInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<StatsCargo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.StatsCargo));
            *(0x3B0B2DA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.StatsCargo));
            L_1FD7794:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FD7920;
            System.Object.ctor(x0);
            this.allCargoStats = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, StatsCargo>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.cargoStatLookup = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<StatsCargo>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.List<object>.ctor(x0);
            this.cargoStats = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<UnitType, int>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            this.destroyedUnitCountsByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, int>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.Dictionary<int, int>.ctor(x0);
            this.destroyedUnitCountsByClass = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<FactionType, int>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.Dictionary<Int32Enum, int>.ctor(x0);
            this.retiredFactionsByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<EngineStats.RetiredFactionInfo>));
            if (x0 == 0) goto L_1FD7920;
            System.Collections.Generic.List<EngineStats.RetiredFactionInfo>.ctor(x0);
            this.retiredFactionInfos = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FD7920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
