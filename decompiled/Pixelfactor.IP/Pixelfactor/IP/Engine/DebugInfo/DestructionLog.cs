// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.DebugInfo
// TypeDefIndex: 2110
// ============================================================================
namespace Pixelfactor.IP.Engine.DebugInfo
{
    public class DestructionLog
    {
        // ---- Fields ----
        private List<DestructionLogItem> logItems; // 0x10

        // ---- Methods ----

        // RVA: 0x21183EC Offset: 0x21183EC
        public void Log(Unit unit, Faction attackerFaction)
        {
            if ((*(0x3B0BD29) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x2 = attackerFaction;
                x20 = attackerFaction;
                x21 = unit;
                x22 = 0x3b0b000;
                goto L_2118444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestructionLogItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD29) = 1;
            x22 = 0x3b0b000;
            L_2118444:
            local_60 = f0;
            local_68 = f0;
            local_40 = f0;
            local_48 = f0;
            if (unit == 0) goto L_2118670;
            local_40 = MEM32(unit + 0xD8);
            local_48 = MEM64(unit + 0xE0);
            IL2CPP_WRITE_BARRIER(((sp + 0x40) | 8), MEM64(unit + 0xE0));
            local_58 = MEM64(unit + 0xA8);
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x18), MEM64(unit + 0xA8));
            local_50 = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x10), MEM64(unit + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.logItems;
                x22 = MEM64(unit + 0xA8);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21184B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.logItems;
            x22 = MEM64(unit + 0xA8);
            x23 = &slot(typeof(UnityEngine.Object));
            L_21184B0:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x1 = 0;
                goto L_21184DC;
            }
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                x1 = 0;
                goto L_2118670;
            }
            t2 = UnityEngine.Object.get_name(MEM64(unit + 0xA8));
            x0 = t2;
            x1 = t2;
            L_21184DC:
            local_60 = x1;
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x20), x1);
            local_68 = attackerFaction;
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x28), attackerFaction);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_211850C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_211850C:
            t3 = UnityEngine.Object.op_Inequality(attackerFaction, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x1 = 0;
                goto L_2118538;
            }
            if (attackerFaction == 0) {
                x0 = t3;
                x1 = 0;
                goto L_2118670;
            }
            t4 = UnityEngine.Object.get_name(attackerFaction);
            x0 = t4;
            x1 = t4;
            L_2118538:
            local_70 = x1;
            IL2CPP_WRITE_BARRIER(((sp + 0x40) + 0x30), x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2118560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2118560:
            if (*(0x3B067FB) != 0) goto L_2118580;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2118580:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2118594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2118594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2118670;
            local_78 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            local_0 = MEM32(unit + 0xD8);
            local_8 = MEM64(unit + 0xE0);
            local_20 = x1;
            local_28 = attackerFaction;
            if (x19 == 0) goto L_2118670;
            local_90 = local_10;
            local_98 = local_18;
            local_80 = MEM32(unit + 0xD8);
            local_b0 = local_30;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_2118670;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<DestructionLogItem>.Add());
                goto L_2118630;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x40) = local_a0;
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x48) = local_a8;
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM32(unit + 0xD8);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28) = local_88;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x28), 0);
            goto L_2118658;
            L_2118630:
            local_c0 = MEM32(unit + 0xD8);
            local_c8 = local_88;
            local_e0 = local_a0;
            local_e8 = local_a8;
            System.Collections.Generic.List<DestructionLogItem>.AddWithResize(x19, (sp + 0xc0));
            L_2118658:
            return;
            L_2118670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2118674 Offset: 0x2118674
        public List<DestructionLogItem> get_LogItems()
        {
            return this.logItems;
        }

        // RVA: 0x211867C Offset: 0x211867C
        public void .ctor()
        {
            if ((*(0x3B0BD2A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<DestructionLogItem>));
                goto L_21186BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DestructionLogItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DestructionLogItem>));
            *(0x3B0BD2A) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<DestructionLogItem>));
            L_21186BC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2118700;
            System.Collections.Generic.List<DestructionLogItem>.ctor(x0);
            this.logItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2118700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
