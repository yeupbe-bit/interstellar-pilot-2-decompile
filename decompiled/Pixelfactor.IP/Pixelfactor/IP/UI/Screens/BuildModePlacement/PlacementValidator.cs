// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildModePlacement
// TypeDefIndex: 854
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildModePlacement
{
    public class PlacementValidator : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI ErrorMessageText; // 0x18
        private UnitClass <UnitClass>k__BackingField; // 0x20
        private Sector <TargetSector>k__BackingField; // 0x28
        private Transform <TargetTransform>k__BackingField; // 0x30
        private bool isValid; // 0x38

        // ---- Methods ----

        // RVA: 0x1EA51CC Offset: 0x1EA51CC
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1EA51D4 Offset: 0x1EA51D4
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1EA51DC Offset: 0x1EA51DC
        public Sector get_TargetSector()
        {
            return this.<TargetSector>k__BackingField;
        }

        // RVA: 0x1EA51E4 Offset: 0x1EA51E4
        public void set_TargetSector(Sector value)
        {
            this.<TargetSector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1EA51EC Offset: 0x1EA51EC
        public Transform get_TargetTransform()
        {
            return this.<TargetTransform>k__BackingField;
        }

        // RVA: 0x1EA51F4 Offset: 0x1EA51F4
        public void set_TargetTransform(Transform value)
        {
            this.<TargetTransform>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x1EA51FC Offset: 0x1EA51FC
        private void Awake()
        {
            if (this.ErrorMessageText == 0) {
                x0 = this.ErrorMessageText;
                goto L_1EA5218;
            }
            UnityEngine.Behaviour.set_enabled(this.ErrorMessageText, 0); // tail call
            return;
            L_1EA5218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA521C Offset: 0x1EA521C
        private void Update()
        {
            if ((*(0x3B0A6EF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA5250;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6EF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA5250:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<TargetTransform>k__BackingField;
                goto L_1EA5264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<TargetTransform>k__BackingField;
            L_1EA5264:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA5314;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.<TargetSector>k__BackingField;
                goto L_1EA528C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.<TargetSector>k__BackingField;
            L_1EA528C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EA5314;
            t3 = Pixelfactor.IP.UI.Screens.BuildModePlacement.PlacementValidator.Validate(this);
            if (this.ErrorMessageText == 0) {
                x0 = t3;
                goto L_1EA5320;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.ErrorMessageText) + 0x558))(this.ErrorMessageText, t3, MEM64(MEM64(this.ErrorMessageText) + 0x560), x3, x4, x5, x6, x7);
            if (this.ErrorMessageText == 0) {
                x0 = this.ErrorMessageText;
                goto L_1EA5320;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.ErrorMessageText) + 0x548))(this.ErrorMessageText, MEM64(MEM64(this.ErrorMessageText) + 0x550), x2, x3, x4, x5, x6, x7);
            t6 = System.String.IsNullOrEmpty(t5);
            this.isValid = (t6 & 1);
            if (this.ErrorMessageText == 0) {
                x0 = t6;
                goto L_1EA5320;
            }
            UnityEngine.Behaviour.set_enabled(this.ErrorMessageText, ((-t6) & 1)); // tail call
            return;
            L_1EA5314:
            return;
            L_1EA5320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA553C Offset: 0x1EA553C
        public bool get_IsValid()
        {
            return this.isValid;
        }

        // RVA: 0x1EA5324 Offset: 0x1EA5324
        public string Validate()
        {
            if ((*(0x3B0A6F0) & 1) != 0) {
                x19 = this;
                goto L_1EA5370;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6F0) = 1;
            L_1EA5370:
            local_8 = 0;
            if (this.<TargetTransform>k__BackingField == 0) {
                x0 = this.<TargetTransform>k__BackingField;
                goto L_1EA5538;
            }
            t1 = UnityEngine.Transform.get_position(this.<TargetTransform>k__BackingField);
            if (this.<TargetSector>k__BackingField == 0) {
                x0 = t1;
                goto L_1EA5538;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(this.<TargetSector>k__BackingField, 0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.<UnitClass>k__BackingField;
                x21 = this.<TargetSector>k__BackingField;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
                goto L_1EA53BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.<UnitClass>k__BackingField;
            x21 = this.<TargetSector>k__BackingField;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            L_1EA53BC:
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuild(x20, x21, (sp + 8), x3);
            if ((t2 & 1) == 0) goto L_1EA5514;
            if (this.<TargetTransform>k__BackingField == 0) {
                x0 = this.<TargetTransform>k__BackingField;
                goto L_1EA5538;
            }
            t3 = UnityEngine.Transform.get_position(this.<TargetTransform>k__BackingField);
            if (this.<TargetSector>k__BackingField == 0) {
                x0 = t3;
                goto L_1EA5538;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(this.<TargetSector>k__BackingField, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = this.<TargetSector>k__BackingField;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA5424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = this.<TargetSector>k__BackingField;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA5424:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EA5444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EA5444:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA5458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA5458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5538;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnitSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = t4;
                goto L_1EA548C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = t4;
            L_1EA548C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA54A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA54A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA5538;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA5538;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x1B8))(t5, MEM64(MEM64(t5) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_1EA54E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_1EA54E0:
            t7 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuildConsideringSourcePosition(x19, x20, (sp + 8), x3, x4);
            if ((t7 & 1) == 0) goto L_1EA5514;
            x0 = 0;
            goto L_1EA5518;
            L_1EA5514:
            x0 = 0;
            L_1EA5518:
            return x0;
            L_1EA5538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA58B0 Offset: 0x1EA58B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
