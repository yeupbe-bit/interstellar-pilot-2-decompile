// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Extensions
// TypeDefIndex: 906
// ============================================================================
namespace Pixelfactor.IP.UI.Extensions
{
    public static class UnityUIExtensions
    {
        // ---- Methods ----

        // RVA: 0x1EB7454 Offset: 0x1EB7454
        public static void ResetScrollValue(Scrollbar scrollbar)
        {
            if (scrollbar == 0) {
                x0 = scrollbar;
                goto L_1EB7488;
            }
            if (MEM64(scrollbar + 0x100) > 3) goto L_1EB7480;
            UnityEngine.UI.Scrollbar.set_value(scrollbar, 0); // tail call
            return;
            L_1EB7480:
            return;
            L_1EB7488:
            IL2CPP_THROW_NULL_REFERENCE(scrollbar);
        }
    }
}
