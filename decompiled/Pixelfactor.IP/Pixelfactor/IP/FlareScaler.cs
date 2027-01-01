// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 23
// ============================================================================
namespace Pixelfactor.IP
{
    public class FlareScaler : MonoBehaviour
    {
        // ---- Fields ----
        public const float DistanceCheckFrequency = 2;
        public const float FadeOutDistance = 60;
        public ActiveUnit ActiveUnit; // 0x18
        public float BrightnessLerpRate; // 0x20
        private float desiredBrightness; // 0x24
        public float FlickerBrightnessChange; // 0x28
        public float FlickerRate; // 0x2C
        private bool inRange; // 0x30
        private LensFlare lensFlare; // 0x38
        public float MaxBrightness; // 0x40
        public float MaxFlickerBrightnessChange; // 0x44
        public float MinBrightness; // 0x48
        private float nextDistanceChk; // 0x4C
        public float NextFlickerTime; // 0x50
        public float ThrottleBrightnessChange; // 0x54
        public float UnitThrottleFlickerEffect; // 0x58

        // ---- Methods ----

        // RVA: 0x1D69488 Offset: 0x1D69488
        private void Awake()
        {
            if ((*(0x3B09CC2) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
                goto L_1D694BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            *(0x3B09CC2) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<ActiveUnit>()));
            L_1D694BC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.ActiveUnit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
            return;
        }

