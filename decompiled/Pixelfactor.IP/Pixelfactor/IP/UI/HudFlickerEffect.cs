// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 140
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudFlickerEffect : MonoBehaviour
    {
        // ---- Fields ----
        public FlickerPanelsAlpha FlickerController; // 0x18
        private HudScreen hud; // 0x20
        public float HudFlickerEffectThreshold; // 0x28
        public float HudFlickerProbabilityOnDamage; // 0x2C
        private float lastKnownCondition; // 0x30
        public float MaxTime; // 0x34
        public float MinTime; // 0x38
        private float deactivateTime; // 0x3C
        public float MinTimeBeforeRepeat; // 0x40
        private float lastStartTime; // 0x44

        // ---- Methods ----

        // RVA: 0x1E71F18 Offset: 0x1E71F18
        private void Awake()
        {
            if ((*(0x3B0A48A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
                goto L_1E71F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HudFlickerEffect.Instance_PlayerUnitChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            *(0x3B0A48A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<HudScreen>()));
            L_1E71F7C:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.hud = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E71FB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E71FB0:
            if (*(0x3B067FB) != 0) goto L_1E71FD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E71FD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler));
                goto L_1E71FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler));
            L_1E71FEC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E7203C;
            Pixelfactor.IP.Engine.EngineASX.PlayerUnitChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.HudFlickerEffect.Instance_PlayerUnitChanged()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7203C;
            Pixelfactor.IP.Engine.EngineASX.add_PlayerUnitChanged(MEM64(MEM64(x0 + 0xB8) + 0x10), x0); // tail call
            return;
            L_1E7203C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72040 Offset: 0x1E72040
        private void Instance_PlayerUnitChanged(EngineASX sender, Unit oldUnit)
        {
            Pixelfactor.IP.UI.HudFlickerEffect.Cancel(this);
            Pixelfactor.IP.UI.HudFlickerEffect.CacheCondition(this); // tail call
            return;
        }

        // RVA: 0x1E72078 Offset: 0x1E72078
        private void CacheCondition()
        {
            if ((*(0x3B0A48B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E720BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A48B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E720BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E720CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E720CC:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1E720EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1E720EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E72100;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E72100:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E72254;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E72134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E72134:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E72238;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E72158;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E72158:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E72174;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E72174:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E72188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E72188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E72254;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E72254;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x90);
                goto L_1E721B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(t3 + 0x90);
            L_1E721B8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E72238;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E721DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E721DC:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1E721F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1E721F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7220C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7220C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E72254;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E72254;
            }
            if (MEM64(t5 + 0x90) == 0) {
                x0 = MEM64(t5 + 0x90);
                goto L_1E72254;
            }
            t6 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(t5 + 0x90));
            f0 = t6;
            goto L_1E72240;
            L_1E72238:
            f0 = -0x800001;
            L_1E72240:
            this.lastKnownCondition = f0;
            return;
            L_1E72254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72058 Offset: 0x1E72058
        public void Cancel()
        {
            if (this.FlickerController == 0) {
                x0 = this.FlickerController;
                goto L_1E72074;
            }
            UnityEngine.Behaviour.set_enabled(this.FlickerController, 0); // tail call
            return;
            L_1E72074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72258 Offset: 0x1E72258
        public void StartFlicker()
        {
            t1 = UnityEngine.Time.get_time();
            this.lastStartTime = t1;
            if (this.FlickerController == 0) {
                x0 = this.FlickerController;
                goto L_1E722B4;
            }
            UnityEngine.Behaviour.set_enabled(this.FlickerController, 1);
            t2 = UnityEngine.Time.get_time();
            t3 = UnityEngine.Random.Range(0, x1);
            this.deactivateTime = (t2 + t3);
            return;
            L_1E722B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E722B8 Offset: 0x1E722B8
        private void Update()
        {
            if (this.FlickerController == 0) {
                x0 = this.FlickerController;
                goto L_1E72314;
            }
            t1 = UnityEngine.Behaviour.get_enabled(this.FlickerController);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1E722F4;
            }
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.deactivateTime) goto L_1E72308;
            Pixelfactor.IP.UI.HudFlickerEffect.Cancel(this);
            goto L_1E72308;
            L_1E722F4:
            t3 = Pixelfactor.IP.UI.HudFlickerEffect.ShouldStartFlicker(this);
            if ((t3 & 1) == 0) goto L_1E72308;
            Pixelfactor.IP.UI.HudFlickerEffect.StartFlicker(this);
            L_1E72308:
            Pixelfactor.IP.UI.HudFlickerEffect.CacheCondition(this); // tail call
            return;
            L_1E72314:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E72318 Offset: 0x1E72318
        private bool ShouldStartFlicker()
        {
            if ((*(0x3B0A48C) & 1) != 0) {
                x19 = this;
                goto L_1E72344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A48C) = 1;
            L_1E72344:
            t1 = UnityEngine.Time.get_time();
            if (t1 < 0) goto L_1E72410;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.hud;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E72378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.hud;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E72378:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E72410;
            if (this.hud == 0) {
                x0 = this.hud;
                goto L_1E72428;
            }
            if (MEM32(this.hud + 0x54) != 0) goto L_1E72410;
            t3 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.hud);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E723BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1E723BC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E72410;
            if (x20 == 0) {
                x0 = t4;
                goto L_1E72428;
            }
            if (MEM64(x20 + 0x90) == 0) {
                x0 = MEM64(x20 + 0x90);
                goto L_1E72428;
            }
            t5 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(x20 + 0x90));
            if (t5 >= 0) goto L_1E72410;
            if (t5 >= 0) goto L_1E72410;
            t6 = UnityEngine.Random.get_value();
            if (t6 < 0) goto L_1E72420;
            L_1E72410:
            x0 = 0;
            L_1E72414:
            return x0;
            L_1E72420:
            x0 = 1;
            goto L_1E72414;
            L_1E72428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7242C Offset: 0x1E7242C
        public void .ctor()
        {
            this.HudFlickerEffectThreshold = *(0x2B42058);
            this.MaxTime = *(0x2B41780);
            this.MinTimeBeforeRepeat = *(0x2B42060);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
