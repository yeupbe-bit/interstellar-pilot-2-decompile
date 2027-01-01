// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units.ActiveUnits
// TypeDefIndex: 2200
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units.ActiveUnits
{
    public class ActiveUnitThrottleControlledParts : MonoBehaviour
    {
        // ---- Fields ----
        public ActiveUnit ActiveUnit; // 0x18
        public List<ActiveUnitThrottleControlledPart> Parts; // 0x20
        private float currentLerp; // 0x28
        public float ChangeRate; // 0x2C
        private float lastTimeThrottleZerod; // 0x30
        private bool lastThrottleActive; // 0x34

        // ---- Methods ----

        // RVA: 0x2133EFC Offset: 0x2133EFC
        private void OnEnable()
        {
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitThrottleControlledParts.GetDesiredLerp(this);
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitThrottleControlledParts.SetLerp(this, x1); // tail call
            return;
        }

        // RVA: 0x213416C Offset: 0x213416C
        private void Update()
        {
            t1 = Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitThrottleControlledParts.GetDesiredLerp(this);
            if (t1 == this.currentLerp) goto L_21341E0;
            t2 = UnityEngine.Time.get_deltaTime();
            if (f1 <= (this.ChangeRate * t2)) {
                f8 = t1;
                x19 = this;
                goto L_21341C8;
            }
            f8 = (this.currentLerp + (((t1 - this.currentLerp) >= 0 ? ? : ?) * (this.ChangeRate * t2)));
            L_21341C8:
            Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitThrottleControlledParts.SetLerp(this, x1); // tail call
            return;
            L_21341E0:
            return;
        }

        // RVA: 0x2133F14 Offset: 0x2133F14
        private float GetDesiredLerp()
        {
            t1 = Pixelfactor.IP.Engine.Core.Units.ActiveUnits.ActiveUnitThrottleControlledParts.IsThrottleActive(this);
            if ((t1 & 1) == 0) {
                x19 = this;
                x20 = (t1 & 1);
                goto L_2133F38;
            }
            this.lastThrottleActive = (t1 & 1);
            x0 = t1;
            goto L_2133F74;
            L_2133F38:
            if (this.lastThrottleActive == 0) goto L_2133F4C;
            t2 = UnityEngine.Time.get_time();
            this.lastTimeThrottleZerod = t2;
            L_2133F4C:
            this.lastThrottleActive = x20;
            t3 = UnityEngine.Time.get_time();
            L_2133F74:
            return x0;
        }

        // RVA: 0x21341F0 Offset: 0x21341F0
        private bool IsThrottleActive()
        {
            if (this.ActiveUnit == 0) {
                x0 = this.ActiveUnit;
                goto L_2134238;
            }
            t1 = Pixelfactor.IP.Engine.ActiveUnit.GetCurrentTurn(this.ActiveUnit);
            if (t1 != 0) goto L_213422C;
            if (this.ActiveUnit == 0) {
                x0 = this.ActiveUnit;
                goto L_2134238;
            }
            t2 = Pixelfactor.IP.Engine.ActiveUnit.GetEffectiveThrottle(this.ActiveUnit);
            x0 = (t2 > 0 ? 1 : 0);
            goto L_2134230;
            L_213422C:
            x0 = 1;
            L_2134230:
            return x0;
            L_2134238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2133F80 Offset: 0x2133F80
        public void SetLerp(float lerp)
        {
            if ((*(0x3B0BE43) & 1) != 0) {
                f8 = f0;
                x1 = lerp;
                x19 = this;
                goto L_2133FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrottleControlledPart>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrottleControlledPart>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrottleControlledPart>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitThrottleControlledPart>.GetEnumerator()));
            *(0x3B0BE43) = 1;
            f8 = f0;
            L_2133FE4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.currentLerp == f8) goto L_21340C4;
            if (this.Parts == 0) {
                x0 = this.Parts;
                goto L_21340F0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Parts);
            f10 = (f8 >= 0 ? min(f8, ?) : 0);
            f9 = *(0x2ADDBE8);
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrottleControlledPart>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrottleControlledPart>.MoveNext()));
            L_2134040:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21340B4;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_21340E0;
            }
            t3 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x10) == 0) {
                x0 = t3;
                goto L_21340E8;
            }
            UnityEngine.Transform.set_localRotation(*(0x10), 0);
            goto L_2134040;
            L_21340B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21340C0:
            this.currentLerp = f8;
            L_21340C4:
            return;
            L_21340E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21340E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_21340F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2134108;
            L_2134108:
            if (x1 != 1) {
                x20 = x0;
                goto L_213413C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_21340C0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_213413C:
            x21 = 0;
            goto L_2134148;
            L_2134148:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_2134160;
            _Unwind_Resume(x20);
            L_2134160:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x213423C Offset: 0x213423C
        public void .ctor()
        {
            this.lastTimeThrottleZerod = -0x800001;
            this.currentLerp = *(0x2B45050);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
