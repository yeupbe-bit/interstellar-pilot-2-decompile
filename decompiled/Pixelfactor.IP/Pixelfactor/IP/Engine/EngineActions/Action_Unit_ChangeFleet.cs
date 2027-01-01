// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2086
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_ChangeFleet : EngineAction
    {
        // ---- Fields ----
        public Fleet TargetFleet; // 0x18
        public Unit TargetUnit; // 0x20

        // ---- Methods ----

        // RVA: 0x2114F90 Offset: 0x2114F90
        public override ActionType get_Type()
        {
            return 0x7530;
        }

        // RVA: 0x2114F98 Offset: 0x2114F98
        public override void Execute()
        {
            if ((*(0x3B0BD0B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2114FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD0B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2114FCC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2114FE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_2114FE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2115074;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetFleet;
                goto L_2115008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetFleet;
            L_2115008:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2115074;
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_2115080;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(this.TargetUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_2115044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_2115044:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2115074;
            if (x20 == 0) {
                x0 = t4;
                goto L_2115080;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(x20, this.TargetFleet); // tail call
            return;
            L_2115074:
            return;
            L_2115080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2115088 Offset: 0x2115088
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.TargetFleet); // tail call
            return;
        }

        // RVA: 0x21150C8 Offset: 0x21150C8
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.TargetFleet = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
            return;
        }

        // RVA: 0x2115128 Offset: 0x2115128
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
