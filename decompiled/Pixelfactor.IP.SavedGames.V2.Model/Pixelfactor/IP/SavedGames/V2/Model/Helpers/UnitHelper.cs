// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Helpers
// TypeDefIndex: 9979
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Helpers
{
    public static class UnitHelper
    {
        // ---- Methods ----

        // RVA: 0x1E5E260 Offset: 0x1E5E260
        public static bool IsProjectile(ModelUnitClass unitClass)
        {
            if ((*(0x3B0A3C7) & 1) != 0) {
                x0 = unitClass;
                x19 = unitClass;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
                goto L_1E5E2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            IL2CPP_RUNTIME_CLASS_INIT("Projectile" /* string literal */);
            *(0x3B0A3C7) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelUnitClass));
            L_1E5E2A4:
            local_8 = MEM64(x21);
            local_10 = -1;
            local_18 = unitClass;
            t1 = System.Enum.ToString((sp + 8));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E5E2EC;
            }
            t2 = System.String.Contains(t1, "Projectile" /* string literal */);
            return (t2 & 1);
            L_1E5E2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
