// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.FactionTransactions
// TypeDefIndex: 765
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.FactionTransactions
{
    public class FactionTransactionsItemList : ScrollList<FactionTransaction>
    {
        // ---- Methods ----

        // RVA: 0x1E8799C Offset: 0x1E8799C
        public void .ctor()
        {
            if ((*(0x3B0A584) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>));
                goto L_1E879DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>));
            *(0x3B0A584) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>));
            L_1E879DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>..ctor()));
                goto L_1E879F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionTransaction>..ctor()));
            L_1E879F4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
