// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2087
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_Dock : EngineAction
    {
        // ---- Fields ----
        public Unit Dock; // 0x18
        public List<Unit> Units; // 0x20

        // ---- Methods ----

        // RVA: 0x2115138 Offset: 0x2115138
        public override ActionType get_Type()
        {
            return 0x75f9;
        }

        // RVA: 0x2115140 Offset: 0x2115140
        public override void Execute()
        {
            if ((*(0x3B0BD0C) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2115194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD0C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2115194:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Dock;
                goto L_21151A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Dock;
            L_21151A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2115264;
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_2115260;
            }
            x0 = this.Units;
            x20 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_21151D0:
            if (x20 >= MEM32(x0 + 0x18)) goto L_2115264;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                goto L_2115200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            L_2115200:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2115254;
            if (x21 == 0) {
                x0 = t3;
                goto L_2115260;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x88);
                goto L_211522C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x88);
            L_211522C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_2115254;
            if (MEM64(x21 + 0x88) == 0) {
                x0 = MEM64(x21 + 0x88);
                goto L_2115260;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInUnit(MEM64(x21 + 0x88), this.Dock);
            L_2115254:
            if (this.Units != 0) {
                x0 = this.Units;
                x20 = (x20 + 1);
                goto L_21151D0;
            }
            x0 = this.Units;
            L_2115260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2115264:
            return;
        }

        // RVA: 0x2115278 Offset: 0x2115278
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            if ((*(0x3B0BD0D) & 1) != 0) {
                x19 = writer;
                x20 = this;
                goto L_21152B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            *(0x3B0BD0D) = 1;
            L_21152B8:
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Dock);
            if (this.Units == 0) goto L_2115334;
            if (writer == 0) goto L_2115334;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(this.Units + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_2115334;
            }
            x0 = this.Units;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_2115300:
            if (x21 >= MEM32(x0 + 0x18)) goto L_2115338;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, t2);
            if (this.Units != 0) {
                x0 = this.Units;
                x21 = (x21 + 1);
                goto L_2115300;
            }
            x0 = this.Units;
            L_2115334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2115338:
            return;
        }

        // RVA: 0x2115348 Offset: 0x2115348
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            if ((*(0x3B0BD0E) & 1) != 0) {
                x19 = engine;
                x20 = reader;
                x21 = this;
                goto L_2115390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD0E) = 1;
            L_2115390:
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Dock = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (reader == 0) goto L_21154A0;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t2 < 1) goto L_211548C;
            x22 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_21153E4:
            t3 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t3;
                goto L_211540C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t3;
            L_211540C:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_2115484;
            if (this.Units == 0) {
                x0 = this.Units;
                goto L_21154A0;
            }
            MEM32(this.Units + 0x1C) = (MEM32(this.Units + 0x1C) + 1);
            if (MEM64(this.Units + 0x10) == 0) {
                x0 = this.Units;
                goto L_21154A0;
            }
            if (MEM64(this.Units + 0x18) >= MEM32(MEM64(this.Units + 0x10) + 0x18)) {
                x0 = this.Units;
                x9 = MEM64(x25);
                goto L_2115470;
            }
            MEM32(this.Units + 0x18) = (MEM64(this.Units + 0x18) + 1);
            MEM64((MEM64(this.Units + 0x10) + MEM64(this.Units + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this.Units + 0x10) + MEM64(this.Units + 0x18)) + 0x20), x23);
            goto L_2115484;
            L_2115470:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_2115484:
            if (MEM64(this.Units + 0x18) != MEM32(MEM64(this.Units + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_21153E4;
            }
            L_211548C:
            return;
            L_21154A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21154A4 Offset: 0x21154A4
        public void .ctor()
        {
            if ((*(0x3B0BD0F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_21154E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0BD0F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_21154E4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2115528;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Units = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2115528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
