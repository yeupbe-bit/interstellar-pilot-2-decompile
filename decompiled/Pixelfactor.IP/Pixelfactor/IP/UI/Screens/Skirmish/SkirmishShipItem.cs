// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish
// TypeDefIndex: 503
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish
{
    public class SkirmishShipItem
    {
        // ---- Fields ----
        public UnitClass UnitClass; // 0x10
        public CustomUnitVariant CustomVariant; // 0x18
        private bool <IsPlayer>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x21B6E24 Offset: 0x21B6E24
        public bool get_IsPlayer()
        {
            return this.<IsPlayer>k__BackingField;
        }

        // RVA: 0x21B6E2C Offset: 0x21B6E2C
        public void set_IsPlayer(bool value)
        {
            this.<IsPlayer>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x21B6E38 Offset: 0x21B6E38
        public static SkirmishShipItem FromCustomVariant(CustomUnitVariant customUnitVariant, bool isPlayer = False)
        {
            if ((*(0x3B0C345) & 1) != 0) {
                x1 = isPlayer;
                x19 = isPlayer;
                x20 = customUnitVariant;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
                goto L_21B6E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            *(0x3B0C345) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            L_21B6E74:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B6ECC;
            System.Object.ctor(x0);
            if (customUnitVariant == 0) goto L_21B6ECC;
            MEM64(x0 + 0x10) = MEM64(customUnitVariant + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(customUnitVariant + 0x20));
            MEM64(x0 + 0x18) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), customUnitVariant);
            MEM8(x0 + 0x20) = (isPlayer & 1);
            return x0;
            L_21B6ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B4414 Offset: 0x21B4414
        public static SkirmishShipItem FromUnitClass(UnitClass unitClass, bool isPlayer = False)
        {
            if ((*(0x3B0C346) & 1) != 0) {
                x1 = isPlayer;
                x19 = isPlayer;
                x20 = unitClass;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
                goto L_21B4450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            *(0x3B0C346) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            L_21B4450:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B4494;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = unitClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), unitClass);
            MEM8(x0 + 0x20) = (isPlayer & 1);
            return x0;
            L_21B4494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6C94 Offset: 0x21B6C94
        public static SkirmishShipItem FromSkirmishTeamParamsItem(SkirmishTeamParamsItem item, bool isPlayer = False)
        {
            if ((*(0x3B0C347) & 1) != 0) {
                x1 = isPlayer;
                x19 = isPlayer;
                x20 = item;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
                goto L_21B6CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            *(0x3B0C347) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            L_21B6CD0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21B6D28;
            System.Object.ctor(x0);
            if (item == 0) goto L_21B6D28;
            MEM64(x0 + 0x10) = MEM64(item + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(item + 0x10));
            MEM64(x0 + 0x18) = MEM64(item + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(item + 0x18));
            MEM8(x0 + 0x20) = (isPlayer & 1);
            return x0;
            L_21B6D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B69E8 Offset: 0x21B69E8
        public SkirmishShipItem Clone()
        {
            if ((*(0x3B0C348) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
                goto L_21B6A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            *(0x3B0C348) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem));
            L_21B6A1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B6A64;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this.UnitClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.UnitClass);
            MEM64(x0 + 0x18) = this.CustomVariant;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this.CustomVariant);
            return x0;
            L_21B6A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6ED8 Offset: 0x21B6ED8
        public string GetClassAndSeriesName()
        {
            if (this.CustomVariant == 0) {
                x8 = this;
                goto L_21B6EF4;
            }
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(this.CustomVariant); // tail call
            L_21B6EF4:
            if (this.UnitClass == 0) {
                x0 = this.UnitClass;
                goto L_21B6F0C;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0); // tail call
            L_21B6F0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6C24 Offset: 0x21B6C24
        public float GetCombatRating()
        {
            if (this.CustomVariant == 0) {
                x0 = this.CustomVariant;
                x8 = this;
                goto L_21B6C40;
            }
            return Pixelfactor.IP.Engine.CombatRatings.CombatRatingHelper.CalculateCustomVariantCombatRating(this.CustomVariant); // tail call
            L_21B6C40:
            if (this.UnitClass == 0) goto L_21B6C54;
            return x0;
            L_21B6C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B6ED0 Offset: 0x21B6ED0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
