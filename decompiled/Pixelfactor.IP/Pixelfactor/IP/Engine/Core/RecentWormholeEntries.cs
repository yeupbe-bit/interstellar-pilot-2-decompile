// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2175
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class RecentWormholeEntries
    {
        // ---- Fields ----
        public Dictionary<int, RecentWormholeEntry> unitEntryTimes; // 0x10

        // ---- Methods ----

        // RVA: 0x213092C Offset: 0x213092C
        public Wormhole GetRecentEnteredWormhole(Unit unit, float maxAge = 20)
        {
            if ((*(0x3B0BE1C) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = maxAge;
                x20 = this;
                goto L_2130968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.TryGetValue()));
            *(0x3B0BE1C) = 1;
            f8 = f0;
            L_2130968:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_21309D4;
            if (this.unitEntryTimes == 0) {
                x0 = this.unitEntryTimes;
                goto L_21309D4;
            }
            t1 = System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.TryGetValue(this.unitEntryTimes, MEM32(unit + 0xD8), (sp + 8));
            if ((t1 & 1) == 0) goto L_21309BC;
            t2 = UnityEngine.Time.get_time();
            if ((t2 - 0) >= 0) {
                x0 = 0;
                goto L_21309C0;
            }
            x0 = 0;
            goto L_21309C0;
            L_21309BC:
            x0 = 0;
            L_21309C0:
            return x0;
            L_21309D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21309D8 Offset: 0x21309D8
        public void RegisterWormholeEntry(Unit unit, Wormhole wormhole)
        {
            if ((*(0x3B0BE1D) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = wormhole;
                x20 = this;
                x22 = wormhole;
                goto L_2130A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.set_Item()));
            *(0x3B0BE1D) = 1;
            L_2130A14:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (unit == 0) goto L_2130AB0;
            local_18 = 0;
            local_20 = 0;
            t1 = UnityEngine.Time.get_time();
            local_20 = t1;
            local_28 = wormhole;
            IL2CPP_WRITE_BARRIER(((sp + 0x18) + 0x10), wormhole);
            local_18 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x18), unit);
            local_0 = unit;
            local_10 = wormhole;
            if (this.unitEntryTimes == 0) goto L_2130AB0;
            local_30 = unit;
            local_40 = wormhole;
            System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.set_Item(this.unitEntryTimes, MEM32(unit + 0xD8), (sp + 0x30));
            return;
            L_2130AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2130AB4 Offset: 0x2130AB4
        public void Trim()
        {
            if ((*(0x3B0BE1E) & 1) != 0) {
                x19 = this;
                goto L_2130B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.get_Keys()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE1E) = 1;
            L_2130B20:
            if (this.unitEntryTimes == 0) {
                x0 = this.unitEntryTimes;
                goto L_2130C9C;
            }
            t1 = System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.get_Keys(this.unitEntryTimes);
            t2 = System.Linq.Enumerable.ToArray<int>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2130C9C;
            }
            if (MEM64(t2 + 0x18) < 1) goto L_2130C80;
            x0 = t2;
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.Remove()));
            x27 = (t2 + 0x20);
            x28 = 0x3b06000;
            x8 = (MEM64(t2 + 0x18) & 0xffffffff);
            L_2130B88:
            if (x24 >= x8) goto L_2130CA0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = MEM32(x27[x24]);
                goto L_2130BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = MEM32(x27[x24]);
            L_2130BA4:
            if (MEM8(x28 + 0x7FB) != 0) goto L_2130BB8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x7FB) = x29;
            L_2130BB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2130BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2130BCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2130C9C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t3;
                goto L_2130BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t3;
            L_2130BFC:
            t4 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t4 & 1) != 0) goto L_2130C5C;
            if (x23 == 0) {
                x0 = t4;
                goto L_2130C9C;
            }
            if (MEM8(x23 + 0x30) == 0) goto L_2130C5C;
            t5 = Pixelfactor.IP.Engine.Core.RecentWormholeEntries.GetRecentEnteredWormhole(this, x23, x2);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t5;
                goto L_2130C48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t5;
            L_2130C48:
            t6 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2130C70;
            }
            L_2130C5C:
            if (this.unitEntryTimes == 0) {
                x0 = this.unitEntryTimes;
                goto L_2130C9C;
            }
            t7 = System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.Remove(this.unitEntryTimes, x22);
            x0 = t7;
            L_2130C70:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_2130B88;
            }
            L_2130C80:
            return;
            L_2130C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2130CA0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2130CA4 Offset: 0x2130CA4
        public void .ctor()
        {
            if ((*(0x3B0BE1F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>));
                goto L_2130CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>));
            *(0x3B0BE1F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, RecentWormholeEntry>));
            L_2130CE4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2130D2C;
            System.Collections.Generic.Dictionary<int, RecentWormholeEntry>.ctor(x0, 0x64);
            this.unitEntryTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2130D2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
