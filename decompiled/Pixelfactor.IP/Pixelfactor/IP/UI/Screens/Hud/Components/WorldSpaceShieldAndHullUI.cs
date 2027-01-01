// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.Components
// TypeDefIndex: 723
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.Components
{
    public class WorldSpaceShieldAndHullUI : HudShieldAndHullUI
    {
        // ---- Fields ----
        public float ManualScale; // 0xB0
        public float UnitShieldRingRadiusMultiplier; // 0xB4
        public Transform WorldRoot; // 0xB8
        public Canvas Canvas; // 0xC0

        // ---- Methods ----

        // RVA: 0x1E7ADB4 Offset: 0x1E7ADB4
        public override void Tick()
        {
            if ((*(0x3B0A4E7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E7ADEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4E7) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E7ADEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x70);
                goto L_1E7AE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x70);
            L_1E7AE00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E7AF3C;
            if (MEM64(this + 0x70) == 0) {
                x0 = MEM64(this + 0x70);
                goto L_1E7AF50;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x70)) + 0x1C8))(MEM64(this + 0x70), MEM64(MEM64(MEM64(this + 0x70)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1E7AF3C;
            if (this.WorldRoot == 0) {
                x0 = this.WorldRoot;
                goto L_1E7AF50;
            }
            t3 = UnityEngine.Component.get_transform(this.WorldRoot);
            if (MEM64(this + 0x70) == 0) {
                x0 = t3;
                goto L_1E7AF50;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this + 0x70));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E7AF50;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (MEM64(this + 0x70) == 0) {
                x0 = t5;
                goto L_1E7AF50;
            }
            if (MEM64(MEM64(this + 0x70) + 0xE0) == 0) {
                x0 = t5;
                goto L_1E7AF50;
            }
            if (MEM64(MEM64(MEM64(this + 0x70) + 0xE0) + 0x40) == 0) {
                x0 = t5;
                goto L_1E7AF50;
            }
            if (t3 == 0) {
                x0 = t5;
                goto L_1E7AF50;
            }
            UnityEngine.Transform.set_position(t3, 0);
            if (this.WorldRoot == 0) {
                x0 = this.WorldRoot;
                goto L_1E7AF50;
            }
            t6 = UnityEngine.Component.get_transform(this.WorldRoot);
            if (MEM64(this + 0x70) == 0) {
                x0 = t6;
                goto L_1E7AF50;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(this + 0x70));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E7AF50;
            }
            UnityEngine.Transform.get_eulerAngles(t7);
            t8 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t6 == 0) {
                x0 = t8;
                goto L_1E7AF50;
            }
            UnityEngine.Transform.set_localRotation(t6, 0);
            if (MEM64(this + 0x70) == 0) goto L_1E7AF50;
            t9 = Pixelfactor.IP.UI.Screens.Hud.Components.WorldSpaceShieldAndHullUI.GetScale(this, MEM64(MEM64(this + 0x70) + 0xE0));
            if (this.WorldRoot == 0) {
                x0 = this.WorldRoot;
                goto L_1E7AF50;
            }
            t10 = UnityEngine.Component.get_transform(this.WorldRoot);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E7AF50;
            }
            UnityEngine.Transform.set_localScale(t10, 0);
            L_1E7AF3C:
            Pixelfactor.IP.UI.Screens.Hud.Components.HudShieldAndHullUI.Tick(this); // tail call
            return;
            L_1E7AF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AFAC Offset: 0x1E7AFAC
        protected override void SetEnabled(bool enabled)
        {
            if (this.Canvas == 0) {
                x0 = this.Canvas;
                x1 = enabled;
                goto L_1E7AFC8;
            }
            UnityEngine.Behaviour.set_enabled(this.Canvas, (enabled & 1)); // tail call
            return;
            L_1E7AFC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AF54 Offset: 0x1E7AF54
        public float GetScale(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_1E7AFA8;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(unitClass);
            if (MEM64(unitClass + 0x40) == 0) goto L_1E7AFA8;
            return x0;
            L_1E7AFA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7AFCC Offset: 0x1E7AFCC
        protected override void RepositionTargetShieldBearing()
        {
            if ((*(0x3B0A4E8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E7B000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4E8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E7B000:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x80);
                goto L_1E7B014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x80);
            L_1E7B014:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E7B0CC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x90);
                goto L_1E7B03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x90);
            L_1E7B03C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E7B0CC;
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1E7B0D8;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this + 0x90));
            if (t3 == 0) {
                x0 = t3;
                goto L_1E7B0D8;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (MEM64(this + 0x70) == 0) {
                x0 = t4;
                goto L_1E7B0D8;
            }
            t5 = Pixelfactor.IP.Engine.Unit.GetShieldIndex(MEM64(this + 0x70), 0);
            if (MEM64(this + 0x80) == 0) {
                x0 = t5;
                goto L_1E7B0D8;
            }
            t6 = UnityEngine.Component.get_transform(MEM64(this + 0x80));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E7B0D8;
            }
            UnityEngine.Transform.set_localEulerAngles(t6, 0); // tail call
            return;
            L_1E7B0CC:
            return;
            L_1E7B0D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7B0DC Offset: 0x1E7B0DC
        public void .ctor()
        {
            this.UnitShieldRingRadiusMultiplier = 0x3f800000;
            Pixelfactor.IP.UnitConditionControllerUI.ctor(this); // tail call
            return;
        }
    }
}
