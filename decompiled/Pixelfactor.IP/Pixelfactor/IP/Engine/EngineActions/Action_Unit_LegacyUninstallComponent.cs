// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2089
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_LegacyUninstallComponent : EngineAction
    {
        // ---- Fields ----
        public string[] BayNames; // 0x18
        public Unit TargetUnit; // 0x20

        // ---- Methods ----

        // RVA: 0x2115BB0 Offset: 0x2115BB0
        public override ActionType get_Type()
        {
            return 0x765d;
        }

        // RVA: 0x2115BB8 Offset: 0x2115BB8
        public override void Execute()
        {
            if ((*(0x3B0BD11) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2115C1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot install component. Bay \"{0}\" is unknown" /* string literal */);
            *(0x3B0BD11) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2115C1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2115C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_2115C30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2115E30;
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_2115D60;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x88);
                goto L_2115C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetUnit + 0x88);
            L_2115C60:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2115E30;
            if (this.BayNames == 0) {
                x0 = t2;
                goto L_2115D60;
            }
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot("Cannot install component. Bay \"{0}\" is unknown" /* string literal */);
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = 4;
            x8 = this.BayNames;
            L_2115C98:
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_2115D60;
            }
            if ((x25 - 4) >= MEM32(x8 + 0x18)) {
                x0 = this.TargetUnit;
                goto L_2115D64;
            }
            if ((x25 - 4) >= MEM32(x8 + 0x18)) {
                x0 = this.TargetUnit;
                goto L_2115E48;
            }
            if (MEM64(this.TargetUnit + 0x88) == 0) {
                x0 = MEM64(this.TargetUnit + 0x88);
                goto L_2115D60;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayByName(MEM64(this.TargetUnit + 0x88), MEM64(x8[x25]));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                x26 = (x25 - 4);
                goto L_2115CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            x26 = (x25 - 4);
            L_2115CE4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2115D0C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_2115D60;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBay.DestroyInstalledComponent(x20, 1);
            goto L_2115D54;
            L_2115D0C:
            if (this.BayNames == 0) goto L_2115D60;
            if (x26 >= MEM32(this.BayNames + 0x18)) goto L_2115E48;
            t5 = System.String.Format(MEM64(x23), MEM64(this.BayNames[x25]));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t5;
                goto L_2115D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t5;
            L_2115D48:
            UnityEngine.Debug.LogError(x20);
            L_2115D54:
            if (this.BayNames != 0) {
                x25 = (x25 + 1);
                x8 = this.BayNames;
                goto L_2115C98;
            }
            L_2115D60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2115D64:
            t6 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(x0);
            if ((t6 & 1) == 0) goto L_2115E30;
            t7 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_2115D60;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(t7 + 0x480);
                goto L_2115D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(t7 + 0x480);
            L_2115D90:
            t8 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t8 & 1) == 0) goto L_2115E30;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2115DB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2115DB4:
            if (*(0x3B067FB) != 0) goto L_2115DD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2115DD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2115DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2115DE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2115D60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_2115D60;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshTurretGrids(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            t9 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(x0);
            if (t9 == 0) {
                x0 = t9;
                goto L_2115D60;
            }
            if (MEM64(t9 + 0x480) == 0) {
                x0 = MEM64(t9 + 0x480);
                goto L_2115D60;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTractorTurretRef(MEM64(t9 + 0x480)); // tail call
            return;
            L_2115E30:
            return;
            L_2115E48:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2115F1C Offset: 0x2115F1C
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit); // tail call
            return;
        }

        // RVA: 0x2115F30 Offset: 0x2115F30
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x2115F5C Offset: 0x2115F5C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
