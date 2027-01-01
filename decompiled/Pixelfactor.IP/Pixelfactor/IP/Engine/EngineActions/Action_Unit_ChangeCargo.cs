// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2084
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_ChangeCargo : EngineAction
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x18
        public bool IgnoreCapacity; // 0x20
        public int Quantity; // 0x24
        public Unit TargetUnit; // 0x28

        // ---- Methods ----

        // RVA: 0x2113B3C Offset: 0x2113B3C
        public override ActionType get_Type()
        {
            return 0x7594;
        }

        // RVA: 0x2113B44 Offset: 0x2113B44
        public override void Execute()
        {
            if ((*(0x3B0BD08) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2113BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot change cargo. Null Unit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot change cargo. Null Cargo bay" /* string literal */);
            *(0x3B0BD08) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2113BA0:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2113BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_2113BC0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2113C40;
            }
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_2113C8C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.TargetUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2113C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2113C04:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2113C74;
            if (x20 == 0) {
                x0 = t3;
                goto L_2113C8C;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(x20, this.CargoClass, this.Quantity, this.IgnoreCapacity); // tail call
            L_2113C40:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot change cargo. Null Unit" /* string literal */);
                goto L_2113C58;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot change cargo. Null Unit" /* string literal */);
            L_2113C54:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2113C58:
            UnityEngine.Debug.LogWarning(MEM64(x20), this); // tail call
            return;
            L_2113C74:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot("Cannot change cargo. Null Cargo bay" /* string literal */);
                goto L_2113C58;
            }
            x0 = MEM64(x22);
            x20 = &slot("Cannot change cargo. Null Cargo bay" /* string literal */);
            goto L_2113C54;
            L_2113C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2113C90 Offset: 0x2113C90
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit); // tail call
            return;
        }

        // RVA: 0x2113CC0 Offset: 0x2113CC0
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2113D04 Offset: 0x2113D04
        public void .ctor()
        {
            this.IgnoreCapacity = 1;
            this.Quantity = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
