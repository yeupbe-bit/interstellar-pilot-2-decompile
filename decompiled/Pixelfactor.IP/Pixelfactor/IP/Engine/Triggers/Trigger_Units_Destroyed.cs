// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1629
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Units_Destroyed : TriggerBase
    {
        // ---- Fields ----
        public int MinCount; // 0x28
        public List<Unit> Units; // 0x30

        // ---- Methods ----

        // RVA: 0x20242F0 Offset: 0x20242F0
        public override TriggerType get_Type()
        {
            return 0x8ca0;
        }

        // RVA: 0x20242F8 Offset: 0x20242F8
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0B4FE) & 1) != 0) {
                x0 = this;
                x1 = writer;
                x19 = writer;
                x2 = engine;
                x20 = this;
                goto L_2024338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            *(0x3B0B4FE) = 1;
            L_2024338:
            if (this.Units == 0) goto L_20243A0;
            if (writer == 0) goto L_20243A0;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(this.Units + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_20243A0;
            }
            x0 = this.Units;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_2024370:
            if (x21 >= MEM32(x0 + 0x18)) goto L_20243A4;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, t2);
            if (this.Units != 0) {
                x0 = this.Units;
                x21 = (x21 + 1);
                goto L_2024370;
            }
            x0 = this.Units;
            L_20243A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20243A4:
            return;
        }

        // RVA: 0x20243B4 Offset: 0x20243B4
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0B4FF) & 1) != 0) {
                x0 = this;
                x1 = reader;
                x19 = engine;
                x2 = engine;
                x20 = reader;
                x21 = this;
                goto L_20243FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            *(0x3B0B4FF) = 1;
            L_20243FC:
            if (this.Units == 0) goto L_20244DC;
            MEM32(this.Units + 0x18) = 0;
            MEM32(this.Units + 0x1C) = (MEM32(this.Units + 0x1C) + 1);
            if (MEM32(this.Units + 0x18) < 1) {
                x2 = MEM32(this.Units + 0x18);
                goto L_2024428;
            }
            System.Array.Clear(MEM64(this.Units + 0x10), 0, MEM32(this.Units + 0x18));
            L_2024428:
            if (reader == 0) goto L_20244DC;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_20244C8;
            x22 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_2024454:
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            if (this.Units == 0) {
                x0 = t2;
                goto L_20244DC;
            }
            MEM32(this.Units + 0x1C) = (MEM32(this.Units + 0x1C) + 1);
            if (MEM64(this.Units + 0x10) == 0) {
                x0 = t2;
                goto L_20244DC;
            }
            if (MEM64(this.Units + 0x18) >= MEM32(MEM64(this.Units + 0x10) + 0x18)) {
                x1 = t2;
                x23 = this.Units;
                x9 = MEM64(x24);
                goto L_20244AC;
            }
            MEM32(this.Units + 0x18) = (MEM64(this.Units + 0x18) + 1);
            MEM64((MEM64(this.Units + 0x10) + MEM64(this.Units + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(this.Units + 0x10) + MEM64(this.Units + 0x18)) + 0x20), t2);
            goto L_20244C0;
            L_20244AC:
            System.Collections.Generic.List<object>.AddWithResize(x23, x1);
            L_20244C0:
            if (MEM64(this.Units + 0x18) != MEM32(MEM64(this.Units + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_2024454;
            }
            L_20244C8:
            return;
            L_20244DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20244E0 Offset: 0x20244E0
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B500) & 1) != 0) {
                x1 = engine;
                x19 = this;
                goto L_202452C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B500) = 1;
            L_202452C:
            if (((this.MinCount >> 31) & 1) != 0) {
                x0 = this.Units;
                x22 = this.MinCount;
                goto L_2024540;
            }
            if (this.Units != 0) {
                x0 = this.Units;
                x22 = this.MinCount;
                goto L_2024548;
            }
            x0 = this.Units;
            x22 = this.MinCount;
            goto L_20245D8;
            L_2024540:
            if (x0 == 0) goto L_20245D8;
            x22 = MEM32(x0 + 0x18);
            L_2024548:
            x20 = 0;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_2024560:
            if (x20 >= MEM32(x0 + 0x18)) goto L_20245DC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t1;
                goto L_2024590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t1;
            L_2024590:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_20245C8;
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_20245D8;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.Units, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_20245D8;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(t3);
            if ((t4 & 1) == 0) goto L_20245CC;
            L_20245C8:
            x23 = (x23 + 1);
            L_20245CC:
            if (this.Units != 0) {
                x0 = this.Units;
                x20 = (x20 + 1);
                goto L_2024560;
            }
            x0 = this.Units;
            L_20245D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20245DC:
            return (x23 >= x22 ? 1 : 0);
        }

        // RVA: 0x20245F8 Offset: 0x20245F8
        public void .ctor()
        {
            if ((*(0x3B0B501) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_2024638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0B501) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_2024638:
            this.MinCount = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2024684;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Units = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2024684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
