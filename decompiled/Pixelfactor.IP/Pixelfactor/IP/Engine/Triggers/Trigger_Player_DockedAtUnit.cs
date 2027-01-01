// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1617
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_DockedAtUnit : TriggerBase
    {
        // ---- Fields ----
        public Unit Target; // 0x28

        // ---- Methods ----

        // RVA: 0x20233B0 Offset: 0x20233B0
        public override TriggerType get_Type()
        {
            return 0x36b0;
        }

        // RVA: 0x20233B8 Offset: 0x20233B8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Target); // tail call
            return;
        }

        // RVA: 0x20233C8 Offset: 0x20233C8
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Target = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x20233F0 Offset: 0x20233F0
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4F4) & 1) != 0) {
                x1 = engine;
                x19 = this;
                x20 = engine;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_202342C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4F4) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_202342C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Target;
                goto L_2023440;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Target;
            L_2023440:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_202352C;
            if (this.Target == 0) {
                x0 = this.Target;
                goto L_2023540;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.Target);
            if ((t2 & 1) != 0) goto L_202352C;
            if (engine == 0) {
                x0 = t2;
                goto L_2023540;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(engine + 0x4B0);
                goto L_2023480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(engine + 0x4B0);
            L_2023480:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_202352C;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = t3;
                goto L_2023540;
            }
            if (MEM64(MEM64(engine + 0x4B0) + 0x48) == 0) {
                x0 = t3;
                goto L_2023540;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0x68);
                x21 = this.Target;
                goto L_20234BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(engine + 0x4B0) + 0x48) + 0x68);
            x21 = this.Target;
            L_20234BC:
            t4 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20234D8;
            }
            L_20234D0:
            x0 = 1;
            goto L_2023530;
            L_20234D8:
            if (x20 == 0) goto L_2023540;
            t5 = Pixelfactor.IP.Engine.Unit.get_IsDocked(x20);
            if ((t5 & 1) == 0) goto L_202352C;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_2023540;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(x20 + 0x88));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.Target;
                x20 = t6;
                goto L_2023518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.Target;
            x20 = t6;
            L_2023518:
            t7 = UnityEngine.Object.op_Equality(x20, x19);
            if ((t7 & 1) != 0) goto L_20234D0;
            L_202352C:
            x0 = 0;
            L_2023530:
            return x0;
            L_2023540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2023544 Offset: 0x2023544
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
