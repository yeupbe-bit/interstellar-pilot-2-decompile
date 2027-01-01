// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 135
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FlickerPanelsAlpha : MonoBehaviour
    {
        // ---- Fields ----
        public bool AllowFlickering; // 0x18
        private float currentAlphaRestoreRate; // 0x1C
        public float MaxAlphaRestoreRate; // 0x20
        public float MaxFlickerAlpha; // 0x24
        public float MaxRestoreDelay; // 0x28
        public float MaxTimeBeforeFlicker; // 0x2C
        public float MinAlphaRestoreRate; // 0x30
        public float MinFlickerAlpha; // 0x34
        public float MinRestoreDelay; // 0x38
        public float MinTimeBeforeFlicker; // 0x3C
        private float nextFlickerTime; // 0x40
        private float nextRestoreTime; // 0x44
        public float PanelDesiredAlpha; // 0x48
        public bool RestoreAlphaOnDisable; // 0x4C
        public List<CanvasGroup> TargetPanels; // 0x50

        // ---- Methods ----

        // RVA: 0x1E70394 Offset: 0x1E70394
        public void Update()
        {
            t1 = UnityEngine.Time.get_time();
            t2 = UnityEngine.Time.get_time();
            if (t1 <= this.nextFlickerTime) {
                f8 = t2;
                x19 = this;
                goto L_1E703EC;
            }
            t3 = UnityEngine.Random.Range(0, x1);
            this.nextFlickerTime = (t2 + t3);
            Pixelfactor.IP.UI.FlickerPanelsAlpha.ApplyFlicker(this); // tail call
            return;
            L_1E703EC:
            if (f8 <= this.nextRestoreTime) goto L_1E70418;
            t4 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.UI.FlickerPanelsAlpha.RestorePanelsAlpha(this, x1); // tail call
            return;
            L_1E70418:
            return;
        }

        // RVA: 0x1E7059C Offset: 0x1E7059C
        public void RestoreAlpha(float alpha)
        {
            if ((*(0x3B0A47C) & 1) != 0) {
                f8 = f0;
                x1 = alpha;
                x19 = this;
                goto L_1E705EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A47C) = 1;
            f8 = f0;
            L_1E705EC:
            if (this.TargetPanels == 0) {
                x0 = this.TargetPanels;
                goto L_1E7066C;
            }
            x0 = this.TargetPanels;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E70608:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1E70670;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E70638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1E70638:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E70660;
            if (x21 == 0) {
                x0 = t2;
                goto L_1E7066C;
            }
            UnityEngine.CanvasGroup.set_alpha(x21, 0);
            L_1E70660:
            if (this.TargetPanels != 0) {
                x0 = this.TargetPanels;
                x20 = (x20 + 1);
                goto L_1E70608;
            }
            x0 = this.TargetPanels;
            L_1E7066C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E70670:
            return;
        }

        // RVA: 0x1E70684 Offset: 0x1E70684
        private void Awake()
        {
            return;
        }

        // RVA: 0x1E70424 Offset: 0x1E70424
        private void ApplyFlicker()
        {
            UnityEngine.Random.Range(0, x1);
            Pixelfactor.IP.UI.FlickerPanelsAlpha.SetPanelsAlpha(this, x1);
            t1 = UnityEngine.Random.Range(0, x1);
            this.currentAlphaRestoreRate = t1;
            t2 = UnityEngine.Time.get_time();
            t3 = UnityEngine.Random.Range(0, x1);
            this.nextRestoreTime = (t2 + t3);
            return;
        }

        // RVA: 0x1E70688 Offset: 0x1E70688
        private void SetPanelsAlpha(float targetAlpha)
        {
            if ((*(0x3B0A47D) & 1) != 0) {
                f8 = f0;
                x1 = targetAlpha;
                x19 = this;
                goto L_1E706D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A47D) = 1;
            f8 = f0;
            L_1E706D8:
            if (this.TargetPanels == 0) {
                x0 = this.TargetPanels;
                goto L_1E70758;
            }
            x0 = this.TargetPanels;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E706F4:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1E7075C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E70724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1E70724:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E7074C;
            if (x21 == 0) {
                x0 = t2;
                goto L_1E70758;
            }
            UnityEngine.CanvasGroup.set_alpha(x21, 0);
            L_1E7074C:
            if (this.TargetPanels != 0) {
                x0 = this.TargetPanels;
                x20 = (x20 + 1);
                goto L_1E706F4;
            }
            x0 = this.TargetPanels;
            L_1E70758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7075C:
            return;
        }

        // RVA: 0x1E70490 Offset: 0x1E70490
        private void RestorePanelsAlpha(float delta)
        {
            if ((*(0x3B0A47E) & 1) != 0) {
                f8 = f0;
                x1 = delta;
                x19 = this;
                goto L_1E704E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A47E) = 1;
            f8 = f0;
            L_1E704E0:
            if (this.TargetPanels == 0) {
                x0 = this.TargetPanels;
                goto L_1E70584;
            }
            x0 = this.TargetPanels;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<CanvasGroup>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E704FC:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1E70588;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1E7052C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1E7052C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E70578;
            if (x21 == 0) {
                x0 = t2;
                goto L_1E70584;
            }
            t3 = UnityEngine.CanvasGroup.get_alpha(x21);
            if (t3 >= 0) goto L_1E70578;
            t4 = UnityEngine.CanvasGroup.get_alpha(x21);
            UnityEngine.CanvasGroup.set_alpha(x21, 0);
            L_1E70578:
            if (this.TargetPanels != 0) {
                x0 = this.TargetPanels;
                x20 = (x20 + 1);
                goto L_1E704FC;
            }
            x0 = this.TargetPanels;
            L_1E70584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E70588:
            return;
        }

        // RVA: 0x1E70770 Offset: 0x1E70770
        private void OnDisable()
        {
            if (this.RestoreAlphaOnDisable == 0) goto L_1E70780;
            Pixelfactor.IP.UI.FlickerPanelsAlpha.SetPanelsAlpha(this, x1); // tail call
            return;
            L_1E70780:
            return;
        }

        // RVA: 0x1E70784 Offset: 0x1E70784
        public void .ctor()
        {
            if ((*(0x3B0A47F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<CanvasGroup>));
                goto L_1E707C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CanvasGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CanvasGroup>));
            *(0x3B0A47F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<CanvasGroup>));
            L_1E707C4:
            this.AllowFlickering = 1;
            this.MinAlphaRestoreRate = 0x3f000000;
            this.MinTimeBeforeFlicker = 0x3e4c;
            this.PanelDesiredAlpha = 0x3f800000;
            this.MaxAlphaRestoreRate = *(0x2B42010);
            this.RestoreAlphaOnDisable = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E7083C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TargetPanels = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E7083C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
