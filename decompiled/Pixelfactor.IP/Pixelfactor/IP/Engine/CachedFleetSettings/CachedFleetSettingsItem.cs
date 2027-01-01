// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CachedFleetSettings
// TypeDefIndex: 2274
// ============================================================================
namespace Pixelfactor.IP.Engine.CachedFleetSettings
{
    public class CachedFleetSettingsItem
    {
        // ---- Fields ----
        private ModelFleetSettings <FleetSettings>k__BackingField; // 0x10
        private SectorTarget <HomeBase>k__BackingField; // 0x18
        private int <FormationId>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x2147C60 Offset: 0x2147C60
        public ModelFleetSettings get_FleetSettings()
        {
            return this.<FleetSettings>k__BackingField;
        }

        // RVA: 0x2147C68 Offset: 0x2147C68
        public void set_FleetSettings(ModelFleetSettings value)
        {
            this.<FleetSettings>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2147C70 Offset: 0x2147C70
        public SectorTarget get_HomeBase()
        {
            return this.<HomeBase>k__BackingField;
        }

        // RVA: 0x2147C78 Offset: 0x2147C78
        public void set_HomeBase(SectorTarget value)
        {
            this.<HomeBase>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2147C80 Offset: 0x2147C80
        public int get_FormationId()
        {
            return this.<FormationId>k__BackingField;
        }

        // RVA: 0x2147C88 Offset: 0x2147C88
        public void set_FormationId(int value)
        {
            this.<FormationId>k__BackingField = value;
            return;
        }

        // RVA: 0x2147C90 Offset: 0x2147C90
        public bool IsSameAs(CachedFleetSettingsItem item)
        {
            if (item == 0) {
                x0 = this;
                x1 = item;
                goto L_2147D10;
            }
            if (this.<FormationId>k__BackingField != MEM32(item + 0x20)) goto L_2147D00;
            if ((((this.<HomeBase>k__BackingField != 0 ? 1 : 0) ^ (MEM64(item + 0x18) != 0 ? 1 : 0)) & 1) != 0) goto L_2147D00;
            if (this.<HomeBase>k__BackingField == 0) {
                x1 = MEM64(item + 0x18);
                x19 = item;
                x20 = this;
                goto L_2147CE4;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.IsSameTargetAs(this.<HomeBase>k__BackingField, MEM64(item + 0x18));
            if ((t1 & 1) == 0) goto L_2147D00;
            L_2147CE4:
            if (this.<FleetSettings>k__BackingField == 0) {
                x0 = this.<FleetSettings>k__BackingField;
                goto L_2147D10;
            }
            return Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSettings.AreSameAs(this.<FleetSettings>k__BackingField, MEM64(item + 0x10)); // tail call
            L_2147D00:
            return 0;
            L_2147D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21478F8 Offset: 0x21478F8
        public void .ctor()
        {
            this.<FormationId>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
