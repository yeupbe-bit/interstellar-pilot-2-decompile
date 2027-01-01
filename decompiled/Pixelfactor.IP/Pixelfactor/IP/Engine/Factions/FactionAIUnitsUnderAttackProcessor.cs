// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1957
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIUnitsUnderAttackProcessor
    {
        // ---- Fields ----
        private Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack> unitsToProcess; // 0x10
        private FactionAIBase factionAI; // 0x18

        // ---- Methods ----

        // RVA: 0x20EE3CC Offset: 0x20EE3CC
        public FactionAIBase get_FactionAI()
        {
            return this.factionAI;
        }

        // RVA: 0x20EE3D4 Offset: 0x20EE3D4
        public void set_FactionAI(FactionAIBase value)
        {
            this.factionAI = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x20EE3DC Offset: 0x20EE3DC
        public void Update()
        {
            if ((*(0x3B0BBC0) & 1) != 0) {
                x19 = this;
                goto L_20EE448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Peek()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.get_Count()));
            *(0x3B0BBC0) = 1;
            L_20EE448:
            if (this.unitsToProcess == 0) {
                x0 = this.unitsToProcess;
                goto L_20EE600;
            }
            if (MEM32(this.unitsToProcess + 0x20) < 1) goto L_20EE5E4;
            System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Peek(this.unitsToProcess);
            t1 = UnityEngine.Time.get_time();
            if ((t1 - f8) <= ?) goto L_20EE5E4;
            if (this.unitsToProcess == 0) {
                x0 = this.unitsToProcess;
                goto L_20EE600;
            }
            System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Dequeue(this.unitsToProcess);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EE4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = 0x3b0b000;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EE4CC:
            if (*(0x3B067FB) != 0) goto L_20EE4EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EE4EC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20EE500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20EE500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20EE600;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitByid(MEM64(MEM64(x0 + 0xB8) + 0x10), x23);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t2;
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20EE538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t2;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20EE538:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_20EE5E4;
            if (x23 == 0) {
                x0 = t3;
                goto L_20EE600;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x20);
                goto L_20EE564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(x23 + 0x20);
            L_20EE564:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_20EE5E4;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EE600;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SendDistressCalls(this.factionAI, x23, x22, x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20EE5A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20EE5A4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_20EE5E4;
            if (x20 == 0) {
                x0 = t5;
                goto L_20EE600;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_20EE5E4;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EE600;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.HandleUnitUnderAttack(this.factionAI, x23, x22, x20, x21);
            L_20EE5E4:
            return;
            L_20EE600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EE604 Offset: 0x20EE604
        public void RegisterUnitUnderAttack(Unit unit, Fleet fleet, Unit attackerUnit, Faction attackerFaction, RecentAttackType attackType)
        {
            if ((*(0x3B0BBC1) & 1) != 0) {
                x0 = this;
                x19 = attackType;
                x2 = fleet;
                x20 = this;
                x21 = unit;
                x22 = attackerFaction;
                x23 = attackerUnit;
                x24 = 0x3b0b000;
                x3 = attackerUnit;
                x4 = attackerFaction;
                x5 = attackType;
                x8 = *(0x3B0BBC1);
                goto L_20EE64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Enqueue()));
            *(0x3B0BBC1) = 1;
            x24 = 0x3b0b000;
            x8 = 1;
            L_20EE64C:
            local_20 = f0;
            local_28 = f0;
            local_28 = attackerUnit;
            IL2CPP_WRITE_BARRIER(((sp + 0x20) | 8), attackerUnit);
            local_30 = attackerFaction;
            IL2CPP_WRITE_BARRIER(((sp + 0x20) + 0x10), attackerFaction);
            if (unit == 0) goto L_20EE6DC;
            local_20 = MEM32(unit + 0xD8);
            t1 = UnityEngine.Time.get_time();
            local_38 = t1;
            local_3c = attackType;
            local_0 = MEM32(unit + 0xD8);
            local_8 = attackerUnit;
            if (this.unitsToProcess == 0) {
                x0 = this.unitsToProcess;
                goto L_20EE6DC;
            }
            local_40 = MEM32(unit + 0xD8);
            local_48 = attackerUnit;
            System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.Enqueue(this.unitsToProcess, (sp + 0x40));
            return;
            L_20EE6DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EE6E0 Offset: 0x20EE6E0
        public void .ctor()
        {
            if ((*(0x3B0BBC2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>));
                goto L_20EE720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>));
            *(0x3B0BBC2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>));
            L_20EE720:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20EE768;
            System.Collections.Generic.Queue<FactionAIUnitsUnderAttackProcessor.UnitUnderAttack>.ctor(x0, 0x14);
            this.unitsToProcess = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20EE768:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
