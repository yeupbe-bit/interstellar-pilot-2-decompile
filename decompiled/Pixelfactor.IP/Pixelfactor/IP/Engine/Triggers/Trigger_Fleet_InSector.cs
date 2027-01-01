// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1613
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Fleet_InSector : TriggerBase
    {
        // ---- Fields ----
        public Fleet Fleet; // 0x28
        public Sector Sector; // 0x30

        // ---- Methods ----

        // RVA: 0x2022D30 Offset: 0x2022D30
        public override TriggerType get_Type()
        {
            return 0x4e20;
        }

        // RVA: 0x2022D38 Offset: 0x2022D38
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.Fleet); // tail call
            return;
        }

        // RVA: 0x2022D48 Offset: 0x2022D48
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.Fleet = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2022D70 Offset: 0x2022D70
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F0) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2022DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2022DA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Fleet;
                goto L_2022DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Fleet;
            L_2022DB8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2022E10;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_2022DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Sector;
            L_2022DE0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2022E10;
            if (this.Fleet == 0) {
                x0 = this.Fleet;
                goto L_2022E20;
            }
            return Pixelfactor.IP.Engine.Fleet.AllUnitsInSector(this.Fleet, this.Sector); // tail call
            L_2022E10:
            return 0;
            L_2022E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2022E24 Offset: 0x2022E24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
