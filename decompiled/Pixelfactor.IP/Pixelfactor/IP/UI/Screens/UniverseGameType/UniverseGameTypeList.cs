// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseGameType
// TypeDefIndex: 384
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseGameType
{
    public class UniverseGameTypeList : ScrollList<UniverseGameTypeInfo>
    {
        // ---- Methods ----

        // RVA: 0x2183CA8 Offset: 0x2183CA8
        public void .ctor()
        {
            if ((*(0x3B0C16C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>));
                goto L_2183CE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>));
            *(0x3B0C16C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>));
            L_2183CE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>..ctor()));
                goto L_2183D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<UniverseGameTypeInfo>..ctor()));
            L_2183D00:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
