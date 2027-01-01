// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1649
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class ColorSettings : MonoBehaviour
    {
        // ---- Fields ----
        public Color UniverseMapUnclaimedSectorLabelColor; // 0x18
        public Color UniverseMapClaimedSectorLabelColor; // 0x28
        public Color UniverseMapHostileSectorColor; // 0x38
        public List<Color> SecurityColors; // 0x48
        public Color WeaponReadyColor; // 0x50
        public Color WeaponNotReadyColor; // 0x60
        public Color WeaponAutoFireReadyColor; // 0x70
        public Color WeaponAutoFireNotReadyColor; // 0x80
        public Color PoweredDownComponentColor; // 0x90
        public Color PoweredUpComponentColor; // 0xA0
        public Color WaypointMissionColor; // 0xB0
        public Color WaypointCustomColor; // 0xC0

        // ---- Methods ----

        // RVA: 0x2025D3C Offset: 0x2025D3C
        public void .ctor()
        {
            if ((*(0x3B0B513) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Color>));
                goto L_2025D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Color>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Color>));
            *(0x3B0B513) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Color>));
            L_2025D80:
            local_0 = *(0x2B42000);
            local_8 = ?;
            this.UniverseMapClaimedSectorLabelColor = ?;
            this.UniverseMapUnclaimedSectorLabelColor = *(0x2B42000);
            this.UniverseMapHostileSectorColor = *(0x2B42460);
            local_20 = *(0x2B42460);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2025E44;
            System.Collections.Generic.List<Color>.ctor(x0);
            this.SecurityColors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            this.WeaponAutoFireReadyColor = *(0x2B42000);
            this.WeaponAutoFireNotReadyColor = 0x3f0000003f000000;
            MEM32(this + 0x88) = 0x3f000000;
            MEM64(this + 0xAC) = ?;
            MEM64(this + 0xBC) = ?;
            this.WeaponReadyColor = *(0x2B421B0);
            MEM64(this + 0x8C) = *(0x2B43B70);
            MEM64(this + 0x9C) = *(0x2B432D0);
            this.WeaponNotReadyColor = *(0x2B42460);
            MEM32(this + 0xCC) = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2025E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
