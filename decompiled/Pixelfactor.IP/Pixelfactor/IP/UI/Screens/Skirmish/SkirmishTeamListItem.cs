// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 507
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishTeamListItem : ScrollListItem<SkirmishTeam>
    {
        // ---- Fields ----
        public ShipIconsController ShipIconsController; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40
        public Transform ShipsContainer; // 0x48
        public Image ShipImagePrefab; // 0x50

        // ---- Methods ----

        // RVA: 0x21B6FB4 Offset: 0x21B6FB4
        public override void Refresh()
        {
            if ((*(0x3B0C34B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B6FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishTeam>.Refresh()));
            *(0x3B0C34B) = 1;
            L_21B6FEC:
            if (MEM64(this + 0x18) == 0) goto L_21B7068;
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_21B7068;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, MEM64(MEM64(this + 0x18) + 0x18), MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_21B7068;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t1;
                goto L_21B7068;
            }
            Pixelfactor.IP.UI.Extensions.GraphicExtensions.SetAlpha(this.NameLabel, 0);
            Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.RefreshShipIcons(this);
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this); // tail call
            return;
            L_21B7068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B706C Offset: 0x21B706C
        private void RefreshShipIcons()
        {
            if ((*(0x3B0C34C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21B70CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SkirmishShipItem, ShipIconsController.ShipIconItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ShipIconsController.ShipIconItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishShipItem, ShipIconsController.ShipIconItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c.<RefreshShipIcons>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c));
            *(0x3B0C34C) = 1;
            L_21B70CC:
            if (MEM64(this + 0x18) == 0) goto L_21B71A8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c);
                x19 = this.ShipIconsController;
                x20 = MEM64(MEM64(this + 0x18) + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c));
                goto L_21B70F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c);
            x19 = this.ShipIconsController;
            x20 = MEM64(MEM64(this + 0x18) + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c));
            L_21B70F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21B7160;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<SkirmishShipItem, ShipIconsController.ShipIconItem>));
                goto L_21B711C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<SkirmishShipItem, ShipIconsController.ShipIconItem>));
            L_21B711C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B71A8;
            System.Func<object, ShipIconsController.ShipIconItem>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamListItem.<>c.<RefreshShipIcons>b__5_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_21B7160:
            t1 = System.Linq.Enumerable.Select<object, ShipIconsController.ShipIconItem>(x20, x21);
            t2 = System.Linq.Enumerable.ToList<ShipIconsController.ShipIconItem>(t1);
            if (x19 == 0) {
                x0 = t2;
                goto L_21B71A8;
            }
            Pixelfactor.IP.UI.Components.ShipIconsController.RefreshShipImages(x19, t2); // tail call
            return;
            L_21B71A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B71AC Offset: 0x21B71AC
        public void .ctor()
        {
            if ((*(0x3B0C34D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishTeam>..ctor()));
                goto L_21B71E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishTeam>..ctor()));
            *(0x3B0C34D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishTeam>..ctor()));
            L_21B71E0:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
