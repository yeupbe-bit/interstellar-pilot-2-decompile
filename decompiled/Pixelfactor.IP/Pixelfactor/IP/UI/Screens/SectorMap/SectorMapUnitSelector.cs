// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 534
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapUnitSelector : MonoBehaviour
    {
        // ---- Fields ----
        public SectorMap SectorMap; // 0x18
        private Button button; // 0x20
        public float MaxSelectDistance; // 0x28

        // ---- Methods ----

        // RVA: 0x21C30AC Offset: 0x21C30AC
        private void Awake()
        {
            if ((*(0x3B0C3D6) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
                goto L_21C30F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitSelector.OnClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3D6) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Button>()));
            L_21C30F8:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.button = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            if (MEM64((this + 0x20)) == 0) goto L_21C3170;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21C3170;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitSelector.OnClick()));
            if (MEM64(MEM64((this + 0x20)) + 0xF8) == 0) goto L_21C3170;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(MEM64((this + 0x20)) + 0xF8), x0); // tail call
            return;
            L_21C3170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C3174 Offset: 0x21C3174
        private void OnClick()
        {
            if ((*(0x3B0C3D7) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21C320C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.RectTransformUtility));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            *(0x3B0C3D7) = 1;
            x20 = 0x3b0c000;
            L_21C320C:
            local_b8 = 0;
            local_90 = f0;
            local_98 = f0;
            if (this.SectorMap == 0) goto L_21C36F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.SectorMap + 0xC0);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_21C323C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.SectorMap + 0xC0);
            x25 = &slot(typeof(UnityEngine.Object));
            L_21C323C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_21C36C4;
            t2 = UnityEngine.Input.get_mousePosition();
            if (this.SectorMap == 0) {
                x0 = t2;
                goto L_21C36F4;
            }
            if (MEM64(this.SectorMap + 0x50) == 0) {
                x0 = t2;
                x20 = MEM64(this.SectorMap + 0x50);
                goto L_21C36F4;
            }
            if (MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
                x20 = MEM64(this.SectorMap + 0x50);
                goto L_21C32AC;
            }
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
            x10 = (MEM64(MEM64(MEM64(this.SectorMap + 0x50)) + 0xB0) + 8);
            x20 = MEM64(this.SectorMap + 0x50);
            x8 = MEM64(MEM64(this.SectorMap + 0x50));
            x9 = MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A);
            L_21C3294:
            if (MEM64(x10 - 0x8) == x1) goto L_21C32BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C3294;
            }
            L_21C32AC:
            il2cpp_helper_0xB00148(x20);
            goto L_21C32C8;
            L_21C32BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C32C8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
                goto L_21C3708;
            }
            f14 = 0;
            x0 = t3;
            x20 = t3;
            x21 = 0;
            x22 = &slot(typeof(System.Math));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            x27 = 0x3b06000;
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_21C3308:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_21C3338;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C3320:
            if (MEM64(x10 - 0x8) == x1) goto L_21C3348;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C3320;
            }
            L_21C3338:
            il2cpp_helper_0xB00148(x20);
            goto L_21C3354;
            L_21C3348:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C3354:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21C34FC;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_21C3394;
            }
            x0 = t4;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C337C:
            if (MEM64(x10 - 0x8) == x1) goto L_21C33A4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C337C;
            }
            L_21C3394:
            il2cpp_helper_0xB00148(x20);
            goto L_21C33B0;
            L_21C33A4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C33B0:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_21C3308;
            }
            if (MEM8(MEM64(t5) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x0 = t5;
                goto L_21C3308;
            }
            if (MEM64((MEM64(MEM64(t5) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) != MEM64(x26)) {
                x0 = t5;
                goto L_21C3308;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t5;
                x24 = MEM64(t5 + 0x20);
                goto L_21C3404;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t5;
            x24 = MEM64(t5 + 0x20);
            L_21C3404:
            t6 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21C3308;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = MEM64(x23 + 0x20);
                goto L_21C36F8;
            }
            t7 = UnityEngine.Behaviour.get_enabled(MEM64(x23 + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21C3308;
            }
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C36FC;
            }
            t8 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CanSelectUnit(this.SectorMap, MEM64(x23 + 0x30));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21C3308;
            }
            if (MEM64(x23 + 0x20) == 0) {
                x0 = MEM64(x23 + 0x20);
                goto L_21C3700;
            }
            t9 = UnityEngine.Component.get_transform(MEM64(x23 + 0x20));
            if (t9 == 0) {
                x0 = t9;
                goto L_21C3704;
            }
            UnityEngine.Transform.get_position(t9);
            if (MEM8(x27 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_21C3480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x27 + 0x710) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_21C3480:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21C3490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21C3490:
            if (sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9))))) >= 0) goto L_21C3308;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f11 = sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9)))));
                goto L_21C34D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f11 = sqrt((((f13 - f10) * (f13 - f10)) + (((f11 - f8) * (f11 - f8)) + ((f12 - f9) * (f12 - f9)))));
            L_21C34D0:
            t10 = UnityEngine.Object.op_Equality(x21, 0);
            f14 = ((((f11 < 0 ? 1 : 0) | t10) & 1) != 0 ? f11 : f14);
            x0 = t10;
            x21 = ((((f11 < 0 ? 1 : 0) | t10) & 1) != 0 ? x23 : x21);
            goto L_21C3308;
            L_21C34FC:
            if (x20 == 0) {
                x22 = 6;
                x23 = 0;
                goto L_21C3568;
            }
            x22 = 6;
            x23 = 0;
            L_21C3508:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21C3540;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C3528:
            if (MEM64(x10 - 0x8) == x1) goto L_21C3550;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C3528;
            }
            L_21C3540:
            il2cpp_helper_0xB00148(x20);
            goto L_21C355C;
            L_21C3550:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C355C:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C3568:
            if (x23 != 0) goto L_21C370C;
            if (x22 == 6) goto L_21C3578;
            if (x22 != 0) goto L_21C36C4;
            L_21C3578:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21C3588;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21C3588:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if (this.SectorMap == 0) {
                x0 = t12;
                goto L_21C36F4;
            }
            if ((t12 & 1) == 0) {
                x8 = this.SectorMap;
                goto L_21C3604;
            }
            if (x21 == 0) {
                x0 = t12;
                goto L_21C36F4;
            }
            if (MEM8(MEM64(x21) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x1 = MEM64(x26);
                goto L_21C3714;
            }
            if (MEM64((MEM64(MEM64(x21) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) != MEM64(x26)) {
                x1 = MEM64(x26);
                goto L_21C3714;
            }
            t13 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.FromUnit(MEM64(x21 + 0x30));
            local_70 = local_50;
            local_78 = local_58;
            if (MEM64(this.SectorMap + 0xC0) == 0) {
                x0 = t13;
                x19 = MEM64(this.SectorMap + 0xC0);
                goto L_21C36F4;
            }
            local_30 = local_50;
            local_38 = local_58;
            x0 = MEM64(this.SectorMap + 0xC0);
            x1 = (sp + 0x30);
            goto L_21C36C0;
            L_21C3604:
            if (MEM32(typeof(UnityEngine.RectTransformUtility) + 0xE0) != 0) {
                x20 = MEM64(x8 + 0x48);
                goto L_21C3620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.RectTransformUtility));
            x20 = MEM64(x8 + 0x48);
            L_21C3620:
            UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(x20, 0, (sp + 0xb8), 0);
            if (MEM64(x19 + 0x18) == 0) {
                x0 = MEM64(x19 + 0x18);
                goto L_21C36F4;
            }
            t14 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CanSelectSectorPosition(MEM64(x19 + 0x18), x1);
            if ((t14 & 1) == 0) goto L_21C36C4;
            if (MEM64(x19 + 0x18) == 0) {
                f8 = (0 / MEM32(MEM64(x19 + 0x18) + 0xA8));
                f9 = (local_bc / MEM32(MEM64(x19 + 0x18) + 0xA8));
                x0 = t14;
                goto L_21C36F4;
            }
            local_70 = f0;
            local_78 = f0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ctor((sp + 0x70), 0, MEM64(MEM64(x19 + 0x18) + 0x30), x3);
            local_90 = f0;
            local_98 = f0;
            if (MEM64(x19 + 0x18) == 0) {
                f8 = (0 / MEM32(MEM64(x19 + 0x18) + 0xA8));
                f9 = (local_bc / MEM32(MEM64(x19 + 0x18) + 0xA8));
                goto L_21C36F4;
            }
            local_70 = f0;
            local_78 = f0;
            if (MEM64(MEM64(x19 + 0x18) + 0xC0) == 0) {
                f8 = (0 / MEM32(MEM64(x19 + 0x18) + 0xA8));
                f9 = (local_bc / MEM32(MEM64(x19 + 0x18) + 0xA8));
                x0 = MEM64(MEM64(x19 + 0x18) + 0xC0);
                goto L_21C36F4;
            }
            local_10 = f0;
            local_18 = f0;
            x0 = MEM64(MEM64(x19 + 0x18) + 0xC0);
            x1 = (sp + 0x10);
            L_21C36C0:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.TrySelect(x0, x1);
            L_21C36C4:
            return;
            L_21C36F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C36F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C36FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C3700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C3704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C3708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C370C:
            il2cpp_helper_0xAF5570(x23);
            L_21C3714:
            il2cpp_helper_0xB0EE7C(x21);
            x21 = 0;
            x22 = x0;
            goto L_21C3764;
            L_21C3764:
            if (x1 != 1) goto L_21C3788;
            t15 = __cxa_begin_catch(x22);
            t16 = __cxa_end_catch(t15);
            if (x20 != 0) {
                x0 = t16;
                x22 = 0;
                x23 = MEM64(t15);
                goto L_21C3508;
            }
            x22 = 0;
            x23 = MEM64(t15);
            goto L_21C3568;
            L_21C3788:
            if (x20 == 0) {
                x23 = 0;
                goto L_21C37F0;
            }
            x23 = 0;
            L_21C3790:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_21C37C8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21C37B0:
            if (MEM64(x10 - 0x8) == x1) goto L_21C37D8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C37B0;
            }
            L_21C37C8:
            il2cpp_helper_0xB00148(x20);
            goto L_21C37E4;
            L_21C37D8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C37E4:
            t17 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C37F0:
            if (x23 != 0) goto L_21C37FC;
            _Unwind_Resume(x22);
            L_21C37FC:
            il2cpp_helper_0xAF5570(x23);
            if (x20 != 0) {
                x22 = x0;
                goto L_21C3790;
            }
            x22 = x0;
            goto L_21C37F0;
        }

        // RVA: 0x21C3814 Offset: 0x21C3814
        public void .ctor()
        {
            this.MaxSelectDistance = 0x42c80000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
