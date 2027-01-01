// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 858
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public class BuildModeList : ScrollList<BuildModeItemWrapper>
    {
        // ---- Methods ----

        // RVA: 0x1EA6618 Offset: 0x1EA6618
        public void .ctor()
        {
            if ((*(0x3B0A6FE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>));
                goto L_1EA6658;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>));
            *(0x3B0A6FE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>));
            L_1EA6658:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>..ctor()));
                goto L_1EA6670;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<BuildModeItemWrapper>..ctor()));
            L_1EA6670:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
