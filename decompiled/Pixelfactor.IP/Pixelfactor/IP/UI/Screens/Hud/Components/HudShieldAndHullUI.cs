// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.Components
// TypeDefIndex: 721
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.Components
{
    public class HudShieldAndHullUI : UnitConditionControllerUI
    {
        // ---- Fields ----
        public Transform ShieldsRoot; // 0xA0
        public Transform HullRoot; // 0xA8

        // ---- Methods ----

        // RVA: 0x1E7A848 Offset: 0x1E7A848
        public override void Tick()
        {
            if ((*(0x3B0A4E3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7A87C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4E3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7A87C:
            Pixelfactor.IP.UnitConditionControllerUI.Tick(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E7A898;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E7A898:
            if (*(0x3B067FB) != 0) goto L_1E7A8B8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7A8B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7A8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7A8CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7A924;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                goto L_1E7A924;
            }
            t1 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7A924;
            }
            if (MEM8(t1 + 0x2D) == 0) goto L_1E7A918;
            t2 = Pixelfactor.IP.UI.Screens.Hud.Components.HudShieldAndHullUI.ShouldShowShieldAndHull(this);
            goto MEM64(MEM64(this) + 0x198); // indirect jump / switch
            L_1E7A918:
            return;
            L_1E7A924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AA58 Offset: 0x1E7AA58
        protected virtual void SetEnabled(bool enabled)
        {
            if (this.HullRoot == 0) {
                x0 = this.HullRoot;
                x1 = enabled;
                goto L_1E7AAB0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.HullRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7AAB0;
            }
            UnityEngine.GameObject.SetActive(t1, (enabled & 1));
            if (this.ShieldsRoot == 0) {
                x0 = this.ShieldsRoot;
                goto L_1E7AAB0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ShieldsRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7AAB0;
            }
            UnityEngine.GameObject.SetActive(t2, (enabled & 1)); // tail call
            return;
            L_1E7AAB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7A928 Offset: 0x1E7A928
        public bool ShouldShowShieldAndHull()
        {
            if ((*(0x3B0A4E4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7A968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4E4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7A968:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E7A978;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E7A978:
            if (*(0x3B067FB) != 0) goto L_1E7A998;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7A998:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7A9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7A9AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7AA54;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480);
                goto L_1E7AA54;
            }
            t1 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_AlwaysShowShieldAndHull(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480));
            if ((t1 & 1) != 0) goto L_1E7AA1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(this + 0x70);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E7A9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(this + 0x70);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E7A9E8:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsShieldDamaged(x20);
            if ((t2 & 1) != 0) goto L_1E7AA1C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x70);
                goto L_1E7AA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x70);
            L_1E7AA0C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsHullDamaged(x20);
            if ((t3 & 1) == 0) goto L_1E7AA2C;
            L_1E7AA1C:
            return 1;
            L_1E7AA2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this + 0x70);
                goto L_1E7AA40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this + 0x70);
            L_1E7AA40:
            return Pixelfactor.IP.Engine.UnitExtensions.IsShieldDisabled(x19); // tail call
            L_1E7AA54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AAB4 Offset: 0x1E7AAB4
        public void .ctor()
        {
            Pixelfactor.IP.UnitConditionControllerUI.ctor(this); // tail call
            return;
        }
    }
}
