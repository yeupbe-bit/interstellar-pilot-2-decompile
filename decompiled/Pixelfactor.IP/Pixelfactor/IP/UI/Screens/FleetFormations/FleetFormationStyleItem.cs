// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FleetFormations
// TypeDefIndex: 759
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FleetFormations
{
    public class FleetFormationStyleItem : ScrollListItem<FleetFormationStyle>
    {
        // ---- Fields ----
        public TextMeshProUGUI Label; // 0x38
        public Image FormationImage; // 0x40

        // ---- Methods ----

        // RVA: 0x1E8545C Offset: 0x1E8545C
        public override void Refresh()
        {
            if ((*(0x3B0A56B) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>.Refresh()));
                goto L_1E85490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>.Refresh()));
            *(0x3B0A56B) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>.Refresh()));
            L_1E85490:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1E854E4;
            if (this.Label == 0) {
                x0 = this.Label;
                goto L_1E854E4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.Label) + 0x558))(this.Label, MEM64(MEM64(this + 0x18) + 0x20), MEM64(MEM64(this.Label) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1E854E4;
            }
            if (this.FormationImage == 0) {
                x0 = this.FormationImage;
                goto L_1E854E4;
            }
            UnityEngine.UI.Image.set_sprite(this.FormationImage, MEM64(MEM64(this + 0x18) + 0x30)); // tail call
            return;
            L_1E854E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E854E8 Offset: 0x1E854E8
        public void .ctor()
        {
            if ((*(0x3B0A56C) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>..ctor()));
                goto L_1E8551C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>..ctor()));
            *(0x3B0A56C) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<FleetFormationStyle>..ctor()));
            L_1E8551C:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
