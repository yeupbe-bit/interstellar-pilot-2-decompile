// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1941
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIPatroller : FactionAIBase
    {
        // ---- Methods ----

        // RVA: 0x20EA5D4 Offset: 0x20EA5D4
        public override FactionAIType get_AIType()
        {
            return 3;
        }

        // RVA: 0x20EA5DC Offset: 0x20EA5DC
        protected override void onNewGame()
        {
            if ((*(0x3B0BB9F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Debug));
                goto L_20EA61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("This faction AI type (patroller) is obsolete" /* string literal */);
            *(0x3B0BB9F) = 1;
            x20 = &slot(typeof(UnityEngine.Debug));
            L_20EA61C:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.onNewGame(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(this + 0xA8);
                x21 = &slot("This faction AI type (patroller) is obsolete" /* string literal */);
                goto L_20EA644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(this + 0xA8);
            x21 = &slot("This faction AI type (patroller) is obsolete" /* string literal */);
            L_20EA644:
            UnityEngine.Debug.LogError(MEM64(x21), x19); // tail call
            return;
        }

        // RVA: 0x20EA65C Offset: 0x20EA65C
        public void .ctor()
        {
            if ((*(0x3B0BBA0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EA690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BBA0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EA690:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EA6A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EA6A0:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }
    }
}
