// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1425
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SkirmishTeamParamsItem
    {
        // ---- Fields ----
        public UnitClass UnitClass; // 0x10
        public CustomUnitVariant CustomUnitVariant; // 0x18

        // ---- Methods ----

        // RVA: 0x1FE5BEC Offset: 0x1FE5BEC
        public int get_SaleCost()
        {
            if (this.CustomUnitVariant == 0) {
                x0 = this.CustomUnitVariant;
                x8 = this;
                goto L_1FE5C08;
            }
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(this.CustomUnitVariant); // tail call
            L_1FE5C08:
            if (this.UnitClass == 0) goto L_1FE5C1C;
            return MEM32(this.UnitClass + 0xC0);
            L_1FE5C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE5BA8 Offset: 0x1FE5BA8
        public float GetCombatRating()
        {
            if (this.CustomUnitVariant == 0) {
                x0 = this.CustomUnitVariant;
                x8 = this;
                goto L_1FE5BC4;
            }
            return Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCustomVariantCombatRating(this.CustomUnitVariant); // tail call
            L_1FE5BC4:
            if (this.UnitClass == 0) goto L_1FE5BD8;
            return x0;
            L_1FE5BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE5C20 Offset: 0x1FE5C20
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
