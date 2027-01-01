// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 466
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class SpawnUnitTypeOptions : MonoBehaviour
    {
        // ---- Fields ----
        public Button ManageCustomVariantsButton; // 0x18
        public Toggle ShowCustomVariantsToggle; // 0x20
        public Toggle CreateFleetToggle; // 0x28
        public UnitType UnitTypeFilter; // 0x30
        public float Spacing; // 0x34
        public Transform ButtonsTransform; // 0x38
        public Button ButtonPrefab; // 0x40
        public Slider CountSlider; // 0x48
        public TextMeshProUGUI CountSliderText; // 0x50
        public Vector2 PreferredButtonSize; // 0x58
        public TargetFactionOptions TargetFactionOptions; // 0x60
        private List<Button> buttons; // 0x68
        private Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper> buttonSpawnUnits; // 0x70

        // ---- Methods ----

        // RVA: 0x21A3880 Offset: 0x21A3880
        public int get_SpawnUnitCount()
        {
            if (this.CountSlider == 0) {
                x0 = this.CountSlider;
                goto L_21A38BC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CountSlider) + 0x418))(this.CountSlider, MEM64(MEM64(this.CountSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            return (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            L_21A38BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A38C0 Offset: 0x21A38C0
        public bool get_ShowCustomVariants()
        {
            if ((*(0x3B0C295) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21A38F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C295) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21A38F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ShowCustomVariantsToggle;
                goto L_21A3908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ShowCustomVariantsToggle;
            L_21A3908:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21A3934;
            if (this.ShowCustomVariantsToggle == 0) {
                x0 = t1;
                goto L_21A3944;
            }
            x0 = (MEM8(this.ShowCustomVariantsToggle + 0x118) != 0 ? 1 : 0);
            goto L_21A3938;
            L_21A3934:
            x0 = 0;
            L_21A3938:
            return x0;
            L_21A3944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3948 Offset: 0x21A3948
        private void Awake()
        {
            if ((*(0x3B0C296) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A39F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.TargetFactionOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<bool>.AddListener()));
            *(0x3B0C296) = 1;
            L_21A39F0:
            if (this.CountSlider == 0) goto L_21A3B9C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_0()));
            if (MEM64(this.CountSlider + 0x120) == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.CountSlider + 0x120), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler));
            if (x0 == 0) goto L_21A3B9C;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.TargetFactionOptions_OptionChanged()));
            if (this.TargetFactionOptions == 0) goto L_21A3B9C;
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.add_OptionChanged(this.TargetFactionOptions, x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ManageCustomVariantsButton;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21A3AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ManageCustomVariantsButton;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21A3AA4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21A3B08;
            if (this.ManageCustomVariantsButton == 0) {
                x0 = t1;
                goto L_21A3B9C;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_1()));
            if (MEM64(this.ManageCustomVariantsButton + 0xF8) == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ManageCustomVariantsButton + 0xF8), x0);
            L_21A3B08:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ShowCustomVariantsToggle;
                goto L_21A3B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ShowCustomVariantsToggle;
            L_21A3B1C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21A3B88;
            if (this.ShowCustomVariantsToggle == 0) {
                x0 = t2;
                goto L_21A3B9C;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<bool>));
            if (x0 == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityAction<bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<Awake>b__17_2()));
            if (MEM64(this.ShowCustomVariantsToggle + 0x110) == 0) goto L_21A3B9C;
            UnityEngine.Events.UnityEvent<bool>.AddListener(MEM64(this.ShowCustomVariantsToggle + 0x110), x0);
            L_21A3B88:
            Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.RefreshFleetToggle(this); // tail call
            return;
            L_21A3B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3C50 Offset: 0x21A3C50
        private void TargetFactionOptions_OptionChanged(TargetFactionOptions sender)
        {
            Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.RefreshFleetToggle(this); // tail call
            return;
        }

        // RVA: 0x21A3BA0 Offset: 0x21A3BA0
        private void RefreshFleetToggle()
        {
            if ((*(0x3B0C297) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21A3BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C297) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21A3BD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CreateFleetToggle;
                goto L_21A3BE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CreateFleetToggle;
            L_21A3BE8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21A3C40;
            if (this.CreateFleetToggle == 0) {
                x0 = this.CreateFleetToggle;
                goto L_21A3C4C;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CreateFleetToggle);
            if (this.TargetFactionOptions == 0) {
                x0 = t2;
                goto L_21A3C4C;
            }
            t3 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            if (t2 == 0) {
                x0 = t3;
                goto L_21A3C4C;
            }
            UnityEngine.GameObject.SetActive(t2, (t3 != 2 ? 1 : 0)); // tail call
            return;
            L_21A3C40:
            return;
            L_21A3C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3CDC Offset: 0x21A3CDC
        private void OnEnable()
        {
            if ((*(0x3B0C298) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21A3D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C298) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21A3D14:
            local_c = 0;
            Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.CreateButtons(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetFactionOptions;
                goto L_21A3D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetFactionOptions;
            L_21A3D34:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21A3D54;
            if (this.TargetFactionOptions == 0) {
                x0 = this.TargetFactionOptions;
                goto L_21A3DC4;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.Refresh(this.TargetFactionOptions);
            L_21A3D54:
            if (this.CountSlider == 0) {
                x0 = this.CountSlider;
                goto L_21A3DC4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.CountSlider) + 0x418))(this.CountSlider, MEM64(MEM64(this.CountSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            local_c = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            t3 = System.Int32.ToString((sp + 12));
            if (this.CountSliderText == 0) {
                x0 = t3;
                goto L_21A3DC4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.CountSliderText) + 0x558))(this.CountSliderText, t3, MEM64(MEM64(this.CountSliderText) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21A3DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A3DC8 Offset: 0x21A3DC8
        private void CreateButtons()
        {
            if ((*(0x3B0C299) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0c000;
                x20 = this;
                goto L_21A3E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SpawnUnitTypeOptions.SpawnUnitWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SpawnUnitTypeOptions.SpawnUnitWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Button>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Button>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c__DisplayClass22_0.<CreateButtons>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c__DisplayClass22_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C299) = 1;
            x19 = 0x3b0c000;
            L_21A3E7C:
            if (this.buttons == 0) goto L_21A4240;
            MEM32(this.buttons + 0x18) = 0;
            MEM32(this.buttons + 0x1C) = (MEM32(this.buttons + 0x1C) + 1);
            if (MEM32(this.buttons + 0x18) < 1) {
                x2 = MEM32(this.buttons + 0x18);
                goto L_21A3EA8;
            }
            System.Array.Clear(MEM64(this.buttons + 0x10), 0, MEM32(this.buttons + 0x18));
            L_21A3EA8:
            if (this.buttonSpawnUnits == 0) {
                x0 = this.buttonSpawnUnits;
                goto L_21A4240;
            }
            System.Collections.Generic.Dictionary<object, SpawnUnitTypeOptions.SpawnUnitWrapper>.Clear(this.buttonSpawnUnits);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.ButtonsTransform, 1);
            t1 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.GetSpawnableUnitClasses(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21A4240;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SpawnUnitTypeOptions.SpawnUnitWrapper>);
                x19 = t1;
                goto L_21A3F18;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<SpawnUnitTypeOptions.SpawnUnitWrapper>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21A3F00:
            if (MEM64(x10 - 0x8) == x1) goto L_21A3F28;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A3F00;
            }
            L_21A3F18:
            il2cpp_helper_0xB00148(x19);
            goto L_21A3F34;
            L_21A3F28:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A3F34:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_21A4244;
            }
            x0 = t2;
            x19 = t2;
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>.Add()));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(UnityEngine.Events.UnityAction));
            x28 = &slot(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c__DisplayClass22_0.<CreateButtons>b__0()));
            L_21A3F70:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21A3FA0;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A3F88:
            if (MEM64(x10 - 0x8) == x1) goto L_21A3FB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A3F88;
            }
            L_21A3FA0:
            il2cpp_helper_0xB00148(x19);
            goto L_21A3FBC;
            L_21A3FB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A3FBC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21A4198;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c__DisplayClass22_0));
            if (x0 == 0) {
                x21 = x0;
                goto L_21A4220;
            }
            System.Object.ctor(x0);
            MEM64(x0 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), this);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<SpawnUnitTypeOptions.SpawnUnitWrapper>);
                x21 = x0;
                goto L_21A4038;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<SpawnUnitTypeOptions.SpawnUnitWrapper>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x21 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A4020:
            if (MEM64(x10 - 0x8) == x1) goto L_21A4048;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A4020;
            }
            L_21A4038:
            il2cpp_helper_0xB00148(x19);
            goto L_21A4054;
            L_21A4048:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A4054:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x10) = t4;
            MEM64((x21 + 0x10) + 0x8) = x1;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), 0);
            MEM64(x21 + 0x20) = MEM64(x21 + 0x10);
            IL2CPP_WRITE_BARRIER((x21 + 0x20), MEM64(x21 + 0x10));
            t5 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.CreateButtonForSpawnItem(this, MEM64(x21 + 0x10));
            if (this.buttons == 0) {
                x0 = this.buttons;
                goto L_21A4224;
            }
            MEM32(this.buttons + 0x1C) = (MEM32(this.buttons + 0x1C) + 1);
            if (MEM64(this.buttons + 0x10) == 0) {
                x0 = this.buttons;
                goto L_21A4228;
            }
            if (MEM64(this.buttons + 0x18) >= MEM32(MEM64(this.buttons + 0x10) + 0x18)) {
                x0 = this.buttons;
                x22 = t5;
                x9 = local_b0;
                goto L_21A40E8;
            }
            MEM32(this.buttons + 0x18) = (MEM64(this.buttons + 0x18) + 1);
            MEM64((MEM64(this.buttons + 0x10) + MEM64(this.buttons + 0x18)) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((MEM64(this.buttons + 0x10) + MEM64(this.buttons + 0x18)) + 0x20), t5);
            x22 = t5;
            goto L_21A40FC;
            L_21A40E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_21A40FC:
            if (this.buttonSpawnUnits == 0) {
                x0 = this.buttonSpawnUnits;
                goto L_21A422C;
            }
            System.Collections.Generic.Dictionary<object, SpawnUnitTypeOptions.SpawnUnitWrapper>.Add(this.buttonSpawnUnits, x22, MEM64(x21 + 0x10));
            if (x22 == 0) goto L_21A4230;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_21A4234;
            UnityEngine.Events.UnityAction.ctor(x0, x21, MEM64(x28));
            if (MEM64(x22 + 0xF8) == 0) goto L_21A4238;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(x22 + 0xF8), x0);
            t6 = UnityEngine.Component.get_gameObject(x22);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = t6;
                x22 = t6;
                goto L_21A4180;
            }
            t7 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.get_ShowCustomVariants(this);
            if (t6 != 0) {
                x1 = (t7 & 1);
                x22 = t6;
                goto L_21A4188;
            }
            x0 = t7;
            x1 = (t7 & 1);
            goto L_21A423C;
            L_21A4180:
            if (x22 == 0) {
                x1 = 1;
                goto L_21A423C;
            }
            x1 = 1;
            L_21A4188:
            UnityEngine.GameObject.SetActive(x22, x1);
            goto L_21A3F70;
            L_21A4198:
            x21 = 0;
            L_21A419C:
            if (x19 == 0) goto L_21A4200;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21A41D8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A41C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21A41E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A41C0;
            }
            L_21A41D8:
            il2cpp_helper_0xB00148(x19);
            goto L_21A41F4;
            L_21A41E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A41F4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A4200:
            if (x21 != 0) goto L_21A4248;
            return;
            L_21A4220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A422C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A423C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A4248:
            il2cpp_helper_0xAF5570(x21);
            goto L_21A429C;
            L_21A429C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21A42BC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x21 = MEM64(t9);
            goto L_21A419C;
            L_21A42BC:
            if (x19 == 0) {
                x21 = 0;
                goto L_21A4324;
            }
            x21 = 0;
            L_21A42C4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21A42FC;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A42E4:
            if (MEM64(x10 - 0x8) == x1) goto L_21A430C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A42E4;
            }
            L_21A42FC:
            il2cpp_helper_0xB00148(x19);
            goto L_21A4318;
            L_21A430C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A4318:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A4324:
            if (x21 != 0) goto L_21A4330;
            _Unwind_Resume(x20);
            L_21A4330:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_21A42C4;
            }
            x20 = x0;
            goto L_21A4324;
        }

        // RVA: 0x21A4D6C Offset: 0x21A4D6C
        private List<Unit> TrySpawnItem(SpawnUnitTypeOptions.SpawnUnitWrapper spawnUnitWrapper, out Faction spawnFaction)
        {
            if ((*(0x3B0C29A) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
                x2 = spawnFaction;
                x20 = x3;
                x22 = this;
                x23 = spawnFaction;
                x24 = spawnUnitWrapper;
                goto L_21A4E14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Could not spawn a fleet for this faction" /* string literal */);
            *(0x3B0C29A) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
            x20 = x3;
            L_21A4E14:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21A54D0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (this.TargetFactionOptions == 0) {
                x19 = x0;
                goto L_21A5318;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetOrCreateTargetFaction(this.TargetFactionOptions, t1);
            MEM64(x20) = t2;
            IL2CPP_WRITE_BARRIER(x20, t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A4E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A4E8C:
            if (*(0x3B067FB) != 0) goto L_21A4EB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A4EB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A4EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A4EC4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A531C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.Testing.Spawning.SpawnUtils.GetSpawnSectorPositionFromLocalUnit(t3, 0);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x25 = &slot(typeof(UnityEngine.Vector3));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0;
            L_21A4F0C:
            t4 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.get_SpawnUnitCount(this);
            if (x28 >= t4) goto L_21A50DC;
            if (local_b70d != 0) {
                x0 = t4;
                goto L_21A4F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x25);
            local_b70d = 1;
            L_21A4F34:
            if (spawnUnitWrapper == 0) goto L_21A5300;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f11 = this.Spacing;
                f12 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x40);
                f13 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x44);
                f14 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x3C);
                x26 = MEM64(spawnUnitWrapper + 0xC8);
                goto L_21A4F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f11 = this.Spacing;
            f12 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x40);
            f13 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x44);
            f14 = MEM32(MEM64(MEM64(x25) + 0xB8) + 0x3C);
            x26 = MEM64(spawnUnitWrapper + 0xC8);
            L_21A4F60:
            if (*(0x3B067FB) != 0) goto L_21A4F80;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B067FB) = 1;
            L_21A4F80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A4F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A4F94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A5304;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(spawnUnitWrapper + 0xE0) != 2) {
                x1 = t5;
                x2 = MEM64(x20);
                goto L_21A4FEC;
            }
            x1 = t5;
            x2 = MEM64(x20);
            x6 = (MEM32(spawnUnitWrapper + 0x38) != 0x400 ? 1 : 0);
            goto L_21A4FF0;
            L_21A4FEC:
            x6 = 1;
            L_21A4FF0:
            t6 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitAtSafePosition(x26, x1, x2, 0, 0, 0, x6, 0);
            if (spawnFaction == 0) {
                x0 = t6;
                x26 = t6;
                goto L_21A5024;
            }
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.InstallComponentsAddCargoAndRename(spawnFaction, t6);
            x26 = t6;
            goto L_21A504C;
            L_21A5024:
            if (x26 == 0) goto L_21A5310;
            if (MEM64(x26 + 0x88) == 0) {
                x0 = MEM64(x26 + 0x88);
                goto L_21A5314;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x26 + 0x88), 0);
            if (MEM64(x26 + 0x88) == 0) {
                x0 = MEM64(x26 + 0x88);
                goto L_21A530C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x26 + 0x88));
            L_21A504C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_21A505C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_21A505C:
            t7 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t7 & 1) == 0) goto L_21A50D4;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t7;
                goto L_21A5308;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<Unit>.Add());
                goto L_21A50BC;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x26;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x26);
            goto L_21A50D4;
            L_21A50BC:
            System.Collections.Generic.List<object>.AddWithResize(x19, x26);
            L_21A50D4:
            x28 = (x28 + 1);
            goto L_21A4F0C;
            L_21A50DC:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = this.CreateFleetToggle;
                goto L_21A50F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = this.CreateFleetToggle;
            L_21A50F0:
            t8 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t8 & 1) == 0) goto L_21A52D0;
            if (this.CreateFleetToggle == 0) {
                x0 = t8;
                goto L_21A5320;
            }
            if (MEM8(this.CreateFleetToggle + 0x118) == 0) goto L_21A52D0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_21A5128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x20);
            L_21A5128:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_21A52D0;
            if (MEM64(x20) == 0) {
                x0 = t9;
                goto L_21A5324;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x20) + 0x1A0);
                goto L_21A5158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(MEM64(x20) + 0x1A0);
            L_21A5158:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) {
                x0 = MEM64(x20);
                x25 = 0x3b06000;
                goto L_21A51C8;
            }
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_21A5328;
            }
            if (MEM64(MEM64(x20) + 0x1A0) == 0) {
                x0 = MEM64(x20);
                goto L_21A532C;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetFleetPrefab(MEM64(MEM64(x20) + 0x1A0));
            if (MEM64(x20) == 0) {
                x0 = t11;
                goto L_21A5334;
            }
            if (MEM64(MEM64(x20) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(x20) + 0x1A0);
                goto L_21A5338;
            }
            t12 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(MEM64(x20) + 0x1A0));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcPilotsForUnits(MEM64(MEM64(x20) + 0x1A0), t11, t12, x19);
            goto L_21A52D0;
            L_21A51C8:
            if (x0 == 0) goto L_21A5330;
            t13 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(x0);
            if ((t13 & 1) == 0) goto L_21A5270;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A51E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A51E8:
            if (*(0x3B067FB) != 0) goto L_21A520C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A520C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A5220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A5220:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A5340;
            }
            t14 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t14;
                goto L_21A5250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t14;
            L_21A5250:
            Pixelfactor.IP.UI.Screens.OrdersHelper.CreateFleetForUnits(x20, x19, 0);
            goto L_21A52D0;
            L_21A5270:
            if (MEM8(x25 + 0x7FC) != 0) goto L_21A5290;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A5290:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21A533C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Could not spawn a fleet for this faction" /* string literal */, 1, 0, 2, 0, 0x202);
            L_21A52D0:
            return x19;
            L_21A5300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5308:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A530C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5310:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A531C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A532C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A533C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21A53FC;
            L_21A53FC:
            if (x1 != 1) {
                x20 = x0;
                goto L_21A54FC;
            }
            t15 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t15;
                goto L_21A54D4;
            }
            t16 = __cxa_end_catch(x0);
            if (*(0x3B067FC) != 0) {
                x0 = t16;
                x20 = MEM64(t15);
                goto L_21A5458;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = MEM64(t15);
            L_21A5458:
            if (x20 == 0) goto L_21A54D0;
            t17 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x188))(x20, MEM64(MEM64(x20) + 0x190), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t17;
                goto L_21A54D0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t17, 1, 0, 2, 0, 0x202);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) goto L_21A54C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21A54C0:
            UnityEngine.Debug.LogException(x20);
            goto L_21A52D0;
            L_21A54D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A54D4:
            t18 = __cxa_allocate_exception(8);
            MEM64(t18) = MEM64(x20);
            t19 = __cxa_throw(t18);
            __cxa_end_catch(t19);
            x20 = t19;
            L_21A54FC:
            t20 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t20);
        }

        // RVA: 0x21A5508 Offset: 0x21A5508
        private string ValidateSpawnUnitClass(UnitClass unitClass, int count)
        {
            if ((*(0x3B0C29B) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = count;
                x2 = count;
                x20 = unitClass;
                goto L_21A557C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot spawn: too many units in sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot spawn Sector HQ as sector is already controlled" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build multiple of this station type" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot determine location to spawn" /* string literal */);
            *(0x3B0C29B) = 1;
            L_21A557C:
            if (unitClass == 0) goto L_21A5834;
            if (count < 2) goto L_21A55A4;
            if (MEM32(unitClass + 0xE0) != 2) goto L_21A55A4;
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeHelper.CanBuildMultiple(unitClass);
            if ((t1 & 1) == 0) goto L_21A56B8;
            L_21A55A4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A55BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A55BC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21A55DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21A55DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A55F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A55F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A5834;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_21A5624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            x24 = &slot(typeof(UnityEngine.Object));
            L_21A5624:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) goto L_21A56AC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A5648;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A5648:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21A5664;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21A5664:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A5678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A5678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A5834;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A5698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A5698:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) goto L_21A56D8;
            L_21A56AC:
            x8 = &slot("Cannot determine location to spawn" /* string literal */);
            goto L_21A56C0;
            L_21A56B8:
            x8 = &slot("Cannot build multiple of this station type" /* string literal */);
            L_21A56C0:
            x0 = MEM64(x8);
            L_21A56C4:
            return x0;
            L_21A56D8:
            if (MEM32(unitClass + 0x38) != 0x400) goto L_21A576C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A56F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A56F4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21A5710;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21A5710:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A5724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A5724:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A5834;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_21A5834;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x110);
                goto L_21A574C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0x110);
            L_21A574C:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_21A576C;
            x8 = &slot("Cannot spawn Sector HQ as sector is already controlled" /* string literal */);
            goto L_21A56C0;
            L_21A576C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A577C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A577C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_21A5798;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_21A5798:
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x0 = MEM64(x21);
                goto L_21A57B0;
            }
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            goto L_21A57DC;
            L_21A57B0:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_21A57DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_21A57DC:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A57EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_21A57EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A5834;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t6;
                goto L_21A5834;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.CanSpawnUnitsInSector(x22, t6, MEM32(unitClass + 0xE0), count);
            x0 = ((t7 & 1) != 0 ? 0 : "Cannot spawn: too many units in sector" /* string literal */);
            goto L_21A56C4;
            L_21A5834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A4AAC Offset: 0x21A4AAC
        private Button CreateButtonForSpawnItem(SpawnUnitTypeOptions.SpawnUnitWrapper spawnUnitWrapper)
        {
            local_10 = spawnUnitWrapper;
            local_18 = x2;
            if ((*(0x3B0C29C) & 1) != 0) {
                x1 = spawnUnitWrapper;
                x19 = spawnUnitWrapper;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21A4B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<LayoutElement>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<Image>()));
            IL2CPP_RUNTIME_CLASS_INIT("{0}\n<size=75%>ID: {1}" /* string literal */);
            *(0x3B0C29C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21A4B30:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ButtonPrefab;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
                goto L_21A4B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ButtonPrefab;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
            L_21A4B4C:
            t1 = UnityEngine.Object.Instantiate<object>(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_21A4D68;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21A4D68;
            }
            UnityEngine.Transform.SetParent(t2, this.ButtonsTransform);
            t3 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x20 = t1;
                x22 = t3;
                goto L_21A4BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = t1;
            x22 = t3;
            L_21A4BA8:
            if (x22 == 0) goto L_21A4D68;
            UnityEngine.Transform.set_localScale(x22, 0);
            t4 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.SpawnUnitWrapper.GetClassAndSeriesName((sp + 0x10));
            if (spawnUnitWrapper == 0) {
                x0 = t4;
                goto L_21A4D68;
            }
            local_c = MEM32(spawnUnitWrapper + 0xC4);
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format("{0}\n<size=75%>ID: {1}" /* string literal */, t4, x0);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x20, t5);
            t6 = UnityEngine.Component.GetComponent<object>(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_21A4D68;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x378))(t6, MEM64(MEM64(t6) + 0x380), x2, x3, x4, x5, x6, x7);
            t8 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x328))(t6, MEM64(MEM64(t6) + 0x330), x2, x3, x4, x5, x6, x7);
            if (f0 <= this.PreferredButtonSize) {
                x22 = t6;
                goto L_21A4C94;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x338))(t6, MEM64(MEM64(t6) + 0x340), x2, x3, x4, x5, x6, x7);
            x22 = t6;
            L_21A4C94:
            t10 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x398))(x22, MEM64(MEM64(x22) + 0x3A0), x2, x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x348))(x22, MEM64(MEM64(x22) + 0x350), x2, x3, x4, x5, x6, x7);
            if (f0 <= MEM32(this + 0x5C)) {
                x24 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<Image>()));
                goto L_21A4CEC;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x358))(x22, MEM64(MEM64(x22) + 0x360), x2, x3, x4, x5, x6, x7);
            x24 = &slot(methodof(Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<Image>()));
            L_21A4CEC:
            t13 = UnityEngine.Component.get_transform(x20);
            t14 = Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<object>(t13);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t14;
                goto L_21A4D18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t14;
            L_21A4D18:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_21A4D4C;
            t16 = Pixelfactor.IP.Engine.UnitClass.GetIconSprite(spawnUnitWrapper);
            if (x21 == 0) {
                x0 = t16;
                goto L_21A4D68;
            }
            UnityEngine.UI.Image.set_sprite(x21, t16);
            L_21A4D4C:
            return x20;
            L_21A4D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A4348 Offset: 0x21A4348
        private IEnumerable<SpawnUnitTypeOptions.SpawnUnitWrapper> GetSpawnableUnitClasses()
        {
            if ((*(0x3B0C29D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A4474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<SpawnUnitTypeOptions.SpawnUnitWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<UnitClass, SpawnUnitTypeOptions.SpawnUnitWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<SpawnUnitTypeOptions.SpawnUnitWrapper, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, SpawnUnitTypeOptions.SpawnUnitWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SpawnUnitTypeOptions.SpawnUnitWrapper>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<GetSpawnableUnitClasses>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
            *(0x3B0C29D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A4474:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A4488;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A4488:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21A44A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21A44A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A44BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A44BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A49CC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                goto L_21A49CC;
            }
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<GetSpawnableUnitClasses>b__26_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618), x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c);
                goto L_21A4538;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c);
            L_21A4538:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_21A45A4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<UnitClass, SpawnUnitTypeOptions.SpawnUnitWrapper>));
                goto L_21A4560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<UnitClass, SpawnUnitTypeOptions.SpawnUnitWrapper>));
            x8 = MEM64(x23);
            L_21A4560:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21A49CC;
            System.Func<object, SpawnUnitTypeOptions.SpawnUnitWrapper>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21A45A4:
            t2 = System.Linq.Enumerable.Select<object, SpawnUnitTypeOptions.SpawnUnitWrapper>(x20, x21);
            t3 = System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>(t2);
            if ((this.UnitTypeFilter - 1) > 1) {
                x19 = t3;
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>()));
                goto L_21A4864;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x19 = t3;
                x20 = (this.UnitTypeFilter != 1 ? 1 : 0);
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>()));
                goto L_21A4600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x19 = t3;
            x20 = (this.UnitTypeFilter != 1 ? 1 : 0);
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>()));
            L_21A4600:
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariants(x20, 1);
            if (t4 == 0) {
                x0 = t4;
                goto L_21A49CC;
            }
            if (MEM16(MEM64(t4) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
                x20 = t4;
                goto L_21A4650;
            }
            x0 = t4;
            x1 = typeof(System.Collections.Generic.IEnumerable<CustomUnitVariant>);
            x10 = (MEM64(MEM64(t4) + 0xB0) + 8);
            x20 = t4;
            x8 = MEM64(t4);
            x9 = MEM16(MEM64(t4) + 0x12A);
            L_21A4638:
            if (MEM64(x10 - 0x8) == x1) goto L_21A4660;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A4638;
            }
            L_21A4650:
            il2cpp_helper_0xB00148(x20);
            goto L_21A466C;
            L_21A4660:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A466C:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                x20 = t5;
                x25 = &slot(typeof(System.IDisposable));
                goto L_21A49D0;
            }
            x0 = t5;
            x20 = t5;
            x21 = (sp + 8);
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<CustomUnitVariant>));
            x28 = &slot(methodof(System.Collections.Generic.List<SpawnUnitTypeOptions.SpawnUnitWrapper>.Add()));
            L_21A46A8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21A46D8;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A46C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21A46E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A46C0;
            }
            L_21A46D8:
            il2cpp_helper_0xB00148(x20);
            goto L_21A46F4;
            L_21A46E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A46F4:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21A47F0;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_21A4734;
            }
            x0 = t6;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A471C:
            if (MEM64(x10 - 0x8) == x1) goto L_21A4744;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A471C;
            }
            L_21A4734:
            il2cpp_helper_0xB00148(x20);
            goto L_21A4750;
            L_21A4744:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A4750:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            local_0 = 0;
            local_8 = 0;
            if (t7 == 0) {
                x0 = t7;
                goto L_21A49C0;
            }
            local_0 = MEM64(t7 + 0x20);
            IL2CPP_WRITE_BARRIER(sp, MEM64(t7 + 0x20));
            local_8 = t7;
            IL2CPP_WRITE_BARRIER(x21, t7);
            if (x19 == 0) goto L_21A49C4;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x1 = MEM64(t7 + 0x20);
                x2 = t7;
                goto L_21A49C8;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = MEM64(t7 + 0x20);
                x2 = t7;
                x9 = MEM64(x28);
                goto L_21A47D8;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM64(t7 + 0x20);
            MEM64(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) + 0x8) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), 0);
            goto L_21A46A8;
            L_21A47D8:
            System.Collections.Generic.List<SpawnUnitTypeOptions.SpawnUnitWrapper>.AddWithResize(x19, x1);
            goto L_21A46A8;
            L_21A47F0:
            if (x20 == 0) {
                x21 = 0;
                x22 = 3;
                goto L_21A4854;
            }
            x21 = 0;
            x22 = 3;
            L_21A47FC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21A482C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A4814:
            if (MEM64(x10 - 0x8) == x1) goto L_21A483C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A4814;
            }
            L_21A482C:
            il2cpp_helper_0xB00148(x20);
            goto L_21A4848;
            L_21A483C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A4848:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_21A4854:
            if (x21 != 0) goto L_21A49D4;
            if (x22 == 3) goto L_21A4864;
            if (x22 != 0) goto L_21A49A0;
            L_21A4864:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x8 = MEM64(x23);
                goto L_21A487C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x8 = MEM64(x23);
            L_21A487C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                x22 = &slot(typeof(System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>));
                goto L_21A48E8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                x22 = &slot(typeof(System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>));
                goto L_21A48A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            x22 = &slot(typeof(System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>));
            x8 = MEM64(x23);
            L_21A48A4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_21A49CC;
            }
            System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_21A48E8:
            t9 = System.Linq.Enumerable.OrderBy<SpawnUnitTypeOptions.SpawnUnitWrapper, int>(x19, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t9;
                x8 = MEM64(x23);
                goto L_21A491C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t9;
            x8 = MEM64(x23);
            L_21A491C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_21A4980;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_21A493C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x18);
            x8 = MEM64(x23);
            L_21A493C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x21 = MEM64(MEM64(x8 + 0xB8));
                goto L_21A49CC;
            }
            System.Func<SpawnUnitTypeOptions.SpawnUnitWrapper, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.<>c.<GetSpawnableUnitClasses>b__26_3()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_21A4980:
            t10 = System.Linq.Enumerable.ThenBy<SpawnUnitTypeOptions.SpawnUnitWrapper, int>(x19, x20);
            t11 = System.Linq.Enumerable.ToList<SpawnUnitTypeOptions.SpawnUnitWrapper>(t10);
            x0 = t11;
            L_21A49A0:
            return x0;
            L_21A49C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A49C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A49C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A49CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A49D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A49D4:
            il2cpp_helper_0xAF5570(x21);
            goto L_21A49F8;
            L_21A49F8:
            if (x1 != 1) {
                x22 = x0;
                goto L_21A4A20;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            if (x20 != 0) {
                x0 = t13;
                x21 = MEM64(t12);
                x22 = 0;
                goto L_21A47FC;
            }
            x0 = t13;
            x21 = MEM64(t12);
            x22 = 0;
            goto L_21A4854;
            L_21A4A20:
            if (x20 == 0) {
                x21 = 0;
                goto L_21A4A80;
            }
            x21 = 0;
            L_21A4A28:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21A4A58;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A4A40:
            if (MEM64(x10 - 0x8) == x1) goto L_21A4A68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A4A40;
            }
            L_21A4A58:
            il2cpp_helper_0xB00148(x20);
            goto L_21A4A74;
            L_21A4A68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A4A74:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A4A80:
            if (x21 != 0) goto L_21A4A8C;
            _Unwind_Resume(x22);
            L_21A4A8C:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_21A4A28;
            }
            x22 = x0;
            goto L_21A4A80;
        }

        // RVA: 0x21A5870 Offset: 0x21A5870
        public void .ctor()
        {
            if ((*(0x3B0C29E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Button>));
                goto L_21A58C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Button>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Button>));
            *(0x3B0C29E) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Button>));
            L_21A58C8:
            this.UnitTypeFilter = 0x4220;
            this.PreferredButtonSize = *(0x2B45400);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21A595C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.buttons = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>));
            if (x0 == 0) goto L_21A595C;
            System.Collections.Generic.Dictionary<object, SpawnUnitTypeOptions.SpawnUnitWrapper>.ctor(x0);
            this.buttonSpawnUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21A595C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A5960 Offset: 0x21A5960
        private void <Awake>b__17_0(float value)
        {
            local_c = 0;
            if (this.CountSlider == 0) {
                x0 = this.CountSlider;
                x1 = value;
                goto L_21A59DC;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CountSlider) + 0x418))(this.CountSlider, MEM64(MEM64(this.CountSlider) + 0x420), x2, x3, x4, x5, x6, x7);
            local_c = (f0 == 0x7f800000 ? -0x80000000 : ((int)(f0)));
            t2 = System.Int32.ToString((sp + 12));
            if (this.CountSliderText == 0) {
                x0 = t2;
                goto L_21A59DC;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CountSliderText) + 0x558))(this.CountSliderText, t2, MEM64(MEM64(this.CountSliderText) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21A59DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A59E0 Offset: 0x21A59E0
        private void <Awake>b__17_1()
        {
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A5A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A5A0C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21A5A44;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowManageCustomUnitVariantsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), (this.UnitTypeFilter != 1 ? 1 : 0)); // tail call
            return;
            L_21A5A44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A5A48 Offset: 0x21A5A48
        private void <Awake>b__17_2(bool value)
        {
            if ((*(0x3B0C29F) & 1) != 0) {
                x1 = value;
                x19 = this;
                goto L_21A5AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Button>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Button>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Button>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Button>.GetEnumerator()));
            *(0x3B0C29F) = 1;
            L_21A5AB0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.buttons == 0) {
                x0 = this.buttons;
                goto L_21A5B9C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.buttons);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Button>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Button>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<Button, SpawnUnitTypeOptions.SpawnUnitWrapper>.get_Item()));
            L_21A5AFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21A5B6C;
            }
            if (this.buttonSpawnUnits == 0) {
                x0 = this.buttonSpawnUnits;
                goto L_21A5B94;
            }
            t3 = System.Collections.Generic.Dictionary<object, SpawnUnitTypeOptions.SpawnUnitWrapper>.get_Item(this.buttonSpawnUnits, 0x3b0c000);
            if (0x3b0c000 == 0) {
                x0 = t3;
                goto L_21A5B98;
            }
            t4 = UnityEngine.Component.get_gameObject(0x3b0c000);
            if (x1 == 0) {
                x0 = t4;
                x20 = t4;
                goto L_21A5B54;
            }
            t5 = Pixelfactor.IP.UI.Screens.Test.SpawnUnitTypeOptions.get_ShowCustomVariants(this);
            if (t4 != 0) {
                x1 = (t5 & 1);
                x20 = t4;
                goto L_21A5B5C;
            }
            x0 = t5;
            x1 = (t5 & 1);
            goto L_21A5B90;
            L_21A5B54:
            if (x20 == 0) {
                x1 = 1;
                goto L_21A5B90;
            }
            x1 = 1;
            L_21A5B5C:
            UnityEngine.GameObject.SetActive(x20, x1);
            goto L_21A5AFC;
            L_21A5B6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21A5B78:
            return;
            L_21A5B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5B98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A5B9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21A5BBC;
            L_21A5BBC:
            if (x1 != 1) goto L_21A5BE8;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_21A5B78;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_21A5BE8:
            x19 = 0;
            x20 = x0;
            goto L_21A5BF8;
            L_21A5BF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_21A5C10;
            _Unwind_Resume(x20);
            L_21A5C10:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21A5C1C Offset: 0x21A5C1C
        private bool <GetSpawnableUnitClasses>b__26_0(UnitClass e)
        {
            if (e == 0) {
                x0 = this;
                x1 = e;
                goto L_21A5C98;
            }
            if (MEM8(e + 0xA8) == 0) {
                x8 = MEM8(e + 0xA8);
                goto L_21A5C38;
            }
            if (MEM8(e + 0xA9) == 0) goto L_21A5C44;
            L_21A5C34:
            x8 = 0;
            L_21A5C38:
            return (x8 & 1);
            L_21A5C44:
            if (MEM32(e + 0xE0) != MEM32(x0 + 0x30)) {
                x8 = MEM32(e + 0xE0);
                x9 = MEM32(x0 + 0x30);
                goto L_21A5C64;
            }
            if (MEM32(e + 0xE0) == 1) goto L_21A5C84;
            x8 = 1;
            goto L_21A5C38;
            L_21A5C64:
            if (x8 != 1) {
                x8 = 0;
                goto L_21A5C38;
            }
            if (x9 != 2) {
                x8 = 0;
                goto L_21A5C38;
            }
            if (MEM32(e + 0xA0) != 1) goto L_21A5C34;
            L_21A5C84:
            t1 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(e);
            x0 = t1;
            x8 = (t1 ^ 1);
            goto L_21A5C38;
            L_21A5C98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