        // RVA: 0x1D694E8 Offset: 0x1D694E8
        private void Start()
        {
            if ((*(0x3B09CC3) & 1) != 0) {
                x19 = this;
                goto L_1D69514;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<LensFlare>()));
            *(0x3B09CC3) = 1;
            L_1D69514:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6955C;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(t1);
            this.lensFlare = t2;
            IL2CPP_WRITE_BARRIER((this + 0x38), t2);
            this.desiredBrightness = this.MaxBrightness;
            Pixelfactor.IP.FlareScaler.CheckInRange(this); // tail call
            return;
            L_1D6955C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6969C Offset: 0x1D6969C
        private void Update()
        {
            if ((*(0x3B09CC4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D696FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CC4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D696FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D69710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D69710:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D699F8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D69734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D69734:
            if (*(0x3B07B16) != 0) goto L_1D69754;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D69754:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D69768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D69768:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D69A18;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D69790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D69790:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D699F8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.lensFlare;
                goto L_1D697B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.lensFlare;
            L_1D697B8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D699F8;
            Pixelfactor.IP.FlareScaler.CheckInRange(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.ActiveUnit;
                goto L_1D697E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.ActiveUnit;
            L_1D697E8:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) != 0) {
                f14 = ?;
                x0 = t3;
                goto L_1D6981C;
            }
            if (this.ActiveUnit == 0) {
                x0 = t3;
                goto L_1D69A18;
            }
            if (MEM64(this.ActiveUnit + 0x70) == 0) {
                x0 = MEM64(this.ActiveUnit + 0x70);
                goto L_1D69A18;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(MEM64(this.ActiveUnit + 0x70));
            if ((t4 & 1) != 0) {
                f14 = ?;
                x0 = t4;
                goto L_1D69988;
            }
            f14 = ?;
            x0 = t4;
            L_1D6981C:
            if (this.inRange == 0) goto L_1D69988;
            t5 = UnityEngine.Component.get_transform(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1D69A18;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D69A18;
            }
            t7 = UnityEngine.Component.get_transform(x20);
            if (t7 == 0) {
                x0 = t7;
                goto L_1D69A18;
            }
            UnityEngine.Transform.get_position(t7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1D69890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1D69890:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_1D698B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1D698B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = this.MaxBrightness;
                f9 = (min((sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) / 0x42700000), f14) * (this.MinBrightness - this.MaxBrightness));
                x20 = this.ActiveUnit;
                goto L_1D69900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = this.MaxBrightness;
            f9 = (min((sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) / 0x42700000), f14) * (this.MinBrightness - this.MaxBrightness));
            x20 = this.ActiveUnit;
            L_1D69900:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                f8 = (f8 + f9);
                x0 = t8;
                goto L_1D6997C;
            }
            if (this.ActiveUnit == 0) {
                x0 = t8;
                goto L_1D69A18;
            }
            if (MEM64(this.ActiveUnit + 0x70) == 0) {
                x0 = t8;
                goto L_1D69A18;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = (f8 + f9);
                x20 = MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88);
                goto L_1D6993C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = (f8 + f9);
            x20 = MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88);
            L_1D6993C:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1D6997C;
            }
            if (this.ActiveUnit == 0) {
                x0 = t9;
                goto L_1D69A18;
            }
            if (MEM64(this.ActiveUnit + 0x70) == 0) {
                x0 = t9;
                goto L_1D69A18;
            }
            if (MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88);
                goto L_1D69A18;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88));
            Pixelfactor.IP.FlareScaler.ApplyFlicker(this);
            f8 = (f8 + t10);
            L_1D6997C:
            this.desiredBrightness = (f8 + this.FlickerBrightnessChange);
            L_1D69988:
            if (this.lensFlare == 0) goto L_1D69A18;
            t11 = UnityEngine.LensFlare.get_brightness(this.lensFlare);
            t12 = UnityEngine.Time.get_deltaTime();
            UnityEngine.LensFlare.set_brightness(this.lensFlare, 0); // tail call
            return;
            L_1D699F8:
            return;
            L_1D69A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69A90 Offset: 0x1D69A90
        private bool ShouldBeEnabled()
        {
            return this.inRange;
        }

        // RVA: 0x1D69A98 Offset: 0x1D69A98
        private void UpdateEnabled()
        {
            if (this.lensFlare == 0) {
                x0 = this.lensFlare;
                goto L_1D69AB8;
            }
            UnityEngine.Behaviour.set_enabled(this.lensFlare, this.inRange); // tail call
            return;
            L_1D69AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69560 Offset: 0x1D69560
        private void CheckInRange()
        {
            if ((*(0x3B09CC5) & 1) != 0) {
                x19 = this;
                goto L_1D69590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CC5) = 1;
            L_1D69590:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextDistanceChk) goto L_1D69624;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.ActiveUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D695C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.ActiveUnit;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D695C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D69620;
            if (this.ActiveUnit == 0) {
                x0 = t2;
                goto L_1D69698;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.ActiveUnit + 0x70);
                goto L_1D695F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.ActiveUnit + 0x70);
            L_1D695F0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D69620;
            if (this.ActiveUnit == 0) {
                x0 = t3;
                goto L_1D69698;
            }
            if (MEM64(this.ActiveUnit + 0x70) == 0) {
                x0 = MEM64(this.ActiveUnit + 0x70);
                goto L_1D69698;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(MEM64(this.ActiveUnit + 0x70));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D69634;
            }
            L_1D69620:
            this.desiredBrightness = 0;
            L_1D69624:
            return;
            L_1D69634:
            if (this.ActiveUnit == 0) goto L_1D69698;
            t5 = UnityEngine.Time.get_time();
            this.nextDistanceChk = (t5 + ?);
            if ((MEM32(this.ActiveUnit + 0x64) < 0 ? 1 : 0) == this.inRange) goto L_1D69624;
            this.inRange = (MEM32(this.ActiveUnit + 0x64) < 0 ? 1 : 0);
            Pixelfactor.IP.FlareScaler.UpdateEnabled(this); // tail call
            return;
            L_1D69698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69A1C Offset: 0x1D69A1C
        private void ApplyFlicker()
        {
            t1 = UnityEngine.Time.get_time();
            if (this.ActiveUnit == 0) goto L_1D69A8C;
            if (MEM64(this.ActiveUnit + 0x70) == 0) goto L_1D69A8C;
            if (MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88) == 0) {
                x0 = MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88);
                goto L_1D69A8C;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(MEM64(this.ActiveUnit + 0x70) + 0x88));
            t3 = sinf(((t1 * this.FlickerRate) * ((t2 * this.UnitThrottleFlickerEffect) + ?)));
            this.FlickerBrightnessChange = (this.MaxFlickerBrightnessChange * t3);
            return;
            L_1D69A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D69ABC Offset: 0x1D69ABC
        public void .ctor()
        {
            this.BrightnessLerpRate = 0x41200000;
            this.FlickerRate = 0x3f800000;
            this.inRange = 1;
            this.MaxBrightness = *(0x2B41758);
            this.ThrottleBrightnessChange = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
