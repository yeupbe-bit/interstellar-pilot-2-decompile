// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.UniverseMap
// TypeDefIndex: 314
// ============================================================================
namespace Pixelfactor.IP.UI.UniverseMap
{
    public class UniverseMapSectorDisplayIcons : MonoBehaviour
    {
        // ---- Fields ----
        public Image PropertyImage; // 0x18
        private Sector sector; // 0x20

        // ---- Methods ----

        // RVA: 0x2156538 Offset: 0x2156538
        public void Refresh()
        {
        }

        // RVA: 0x215653C Offset: 0x215653C
        private void RefreshPropertyImage()
        {
            if ((*(0x3B0BFBF) & 1) != 0) {
                x19 = this;
                goto L_2156568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFBF) = 1;
            L_2156568:
            if (this.PropertyImage == 0) {
                x0 = this.PropertyImage;
                goto L_21565E4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PropertyImage);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.sector;
                goto L_215659C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.sector;
            L_215659C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21565C4;
            t3 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerProperty(this.sector);
            if (x20 != 0) {
                x0 = t3;
                goto L_21565CC;
            }
            x0 = t3;
            goto L_21565E4;
            L_21565C4:
            if (x20 == 0) {
                x0 = 0;
                goto L_21565E4;
            }
            x0 = 0;
            L_21565CC:
            UnityEngine.GameObject.SetActive(x20, (x0 & 1)); // tail call
            return;
            L_21565E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21565E8 Offset: 0x21565E8
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x21565F0 Offset: 0x21565F0
        public void set_Sector(Sector value)
        {
            this.sector = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x21565F8 Offset: 0x21565F8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
