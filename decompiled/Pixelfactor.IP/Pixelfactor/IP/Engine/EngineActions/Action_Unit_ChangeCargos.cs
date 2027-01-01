// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2085
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_ChangeCargos : EngineAction
    {
        // ---- Fields ----
        public List<UnitCargoLoadoutItem> CargoItems; // 0x18
        public bool IgnoreCargoCapacity; // 0x20
        public Unit Unit; // 0x28

        // ---- Methods ----

        // RVA: 0x2113D18 Offset: 0x2113D18
        public override ActionType get_Type()
        {
            return 0x75f8;
        }

        // RVA: 0x2113D20 Offset: 0x2113D20
        public override void Execute()
        {
            if ((*(0x3B0BD09) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2113D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD09) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2113D74:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2113D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_2113D94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2113E80;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_2113E7C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(this.Unit);
            if (this.CargoItems == 0) {
                x0 = t2;
                goto L_2113E7C;
            }
            x20 = t2;
            x21 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.get_Item()));
            x8 = this.CargoItems;
            L_2113DD0:
            if (x21 >= MEM32(x8 + 0x18)) goto L_2113E80;
            t3 = System.Collections.Generic.List<object>.get_Item(x8, x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_2113E7C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(t3 + 0x10);
                goto L_2113E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(t3 + 0x10);
            L_2113E08:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2113E70;
            }
            if (this.CargoItems == 0) {
                x0 = this.CargoItems;
                goto L_2113E7C;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.CargoItems, x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_2113E7C;
            }
            if (this.CargoItems == 0) {
                x0 = t5;
                goto L_2113E7C;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(this.CargoItems, x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_2113E7C;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_2113E7C;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargo(x20, MEM64(t5 + 0x10), MEM32(t6 + 0x18), this.IgnoreCargoCapacity);
            x0 = t7;
            L_2113E70:
            if (this.CargoItems != 0) {
                x21 = (x21 + 1);
                x8 = this.CargoItems;
                goto L_2113DD0;
            }
            L_2113E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2113E80:
            return;
        }

        // RVA: 0x2113E94 Offset: 0x2113E94
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.WriteBinary(this, writer, engine);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.Unit); // tail call
            return;
        }

        // RVA: 0x2113EC4 Offset: 0x2113EC4
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ReadBinary(this, reader, engine);
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.Unit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x28), t1); // tail call
            return;
        }

        // RVA: 0x2113F08 Offset: 0x2113F08
        public void .ctor()
        {
            if ((*(0x3B0BD0A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
                goto L_2113F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
            *(0x3B0BD0A) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitCargoLoadoutItem>));
            L_2113F48:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2113F8C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.CargoItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_2113F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            return Pixelfactor.IP.Engine.EngineActions.Action_Unit_ChangeFleet.get_Type(x0); // tail call
        }
    }
}
