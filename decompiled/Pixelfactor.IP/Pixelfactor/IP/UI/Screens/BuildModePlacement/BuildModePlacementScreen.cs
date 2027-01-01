// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildModePlacement
// TypeDefIndex: 852
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildModePlacement
{
    public class BuildModePlacementScreen : EngineScreen
    {
        // ---- Fields ----
        private int oldCredits; // 0xB4
        public TextMeshProUGUI CreditsLabel; // 0xB8
        public TextMeshProUGUI CostLabel; // 0xC0
        public PlacementValidator PlacementValidator; // 0xC8
        public PlacementUnitTransformer PlacementUnitTransformer; // 0xD0
        private BuildModeItemWrapper <CurrentItem>k__BackingField; // 0xD8
        public Button BuildAndExitButton; // 0xE0
        public Button BuildAndContinueButton; // 0xE8
        public Button CustomizeButton; // 0xF0
        private BuildModePlacementScreen.OnBuiltHandler OnBuilt; // 0xF8
        private BuildModePlacementScreen.RequestBuildHandler RequestBuild; // 0x100
        private ActiveUnit activeUnitPreview; // 0x108
        private Vector3 cameraInitialDirectionFromNewStation; // 0x110
        public float CamAngleY; // 0x11C
        public float CamAngleX; // 0x120
        private float distanceFromNewStation; // 0x124
        public float DefaultDistanceFromNewStation; // 0x128
        public float CameraDistanceRadiusMultiplier; // 0x12C
        public float InitialPlacementOffsetFromLocalUnit; // 0x130
        private float time; // 0x134
        public float NewStationFadeRateMultiplier; // 0x138
        public float NewStationMinAlpha; // 0x13C
        public float NewStationMaxAlpha; // 0x140
        public MeshRenderer PlacementRadiusRenderer; // 0x148
        public Color PlacementRadiusRendererValidColor; // 0x150
        public Color PlacementRadiusRendererInvalidColor; // 0x160
        public float PlacementRadiusRendererRadiusMultiplier; // 0x170
        public Transform TargetTransform; // 0x178

        // ---- Methods ----

        // RVA: 0x1EA2B4C Offset: 0x1EA2B4C
        public CustomUnitVariant get_CustomUnitVariant()
        {
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA2B5C;
            return MEM64(this.<CurrentItem>k__BackingField + 0x10);
            L_1EA2B5C:
            return 0;
        }

        // RVA: 0x1EA2B64 Offset: 0x1EA2B64
        public BuildModeItemWrapper get_CurrentItem()
        {
            return this.<CurrentItem>k__BackingField;
        }

        // RVA: 0x1EA2B6C Offset: 0x1EA2B6C
        public void set_CurrentItem(BuildModeItemWrapper value)
        {
            this.<CurrentItem>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xD8), value); // tail call
            return;
        }

        // RVA: 0x1EA2B74 Offset: 0x1EA2B74
        public UnitClass get_UnitClass()
        {
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA2B84;
            return MEM64(this.<CurrentItem>k__BackingField + 0x18);
            L_1EA2B84:
            return 0;
        }

        // RVA: 0x1EA2B8C Offset: 0x1EA2B8C
        public void add_OnBuilt(BuildModePlacementScreen.OnBuiltHandler value)
        {
            if ((*(0x3B0A6DB) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA2BC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
            *(0x3B0A6DB) = 1;
            L_1EA2BC0:
            x20 = (this + 0xF8);
            x21 = this.OnBuilt;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
            L_1EA2BCC:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA2BF4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA2C20;
            }
            x8 = t1;
            L_1EA2BF4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA2BCC;
            }
            return;
            L_1EA2C20:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA2C28 Offset: 0x1EA2C28
        public void remove_OnBuilt(BuildModePlacementScreen.OnBuiltHandler value)
        {
            if ((*(0x3B0A6DC) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA2C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
            *(0x3B0A6DC) = 1;
            L_1EA2C5C:
            x20 = (this + 0xF8);
            x21 = this.OnBuilt;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.OnBuiltHandler));
            L_1EA2C68:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA2C90;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA2CBC;
            }
            x8 = t1;
            L_1EA2C90:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA2C68;
            }
            return;
            L_1EA2CBC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA2CC4 Offset: 0x1EA2CC4
        public void add_RequestBuild(BuildModePlacementScreen.RequestBuildHandler value)
        {
            if ((*(0x3B0A6DD) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA2CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
            *(0x3B0A6DD) = 1;
            L_1EA2CF8:
            x20 = (this + 0x100);
            x21 = this.RequestBuild;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
            L_1EA2D08:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA2D30;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA2D5C;
            }
            x8 = t1;
            L_1EA2D30:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA2D08;
            }
            return;
            L_1EA2D5C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA2D64 Offset: 0x1EA2D64
        public void remove_RequestBuild(BuildModePlacementScreen.RequestBuildHandler value)
        {
            if ((*(0x3B0A6DE) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1EA2D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
            *(0x3B0A6DE) = 1;
            L_1EA2D98:
            x20 = (this + 0x100);
            x21 = this.RequestBuild;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RequestBuildHandler));
            L_1EA2DA8:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1EA2DD0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1EA2DFC;
            }
            x8 = t1;
            L_1EA2DD0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1EA2DA8;
            }
            return;
            L_1EA2DFC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1EA2E04 Offset: 0x1EA2E04
        protected override void awake()
        {
            if ((*(0x3B0A6DF) & 1) != 0) {
                x19 = this;
                goto L_1EA2E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildAndExitButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.CustomizeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A6DF) = 1;
            L_1EA2E58:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            if (this.BuildAndExitButton == 0) goto L_1EA2F64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildAndExitButtonClick()));
            if (MEM64(this.BuildAndExitButton + 0xF8) == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuildAndExitButton + 0xF8), x0);
            if (this.BuildAndContinueButton == 0) goto L_1EA2F64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildButtonClick()));
            if (MEM64(this.BuildAndContinueButton + 0xF8) == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.BuildAndContinueButton + 0xF8), x0);
            if (this.CustomizeButton == 0) goto L_1EA2F64;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.CustomizeButtonClick()));
            if (MEM64(this.CustomizeButton + 0xF8) == 0) goto L_1EA2F64;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CustomizeButton + 0xF8), x0);
            if (this.PlacementUnitTransformer == 0) {
                x0 = this.PlacementUnitTransformer;
                goto L_1EA2F64;
            }
            MEM64(this.PlacementUnitTransformer + 0x20) = this.TargetTransform;
            IL2CPP_WRITE_BARRIER((this.PlacementUnitTransformer + 0x20), this.TargetTransform); // tail call
            return;
            L_1EA2F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA2F68 Offset: 0x1EA2F68
        protected override void refresh()
        {
            if ((*(0x3B0A6E0) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA2FAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6E0) = 1;
            x20 = 0x3b0a000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA2FAC:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.Cleanup(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA2FD0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA2FD0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1EA2FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1EA2FF0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA3004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA3004:
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3020;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x1 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA3028;
            }
            x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x1 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
            goto L_1EA3410;
            L_1EA3020:
            if (x0 == 0) {
                x1 = 0;
                goto L_1EA3410;
            }
            x1 = 0;
            L_1EA3028:
            t1 = Pixelfactor.IP.Engine.EngineASX.InstantiateActiveUnit(x0, x1);
            this.activeUnitPreview = t1;
            IL2CPP_WRITE_BARRIER((this + 0x108), t1);
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA3410;
            }
            t2 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA3410;
            }
            UnityEngine.Transform.SetParent(t2, this.TargetTransform);
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA3410;
            }
            t3 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x20 = (this + 0x108);
                x21 = t3;
                goto L_1EA3098;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = (this + 0x108);
            x21 = t3;
            L_1EA3098:
            if (x21 == 0) goto L_1EA3410;
            UnityEngine.Transform.set_localScale(x21, 0);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1EA3410;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(x20));
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x21 = t4;
                x24 = &slot(typeof(UnityEngine.Vector3));
                goto L_1EA30F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = t4;
            x24 = &slot(typeof(UnityEngine.Vector3));
            L_1EA30F4:
            if (x21 == 0) goto L_1EA3410;
            UnityEngine.Transform.set_localPosition(x21, 0);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.SetInitialPlacementPosition(this);
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA3410;
            }
            Pixelfactor.IP.Engine.ActiveUnit.set_ActiveUnitRenderMode(this.activeUnitPreview, 1);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1EA3410;
            }
            Pixelfactor.IP.Engine.ActiveUnit.SetFadeAlpha(MEM64(x20), 0, 0);
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA3410;
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA3410;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.<CurrentItem>k__BackingField + 0x18));
            this.distanceFromNewStation = (this.DefaultDistanceFromNewStation + (t5 * this.CameraDistanceRadiusMultiplier));
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EA3190;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EA3190:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA31A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA31A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3410;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1EA3410;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EA3410;
            }
            UnityEngine.Transform.get_position(t7);
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1EA3410;
            }
            t8 = UnityEngine.Component.get_transform(MEM64(x20));
            if (t8 == 0) {
                x0 = t8;
                goto L_1EA3410;
            }
            UnityEngine.Transform.get_position(t8);
            t9 = Pixelfactor.IP.Engine.Unit.GetYBearing(0, x1);
            this.CamAngleY = t9;
            if (*(0x3B0666E) != 0) goto L_1EA3230;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            L_1EA3230:
            this.cameraInitialDirectionFromNewStation = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x48);
            MEM32(this + 0x118) = MEM32(MEM64(MEM64(x24) + 0xB8) + 0x50);
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = this.TargetTransform;
                goto L_1EA3268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = this.TargetTransform;
            L_1EA3268:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA327C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA327C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3410;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_1EA3410;
            }
            t11 = UnityEngine.Component.get_transform(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_1EA3410;
            }
            UnityEngine.Transform.get_forward(t11);
            if (*(0x3B06671) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1EA32D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1EA32D4:
            t12 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x20 == 0) {
                x0 = t12;
                goto L_1EA3410;
            }
            UnityEngine.Transform.set_localRotation(x20, 0);
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = this.PlacementValidator;
                goto L_1EA3320;
            }
            if (this.PlacementValidator != 0) {
                x0 = this.PlacementValidator;
                x1 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA3328;
            }
            x0 = this.PlacementValidator;
            x1 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
            goto L_1EA3410;
            L_1EA3320:
            if (x0 == 0) {
                x1 = 0;
                goto L_1EA3410;
            }
            x1 = 0;
            L_1EA3328:
            MEM64(x0 + 0x20) = x1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x1);
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = this.PlacementValidator;
                goto L_1EA3350;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = this.PlacementValidator;
            L_1EA3350:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA3364;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA3364:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3410;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t13;
                goto L_1EA3410;
            }
            MEM64(x20 + 0x28) = t13;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), t13);
            if (this.PlacementValidator == 0) {
                x0 = this.PlacementValidator;
                goto L_1EA3410;
            }
            MEM64(this.PlacementValidator + 0x30) = this.TargetTransform;
            IL2CPP_WRITE_BARRIER((this.PlacementValidator + 0x30), this.TargetTransform);
            if (MEM8(x23 + 0x7FB) != 0) goto L_1EA33BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1EA33BC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA33D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA33D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3410;
            }
            Pixelfactor.IP.Engine.EngineASX.TrySetCameraSpectatorEnabled(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RefreshCreditsLabel(this);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RefreshCostLabel(this); // tail call
            return;
            L_1EA3410:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA37AC Offset: 0x1EA37AC
        private void RefreshCostLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetTotalCostText(this);
            if (this.CostLabel == 0) {
                x0 = t1;
                goto L_1EA3864;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.CostLabel) + 0x558))(this.CostLabel, t1, MEM64(MEM64(this.CostLabel) + 0x560), x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.CanAffordPurchase(this);
            t4 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA3864;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA3864;
            }
            if ((t3 & 1) == 0) {
                x0 = t5;
                x19 = this.CostLabel;
                goto L_1EA3824;
            }
            if (this.CostLabel != 0) {
                x10 = (t5 + 0x324);
                x11 = (t5 + 0x328);
                x19 = this.CostLabel;
                x8 = (t5 + 0x31c);
                x9 = (t5 + 0x320);
                goto L_1EA3838;
            }
            x0 = t5;
            goto L_1EA3864;
            L_1EA3824:
            if (x19 == 0) goto L_1EA3864;
            x10 = (x0 + 0x540);
            x11 = (x0 + 0x544);
            x8 = (x0 + 0x538);
            x9 = (x0 + 0x53c);
            L_1EA3838:
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_1EA3864:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA3868 Offset: 0x1EA3868
        private string GetTotalCostText()
        {
            if ((*(0x3B0A6E1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1EA389C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A6E1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1EA389C:
            t1 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetCurrentItemCostPerUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1EA38BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1EA38BC:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 1); // tail call
        }

        // RVA: 0x1EA3924 Offset: 0x1EA3924
        private int GetCurrentItemCostPerUnit()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA3954;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            return Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetCost(this, 0, t2); // tail call
            L_1EA3954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA3920 Offset: 0x1EA3920
        private int GetTotalCost()
        {
        }

        // RVA: 0x1EA38D4 Offset: 0x1EA38D4
        private bool CanAffordPurchase()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA391C;
            }
            if (MEM64(t1 + 0x4B0) == 0) {
                x0 = MEM64(t1 + 0x4B0);
                goto L_1EA391C;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Credits(MEM64(t1 + 0x4B0));
            t3 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetCurrentItemCostPerUnit(this);
            return (t2 >= t3 ? 1 : 0);
            L_1EA391C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA36B4 Offset: 0x1EA36B4
        private void RefreshCreditsLabel()
        {
            if ((*(0x3B0A6E2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA36F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A6E2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA36F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.CreditsLabel;
                goto L_1EA3708;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.CreditsLabel;
            L_1EA3708:
            if (*(0x3B067FB) != 0) goto L_1EA3728;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA3728:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA373C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA373C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA37A8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA37A8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM32(t1 + 0x160);
                goto L_1EA3774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM32(t1 + 0x160);
            L_1EA3774:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            if (x19 == 0) {
                x0 = t2;
                goto L_1EA37A8;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1EA37A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA34BC Offset: 0x1EA34BC
        private void SetInitialPlacementPosition()
        {
            if ((*(0x3B0A6E3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA3504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6E3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA3504:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetTransform;
                goto L_1EA3518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetTransform;
            L_1EA3518:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1EA3538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1EA3538:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA354C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA354C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA36B0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA36B0;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1EA36B0;
            }
            UnityEngine.Transform.get_position(t2);
            if (MEM8(x22 + 0x7FB) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1EA35A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1EA35A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA35B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA35B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA36B0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA36B0;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA36B0;
            }
            UnityEngine.Transform.get_forward(t4);
            if (MEM8(x22 + 0x7FB) != 0) {
                f11 = f1;
                f12 = f2;
                f13 = f0;
                goto L_1EA3608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            f11 = f1;
            f12 = f2;
            f13 = f0;
            L_1EA3608:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA361C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA361C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA36B0;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1EA36B0;
            }
            if (MEM64(t5 + 0xE0) == 0) {
                x0 = MEM64(t5 + 0xE0);
                goto L_1EA36B0;
            }
            t6 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t5 + 0xE0));
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA36B0;
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA36B0;
            }
            t7 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.<CurrentItem>k__BackingField + 0x18));
            if (x20 == 0) goto L_1EA36B0;
            UnityEngine.Transform.set_position(x20, 0); // tail call
            return;
            L_1EA36B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA3A84 Offset: 0x1EA3A84
        private void BuildAndExitButtonClick()
        {
        }

        // RVA: 0x1EA3F44 Offset: 0x1EA3F44
        private void BuildButtonClick()
        {
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildNewStation(this, 0); // tail call
            return;
        }

        // RVA: 0x1EA3F4C Offset: 0x1EA3F4C
        private void CustomizeButtonClick()
        {
            if ((*(0x3B0A6E4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1EA3F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<CreateUnitVariantScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c.<CustomizeButtonClick>b__52_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
            *(0x3B0A6E4) = 1;
            L_1EA3F94:
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA40EC;
            if (MEM64(this.<CurrentItem>k__BackingField + 0x10) != 0) {
                x20 = this.<CurrentItem>k__BackingField;
                goto L_1EA3FCC;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CreateFromUnitClass(MEM64(this.<CurrentItem>k__BackingField + 0x18));
            MEM64(this.<CurrentItem>k__BackingField + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((this.<CurrentItem>k__BackingField + 0x10), t1);
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA40EC;
            x20 = this.<CurrentItem>k__BackingField;
            L_1EA3FCC:
            if (MEM64(x20 + 0x10) == 0) {
                x0 = MEM64(x20 + 0x10);
                goto L_1EA40EC;
            }
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.Clone(MEM64(x20 + 0x10));
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            if (*(0x3B067FC) != 0) goto L_1EA400C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1EA400C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1EA40EC;
            if (this.<CurrentItem>k__BackingField == 0) {
                x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
                goto L_1EA4040;
            }
            x19 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x20 = MEM64(this.<CurrentItem>k__BackingField + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c));
            goto L_1EA4044;
            L_1EA4040:
            x20 = 0;
            L_1EA4044:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EA4058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EA4058:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1EA40C0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<CreateUnitVariantScreen>));
                goto L_1EA407C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<CreateUnitVariantScreen>));
            L_1EA407C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA40EC;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.<>c.<CustomizeButtonClick>b__52_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1EA40C0:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomVariantScreen(x19, x20, 1, 0, 1, x21); // tail call
            return;
            L_1EA40EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA40F0 Offset: 0x1EA40F0
        protected override bool onNavigatingBack()
        {
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.Cleanup(this);
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
        }

        // RVA: 0x1EA410C Offset: 0x1EA410C
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_1EA4138;
            }
            return;
            L_1EA4138:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1EA3414 Offset: 0x1EA3414
        private void Cleanup()
        {
            if ((*(0x3B0A6E5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA3448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6E5) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA3448:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.activeUnitPreview;
                goto L_1EA345C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.activeUnitPreview;
            L_1EA345C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA34AC;
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA34B8;
            }
            t2 = UnityEngine.Component.get_gameObject(this.activeUnitPreview);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1EA3498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1EA3498:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1EA34AC:
            return;
            L_1EA34B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA414C Offset: 0x1EA414C
        protected override void update()
        {
            if ((*(0x3B0A6E6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA4190;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6E6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA4190:
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnitPreview;
                goto L_1EA41B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnitPreview;
            L_1EA41B0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA4240;
            if (this.PlacementValidator == 0) {
                x0 = t1;
                goto L_1EA4338;
            }
            if (this.BuildAndExitButton == 0) {
                x0 = this.BuildAndExitButton;
                goto L_1EA4338;
            }
            UnityEngine.UI.Selectable.set_interactable(this.BuildAndExitButton, MEM8(this.PlacementValidator + 0x38));
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = this.<CurrentItem>k__BackingField;
                goto L_1EA4338;
            }
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = this.<CurrentItem>k__BackingField;
                goto L_1EA4338;
            }
            if (MEM32(MEM64(this.<CurrentItem>k__BackingField + 0x18) + 0x38) == 0x400) {
                x0 = this.<CurrentItem>k__BackingField;
                x20 = this.BuildAndContinueButton;
                goto L_1EA4224;
            }
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.CanAffordToBuildMultiple(this.<CurrentItem>k__BackingField);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = this.BuildAndContinueButton;
                goto L_1EA4224;
            }
            if (this.PlacementValidator == 0) {
                x0 = t2;
                goto L_1EA4338;
            }
            if (this.BuildAndContinueButton != 0) {
                x1 = (MEM8(this.PlacementValidator + 0x38) != 0 ? 1 : 0);
                x20 = this.BuildAndContinueButton;
                goto L_1EA422C;
            }
            x0 = t2;
            x1 = (MEM8(this.PlacementValidator + 0x38) != 0 ? 1 : 0);
            goto L_1EA4338;
            L_1EA4224:
            if (x20 == 0) {
                x1 = 0;
                goto L_1EA4338;
            }
            x1 = 0;
            L_1EA422C:
            UnityEngine.UI.Selectable.set_interactable(x20, x1);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.UpdatePlacementWidget(this);
            L_1EA4240:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = this.oldCredits;
                goto L_1EA425C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = this.oldCredits;
            L_1EA425C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1EA427C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1EA427C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA4290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA4290:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA4338;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA4338;
            }
            if (x22 != MEM32(t3 + 0x160)) goto L_1EA42C4;
            return;
            L_1EA42C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1EA42D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1EA42D4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1EA42F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1EA42F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1EA4304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1EA4304:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA4338;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA4338;
            }
            this.oldCredits = MEM32(t4 + 0x160);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.RefreshCreditsLabel(this); // tail call
            return;
            L_1EA4338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA4468 Offset: 0x1EA4468
        private void UpdatePlacementWidget()
        {
            if (this.PlacementRadiusRenderer == 0) {
                x0 = this.PlacementRadiusRenderer;
                goto L_1EA45C8;
            }
            t1 = UnityEngine.Renderer.get_material(this.PlacementRadiusRenderer);
            if (this.PlacementValidator == 0) {
                x0 = t1;
                goto L_1EA45C8;
            }
            if (MEM8(this.PlacementValidator + 0x38) == 0) {
                x0 = t1;
                x19 = this;
                x8 = MEM8(this.PlacementValidator + 0x38);
                goto L_1EA44B4;
            }
            if (t1 != 0) {
                x0 = t1;
                x10 = (this + 0x158);
                x11 = (this + 0x15c);
                x8 = (this + 0x150);
                x9 = (this + 0x154);
                goto L_1EA44C8;
            }
            x0 = t1;
            goto L_1EA45C8;
            L_1EA44B4:
            if (x0 == 0) goto L_1EA45C8;
            x10 = (this + 0x168);
            x11 = (this + 0x16c);
            x8 = (this + 0x160);
            x9 = (this + 0x164);
            L_1EA44C8:
            UnityEngine.Material.set_color(x0, 0);
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA45C8;
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA45C8;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.<CurrentItem>k__BackingField + 0x18));
            if (this.PlacementRadiusRenderer == 0) {
                x0 = this.PlacementRadiusRenderer;
                goto L_1EA45C8;
            }
            t3 = UnityEngine.Component.get_transform(this.PlacementRadiusRenderer);
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA45C8;
            }
            UnityEngine.Transform.set_localScale(t3, 0);
            if (this.PlacementRadiusRenderer == 0) {
                x0 = this.PlacementRadiusRenderer;
                goto L_1EA45C8;
            }
            t4 = UnityEngine.Component.get_transform(this.PlacementRadiusRenderer);
            if (*(0x3B080F4) != 0) {
                x0 = t4;
                x20 = t4;
                goto L_1EA455C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F4) = 1;
            x20 = t4;
            L_1EA455C:
            if (this.<CurrentItem>k__BackingField == 0) goto L_1EA45C8;
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA45C8;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.<CurrentItem>k__BackingField + 0x18));
            if (x20 == 0) goto L_1EA45C8;
            UnityEngine.Transform.set_localPosition(x20, 0); // tail call
            return;
            L_1EA45C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA45CC Offset: 0x1EA45CC
        protected override void lateUpdate()
        {
            if ((*(0x3B0A6E7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1EA4600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6E7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1EA4600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnitPreview;
                goto L_1EA4614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnitPreview;
            L_1EA4614:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1EA4640;
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.TransformCamera(this);
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.UpdatePreviewUnitFade(this); // tail call
            return;
            L_1EA4640:
            return;
        }

        // RVA: 0x1EA4788 Offset: 0x1EA4788
        private void UpdatePreviewUnitFade()
        {
            t1 = RealTime.get_deltaTime();
            this.time = (this.time + (t1 * this.NewStationFadeRateMultiplier));
            t2 = sinf((this.time + (t1 * this.NewStationFadeRateMultiplier)));
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA4804;
            }
            Pixelfactor.IP.Engine.ActiveUnit.SetFadeAlpha(this.activeUnitPreview, 0, 0); // tail call
            return;
            L_1EA4804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA464C Offset: 0x1EA464C
        private void TransformCamera()
        {
            if ((*(0x3B0A6E8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1EA4684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A6E8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1EA4684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EA4694;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EA4694:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1EA46B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1EA46B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA46C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA46C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EA4784;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1EA4784;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            t2 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetCameraPosition(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1EA4784;
            }
            UnityEngine.Transform.set_position(t1, 0);
            if (MEM8(x22 + 0xB16) != 0) goto L_1EA471C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1EA471C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA4730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA4730:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EA4784;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1EA4784;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (this.activeUnitPreview == 0) {
                x0 = t3;
                goto L_1EA4784;
            }
            t4 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (t3 == 0) {
                x0 = t4;
                goto L_1EA4784;
            }
            UnityEngine.Transform.LookAt(t3, t4); // tail call
            return;
            L_1EA4784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA4808 Offset: 0x1EA4808
        private Vector3 GetCameraPosition()
        {
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA48DC;
            }
            t1 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA48DC;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Quaternion.op_Multiply(0, x1);
            return t2;
            L_1EA48DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA48E0 Offset: 0x1EA48E0
        public bool TryBuildNewStation(bool preferExit)
        {
            if (this.RequestBuild == 0) {
                x1 = preferExit;
                x19 = this;
                x20 = preferExit;
                goto L_1EA4910;
            }
            t1 = INDIRECT_CALL(MEM64(this.RequestBuild + 0x18))(MEM64(this.RequestBuild + 0x40), this.<CurrentItem>k__BackingField, MEM64(this.RequestBuild + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_1EA4924;
            L_1EA4910:
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.BuildNewStation(this, (preferExit & 1));
            x0 = 1;
            goto L_1EA4928;
            L_1EA4924:
            x0 = 0;
            L_1EA4928:
            return x0;
        }

        // RVA: 0x1EA3A8C Offset: 0x1EA3A8C
        public void BuildNewStation(bool preferExit)
        {
            if ((*(0x3B0A6E9) & 1) != 0) {
                x1 = preferExit;
                x19 = preferExit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA3AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A6E9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA3AE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EA3AF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EA3AF4:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1EA3B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1EA3B14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3B28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3B28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA3F40;
            if (this.activeUnitPreview == 0) {
                x0 = this.activeUnitPreview;
                goto L_1EA3F40;
            }
            t1 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA3F40;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = t2;
                goto L_1EA3F40;
            }
            t3 = Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0);
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = t3;
                goto L_1EA3F40;
            }
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = t3;
                goto L_1EA3F40;
            }
            if (MEM8(x24 + 0x7FB) != 0) {
                f8 = f0;
                f9 = f2;
                x22 = MEM64(MEM64(this.<CurrentItem>k__BackingField + 0x18) + 0xC8);
                goto L_1EA3B9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            f8 = f0;
            f9 = f2;
            x22 = MEM64(MEM64(this.<CurrentItem>k__BackingField + 0x18) + 0xC8);
            L_1EA3B9C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3BB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3F40;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = t4;
                goto L_1EA3F40;
            }
            if (MEM64(this.<CurrentItem>k__BackingField + 0x18) == 0) {
                x0 = t4;
                goto L_1EA3F40;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x23 = t4;
                x25 = MEM32(MEM64(this.<CurrentItem>k__BackingField + 0x18) + 0xE0);
                goto L_1EA3BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x23 = t4;
            x25 = MEM32(MEM64(this.<CurrentItem>k__BackingField + 0x18) + 0xE0);
            L_1EA3BF4:
            t5 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(x22, x23, 0, 0, (x25 != 1 ? 1 : 0), 0, x6);
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = t5;
                x22 = t5;
                goto L_1EA3C4C;
            }
            if (MEM64(this.<CurrentItem>k__BackingField + 0x10) == 0) {
                x0 = MEM64(this.<CurrentItem>k__BackingField + 0x10);
                x22 = t5;
                goto L_1EA3C4C;
            }
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.InstallComponentsAddCargoAndRename(MEM64(this.<CurrentItem>k__BackingField + 0x10), t5);
            if (t5 != 0) {
                x22 = t5;
                goto L_1EA3C74;
            }
            goto L_1EA3F40;
            L_1EA3C4C:
            if (x22 == 0) goto L_1EA3F40;
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_1EA3F40;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x22 + 0x88), 0);
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_1EA3F40;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x22 + 0x88));
            L_1EA3C74:
            t6 = UnityEngine.Component.get_transform(x22);
            if (this.activeUnitPreview == 0) {
                x0 = t6;
                goto L_1EA3F40;
            }
            t7 = UnityEngine.Component.get_transform(this.activeUnitPreview);
            if (t7 == 0) {
                x0 = t7;
                goto L_1EA3F40;
            }
            UnityEngine.Transform.get_forward(t7);
            if (*(0x3B06671) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x23 = t6;
                goto L_1EA3CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x23 = t6;
            L_1EA3CD0:
            t8 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x23 == 0) {
                x0 = t8;
                goto L_1EA3F40;
            }
            UnityEngine.Transform.set_localRotation(x23, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EA3D1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EA3D1C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EA3D38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EA3D38:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3D4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3D4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3F40;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Engine.Unit.set_Faction(x22, t9);
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EA3D8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EA3D8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3DA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3F40;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t11 = Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.GetCost(this, 0, t10);
            if (MEM8(x24 + 0x7FB) != 0) {
                x23 = t11;
                goto L_1EA3DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x23 = t11;
            L_1EA3DE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3DF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3F40;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.<CurrentItem>k__BackingField == 0) {
                x0 = t12;
                goto L_1EA3E20;
            }
            if (t12 != 0) {
                x0 = t12;
                x6 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
                goto L_1EA3E28;
            }
            x0 = t12;
            x6 = MEM64(this.<CurrentItem>k__BackingField + 0x18);
            goto L_1EA3F40;
            L_1EA3E20:
            if (x0 == 0) {
                x6 = 0;
                goto L_1EA3F40;
            }
            x6 = 0;
            L_1EA3E28:
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x0, (-x23), 15, 0, 0, 0, x6, 0);
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EA3E68;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1EA3E68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA3E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA3E7C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA3F40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) == 0) goto L_1EA3F40;
            MEM8(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3D8) + 0x18) = 1;
            if (MEM8(x24 + 0x7FB) != 0) goto L_1EA3EB0;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x21);
            L_1EA3EB0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1EA3EC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1EA3EC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3F40;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyNewStationConstructionStarted(MEM64(MEM64(x0 + 0xB8) + 0x10), x22, 0);
            if ((preferExit & 1) == 0) goto L_1EA3EE8;
            Pixelfactor.IP.UI.Screens.BuildModePlacement.BuildModePlacementScreen.Cleanup(this);
            L_1EA3EE8:
            if (this.OnBuilt == 0) goto L_1EA3F20;
            goto MEM64(this.OnBuilt + 0x18); // indirect jump / switch
            L_1EA3F20:
            return;
            L_1EA3F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA3958 Offset: 0x1EA3958
        public int GetCost(Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0A6EA) & 1) != 0) {
                x1 = sellerFaction;
                x19 = buyerFaction;
                x2 = buyerFaction;
                x20 = sellerFaction;
                x21 = this;
                goto L_1EA3994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6EA) = 1;
            L_1EA3994:
            if (this.<CurrentItem>k__BackingField == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA39B4;
            }
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = (MEM64(this.<CurrentItem>k__BackingField + 0x10) != 0 ? 1 : 0);
            goto L_1EA39B8;
            L_1EA39B4:
            x23 = 0;
            L_1EA39B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA39C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA39C8:
            if (*(0x3B067FB) != 0) goto L_1EA39E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA39E8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA39FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EA39FC:
            if (x23 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x8 = this.<CurrentItem>k__BackingField;
                goto L_1EA3A18;
            }
            if (this.<CurrentItem>k__BackingField == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA3A4C;
            }
            x0 = MEM64(this.<CurrentItem>k__BackingField + 0x10);
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_1EA3A50;
            L_1EA3A18:
            if (x8 == 0) goto L_1EA3A80;
            if (MEM64(x8 + 0x18) == 0) goto L_1EA3A80;
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(x22, MEM64(MEM64(x8 + 0x18) + 0xC8), sellerFaction, buyerFaction); // tail call
            L_1EA3A4C:
            x0 = 0;
            L_1EA3A50:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(x0);
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(x22, t1, sellerFaction, buyerFaction); // tail call
            L_1EA3A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA4934 Offset: 0x1EA4934
        public void .ctor()
        {
            this.oldCredits = -1;
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1EA4968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1EA4968:
            this.DefaultDistanceFromNewStation = *(0x2B421C8);
            this.CamAngleX = 0x42340000;
            this.InitialPlacementOffsetFromLocalUnit = 0x42c80000;
            this.cameraInitialDirectionFromNewStation = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            this.NewStationFadeRateMultiplier = *(0x2B421D0);
            this.PlacementRadiusRendererValidColor = *(0x2B421B0);
            this.NewStationMaxAlpha = 0x3f4c;
            this.PlacementRadiusRendererInvalidColor = 0x3f800000;
            MEM64(this + 0x168) = *(0x2ADDDA0);
            MEM32(this + 0x118) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.PlacementRadiusRendererRadiusMultiplier = 0x3f800000;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
