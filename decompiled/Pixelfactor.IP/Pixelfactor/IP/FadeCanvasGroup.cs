// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 22
// ============================================================================
namespace Pixelfactor.IP
{
    public class FadeCanvasGroup : MonoBehaviour
    {
        // ---- Fields ----
        private CanvasGroup canvasGroup; // 0x18
        public bool UseRealTime; // 0x20
        public float FadeInTime; // 0x24
        public float FadeOutTime; // 0x28
        public float DisplayTime; // 0x2C
        private FadeCanvasGroup.FadeCanvasGroupState state; // 0x30

        // ---- Methods ----

        // RVA: 0x1D69258 Offset: 0x1D69258
        private void Awake()
        {
            if ((*(0x3B09CC1) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponent<CanvasGroup>()));
                goto L_1D6928C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<CanvasGroup>()));
            *(0x3B09CC1) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<CanvasGroup>()));
            L_1D6928C:
            t1 = UnityEngine.Component.GetComponent<object>(this);
            this.canvasGroup = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                goto L_1D692C4;
            }
            UnityEngine.CanvasGroup.set_alpha(MEM64((this + 0x18)), 0); // tail call
            return;
            L_1D692C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D692C8 Offset: 0x1D692C8
        public FadeCanvasGroup.FadeCanvasGroupState get_State()
        {
            return this.state;
        }

        // RVA: 0x1D692D0 Offset: 0x1D692D0
        private void Update()
        {
            if (this.UseRealTime == 0) {
                x19 = this;
                goto L_1D692E8;
            }
            RealTime.get_deltaTime();
            goto L_1D692F0;
            L_1D692E8:
            UnityEngine.Time.get_deltaTime();
            L_1D692F0:
            if (this.state == 2) goto L_1D6930C;
            if (this.state != 0) goto L_1D69318;
            return Pixelfactor.IP.FadeCanvasGroup.FadeIn(this, x1); // tail call
            L_1D6930C:
            return Pixelfactor.IP.FadeCanvasGroup.FadeOut(this, x1); // tail call
            L_1D69318:
            return;
        }

        // RVA: 0x1D693CC Offset: 0x1D693CC
        private float FadeOut(float timeDelta)
        {
            if (this.canvasGroup == 0) {
                x0 = this;
                x1 = timeDelta;
                goto L_1D69464;
            }
            t1 = UnityEngine.CanvasGroup.get_alpha(this.canvasGroup);
            UnityEngine.CanvasGroup.set_alpha(this.canvasGroup, 0);
            if (this.canvasGroup == 0) {
                x0 = this.canvasGroup;
                goto L_1D69464;
            }
            t2 = UnityEngine.CanvasGroup.get_alpha(this.canvasGroup);
            if (t2 > ?) {
                f8 = (? / this.FadeInTime);
                goto L_1D6944C;
            }
            if (this.canvasGroup == 0) {
                x0 = this.canvasGroup;
                goto L_1D69464;
            }
            UnityEngine.CanvasGroup.set_alpha(this.canvasGroup, 0);
            this.state = 3;
            f8 = (? / this.FadeInTime);
            L_1D6944C:
            return x0;
            L_1D69464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69330 Offset: 0x1D69330
        private float FadeIn(float timeDelta)
        {
            if (this.canvasGroup == 0) {
                x0 = this;
                x1 = timeDelta;
                goto L_1D693C8;
            }
            t1 = UnityEngine.CanvasGroup.get_alpha(this.canvasGroup);
            UnityEngine.CanvasGroup.set_alpha(this.canvasGroup, 0);
            if (this.canvasGroup == 0) {
                x0 = this.canvasGroup;
                goto L_1D693C8;
            }
            t2 = UnityEngine.CanvasGroup.get_alpha(this.canvasGroup);
            if (t2 < ?) {
                f8 = (? / this.FadeInTime);
                goto L_1D693B0;
            }
            if (this.canvasGroup == 0) {
                x0 = this.canvasGroup;
                goto L_1D693C8;
            }
            UnityEngine.CanvasGroup.set_alpha(this.canvasGroup, 0);
            this.state = 1;
            f8 = (? / this.FadeInTime);
            L_1D693B0:
            return x0;
            L_1D693C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69320 Offset: 0x1D69320
        private float GetTimeDelta(bool useRealTime)
        {
            if ((useRealTime & 1) == 0) goto L_1D69328;
            return RealTime.get_deltaTime(); // tail call
            L_1D69328:
            return UnityEngine.Time.get_deltaTime(); // tail call
        }

        // RVA: 0x1D69468 Offset: 0x1D69468
        public void .ctor()
        {
            this.UseRealTime = 1;
            this.FadeInTime = f0;
            this.DisplayTime = 0x40a00000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
