// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2138
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class ComponentClass : MonoBehaviour
    {
        // ---- Fields ----
        public int RechargePriority; // 0x18
        public string ShortIconName; // 0x20
        public string IconSpriteNameOverride; // 0x28
        public const int CostRounding = 25;
        public bool AllowBuy; // 0x30
        public int BaseCost; // 0x34
        public ComponentBayType ComponentBayType; // 0x38
        public ComponentBase ComponentPrefab; // 0x40
        public ComponentType ComponentType; // 0x48
        public string Description; // 0x50
        public float EnergyChargeRate; // 0x58
        public bool IgnoreFiringArc; // 0x5C
        public Faction Manufacturer; // 0x60
        public float MaxHealthPoints; // 0x68
        public ShipHullType MaxHullType; // 0x6C
        public ShipHullType MinHullType; // 0x70
        public string Name; // 0x78
        public float RepairCostFactor; // 0x80
        public int UniqueId; // 0x84

        // ---- Methods ----

        // RVA: 0x21234A8 Offset: 0x21234A8
        public ComponentBase CreateComponent(GameObject target)
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        // RVA: 0x2122738 Offset: 0x2122738
        public int GetActualCost()
        {
            if ((*(0x3B0BD9F) & 1) != 0) {
                x20 = this;
                goto L_2122764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BD9F) = 1;
            L_2122764:
            if (((this.BaseCost >> 31) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2122784;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.BaseCost;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21227AC;
            }
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x19 = this.BaseCost;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21227A8;
            L_2122784:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                goto L_21227AC;
            }
            x0 = MEM64(x21);
            x19 = t1;
            L_21227A8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21227AC:
            if (*(0x3B067FB) != 0) goto L_21227CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21227CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21227E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21227E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2122804;
            return Pixelfactor.IP.Engine.ComponentTradeHelper.AdjustComponentPrice(x19, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440)); // tail call
            L_2122804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123BC8 Offset: 0x2123BC8
        public int GetActualCost(EngineEconomySettings engineEconomySettings)
        {
            if (((this.BaseCost >> 31) & 1) == 0) {
                x19 = engineEconomySettings;
                x8 = this.BaseCost;
                goto L_2123BE8;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            x8 = t1;
            L_2123BE8:
            return Pixelfactor.IP.Engine.ComponentTradeHelper.AdjustComponentPrice(x8, engineEconomySettings); // tail call
        }

        // RVA: 0x2119748 Offset: 0x2119748
        public int GetRawActualCost()
        {
            if (((this.BaseCost >> 31) & 1) != 0) {
                x0 = this;
                goto L_2119758;
            }
            return this.BaseCost;
            L_2119758:
            goto MEM64(MEM64(x0) + 0x198); // indirect jump / switch
        }

        // RVA: 0x2123BFC Offset: 0x2123BFC
        public virtual string GetFriendlyName()
        {
            return this.Name;
        }

        // RVA: 0x2123C04 Offset: 0x2123C04
        protected virtual ComponentBase createComponent(GameObject target)
        {
            return 0;
        }

        // RVA: 0x2123C0C Offset: 0x2123C0C
        protected virtual int CalculateCost()
        {
            return 0x3e8;
        }

        // RVA: 0x2123C14 Offset: 0x2123C14
        public virtual string GetIconSpriteName()
        {
            t1 = System.String.IsNullOrEmpty(this.IconSpriteNameOverride);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_2123C48;
            }
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_2123C54;
            }
            return UnityEngine.Object.get_name(t2); // tail call
            L_2123C48:
            return this.IconSpriteNameOverride;
            L_2123C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123C58 Offset: 0x2123C58
        public Sprite GetIconSprite()
        {
            if ((*(0x3B0BDA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2123C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BDA0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2123C8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2123C9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2123C9C:
            if (*(0x3B067FB) != 0) goto L_2123CBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2123CBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2123CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2123CD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2123CF8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_2123CF8;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetComponentClassSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), this); // tail call
            L_2123CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2122B94 Offset: 0x2122B94
        public bool get_CanChangeUserPowered()
        {
            if (this.ComponentType == 0) {
                x0 = this;
                goto L_2122BAC;
            }
            return MEM8(this.ComponentType + 0x1A);
            L_2122BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123CFC Offset: 0x2123CFC
        public virtual bool get_IsWeapon()
        {
            return 0;
        }

        // RVA: 0x2123D04 Offset: 0x2123D04
        public bool get_IsPointDefenceTurret()
        {
            if ((*(0x3B0BDA1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2123D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass));
            *(0x3B0BDA1) = 1;
            L_2123D30:
            if (this == 0) goto L_2123D6C;
            if (MEM8(MEM64(this) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) goto L_2123D6C;
            if (MEM64((MEM64(MEM64(this) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass)) {
                x8 = (MEM64((MEM64(MEM64(this) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.TurretClass) ? this : 0);
                goto L_2123D7C;
            }
            L_2123D6C:
            x0 = 0;
            L_2123D70:
            return x0;
            L_2123D7C:
            if (x8 == 0) goto L_2123D90;
            x0 = (MEM8(x8 + 0x88) != 0 ? 1 : 0);
            goto L_2123D70;
            L_2123D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2123D94 Offset: 0x2123D94
        public float GetUpgradeTime()
        {
            if (this.MinHullType <= 8) {
                x0 = this;
                x8 = this.MinHullType;
                goto L_2123DB8;
            }
            if (this.MinHullType == 0x10) goto L_2123DD0;
            if (this.MinHullType != 0x20) {
                x8 = this.MinHullType;
                goto L_2123DD8;
            }
            return this;
            L_2123DB8:
            if (x8 == 2) goto L_2123DEC;
            if (x8 != 4) goto L_2123DF4;
            return this;
            L_2123DD0:
            return this;
            L_2123DD8:
            f0 = ?;
            f1 = 0x42000000;
            goto L_2123E00;
            L_2123DEC:
            return this;
            L_2123DF4:
            f0 = ?;
            f1 = ?;
            L_2123E00:
            return this;
        }

        // RVA: 0x211E67C Offset: 0x211E67C
        public void .ctor()
        {
            if ((*(0x3B0BDA2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(string));
                goto L_211E6B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0BDA2) = 1;
            x20 = &slot(typeof(string));
            L_211E6B0:
            this.AllowBuy = 1;
            this.BaseCost = 0x3e8;
            this.Description = MEM64(MEM64(MEM64(x20) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(MEM64(MEM64(x20) + 0xB8)));
            this.MaxHealthPoints = 0x42480000;
            this.MaxHullType = *(0x2B44E10);
            this.Name = MEM64(MEM64(MEM64(x20) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x78), MEM64(MEM64(MEM64(x20) + 0xB8)));
            this.RepairCostFactor = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
