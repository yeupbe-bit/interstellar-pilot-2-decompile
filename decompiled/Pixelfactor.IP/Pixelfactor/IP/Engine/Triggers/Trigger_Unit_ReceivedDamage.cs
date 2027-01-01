// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1632
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Unit_ReceivedDamage : TriggerBase
    {
        // ---- Fields ----
        private float tDamage; // 0x28
        public Unit Unit; // 0x30

        // ---- Methods ----

        // RVA: 0x2024AB0 Offset: 0x2024AB0
        public override TriggerType get_Type()
        {
            return 0x7530;
        }

        // RVA: 0x2024AB8 Offset: 0x2024AB8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0B505) & 1) != 0) {
                x1 = writer;
                x19 = writer;
                x2 = engine;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B505) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024AF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024B08:
            t1 = UnityEngine.Object.op_Implicit(x20);
            if (writer == 0) {
                x0 = t1;
                goto L_2024B38;
            }
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_2024B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024B3C Offset: 0x2024B3C
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2024B64 Offset: 0x2024B64
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B506) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B506) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024B98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024BAC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2024C1C;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2024C2C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_2024BDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x90);
            L_2024BDC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2024C1C;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_2024C2C;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = t2;
                goto L_2024C2C;
            }
            if (MEM32(MEM64(this.Unit + 0x90) + 0x28) <= this.tDamage) goto L_2024C1C;
            this.tDamage = MEM32(MEM64(this.Unit + 0x90) + 0x28);
            x0 = 1;
            goto L_2024C20;
            L_2024C1C:
            x0 = 0;
            L_2024C20:
            return x0;
            L_2024C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024C30 Offset: 0x2024C30
        private void OnEnable()
        {
            if ((*(0x3B0B507) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2024C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B507) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2024C64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2024C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_2024C78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2024CD4;
            if (this.Unit == 0) {
                x0 = t1;
                goto L_2024CE0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.Unit + 0x90);
                goto L_2024CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.Unit + 0x90);
            L_2024CA8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2024CD4;
            if (this.Unit == 0) {
                x0 = t2;
                goto L_2024CE0;
            }
            if (MEM64(this.Unit + 0x90) == 0) {
                x0 = t2;
                goto L_2024CE0;
            }
            this.tDamage = MEM32(MEM64(this.Unit + 0x90) + 0x28);
            L_2024CD4:
            return;
            L_2024CE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2024CE4 Offset: 0x2024CE4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
