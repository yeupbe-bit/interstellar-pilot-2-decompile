// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 311
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitPathIconsDisplay : MonoBehaviour
    {
        // ---- Fields ----
        public Graphic MissionPathIcon; // 0x18
        public Graphic CustomPathIcon; // 0x20
        public GameObject BountyIcon; // 0x28
        private Unit unit; // 0x30

        // ---- Methods ----

        // RVA: 0x2155A70 Offset: 0x2155A70
        private void OnEnable()
        {
            if ((*(0x3B0BFB6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2155AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFB6) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2155AA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MissionPathIcon;
                goto L_2155AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MissionPathIcon;
            L_2155AB8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2155AEC;
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_2155B90;
            }
            t2 = UnityEngine.Component.get_gameObject(this.MissionPathIcon);
            if (t2 == 0) {
                x0 = t2;
                goto L_2155B90;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            L_2155AEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CustomPathIcon;
                goto L_2155B00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CustomPathIcon;
            L_2155B00:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2155B34;
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_2155B90;
            }
            t4 = UnityEngine.Component.get_gameObject(this.CustomPathIcon);
            if (t4 == 0) {
                x0 = t4;
                goto L_2155B90;
            }
            UnityEngine.GameObject.SetActive(t4, 0);
            L_2155B34:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BountyIcon;
                goto L_2155B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BountyIcon;
            L_2155B48:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2155B84;
            if (this.BountyIcon == 0) {
                x0 = this.BountyIcon;
                goto L_2155B90;
            }
            t6 = UnityEngine.GameObject.get_gameObject(this.BountyIcon);
            if (t6 == 0) {
                x0 = t6;
                goto L_2155B90;
            }
            UnityEngine.GameObject.SetActive(t6, 0); // tail call
            return;
            L_2155B84:
            return;
            L_2155B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155B94 Offset: 0x2155B94
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x2155820 Offset: 0x2155820
        public void set_Unit(Unit value)
        {
            if ((*(0x3B0BFB7) & 1) != 0) {
                x19 = this;
                x21 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_215585C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFB7) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_215585C:
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x30);
                x21 = MEM64((this + 0x30));
                goto L_2155884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x30);
            x21 = MEM64((this + 0x30));
            L_2155884:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21558DC;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_21558EC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20) + 0xA0);
                goto L_21558B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x20) + 0xA0);
            L_21558B4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21558DC;
            Pixelfactor.IP.UI.UnitPathIconsDisplay.UpdatePathIconColors(this); // tail call
            return;
            L_21558DC:
            return;
            L_21558EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155D4C Offset: 0x2155D4C
        private void Update()
        {
            if ((*(0x3B0BFB8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2155D8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFB8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2155D8C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_2155DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_2155DA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2155E5C;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_2155E88;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.unit) + 0x1C8))(this.unit, MEM64(MEM64(this.unit) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_2155E5C;
            Pixelfactor.IP.UI.UnitPathIconsDisplay.UpdateMissionPathIcon(this);
            Pixelfactor.IP.UI.UnitPathIconsDisplay.UpdateCustomPathIcon(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BountyIcon;
                goto L_2155DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BountyIcon;
            L_2155DF0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2155E5C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BountyIcon;
                x21 = this.unit;
                goto L_2155E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BountyIcon;
            x21 = this.unit;
            L_2155E18:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2155E68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.unit;
                goto L_2155E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.unit;
            L_2155E48:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.UnitPilotHasBounty(x19);
            if (x20 != 0) {
                x0 = t5;
                goto L_2155E70;
            }
            x0 = t5;
            goto L_2155E88;
            L_2155E5C:
            return;
            L_2155E68:
            if (x20 == 0) {
                x0 = 0;
                goto L_2155E88;
            }
            x0 = 0;
            L_2155E70:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_2155E88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155FA8 Offset: 0x2155FA8
        private void UpdateCustomPathIcon()
        {
            if ((*(0x3B0BFB9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2155FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFB9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2155FE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CustomPathIcon;
                goto L_2155FFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CustomPathIcon;
            L_2155FFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2156088;
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_21560C0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CustomPathIcon);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.unit;
                goto L_215603C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = this.unit;
            L_215603C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2156068;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_21560C0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            if (t4 != 0x800) goto L_2156094;
            L_2156068:
            if (x20 == 0) {
                x0 = 0;
                goto L_21560C0;
            }
            x0 = 0;
            L_2156070:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_2156088:
            return;
            L_2156094:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.unit;
                goto L_21560B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.unit;
            L_21560B0:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(x19);
            if (x20 != 0) {
                x0 = t5;
                goto L_2156070;
            }
            x0 = t5;
            L_21560C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155E8C Offset: 0x2155E8C
        private void UpdateMissionPathIcon()
        {
            if ((*(0x3B0BFBA) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2155ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BFBA) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2155ECC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MissionPathIcon;
                goto L_2155EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MissionPathIcon;
            L_2155EE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2155F6C;
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_2155FA4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.MissionPathIcon);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.unit;
                goto L_2155F20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = this.unit;
            L_2155F20:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2155F4C;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_2155FA4;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.unit);
            if (t4 != 0x800) goto L_2155F78;
            L_2155F4C:
            if (x20 == 0) {
                x0 = 0;
                goto L_2155FA4;
            }
            x0 = 0;
            L_2155F54:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_2155F6C:
            return;
            L_2155F78:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = this.unit;
                goto L_2155F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = this.unit;
            L_2155F94:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(x19);
            if (x20 != 0) {
                x0 = t5;
                goto L_2155F54;
            }
            x0 = t5;
            L_2155FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155B9C Offset: 0x2155B9C
        private void UpdatePathIconColors()
        {
            if ((*(0x3B0BFBB) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2155BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFBB) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2155BE0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CustomPathIcon;
                goto L_2155BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CustomPathIcon;
            L_2155BF4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_2155C8C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.CustomPathIcon;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = 0x3b06000;
                goto L_2155C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.CustomPathIcon;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0x3b06000;
            L_2155C28:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2155C44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2155C44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2155C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2155C58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2155D48;
            if (x20 == 0) goto L_2155D48;
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_2155C8C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.MissionPathIcon;
                goto L_2155CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.MissionPathIcon;
            L_2155CA0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2155D38;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.MissionPathIcon;
                goto L_2155CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.MissionPathIcon;
            L_2155CC8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2155CE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2155CE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2155CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2155CF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2155D48;
            if (x19 == 0) goto L_2155D48;
            goto MEM64(MEM64(x19) + 0x2A8); // indirect jump / switch
            L_2155D38:
            return;
            L_2155D48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21560C4 Offset: 0x21560C4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
