// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2088
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_LegacyInstallComponent : EngineAction
    {
        // ---- Fields ----
        public bool AddAmmoIfPossible; // 0x18
        public bool AutoChargeComponent; // 0x19
        public string BayName; // 0x20
        public ComponentClass ComponentClass; // 0x28
        public Unit TargetUnit; // 0x30

        // ---- Methods ----

        // RVA: 0x211552C Offset: 0x211552C
        public override ActionType get_Type()
        {
            return 0x765c;
        }

        // RVA: 0x2115534 Offset: 0x2115534
        public override void Execute()
        {
            if ((*(0x3B0BD10) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21155A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot install component. Unit does not support component or component no specified" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot install component. Bay \"{0}\" is unknown" /* string literal */);
            *(0x3B0BD10) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21155A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_21155BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.TargetUnit;
            L_21155BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_2115704;
            }
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_21158D0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x88);
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_21155F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TargetUnit + 0x88);
            x21 = &slot(typeof(UnityEngine.Debug));
            L_21155F4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2115704;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ComponentClass;
                goto L_211561C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ComponentClass;
            L_211561C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2115704;
            if (this.TargetUnit == 0) {
                x0 = t3;
                goto L_21158D0;
            }
            if (MEM64(this.TargetUnit + 0x88) == 0) {
                x0 = MEM64(this.TargetUnit + 0x88);
                goto L_21158D0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponentHolder.GetBayByName(MEM64(this.TargetUnit + 0x88), this.BayName);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_2115664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_2115664:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2115734;
            if (x20 == 0) {
                x0 = t5;
                goto L_21158D0;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(x20, this.ComponentClass);
            if (t6 == 0) {
                x0 = t6;
                goto L_21158D0;
            }
            if (MEM8(t6 + 0x48) == 1) {
                x20 = t6;
                goto L_21156B8;
            }
            MEM8(t6 + 0x48) = 1;
            t7 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x258))(t6, MEM64(MEM64(t6) + 0x260), x2, x3, x4, x5, x6, x7);
            x20 = t6;
            L_21156B8:
            if (this.AutoChargeComponent == 0) goto L_21156D4;
            t8 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x218))(x20, MEM64(MEM64(x20) + 0x220), x2, x3, x4, x5, x6, x7);
            L_21156D4:
            if (this.ComponentClass == 0) goto L_21156FC;
            if (MEM8(MEM64(this.ComponentClass) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x10 = MEM64(this.ComponentClass);
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C);
                x8 = this.ComponentClass;
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_211576C;
            }
            L_21156FC:
            x20 = 0;
            goto L_2115780;
            L_2115704:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = &slot("Cannot install component. Unit does not support component or component no specified" /* string literal */);
                goto L_211571C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = &slot("Cannot install component. Unit does not support component or component no specified" /* string literal */);
            L_211571C:
            L_2115720:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_2115734:
            t9 = System.String.Format("Cannot install component. Bay \"{0}\" is unknown" /* string literal */, MEM64(x19 + 0x20));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t9;
                goto L_2115764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t9;
            L_2115764:
            goto L_2115720;
            L_211576C:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_2115780:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2115790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2115790:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_21157EC;
            if (MEM8(x19 + 0x18) == 0) goto L_21157EC;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = t10;
                goto L_21158D0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x19 + 0x30) + 0x88);
                goto L_21157C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(x19 + 0x30) + 0x88);
            L_21157C8:
            t11 = UnityEngine.Object.op_Implicit(x20);
            if (x21 == 0) {
                x0 = t11;
                goto L_21158D0;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultProjectileAmmo(x21, (t11 & 1), 0);
            L_21157EC:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_21158D0;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(x19 + 0x30));
            if ((t12 & 1) == 0) goto L_21158C0;
            t13 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(t12);
            if (t13 == 0) {
                x0 = t13;
                goto L_21158D0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(t13 + 0x480);
                goto L_2115820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(t13 + 0x480);
            L_2115820:
            t14 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t14 & 1) == 0) goto L_21158C0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_211584C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_211584C:
            if (*(0x3B067FB) != 0) goto L_211586C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_211586C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2115880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2115880:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21158D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_21158D0;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.RefreshTurretGrids(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            t15 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(x0);
            if (t15 == 0) {
                x0 = t15;
                goto L_21158D0;
            }
            if (MEM64(t15 + 0x480) == 0) {
                x0 = MEM64(t15 + 0x480);
                goto L_21158D0;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.UpdateTractorTurretRef(MEM64(t15 + 0x480)); // tail call
            return;
            L_21158C0:
            return;
            L_21158D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2115B60 Offset: 0x2115B60
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit); // tail call
            return;
        }

        // RVA: 0x2115B74 Offset: 0x2115B74
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1); // tail call
            return;
        }

        // RVA: 0x2115BA0 Offset: 0x2115BA0
        public void .ctor()
        {
            this.AddAmmoIfPossible = 0x101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
