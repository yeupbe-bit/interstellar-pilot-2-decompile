// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 481
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class UpgradeUnitOptions : MonoBehaviour
    {
        // ---- Fields ----
        public TargetUnitOptions TargetUnitOptions; // 0x18
        public Button CustomUpgradeButton; // 0x20
        public Button ButtonPrefab; // 0x28
        public Transform UpgradeButtonsRoot; // 0x30
        public Toggle AutoAddAmmoToggle; // 0x38
        public CanvasGroup OptionsCanvasGroup; // 0x40
        public Vector2 PreferredButtonSize; // 0x48

        // ---- Methods ----

        // RVA: 0x21A928C Offset: 0x21A928C
        private void Awake()
        {
            if ((*(0x3B0C2CB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A93D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<LayoutElement>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Component, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<Image>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<Awake>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<Awake>b__7_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c__DisplayClass7_0.<Awake>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c__DisplayClass7_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.CustomUpgradeButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.TargetUnitOptions_OptionChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.TargetUnitOptions_SetupSectorMap()));
            *(0x3B0C2CB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A93D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21A93E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21A93E8:
            if (*(0x3B067FB) != 0) goto L_21A9408;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A9408:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21A941C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21A941C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A9A9C;
            if (MEM32(local_b0 + 0xE0) != 0) {
                x0 = local_b0;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0);
                goto L_21A9448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x0 = local_b0;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0);
            L_21A9448:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21A94B0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ComponentClass, bool>));
                goto L_21A946C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = local_b0;
            x21 = &slot(typeof(System.Func<ComponentClass, bool>));
            L_21A946C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_21A9A9C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<Awake>b__7_0()));
            MEM64(MEM64(local_b0 + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(local_b0 + 0xB8) + 0x8), x0);
            x21 = x0;
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_21A94B0:
            t1 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_21A9A9C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
                x20 = t1;
                goto L_21A9508;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21A94F0:
            if (MEM64(x10 - 0x8) == x1) goto L_21A9518;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A94F0;
            }
            L_21A9508:
            il2cpp_helper_0xB00148(x20);
            goto L_21A9524;
            L_21A9518:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A9524:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                goto L_21A9AA0;
            }
            x0 = t2;
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 0x3b07000;
            L_21A954C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.Collections.IEnumerator);
                goto L_21A9584;
            }
            x1 = typeof(System.Collections.IEnumerator);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A956C:
            if (MEM64(x10 - 0x8) == x1) goto L_21A9594;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A956C;
            }
            L_21A9584:
            il2cpp_helper_0xB00148(x20);
            goto L_21A95A0;
            L_21A9594:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A95A0:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21A991C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c__DisplayClass7_0));
            if (x0 == 0) goto L_21A9A70;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<ComponentClass>);
                x24 = x0;
                goto L_21A961C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<ComponentClass>);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x24 = x0;
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A9604:
            if (MEM64(x10 - 0x8) == x1) goto L_21A962C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A9604;
            }
            L_21A961C:
            il2cpp_helper_0xB00148(x20);
            goto L_21A9638;
            L_21A962C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A9638:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x24 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x24 + 0x10), t4);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = (x24 + 0x10);
                x23 = this.ButtonPrefab;
                goto L_21A966C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = (x24 + 0x10);
            x23 = this.ButtonPrefab;
            L_21A966C:
            t5 = UnityEngine.Object.Instantiate<object>(x23);
            if (t5 == 0) {
                x0 = t5;
                goto L_21A9A74;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_21A9A78;
            }
            UnityEngine.Transform.SetParent(t6, this.UpgradeButtonsRoot);
            t7 = UnityEngine.Component.get_transform(t5);
            if (MEM8(x28 + 0xB17) != 0) {
                x0 = t7;
                x23 = t5;
                x25 = t7;
                goto L_21A96CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB17) = 1;
            x23 = t5;
            x25 = t7;
            L_21A96CC:
            if (x25 == 0) goto L_21A9A7C;
            UnityEngine.Transform.set_localScale(x25, 0);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21A9A80;
            UnityEngine.Events.UnityAction.ctor(x0, x24, methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c__DisplayClass7_0.<Awake>b__1()));
            if (MEM64(x23 + 0xF8) == 0) goto L_21A9A84;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(x23 + 0xF8), x0);
            if (MEM64(x22) == 0) goto L_21A9A88;
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x23, MEM64(MEM64(x22) + 0x78));
            t8 = UnityEngine.Component.GetComponent<object>(x23);
            t9 = UnityEngine.Object.op_Inequality(t8, 0);
            if ((t9 & 1) == 0) goto L_21A981C;
            if (t8 == 0) {
                x0 = t9;
                goto L_21A9A8C;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x378))(t8, MEM64(MEM64(t8) + 0x380), x2, x3, x4, x5, x6, x7);
            t11 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x328))(t8, MEM64(MEM64(t8) + 0x330), x2, x3, x4, x5, x6, x7);
            if (f0 <= this.PreferredButtonSize) {
                x24 = t8;
                goto L_21A97CC;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x338))(t8, MEM64(MEM64(t8) + 0x340), x2, x3, x4, x5, x6, x7);
            x24 = t8;
            L_21A97CC:
            t13 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x398))(x24, MEM64(MEM64(x24) + 0x3A0), x2, x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x348))(x24, MEM64(MEM64(x24) + 0x350), x2, x3, x4, x5, x6, x7);
            if (f0 <= MEM32(this + 0x4C)) goto L_21A981C;
            t15 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x358))(x24, MEM64(MEM64(x24) + 0x360), x2, x3, x4, x5, x6, x7);
            L_21A981C:
            t16 = UnityEngine.Component.get_transform(x23);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x23 = t16;
                x8 = local_b0;
                goto L_21A9844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x23 = t16;
            x8 = local_b0;
            L_21A9844:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x24 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21A98B4;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_21A9864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = local_b0;
            L_21A9864:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Component, bool>));
            if (x0 == 0) goto L_21A9A98;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<Awake>b__7_2()));
            MEM64(MEM64(local_b0 + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(local_b0 + 0xB8) + 0x10), x0);
            x24 = x0;
            L_21A98B4:
            t17 = Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<object>(x23, x24);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = t17;
                goto L_21A98E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = t17;
            L_21A98E0:
            t18 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_21A954C;
            }
            if (MEM64(x22) == 0) {
                x0 = MEM64(x22);
                goto L_21A9A90;
            }
            t19 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetIconSprite(MEM64(x22));
            if (x23 == 0) {
                x0 = t19;
                x1 = t19;
                goto L_21A9A94;
            }
            UnityEngine.UI.Image.set_sprite(x23, t19);
            goto L_21A954C;
            L_21A991C:
            x22 = 0;
            L_21A9920:
            if (x20 == 0) goto L_21A9984;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21A995C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A9944:
            if (MEM64(x10 - 0x8) == x1) goto L_21A996C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A9944;
            }
            L_21A995C:
            il2cpp_helper_0xB00148(x20);
            goto L_21A9978;
            L_21A996C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A9978:
            t20 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t20;
            L_21A9984:
            if (x22 != 0) goto L_21A9AA4;
            if (this.CustomUpgradeButton == 0) goto L_21A9A9C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) {
                x20 = MEM64(this.CustomUpgradeButton + 0xF8);
                goto L_21A9A9C;
            }
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.CustomUpgradeButtonClick()));
            if (MEM64(this.CustomUpgradeButton + 0xF8) == 0) {
                x20 = MEM64(this.CustomUpgradeButton + 0xF8);
                goto L_21A9A9C;
            }
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CustomUpgradeButton + 0xF8), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
            if (x0 == 0) {
                x20 = this.TargetUnitOptions;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
                goto L_21A9A9C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.TargetUnitOptions_SetupSectorMap()));
            if (this.TargetUnitOptions == 0) {
                x20 = this.TargetUnitOptions;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.SetupSectorMapHandler));
                goto L_21A9A9C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_SetupSectorMap(this.TargetUnitOptions, x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
            if (x0 == 0) {
                x20 = this.TargetUnitOptions;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
                goto L_21A9A9C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.TargetUnitOptions_OptionChanged()));
            if (this.TargetUnitOptions == 0) {
                x20 = this.TargetUnitOptions;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.OptionChangedHandler));
                goto L_21A9A9C;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.add_OptionChanged(this.TargetUnitOptions, x0); // tail call
            return;
            L_21A9A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9AA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A9AA4:
            il2cpp_helper_0xAF5570(x22);
            goto L_21A9B48;
            L_21A9B48:
            if (x1 != 1) {
                x21 = x0;
                goto L_21A9B68;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            x0 = t22;
            x22 = MEM64(t21);
            goto L_21A9920;
            L_21A9B68:
            if (x20 == 0) {
                x22 = 0;
                goto L_21A9BD0;
            }
            x22 = 0;
            L_21A9B70:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21A9BA8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21A9B90:
            if (MEM64(x10 - 0x8) == x1) goto L_21A9BB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A9B90;
            }
            L_21A9BA8:
            il2cpp_helper_0xB00148(x20);
            goto L_21A9BC4;
            L_21A9BB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A9BC4:
            t23 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A9BD0:
            if (x22 != 0) goto L_21A9BDC;
            _Unwind_Resume(x21);
            L_21A9BDC:
            il2cpp_helper_0xAF5570(x22);
            if (x20 != 0) {
                x21 = x0;
                goto L_21A9B70;
            }
            x21 = x0;
            goto L_21A9BD0;
        }

        // RVA: 0x21A9BFC Offset: 0x21A9BFC
        private void OnEnable()
        {
        }

        // RVA: 0x21A9CB0 Offset: 0x21A9CB0
        private void TargetUnitOptions_OptionChanged(TargetUnitOptions sender)
        {
            Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21A9CB4 Offset: 0x21A9CB4
        private void TargetUnitOptions_SetupSectorMap(TargetUnitOptions sender, SectorMapScreen sectorMap)
        {
            if ((*(0x3B0C2CC) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = sectorMap;
                x2 = sectorMap;
                goto L_21A9D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorMapSelectionItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__10_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            *(0x3B0C2CC) = 1;
            L_21A9D14:
            if (sectorMap == 0) goto L_21A9E64;
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21A9E64;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c);
                x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
                goto L_21A9D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c);
            x20 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            L_21A9D40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_21A9DA8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_21A9D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_21A9D64:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21A9E64;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__10_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_21A9DA8:
            if (x20 == 0) goto L_21A9E64;
            MEM64(x20 + 0xD0) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0xD0), x21);
            if (MEM64(sectorMap + 0xB8) == 0) goto L_21A9E64;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x19 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
                goto L_21A9DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x19 = MEM64(MEM64(sectorMap + 0xB8) + 0x58);
            L_21A9DDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_21A9E44;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
                goto L_21A9E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<SectorMapSelectionItem, bool>));
            L_21A9E00:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21A9E64;
            System.Func<SectorMapSelectionItem, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<TargetUnitOptions_SetupSectorMap>b__10_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_21A9E44:
            if (x19 == 0) goto L_21A9E64;
            MEM64(x19 + 0xE0) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0xE0), x20); // tail call
            return;
            L_21A9E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A9E68 Offset: 0x21A9E68
        private void CustomUpgradeButtonClick()
        {
            if ((*(0x3B0C2CD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A9EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<ComponentTradeScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<CustomUpgradeButtonClick>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            *(0x3B0C2CD) = 1;
            L_21A9EBC:
            if (this.TargetUnitOptions == 0) goto L_21AA030;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21A9EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21A9EF8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_21AA020;
            if (x19 == 0) {
                x0 = t3;
                goto L_21AA030;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(x19 + 0x88);
                goto L_21A9F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(x19 + 0x88);
            L_21A9F24:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21AA020;
            if (*(0x3B067FC) != 0) {
                x0 = t4;
                goto L_21A9F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21A9F58:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_21AA030;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c);
                x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
                goto L_21A9F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c);
            x20 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c));
            L_21A9F90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_21A9FF8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Action<ComponentTradeScreen>));
                goto L_21A9FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Action<ComponentTradeScreen>));
            L_21A9FB4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21AA030;
            System.Action<object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<>c.<CustomUpgradeButtonClick>b__11_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x21 = x0;
            L_21A9FF8:
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowEquipmentTradeScreen(x20, x19, 0, 0, x21); // tail call
            return;
            L_21AA020:
            return;
            L_21AA030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A9C00 Offset: 0x21A9C00
        private void Refresh()
        {
            if ((*(0x3B0C2CE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21A9C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C2CE) = 1;
            L_21A9C30:
            if (this.TargetUnitOptions == 0) goto L_21A9CAC;
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.OptionsCanvasGroup;
                x21 = t2;
                goto L_21A9C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.OptionsCanvasGroup;
            x21 = t2;
            L_21A9C70:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t3;
                goto L_21A9CAC;
            }
            UnityEngine.CanvasGroup.set_interactable(x20, (t3 & 1));
            if (this.TargetUnitOptions == 0) {
                x0 = this.TargetUnitOptions;
                goto L_21A9CAC;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.Refresh(this.TargetUnitOptions); // tail call
            return;
            L_21A9CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AA034 Offset: 0x21AA034
        private void UpgradeUnit(ComponentClass componentClass)
        {
            if ((*(0x3B0C2CF) & 1) != 0) {
                x0 = this;
                x1 = componentClass;
                x20 = componentClass;
                x21 = this;
                goto L_21AA108;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            IL2CPP_RUNTIME_CLASS_INIT("No compatible bays were found to upgrade" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} bays were upgraded" /* string literal */);
            *(0x3B0C2CF) = 1;
            L_21AA108:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.TargetUnitOptions == 0) {
                x19 = this.TargetUnitOptions;
                goto L_21AA5CC;
            }
            t1 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.get_TargetUnitType(this.TargetUnitOptions);
            t2 = Pixelfactor.IP.UI.Screens.Test.TargetUnitOptions.GetTargetUnit(this.TargetUnitOptions, t1);
            t3 = Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.FindBaysForComponentClass(t2, t2, componentClass);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_21AA5D0;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBay>);
                x19 = t3;
                x22 = t2;
                goto L_21AA17C;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBay>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x19 = t3;
            x22 = t2;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_21AA164:
            if (MEM64(x10 - 0x8) == x1) goto L_21AA18C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21AA164;
            }
            L_21AA17C:
            il2cpp_helper_0xB00148(x19);
            goto L_21AA198;
            L_21AA18C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21AA198:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                goto L_21AA5D4;
            }
            x0 = t4;
            x19 = t4;
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<ComponentBay>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            x28 = 0;
            L_21AA1D8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21AA208;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21AA1F0:
            if (MEM64(x10 - 0x8) == x1) goto L_21AA218;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21AA1F0;
            }
            L_21AA208:
            il2cpp_helper_0xB00148(x19);
            goto L_21AA224;
            L_21AA218:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21AA224:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21AA3F8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21AA264;
            }
            x0 = t5;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21AA24C:
            if (MEM64(x10 - 0x8) == x1) goto L_21AA274;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21AA24C;
            }
            L_21AA264:
            il2cpp_helper_0xB00148(x19);
            goto L_21AA280;
            L_21AA274:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21AA280:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_21AA5AC;
            }
            t7 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.InstallComponent(t6, componentClass);
            if (t7 == 0) {
                x0 = t7;
                goto L_21AA5B0;
            }
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.RechargeFull(t7);
            if (componentClass == 0) {
                x28 = (x28 + 1);
                goto L_21AA1D8;
            }
            if (MEM8(MEM64(componentClass) + 0x12C) < MEM8(MEM64(x27) + 0x12C)) {
                x28 = (x28 + 1);
                goto L_21AA1D8;
            }
            if (MEM64((MEM64(MEM64(componentClass) + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) {
                x28 = (x28 + 1);
                goto L_21AA1D8;
            }
            if (MEM8(componentClass + 0x9C) == 0) {
                x28 = (x28 + 1);
                goto L_21AA1D8;
            }
            if (this.AutoAddAmmoToggle == 0) goto L_21AA5B4;
            if (MEM8(this.AutoAddAmmoToggle + 0x118) == 0) {
                x28 = (x28 + 1);
                goto L_21AA1D8;
            }
            if (MEM8(MEM64(componentClass) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_21AA5B8;
            }
            if (MEM64((MEM64(MEM64(componentClass) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass)) {
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_21AA5B8;
            }
            if (MEM64(componentClass + 0x108) == 0) {
                x0 = MEM64(componentClass + 0x108);
                x1 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass);
                goto L_21AA5C0;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(componentClass + 0x108));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t8;
            x28 = (x28 + 1);
            L_21AA340:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_21AA380;
            }
            if (x22 == 0) {
                x0 = t9;
                goto L_21AA3A0;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = t9;
                goto L_21AA3A8;
            }
            if (local_28 == 0) {
                x0 = t9;
                goto L_21AA3B0;
            }
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_21AA3B8;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.AddToCargoIfFits(MEM64(MEM64(x22 + 0x88) + 0xC8), MEM64(local_28 + 0x38), MEM32(local_28 + 0x58));
            x0 = t10;
            goto L_21AA340;
            L_21AA380:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (0 == 0) {
                x24 = 0;
                goto L_21AA1D8;
            }
            x24 = 0;
            goto L_21AA5C4;
            L_21AA3A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21AA5B4;
            L_21AA3A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21AA5AC;
            L_21AA3B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21AA5B4;
            L_21AA3B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21AA5B4;
            L_21AA3F8:
            x20 = 0;
            x21 = 6;
            L_21AA400:
            if (x19 == 0) {
                x22 = 0x3b06000;
                goto L_21AA468;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x22 = 0x3b06000;
                goto L_21AA440;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = 0x3b06000;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21AA428:
            if (MEM64(x10 - 0x8) == x1) goto L_21AA450;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21AA428;
            }
            L_21AA440:
            il2cpp_helper_0xB00148(x19);
            goto L_21AA45C;
            L_21AA450:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21AA45C:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21AA468:
            if (x20 != 0) goto L_21AA5D8;
            if (x21 == 6) goto L_21AA478;
            if (x21 != 0) goto L_21AA564;
            L_21AA478:
            if (x28 < 1) {
                x8 = MEM8(x22 + 0x7FC);
                goto L_21AA50C;
            }
            if (MEM8(x22 + 0x7FC) != 0) goto L_21AA49C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_21AA49C:
            local_18 = x28;
            il2cpp_helper_0xB0EA88(typeof(int));
            t12 = System.String.Format("{0} bays were upgraded" /* string literal */, x0);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t12;
                x1 = t12;
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21AA5E0;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t12, 1, 0, 3, 0, 0x202);
            goto L_21AA564;
            L_21AA50C:
            if (x8 != 0) goto L_21AA524;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x22 + 0x7FC) = 1;
            L_21AA524:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21AA5E4;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "No compatible bays were found to upgrade" /* string literal */, 1, 0, 5, 0, 0x202);
            L_21AA564:
            return;
            L_21AA5AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5B8:
            il2cpp_helper_0xB0EE7C(x20);
            L_21AA5C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5C4:
            il2cpp_helper_0xAF5570(x24);
            L_21AA5CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5D8:
            il2cpp_helper_0xAF5570(x20);
            L_21AA5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            local_10 = x0;
            x28 = 0;
            goto L_21AA654;
            L_21AA654:
            if (x1 != 1) goto L_21AA674;
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            x0 = t14;
            x20 = MEM64(t13);
            x21 = 0;
            goto L_21AA400;
            L_21AA674:
            if (x19 == 0) {
                x20 = 0;
                x21 = x1;
                goto L_21AA6E0;
            }
            x20 = 0;
            x21 = x1;
            L_21AA680:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21AA6B8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21AA6A0:
            if (MEM64(x10 - 0x8) == x1) goto L_21AA6C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21AA6A0;
            }
            L_21AA6B8:
            il2cpp_helper_0xB00148(x19);
            goto L_21AA6D4;
            L_21AA6C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21AA6D4:
            t15 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21AA6E0:
            if (x20 != 0) goto L_21AA7BC;
            if (x21 != 1) goto L_21AA7DC;
            t16 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t16;
                goto L_21AA798;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t16);
                goto L_21AA734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t16);
            L_21AA734:
            UnityEngine.Debug.LogException(x19);
            if (*(0x3B067FC) != 0) goto L_21AA760;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_21AA760:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x19 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_21AA7B8;
            }
            il2cpp_helper_0xB0E95C("Failed to ugprade unit" /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), x0);
            goto L_21AA564;
            L_21AA798:
            t17 = __cxa_allocate_exception(8);
            MEM64(t17) = MEM64(x19);
            t18 = __cxa_throw(t17);
            x0 = t18;
            L_21AA7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21AA7BC:
            il2cpp_helper_0xAF5570(x20);
            local_10 = x0;
            if (x19 != 0) {
                x21 = x1;
                goto L_21AA680;
            }
            x21 = x1;
            goto L_21AA6E0;
            L_21AA7DC:
            t19 = _Unwind_Resume(x0);
            il2cpp_helper_0x8B290C(t19);
        }

        // RVA: 0x21AA7E8 Offset: 0x21AA7E8
        private IEnumerable<ComponentBay> FindBaysForComponentClass(Unit unit, ComponentClass componentClass)
        {
            if ((*(0x3B0C2D0) & 1) != 0) {
                x1 = unit;
                x19 = componentClass;
                x2 = componentClass;
                x20 = unit;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14));
                goto L_21AA824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14));
            *(0x3B0C2D0) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.UpgradeUnitOptions.<FindBaysForComponentClass>d__14));
            L_21AA824:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21AA884;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = -2;
            t1 = System.Environment.get_CurrentManagedThreadId();
            MEM32(x0 + 0x20) = t1;
            MEM64(x0 + 0x30) = unit;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), unit);
            MEM64(x0 + 0x40) = componentClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), componentClass);
            return x0;
            L_21AA884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AA8BC Offset: 0x21AA8BC
        public void .ctor()
        {
            this.PreferredButtonSize = *(0x2B45408);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
