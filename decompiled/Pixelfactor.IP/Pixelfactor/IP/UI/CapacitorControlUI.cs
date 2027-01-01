// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 82
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CapacitorControlUI : MonoBehaviour
    {
        // ---- Fields ----
        private EngineASX engine; // 0x18
        private bool expire; // 0x20
        private float expiryTime; // 0x24
        public List<GameObject> HideableObjects; // 0x28
        private HudScreen hud; // 0x30
        private float lastCapacitorValue; // 0x38
        private bool visible; // 0x3C

        // ---- Methods ----

        // RVA: 0x1D78AB4 Offset: 0x1D78AB4
        private void Awake()
        {
            if ((*(0x3B09D69) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_1D78AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B09D69) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_1D78AF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D78B04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D78B04:
            if (*(0x3B09D97) != 0) goto L_1D78B24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B09D97) = 1;
            L_1D78B24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D78B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D78B40:
            this.hud = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D78B64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D78B64:
            if (*(0x3B067FB) != 0) goto L_1D78B84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D78B84:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D78B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D78B98:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1D78BB4 Offset: 0x1D78BB4
        private void Start()
        {
            t1 = Pixelfactor.IP.UI.CapacitorControlUI.GetCapacitorNormalizedValue(this);
            this.lastCapacitorValue = t1;
            return;
        }

        // RVA: 0x1D78CB0 Offset: 0x1D78CB0
        private void OnEnable()
        {
            t1 = Pixelfactor.IP.UI.CapacitorControlUI.GetCapacitorNormalizedValue(this);
            this.lastCapacitorValue = t1;
            return;
        }

        // RVA: 0x1D78CC8 Offset: 0x1D78CC8
        private void SetHideableObjectsActive(bool active)
        {
            if ((*(0x3B09D6A) & 1) != 0) {
                x1 = active;
                x19 = active;
                x20 = this;
                goto L_1D78D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<GameObject>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.GetEnumerator()));
            *(0x3B09D6A) = 1;
            L_1D78D20:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.HideableObjects == 0) {
                x0 = this.HideableObjects;
                goto L_1D78DA0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.HideableObjects);
            x0 = t1;
            x19 = (active & 1);
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<GameObject>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<GameObject>.MoveNext()));
            L_1D78D58:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1D78D80;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1D78D9C;
            }
            UnityEngine.GameObject.SetActive(0, x19);
            goto L_1D78D58;
            L_1D78D80:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D78D8C:
            return;
            L_1D78D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D78DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D78DAC;
            L_1D78DAC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1D78DE8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1D78D8C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1D78DE8:
            x20 = 0;
            goto L_1D78DF4;
            L_1D78DF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1D78E14;
            _Unwind_Resume(x19);
            L_1D78E14:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D78BCC Offset: 0x1D78BCC
        private float GetCapacitorNormalizedValue()
        {
            if ((*(0x3B09D6B) & 1) != 0) {
                x19 = this;
                goto L_1D78BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D6B) = 1;
            L_1D78BF8:
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1D78CAC;
            }
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this.hud);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D78CAC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1D78C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1D78C34:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D78C9C;
            }
            if (x19 == 0) {
                x0 = t3;
                goto L_1D78CAC;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t3;
                goto L_1D78CAC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19 + 0x88) + 0xC0);
                goto L_1D78C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(MEM64(x19 + 0x88) + 0xC0);
            L_1D78C68:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D78C9C;
            }
            if (MEM64(x19 + 0x88) == 0) {
                x0 = t4;
                goto L_1D78CAC;
            }
            if (MEM64(MEM64(x19 + 0x88) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0xC0);
                goto L_1D78CAC;
            }
            return Pixelfactor.IP.Engine.UnitComponents.CapacitorComponent.get_ChargeNormalized(MEM64(MEM64(x19 + 0x88) + 0xC0)); // tail call
            L_1D78C9C:
            return x0;
            L_1D78CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78E20 Offset: 0x1D78E20
        private void Update()
        {
            t1 = Pixelfactor.IP.UI.CapacitorControlUI.GetCapacitorNormalizedValue(this);
            if (t1 != this.lastCapacitorValue) {
                f8 = t1;
                x19 = this;
                goto L_1D78E98;
            }
            if (this.expire == 0) {
                f8 = t1;
                goto L_1D78EE0;
            }
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.expiryTime) goto L_1D78F08;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1D78F18;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D78F18;
            }
            if (t1 <= MEM32(t3 + 0x4DC)) goto L_1D78F08;
            this.expire = 0;
            Pixelfactor.IP.UI.CapacitorControlUI.SetHideableObjectsActive(this, 0);
            this.visible = 0;
            goto L_1D78F08;
            L_1D78E98:
            this.lastCapacitorValue = f8;
            this.expire = 0;
            if (this.visible != 0) goto L_1D78F08;
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1D78F18;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D78F18;
            }
            if (f8 >= 0) goto L_1D78F08;
            Pixelfactor.IP.UI.CapacitorControlUI.SetHideableObjectsActive(this, 1);
            this.visible = 1;
            goto L_1D78F08;
            L_1D78EE0:
            if (f8 < ?) goto L_1D78F08;
            this.expire = 1;
            t5 = UnityEngine.Time.get_time();
            this.expiryTime = (t5 + ?);
            L_1D78F08:
            return;
            L_1D78F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D78F1C Offset: 0x1D78F1C
        public void .ctor()
        {
            if ((*(0x3B09D6C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<GameObject>));
                goto L_1D78F5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GameObject>));
            *(0x3B09D6C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<GameObject>));
            L_1D78F5C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D78FA8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.HideableObjects = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.lastCapacitorValue = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1D78FA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
