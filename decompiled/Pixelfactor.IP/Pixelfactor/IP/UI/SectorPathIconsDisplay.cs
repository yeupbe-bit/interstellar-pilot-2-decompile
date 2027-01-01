// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 249
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SectorPathIconsDisplay : MonoBehaviour
    {
        // ---- Fields ----
        public Graphic MissionPathIcon; // 0x18
        public Graphic CustomPathIcon; // 0x20
        private Sector sector; // 0x28

        // ---- Methods ----

        // RVA: 0x20A9E98 Offset: 0x20A9E98
        private void OnEnable()
        {
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_20A9EE4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.MissionPathIcon);
            if (t1 == 0) {
                x0 = t1;
                goto L_20A9EE4;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_20A9EE4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CustomPathIcon);
            if (t2 == 0) {
                x0 = t2;
                goto L_20A9EE4;
            }
            UnityEngine.GameObject.SetActive(t2, 0); // tail call
            return;
            L_20A9EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A9EE8 Offset: 0x20A9EE8
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x20A9EF0 Offset: 0x20A9EF0
        public void set_Sector(Sector value)
        {
            if ((*(0x3B0B950) & 1) != 0) {
                x19 = this;
                x21 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20A9F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B950) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20A9F2C:
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x28);
                x21 = MEM64((this + 0x28));
                goto L_20A9F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x28);
            x21 = MEM64((this + 0x28));
            L_20A9F54:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20A9FAC;
            if (MEM64(x20) == 0) {
                x0 = t1;
                goto L_20A9FBC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x20) + 0x90);
                goto L_20A9F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x20) + 0x90);
            L_20A9F84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20A9FAC;
            Pixelfactor.IP.UI.SectorPathIconsDisplay.UpdatePathIconColors(this); // tail call
            return;
            L_20A9FAC:
            return;
            L_20A9FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA040 Offset: 0x20AA040
        public void Refresh()
        {
            Pixelfactor.IP.UI.SectorPathIconsDisplay.UpdateMissionPathIcon(this);
            Pixelfactor.IP.UI.SectorPathIconsDisplay.UpdateCustomPathIcon(this); // tail call
            return;
        }

        // RVA: 0x20AA104 Offset: 0x20AA104
        private void UpdateCustomPathIcon()
        {
            if ((*(0x3B0B951) & 1) != 0) {
                x19 = this;
                goto L_20AA130;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B951) = 1;
            L_20AA130:
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_20AA1AC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.CustomPathIcon);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.sector;
                goto L_20AA164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.sector;
            L_20AA164:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20AA18C;
            t3 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerCustomWaypointTarget(this.sector);
            if (x20 != 0) {
                x0 = t3;
                goto L_20AA194;
            }
            x0 = t3;
            goto L_20AA1AC;
            L_20AA18C:
            if (x20 == 0) {
                x0 = 0;
                goto L_20AA1AC;
            }
            x0 = 0;
            L_20AA194:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_20AA1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA058 Offset: 0x20AA058
        private void UpdateMissionPathIcon()
        {
            if ((*(0x3B0B952) & 1) != 0) {
                x19 = this;
                goto L_20AA084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B952) = 1;
            L_20AA084:
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_20AA100;
            }
            t1 = UnityEngine.Component.get_gameObject(this.MissionPathIcon);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.sector;
                goto L_20AA0B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.sector;
            L_20AA0B8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_20AA0E0;
            t3 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerMissionWaypointTarget(this.sector);
            if (x20 != 0) {
                x0 = t3;
                goto L_20AA0E8;
            }
            x0 = t3;
            goto L_20AA100;
            L_20AA0E0:
            if (x20 == 0) {
                x0 = 0;
                goto L_20AA100;
            }
            x0 = 0;
            L_20AA0E8:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_20AA100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A9FC0 Offset: 0x20A9FC0
        private void UpdatePathIconColors()
        {
            if (this.sector == 0) {
                x0 = this;
                goto L_20AA03C;
            }
            if (MEM64(this.sector + 0x90) == 0) goto L_20AA03C;
            if (this.CustomPathIcon == 0) {
                x0 = this.CustomPathIcon;
                goto L_20AA03C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.CustomPathIcon) + 0x2A8))(this.CustomPathIcon, MEM64(MEM64(this.CustomPathIcon) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.sector == 0) {
                x0 = t1;
                goto L_20AA03C;
            }
            if (MEM64(this.sector + 0x90) == 0) {
                x0 = t1;
                goto L_20AA03C;
            }
            if (this.MissionPathIcon == 0) {
                x0 = this.MissionPathIcon;
                goto L_20AA03C;
            }
            goto MEM64(MEM64(this.MissionPathIcon) + 0x2A8); // indirect jump / switch
            L_20AA03C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AA1B0 Offset: 0x20AA1B0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
