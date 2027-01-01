// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1398
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class TradeRouteSort : IComparer<TradeRoute>
    {
        // ---- Fields ----
        public TradeRouteCalculator Calculator; // 0x10

        // ---- Methods ----

        // RVA: 0x1FDB8E4 Offset: 0x1FDB8E4
        public int Compare(TradeRoute x, TradeRoute y)
        {
            if (this.Calculator == 0) {
                x0 = this;
                x1 = x;
                x2 = y;
                goto L_1FDB950;
            }
            if (MEM32(this.Calculator + 0x34) == 1) goto L_1FDB918;
            if (MEM32(this.Calculator + 0x34) != 2) goto L_1FDB934;
            if (y == 0) goto L_1FDB950;
            if (x == 0) goto L_1FDB950;
            goto L_1FDB944;
            L_1FDB918:
            if (y == 0) goto L_1FDB950;
            if (x == 0) goto L_1FDB950;
            return System.Int32.CompareTo((y + 0x38), MEM32(x + 0x38)); // tail call
            L_1FDB934:
            if (x2 == 0) goto L_1FDB950;
            if (x1 == 0) goto L_1FDB950;
            L_1FDB944:
            return System.Single.CompareTo((x2 + 0x2c), 0); // tail call
            L_1FDB950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FDB954 Offset: 0x1FDB954
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
