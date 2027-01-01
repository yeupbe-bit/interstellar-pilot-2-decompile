// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 289
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TurnButtonUI : MonoBehaviour
    {
        // ---- Fields ----
        private RepeatableButton button; // 0x18
        private HudScreen Hud; // 0x20
        public float TurnMultiplier; // 0x28

        // ---- Methods ----

        // RVA: 0x20B3168 Offset: 0x20B3168
        private void Start()
        {
            if ((*(0x3B0B9B2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
                goto L_20B31A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<RepeatableButton>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B0B9B2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            L_20B31A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20B31B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20B31B8:
            if (*(0x3B09D97) != 0) goto L_20B31D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScreen));
            *(0x3B09D97) = 1;
            L_20B31D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B31EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B31EC:
            this.Hud = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8)));
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_20B3238;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(t1);
            this.button = t2;
            IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
            return;
            L_20B3238:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B323C Offset: 0x20B323C
        private void Update()
        {
            if ((*(0x3B0B9B3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20B3284;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B9B3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20B3284:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20B3298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20B3298:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20B33EC;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B3400;
            }
            if (MEM8(this.Hud + 0x141) == 0) goto L_20B33EC;
            if (this.button == 0) {
                x0 = this.Hud;
                goto L_20B3400;
            }
            if (MEM8(this.button + 0x18) == 0) goto L_20B33EC;
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20B32EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20B32EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20B33EC;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B3400;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t3 == 0) {
                x0 = t3;
                goto L_20B3400;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x70);
                goto L_20B332C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t3 + 0x70);
            L_20B332C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20B33EC;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B3400;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B3400;
            }
            if (MEM64(t5 + 0x70) == 0) {
                x0 = t5;
                goto L_20B3400;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(t5 + 0x70) + 0xC8);
                goto L_20B3370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(t5 + 0x70) + 0xC8);
            L_20B3370:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20B33EC;
            if (this.Hud == 0) {
                x0 = this.Hud;
                goto L_20B3400;
            }
            t7 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.Hud);
            if (t7 == 0) {
                x0 = t7;
                goto L_20B3400;
            }
            if (MEM64(t7 + 0x70) == 0) {
                x0 = t7;
                goto L_20B3400;
            }
            if (MEM64(MEM64(t7 + 0x70) + 0xC8) == 0) {
                x0 = t7;
                goto L_20B3400;
            }
            if (this.Hud == 0) {
                x0 = t7;
                goto L_20B3400;
            }
            t8 = UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(MEM64(MEM64(t7 + 0x70) + 0xC8), 0); // tail call
            return;
            L_20B33EC:
            return;
            L_20B3400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B3404 Offset: 0x20B3404
        public void .ctor()
        {
            this.TurnMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
