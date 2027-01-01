// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CachedFleetSettings
// TypeDefIndex: 2275
// ============================================================================
namespace Pixelfactor.IP.Engine.CachedFleetSettings
{
    public class DefaultPlayerFleetSettings
    {
        // ---- Fields ----
        private ModelFleetSettings <FleetSettings>k__BackingField; // 0x10
        private SectorTarget <HomeBase>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x2147D14 Offset: 0x2147D14
        public ModelFleetSettings get_FleetSettings()
        {
            return this.<FleetSettings>k__BackingField;
        }

        // RVA: 0x2147D1C Offset: 0x2147D1C
        public void set_FleetSettings(ModelFleetSettings value)
        {
            this.<FleetSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2147D24 Offset: 0x2147D24
        public SectorTarget get_HomeBase()
        {
            return this.<HomeBase>k__BackingField;
        }

        // RVA: 0x2147D2C Offset: 0x2147D2C
        public void set_HomeBase(SectorTarget value)
        {
            this.<HomeBase>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2147D34 Offset: 0x2147D34
        public bool IsSameAs(CachedFleetSettingsItem item)
        {
            if (item == 0) {
                x0 = this;
                x1 = item;
                goto L_2147DA4;
            }
            if ((((this.<HomeBase>k__BackingField != 0 ? 1 : 0) ^ (MEM64(item + 0x18) != 0 ? 1 : 0)) & 1) != 0) goto L_2147D94;
            if (this.<HomeBase>k__BackingField == 0) {
                x1 = MEM64(item + 0x18);
                x19 = item;
                x20 = this;
                goto L_2147D78;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.IsSameTargetAs(this.<HomeBase>k__BackingField, MEM64(item + 0x18));
            if ((t1 & 1) == 0) goto L_2147D94;
            L_2147D78:
            if (this.<FleetSettings>k__BackingField == 0) {
                x0 = this.<FleetSettings>k__BackingField;
                goto L_2147DA4;
            }
            return Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.AreSameAs(this.<FleetSettings>k__BackingField, MEM64(item + 0x10)); // tail call
            L_2147D94:
            return 0;
            L_2147DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2147DA8 Offset: 0x2147DA8
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
