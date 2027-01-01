// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 125
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class FactionList : ScrollList<Faction>
    {
        // ---- Fields ----
        public FactionsScreen DiplomacyUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x1E6D544 Offset: 0x1E6D544
        public void .ctor()
        {
            if ((*(0x3B0A459) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Faction>));
                goto L_1E6D584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Faction>));
            *(0x3B0A459) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Faction>));
            L_1E6D584:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Faction>..ctor()));
                goto L_1E6D59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Faction>..ctor()));
            L_1E6D59C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
