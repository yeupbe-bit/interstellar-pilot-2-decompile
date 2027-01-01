// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9904
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPlayerFleetSettings
    {
        // ---- Fields ----
        private bool <NotifyWhenOrderComplete>k__BackingField; // 0x10
        private bool <NotifyWhenScannedHostile>k__BackingField; // 0x11
        private bool <NotifyWhenAbandonedUnitFound>k__BackingField; // 0x12
        private bool <NotifyWhenAbandonedCargoFound>k__BackingField; // 0x13

        // ---- Methods ----

        // RVA: 0x1E5BBE8 Offset: 0x1E5BBE8
        public bool get_NotifyWhenOrderComplete()
        {
            return this.<NotifyWhenOrderComplete>k__BackingField;
        }

        // RVA: 0x1E5BBF0 Offset: 0x1E5BBF0
        public void set_NotifyWhenOrderComplete(bool value)
        {
            this.<NotifyWhenOrderComplete>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BBFC Offset: 0x1E5BBFC
        public bool get_NotifyWhenScannedHostile()
        {
            return this.<NotifyWhenScannedHostile>k__BackingField;
        }

        // RVA: 0x1E5BC04 Offset: 0x1E5BC04
        public void set_NotifyWhenScannedHostile(bool value)
        {
            this.<NotifyWhenScannedHostile>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BC10 Offset: 0x1E5BC10
        public bool get_NotifyWhenAbandonedUnitFound()
        {
            return this.<NotifyWhenAbandonedUnitFound>k__BackingField;
        }

        // RVA: 0x1E5BC18 Offset: 0x1E5BC18
        public void set_NotifyWhenAbandonedUnitFound(bool value)
        {
            this.<NotifyWhenAbandonedUnitFound>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5BC24 Offset: 0x1E5BC24
        public bool get_NotifyWhenAbandonedCargoFound()
        {
            return this.<NotifyWhenAbandonedCargoFound>k__BackingField;
        }

        // RVA: 0x1E5BC2C Offset: 0x1E5BC2C
        public void set_NotifyWhenAbandonedCargoFound(bool value)
        {
            this.<NotifyWhenAbandonedCargoFound>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E5AF64 Offset: 0x1E5AF64
        public bool AreSameAs(ModelPlayerFleetSettings modelPlayerFleetSettings)
        {
            if (modelPlayerFleetSettings == 0) {
                x0 = this;
                x1 = modelPlayerFleetSettings;
                goto L_1E5AFF8;
            }
            if ((this.<NotifyWhenOrderComplete>k__BackingField == 0 ? 1 : 0) == (MEM8(modelPlayerFleetSettings + 0x10) != 0 ? 1 : 0)) goto L_1E5AFEC;
            if ((this.<NotifyWhenScannedHostile>k__BackingField == 0 ? 1 : 0) == (MEM8(modelPlayerFleetSettings + 0x11) != 0 ? 1 : 0)) goto L_1E5AFEC;
            if ((this.<NotifyWhenAbandonedUnitFound>k__BackingField == 0 ? 1 : 0) == (MEM8(modelPlayerFleetSettings + 0x12) != 0 ? 1 : 0)) goto L_1E5AFEC;
            x0 = ((this.<NotifyWhenAbandonedCargoFound>k__BackingField == 0 ? 1 : 0) ^ (MEM8(modelPlayerFleetSettings + 0x13) != 0 ? 1 : 0));
            goto L_1E5AFF0;
            L_1E5AFEC:
            x0 = 0;
            L_1E5AFF0:
            return x0;
            L_1E5AFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E5BC38 Offset: 0x1E5BC38
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
