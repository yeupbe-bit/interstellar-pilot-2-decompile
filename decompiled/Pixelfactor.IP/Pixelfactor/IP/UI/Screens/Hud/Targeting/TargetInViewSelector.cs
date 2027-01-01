// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.Targeting
// TypeDefIndex: 712
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.Targeting
{
    public class TargetInViewSelector : MonoBehaviour
    {
        // ---- Fields ----
        public HudUnitTargetScorer TargetScorer; // 0x18
        public HudScreen HudScreen; // 0x20
        public HudScanner Scanner; // 0x28

        // ---- Methods ----

        // RVA: 0x21FE4C4 Offset: 0x21FE4C4
        public Unit GetTargetInView()
        {
            if ((*(0x3B0C65C) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FE564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C65C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FE564:
            local_20 = f0;
            local_28 = f0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.Scanner;
                goto L_21FE580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.Scanner;
            L_21FE580:
            if (*(0x3B07B16) != 0) {
                x26 = 0x3b07000;
                goto L_21FE5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x26 = 0x3b07000;
            L_21FE5A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FE5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FE5B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE818;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen);
                x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_21FE5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            x27 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_21FE5D8:
            if (x19 == 0) goto L_21FE818;
            Pixelfactor.IP.UI.Screens.Hud.HudScanner.PopulateSceneUnitCache(x0, x1, MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8));
            if (MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8);
                goto L_21FE818;
            }
            t1 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(MEM64(MEM64(MEM64(x27) + 0xB8) + 0x8));
            local_20 = local_0;
            local_28 = local_8;
            f13 = 0;
            f14 = ?;
            f15 = ?;
            f8 = ?;
            f9 = *(0x2B421D8);
            x0 = t1;
            x19 = 0;
            x22 = &slot(typeof(System.Math));
            x25 = 1;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            L_21FE64C:
            t2 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21FE7C0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21FE670;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21FE670:
            if (MEM8(x26 + 0xB16) != 0) goto L_21FE684;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0xB16) = x25;
            L_21FE684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21FE698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21FE698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE808;
            if (x23 == 0) goto L_21FE80C;
            t3 = UnityEngine.Component.get_transform(x23);
            if (t3 == 0) {
                x0 = t3;
                goto L_21FE810;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = t4;
                goto L_21FE814;
            }
            UnityEngine.Camera.WorldToViewportPoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0), 0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                x0 = MEM64(x27);
                goto L_21FE6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            L_21FE6F0:
            if (f10 < 0) goto L_21FE64C;
            if (f10 >= 0) goto L_21FE64C;
            if (f11 < 0) goto L_21FE64C;
            if (f11 >= 0) goto L_21FE64C;
            if (f12 <= 0) goto L_21FE64C;
            if (local_b7ae != 0) goto L_21FE72C;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            local_b7ae = x25;
            L_21FE72C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21FE73C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21FE73C:
            if (this.TargetScorer == 0) goto L_21FE81C;
            t5 = Pixelfactor.IP.UI.Screens.Hud.TargetScorer.HudUnitTargetScorer.GetSelectTargetScore(x0, MEM64(x23 + 0x70), x2, x3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f12 = t5;
                goto L_21FE770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f12 = t5;
            L_21FE770:
            t6 = UnityEngine.Object.op_Equality(x19, 0);
            f13 = (((((f12 + (sqrt((((f10 + f15) * (f10 + f15)) + ((f11 + f15) * (f11 + f15)))) * ?)) > f13 ? 1 : 0) | t6) & 1) != 0 ? (f12 + (sqrt((((f10 + f15) * (f10 + f15)) + ((f11 + f15) * (f11 + f15)))) * ?)) : f13);
            x0 = t6;
            x19 = (((((f12 + (sqrt((((f10 + f15) * (f10 + f15)) + ((f11 + f15) * (f11 + f15)))) * ?)) > f13 ? 1 : 0) | t6) & 1) != 0 ? x23 : x19);
            goto L_21FE64C;
            L_21FE7C0:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            L_21FE7D4:
            return x19;
            L_21FE808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FE80C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FE810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FE814:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FE818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FE81C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21FE85C;
            L_21FE85C:
            if (x1 != 1) {
                x20 = x0;
                goto L_21FE898;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_21FE7D4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_21FE898:
            x21 = 0;
            goto L_21FE8A4;
            L_21FE8A4:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21FE8C4;
            _Unwind_Resume(x20);
            L_21FE8C4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21FAA98 Offset: 0x21FAA98
        public void SelectTargetInView()
        {
            if ((*(0x3B0C65D) & 1) != 0) {
                x19 = this;
                goto L_21FAAC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C65D) = 1;
            L_21FAAC4:
            if (this.HudScreen == 0) {
                x0 = this.HudScreen;
                goto L_21FAB5C;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.HudScreen);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21FAAF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21FAAF0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21FAB50;
            t3 = Pixelfactor.IP.UI.Screens.Hud.Targeting.TargetInViewSelector.GetTargetInView(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_21FAB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_21FAB24:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21FAB50;
            if (this.HudScreen == 0) {
                x0 = this.HudScreen;
                goto L_21FAB5C;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this.HudScreen, x20); // tail call
            return;
            L_21FAB50:
            return;
            L_21FAB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE8D0 Offset: 0x21FE8D0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
