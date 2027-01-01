// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Avatars.dll
// Namespace: Pixelfactor.IP.Avatars
// TypeDefIndex: 11544
// ============================================================================
namespace Pixelfactor.IP.Avatars
{
    public class AvatarDataAsset
    {
        // ---- Fields ----
        private AvatarLayerType <LayerType>k__BackingField; // 0x10
        private AvatarAsset <Asset>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1D64B6C Offset: 0x1D64B6C
        public AvatarLayerType get_LayerType()
        {
            return this.<LayerType>k__BackingField;
        }

        // RVA: 0x1D64B74 Offset: 0x1D64B74
        public void set_LayerType(AvatarLayerType value)
        {
            this.<LayerType>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1D64B7C Offset: 0x1D64B7C
        public AvatarAsset get_Asset()
        {
            return this.<Asset>k__BackingField;
        }

        // RVA: 0x1D64B84 Offset: 0x1D64B84
        public void set_Asset(AvatarAsset value)
        {
            this.<Asset>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1D64B8C Offset: 0x1D64B8C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
