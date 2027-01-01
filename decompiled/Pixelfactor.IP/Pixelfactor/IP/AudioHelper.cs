// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 8
// ============================================================================
namespace Pixelfactor.IP
{
    public static class AudioHelper
    {
        // ---- Methods ----

        // RVA: 0x1D6860C Offset: 0x1D6860C
        public static AudioSource PlaySound(AudioClip clip, float volume = 1)
        {
            if ((*(0x3B09CB7) & 1) != 0) {
                f8 = f0;
                x1 = volume;
                x19 = clip;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D68648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B09CB7) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D68648:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D68658;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D68658:
            if (*(0x3B07B16) != 0) goto L_1D68678;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D68678:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D6868C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D6868C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D686C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1E0) == 0) goto L_1D686C8;
            UnityEngine.AudioSource.PlayOneShot(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1E0), clip, 0);
            return MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1E0);
            L_1D686C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
