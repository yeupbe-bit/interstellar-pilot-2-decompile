// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1630
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Unit_HasCargo : TriggerBase
    {
        // ---- Fields ----
        public CargoClass CargoType; // 0x28
        public ComparisonOp Operator; // 0x30
        public int Quantity; // 0x34
        public Unit Unit; // 0x38

        // ---- Methods ----

        // RVA: 0x2024688 Offset: 0x2024688
        public override TriggerType get_Type()
        {
            return 0x88b8;
        }

        // RVA: 0x2024690 Offset: 0x2024690
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0B502) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = engine;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20246CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B502) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20246CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_20246E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_20246E0:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if (writer == 0) {
                x0 = t1;
                goto L_2024710;
            }
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_2024710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024714 Offset: 0x2024714
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1); // tail call
            return;
        }

        // RVA: 0x202473C Offset: 0x202473C
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B503) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B503) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024770:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024784:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_202481C;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_202485C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_20247C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_20247C0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_202481C;
            if (x20 == 0) {
                x0 = t3;
                goto L_202485C;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetCountOf(x20, this.CargoType);
            if (this.Operator > 3) goto L_202481C;
            goto (0x202480c + MEM8(0x2b43ab4[this.Operator])); // indirect jump / switch
            L_202481C:
            return 0;
            L_202485C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024860 Offset: 0x2024860
        public void .ctor()
        {
            this.Operator = f0;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
