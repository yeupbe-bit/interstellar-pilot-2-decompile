// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 306
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitConditionControllerStatic : MonoBehaviour
    {
        // ---- Fields ----
        private bool localUnitHasShields; // 0x18
        public Image HullWidget; // 0x20
        private Unit localUnit; // 0x28
        public Image[] ShieldBarWidgets; // 0x30

        // ---- Methods ----

        // RVA: 0x2153344 Offset: 0x2153344
        private void Awake()
        {
            return;
        }

        // RVA: 0x2153348 Offset: 0x2153348
        public Unit get_LocalUnit()
        {
            return this.localUnit;
        }

        // RVA: 0x2153350 Offset: 0x2153350
        public void set_LocalUnit(Unit value)
        {
            if ((*(0x3B0BF98) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_215339C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF98) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_215339C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x22 = this.localUnit;
                goto L_21533B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x28);
            x22 = this.localUnit;
            L_21533B4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2153508;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_21533EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_21533EC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2153508;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2153584;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1C8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_2153508;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = this.HullWidget;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2153434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = this.HullWidget;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2153434:
            if (*(0x3B067FB) != 0) goto L_2153454;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2153454:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2153468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2153468:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2153584;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_2153584;
            }
            t4 = Pixelfactor.IP.Engine.EngineResources.GetUnitThumbnailSpriteOrCargoClassSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(x20));
            if (x21 == 0) {
                x0 = t4;
                goto L_2153584;
            }
            UnityEngine.UI.Image.set_sprite(x21, t4);
            if (MEM64(x20) == 0) goto L_2153584;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20) + 0x88);
                goto L_21534B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20) + 0x88);
            L_21534B8:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_215351C;
            if (MEM64(x20) == 0) {
                x0 = t5;
                goto L_2153584;
            }
            if (MEM64(MEM64(x20) + 0x88) == 0) {
                x0 = t5;
                goto L_2153584;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x20) + 0x88) + 0x158);
                goto L_21534F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(MEM64(x20) + 0x88) + 0x158);
            L_21534F0:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            x1 = (t6 & 1);
            goto L_2153520;
            L_2153508:
            return;
            L_215351C:
            x1 = 0;
            L_2153520:
            this.localUnitHasShields = x1;
            Pixelfactor.IP.UI.UnitConditionControllerStatic.SetShieldWidgetsEnabled(this, x1);
            if (this.localUnitHasShields == 0) goto L_2153550;
            x20 = 0;
            L_2153538:
            Pixelfactor.IP.UI.UnitConditionControllerStatic.SetShieldWidgetColor(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_2153538;
            }
            L_2153550:
            t7 = Pixelfactor.IP.UI.UnitConditionControllerStatic.GetHullWidgetColor(this);
            if (this.HullWidget == 0) {
                x0 = t7;
                goto L_2153584;
            }
            goto MEM64(MEM64(this.HullWidget) + 0x2A8); // indirect jump / switch
            L_2153584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21535C4 Offset: 0x21535C4
        public Color GetHullWidgetColor()
        {
            if ((*(0x3B0BF99) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21535FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF99) = 1;
            L_21535FC:
            if (this.localUnit == 0) goto L_2153714;
            if (MEM64(this.localUnit + 0xE0) == 0) {
                x0 = MEM64(this.localUnit + 0xE0);
                goto L_2153714;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ApplyThumbnailHullColor(MEM64(this.localUnit + 0xE0));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2153680;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2153630;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2153630:
            if (*(0x3B067FB) != 0) goto L_2153650;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2153650:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2153664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2153664:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2153714;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), this.localUnit);
            x0 = t2;
            goto L_2153708;
            L_2153680:
            if (this.localUnit == 0) goto L_2153714;
            if (MEM64(this.localUnit + 0xE0) == 0) goto L_2153714;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.localUnit + 0xE0) + 0x40);
                goto L_21536AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this.localUnit + 0xE0) + 0x40);
            L_21536AC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                f0 = ?;
                x0 = t3;
                goto L_21536FC;
            }
            if (this.localUnit == 0) {
                x0 = t3;
                goto L_2153714;
            }
            if (MEM64(this.localUnit + 0xE0) == 0) {
                x0 = t3;
                goto L_2153714;
            }
            if (MEM64(MEM64(this.localUnit + 0xE0) + 0x40) == 0) {
                x0 = t3;
                goto L_2153714;
            }
            if (MEM8(MEM64(MEM64(this.localUnit + 0xE0) + 0x40) + 0x68) == 0) {
                x0 = t3;
                goto L_2153708;
            }
            x0 = t3;
            goto L_2153708;
            L_21536FC:
            L_2153708:
            return x0;
            L_2153714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153588 Offset: 0x2153588
        public void RefreshShieldWidgetsActive()
        {
            Pixelfactor.IP.UI.UnitConditionControllerStatic.SetShieldWidgetsEnabled(this, this.localUnitHasShields); // tail call
            return;
        }

        // RVA: 0x2153718 Offset: 0x2153718
        private void SetShieldWidgetsEnabled(bool enabled)
        {
            if ((*(0x3B0BF9A) & 1) != 0) {
                x0 = this;
                x1 = enabled;
                x19 = this;
                x20 = enabled;
                goto L_2153750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF9A) = 1;
            L_2153750:
            x20 = (enabled & 1);
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = 4;
            L_2153760:
            if (this.ShieldBarWidgets == 0) goto L_21537F0;
            if ((x23 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x24 = (x23 - 4);
                goto L_21537D0;
            }
            if ((x23 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) goto L_21537F4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.ShieldBarWidgets[x23]);
                x24 = (x23 - 4);
                goto L_2153794;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.ShieldBarWidgets[x23]);
            x24 = (x23 - 4);
            L_2153794:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21537D0;
            }
            if (this.ShieldBarWidgets == 0) {
                x0 = t1;
                goto L_21537F0;
            }
            if (x24 >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x0 = t1;
                goto L_21537F4;
            }
            if (MEM64(this.ShieldBarWidgets[x23]) == 0) {
                x0 = MEM64(this.ShieldBarWidgets[x23]);
                goto L_21537F0;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(this.ShieldBarWidgets[x23]), x20);
            L_21537D0:
            if ((x23 + 1) != 10) {
                x23 = (x23 + 1);
                goto L_2153760;
            }
            return;
            L_21537F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21537F4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2153590 Offset: 0x2153590
        private void SetShieldWidgetsColor()
        {
            x19 = this;
            x20 = 0;
            L_21535A0:
            Pixelfactor.IP.UI.UnitConditionControllerStatic.SetShieldWidgetColor(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_21535A0;
            }
            return;
        }

        // RVA: 0x21537F8 Offset: 0x21537F8
        private void SetShieldWidgetColor(int index)
        {
            if ((*(0x3B0BF9B) & 1) != 0) {
                x0 = this;
                x1 = index;
                x19 = index;
                x20 = this;
                goto L_215382C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BF9B) = 1;
            L_215382C:
            if (this.ShieldBarWidgets == 0) goto L_21538D4;
            if (MEM32(this.ShieldBarWidgets + 0x18) <= index) goto L_21538D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64((this.ShieldBarWidgets + index) + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2153860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64((this.ShieldBarWidgets + index) + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2153860:
            if (*(0x3B067FB) != 0) goto L_2153880;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2153880:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2153894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2153894:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21538D4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitShieldColor(MEM64(MEM64(x0 + 0xB8) + 0x10), this.localUnit, index);
            if (x21 == 0) {
                x0 = t1;
                goto L_21538D4;
            }
            goto MEM64(MEM64(x21) + 0x2A8); // indirect jump / switch
            L_21538D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21538D8:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21538DC Offset: 0x21538DC
        public void .ctor()
        {
            if ((*(0x3B0BF9C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.UI.Image[]));
                goto L_2153910;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.UI.Image[]));
            *(0x3B0BF9C) = 1;
            x21 = &slot(typeof(UnityEngine.UI.Image[]));
            L_2153910:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            this.ShieldBarWidgets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
