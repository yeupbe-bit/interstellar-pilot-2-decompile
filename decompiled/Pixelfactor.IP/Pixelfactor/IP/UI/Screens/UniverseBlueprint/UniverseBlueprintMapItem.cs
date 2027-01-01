// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseBlueprint
// TypeDefIndex: 391
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseBlueprint
{
    public class UniverseBlueprintMapItem : MonoBehaviour
    {
        // ---- Fields ----
        public UniverseBlueprintSectorIcons SectorDisplayIcons; // 0x18
        public Text NameLabel; // 0x20
        public SectorBlueprint Sector; // 0x28
        public Graphic Sprite; // 0x30
        private UniverseBlueprintDrawer universeDrawer; // 0x38
        public Toggle Toggle; // 0x40

        // ---- Methods ----

        // RVA: 0x2186A9C Offset: 0x2186A9C
        public UniverseBlueprintDrawer get_UniverseDrawer()
        {
            return this.universeDrawer;
        }

        // RVA: 0x2186AA4 Offset: 0x2186AA4
        public void set_UniverseDrawer(UniverseBlueprintDrawer value)
        {
            this.universeDrawer = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x2186AAC Offset: 0x2186AAC
        public Vector3 CalcLocalPosition()
        {
            if (this.universeDrawer == 0) {
                x0 = this;
                goto L_2186AEC;
            }
            t1 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this.universeDrawer, this.Sector);
            return t1;
            L_2186AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186AF0 Offset: 0x2186AF0
        public void Reposition()
        {
            if (this.Sector == 0) goto L_2186B5C;
            t1 = UnityEngine.Component.get_transform(this);
            t2 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintMapItem.CalcLocalPosition(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_2186B68;
            }
            UnityEngine.Transform.set_localPosition(t1, 0);
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_2186B68;
            }
            t3 = UnityEngine.Component.get_transform(this.NameLabel);
            if (this.universeDrawer == 0) {
                x0 = t3;
                goto L_2186B68;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_2186B68;
            }
            UnityEngine.Transform.set_localPosition(t3, 0); // tail call
            return;
            L_2186B5C:
            return;
            L_2186B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218689C Offset: 0x218689C
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintMapItem.Reposition(this);
            if (this.Sector == 0) {
                x0 = this.NameLabel;
                x19 = this;
                goto L_21868D4;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_218696C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(this.Sector + 0x40), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            goto L_21868EC;
            L_21868D4:
            if (x0 == 0) goto L_218696C;
            t2 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x5E8))(x0, 0, MEM64(MEM64(x0) + 0x5F0), x3, x4, x5, x6, x7);
            L_21868EC:
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_218696C;
            }
            MEM64(this.SectorDisplayIcons + 0x30) = this.Sector;
            IL2CPP_WRITE_BARRIER((this.SectorDisplayIcons + 0x30), this.Sector);
            if (this.SectorDisplayIcons == 0) goto L_218696C;
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintSectorIcons.RefreshAsteroidImage(this.SectorDisplayIcons);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintSectorIcons.RefreshPlanetImage(this.SectorDisplayIcons);
            if (this.Sector == 0) goto L_218696C;
            if (this.Sprite == 0) {
                x0 = this.Sprite;
                goto L_218696C;
            }
            t3 = UnityEngine.Component.get_transform(this.Sprite);
            if (t3 == 0) {
                x0 = t3;
                goto L_218696C;
            }
            UnityEngine.Transform.set_localScale(t3, 0); // tail call
            return;
            L_218696C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186B84 Offset: 0x2186B84
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
