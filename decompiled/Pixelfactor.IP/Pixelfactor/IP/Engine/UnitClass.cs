// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1195
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitClass : MonoBehaviour
    {
        // ---- Fields ----
        public float RelativeShipSaleCost; // 0x18
        public float CaptureLikelihood; // 0x1C
        public List<ShipPurposeItem> ShipPurposes; // 0x20
        public float AIBuildPreferenceMultiplierFudge; // 0x28
        public float PassengerGroupCountMultiplier; // 0x2C
        public bool Legal; // 0x30
        public int AICreditsReserve; // 0x34
        public StationPurpose StationPurpose; // 0x38
        public UnitClassDisplayData DisplayData; // 0x40
        public bool CanTradeAtOwnStation; // 0x48
        public bool PurposeWarship; // 0x49
        public bool PurposeTrader; // 0x4A
        public bool PurposeMiner; // 0x4B
        public bool PurposeStealth; // 0x4C
        public bool PurposePassengerTransport; // 0x4D
        public bool PurposeCourier; // 0x4E
        public bool PurposeEquipmentDealer; // 0x4F
        public bool PurposeScout; // 0x50
        public float CombatRating; // 0x54
        public IPProduct RequiredProduct; // 0x58
        public float AIMaxAttackDist; // 0x60
        public int BaseCost; // 0x64
        public bool CanFireAt; // 0x68
        public string className; // 0x70
        public string ShortClassName; // 0x78
        public string Description; // 0x80
        public string ShortDescription; // 0x88
        public float Drag; // 0x90
        public bool ExcludeFromDeliverShipMission; // 0x94
        public bool GenerateMissions; // 0x95
        public bool HasRepairFacilities; // 0x96
        public float RepairFacilitiesCostMultiplier; // 0x98
        public ShipHullType HullType; // 0x9C
        public ShipType ShipType; // 0xA0
        public bool IsArmed; // 0xA4
        public bool IsCivilian; // 0xA5
        public bool IsFreighter; // 0xA6
        public bool IsPilottable; // 0xA7
        public bool IsUsable; // 0xA8
        public bool ExcludeFromGodModeSpawn; // 0xA9
        public bool AllowBuildByPlayer; // 0xAA
        public bool SeedInSandbox; // 0xAB
        public Faction Manufacturer; // 0xB0
        public float RepairCostMultiplier; // 0xB8
        public int RpCost; // 0xBC
        public int SaleCost; // 0xC0
        public int UniqueID; // 0xC4
        public Unit UnitPrefab; // 0xC8
        public float ConstructionRateMultiplier; // 0xD0
        public UnitSeries UnitSeries; // 0xD8
        public UnitType UnitType; // 0xE0
        public float ClaimRateMultiplier; // 0xE4
        public float DetectionRange; // 0xE8
        public PlanetClass PlanetClass; // 0xF0

        // ---- Methods ----

        // RVA: 0x1F48C34 Offset: 0x1F48C34
        public UnitPurpose get_Purposes()
        {
            return (this.PurposeEquipmentDealer == 0 ? (this.PurposeStealth == 0 ? (this.PurposePassengerTransport == 0 ? (this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) : ((this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) | 8)) : ((this.PurposePassengerTransport == 0 ? (this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) : ((this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) | 8)) | 0x20)) : ((this.PurposeStealth == 0 ? (this.PurposePassengerTransport == 0 ? (this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) : ((this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) | 8)) : ((this.PurposePassengerTransport == 0 ? (this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) : ((this.PurposeCourier == 0 ? (this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) : ((this.PurposeMiner == 0 ? (this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) : ((this.PurposeTrader == 0 ? this.PurposeWarship : (this.PurposeWarship | 4)) | 2)) | 0x10)) | 8)) | 0x20)) | 0x40));
        }

        // RVA: 0x1F48C9C Offset: 0x1F48C9C
        public float GetMaxHealth()
        {
            if ((*(0x3B0AD53) & 1) != 0) {
                x19 = this;
                goto L_1F48CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DestructableUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD53) = 1;
            L_1F48CD4:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F48D3C;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F48D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1F48D0C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F48D2C;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1F48D3C;
            }
            x0 = t2;
            goto L_1F48D30;
            L_1F48D2C:
            L_1F48D30:
            return x0;
            L_1F48D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F48D40 Offset: 0x1F48D40
        public bool get_IsTurret()
        {
            return (this.StationPurpose == 0x40 ? 1 : 0);
        }

        // RVA: 0x1F48D50 Offset: 0x1F48D50
        public bool get_IsBarebonesShip()
        {
            if (this.UnitType != 1) goto L_1F48D68;
            if (this.ShipType == 0) {
                x0 = this;
                goto L_1F48D74;
            }
            L_1F48D68:
            return 0;
            L_1F48D74:
            if (MEM64(x0 + 0xC8) == 0) goto L_1F48D8C;
            return System.String.IsNullOrEmpty(MEM64(MEM64(x0 + 0xC8) + 0x28)); // tail call
            L_1F48D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F362EC Offset: 0x1F362EC
        public float get_ShieldRingRadius()
        {
            if (this.DisplayData == 0) {
                x0 = this;
                goto L_1F36304;
            }
            return this;
            L_1F36304:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F48D90 Offset: 0x1F48D90
        public bool get_HasComponentTrader()
        {
            if ((*(0x3B0AD54) & 1) != 0) {
                x19 = this;
                goto L_1F48DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentTrader>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD54) = 1;
            L_1F48DC8:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F48E18;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F48E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1F48E00:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F48E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F48E1C Offset: 0x1F48E1C
        public bool get_ApplyThumbnailHullColor()
        {
            if (this.DisplayData == 0) {
                x0 = this;
                goto L_1F48E34;
            }
            return MEM8(this.DisplayData + 0x69);
            L_1F48E34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F46808 Offset: 0x1F46808
        public string get_ActiveUnitClassName()
        {
            if ((*(0x3B0AD55) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F4683C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD55) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F4683C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DisplayData;
                goto L_1F46850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DisplayData;
            L_1F46850:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F46878;
            }
            if (this.DisplayData == 0) {
                x0 = 0;
                goto L_1F46884;
            }
            x0 = MEM64(this.DisplayData + 0x38);
            L_1F46878:
            return x0;
            L_1F46884:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F43728 Offset: 0x1F43728
        public int get_XpValue()
        {
            return ((this.RpCost < 0 ? (this.RpCost + 1) : this.RpCost) >>s 1);
        }

        // RVA: 0x1F475EC Offset: 0x1F475EC
        public bool get_ShowWithOwnershipColours()
        {
            if ((this.UnitType - 1) < 2) goto L_1F47608;
            return (this.UnitType == 4 ? 1 : 0);
            L_1F47608:
            return 1;
        }

        // RVA: 0x1F48E38 Offset: 0x1F48E38
        public string GetSeriesName()
        {
            if ((*(0x3B0AD56) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F48E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD56) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F48E6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.UnitSeries;
                goto L_1F48E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.UnitSeries;
            L_1F48E80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F48EA0;
            }
            if (this.UnitSeries != 0) {
                x8 = this.UnitSeries;
                goto L_1F48EA8;
            }
            x0 = t1;
            L_1F48E9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F48EA0:
            if (this.UnitPrefab == 0) goto L_1F48E9C;
            x8 = this.UnitPrefab;
            L_1F48EA8:
            return MEM64(x8 + 0x28);
        }

        // RVA: 0x1F48EB8 Offset: 0x1F48EB8
        public void UpdateCombatRating()
        {
            return;
        }

        // RVA: 0x1F48EBC Offset: 0x1F48EBC
        public string GetClassAndSeriesName(bool shortName = False)
        {
            if ((*(0x3B0AD57) & 1) != 0) {
                x1 = shortName;
                x19 = shortName;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F48EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD57) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F48EF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.UnitPrefab;
                goto L_1F48F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.UnitPrefab;
            L_1F48F0C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F48F3C;
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F48F50;
            }
            return Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(this.UnitPrefab, (shortName & 1)); // tail call
            L_1F48F3C:
            return 0;
            L_1F48F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F48F54 Offset: 0x1F48F54
        public string GetDescription()
        {
            if ((*(0x3B0AD58) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F48F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD58) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F48F88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.UnitSeries;
                goto L_1F48F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.UnitSeries;
            L_1F48F9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F48FC8;
            if (this.UnitSeries == 0) {
                x0 = t1;
                goto L_1F48FEC;
            }
            t2 = System.String.IsNullOrWhiteSpace(MEM64(this.UnitSeries + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F48FD0;
            }
            L_1F48FC8:
            x8 = (this + 0x80);
            goto L_1F48FDC;
            L_1F48FD0:
            if (this.UnitSeries == 0) goto L_1F48FEC;
            x8 = (this.UnitSeries + 0x18);
            L_1F48FDC:
            return MEM64(x8);
            L_1F48FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F48FF0 Offset: 0x1F48FF0
        public string GetShortDescriptionElseLong()
        {
            il2cpp_helper_0x1F4B0A4(this); // tail call
            return x0;
        }

        // RVA: 0x1F490C0 Offset: 0x1F490C0
        public string GetClassName(bool shortName = False)
        {
            if ((shortName & 1) == 0) {
                x0 = this;
                x1 = shortName;
                x19 = this;
                goto L_1F490E4;
            }
            t1 = System.String.IsNullOrEmpty(this.ShortClassName);
            if ((t1 & 1) == 0) {
                x20 = (this + 0x78);
                goto L_1F490F0;
            }
            x0 = t1;
            x20 = (this + 0x78);
            L_1F490E4:
            if (this.UnitPrefab == 0) goto L_1F49100;
            x20 = (this.UnitPrefab + 0x28);
            L_1F490F0:
            return MEM64(x20);
            L_1F49100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F42F5C Offset: 0x1F42F5C
        public UnitDebris CreateDebris(EngineASX engine, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0AD5A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = engine;
                x2 = sector;
                x20 = this;
                x21 = engine;
                x22 = sector;
                x3 = sectorPosition;
                goto L_1F42FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitDebris>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD5A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F42FDC:
            if (engine == 0) goto L_1F43318;
            local_8 = sector;
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F43318;
            }
            if (MEM64(t1 + 0x438) == 0) {
                x0 = t1;
                goto L_1F43318;
            }
            x0 = t1;
            x19 = 0x7f800000;
            x22 = t1;
            x23 = &slot(typeof(System.Math));
            x26 = -0x80000000;
            x27 = 0x3b07000;
            x28 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t1 + 0x438);
            L_1F43020:
            if (x29 >= MEM32(x8 + 0x18)) goto L_1F431C0;
            if (x29 >= MEM32(x8 + 0x18)) goto L_1F43314;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64((x8 + x29) + 0x20);
                x25 = MEM64(engine + 0x5B8);
                goto L_1F43050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64((x8 + x29) + 0x20);
            x25 = MEM64(engine + 0x5B8);
            L_1F43050:
            t2 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F431B0;
            }
            if (MEM64(x22 + 0x458) == 0) {
                x0 = t2;
                goto L_1F43318;
            }
            if (x29 >= MEM32(MEM64(x22 + 0x458) + 0x18)) {
                x0 = t2;
                goto L_1F43314;
            }
            if (MEM8(x27 + 0x29D) != 0) {
                f11 = MEM32((MEM64(x22 + 0x458) + x29) + 0x20);
                f12 = (float)(this.SaleCost);
                goto L_1F430A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x29D) = 1;
            f11 = MEM32((MEM64(x22 + 0x458) + x29) + 0x20);
            f12 = (float)(this.SaleCost);
            L_1F430A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = (f12 / f11);
                x0 = MEM64(x23);
                goto L_1F430B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = (f12 / f11);
            L_1F430B4:
            if (MEM64(x22 + 0x450) == 0) goto L_1F43318;
            if (x29 >= MEM32(MEM64(x22 + 0x450) + 0x18)) goto L_1F43314;
            if (MEM8(x27 + 0x29D) != 0) {
                f11 = MEM32(x22 + 0x440);
                f12 = (float)(((((int)(f11)) == x19 ? x26 : x8) < MEM32((MEM64(x22 + 0x450) + x29) + 0x20) ? MEM32((MEM64(x22 + 0x450) + x29) + 0x20) : (((int)(f11)) == x19 ? x26 : x8)));
                x24 = ((((int)(f11)) == x19 ? x26 : x8) < MEM32((MEM64(x22 + 0x450) + x29) + 0x20) ? MEM32((MEM64(x22 + 0x450) + x29) + 0x20) : (((int)(f11)) == x19 ? x26 : x8));
                goto L_1F4310C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x29D) = 1;
            f11 = MEM32(x22 + 0x440);
            f12 = (float)(((((int)(f11)) == x19 ? x26 : x8) < MEM32((MEM64(x22 + 0x450) + x29) + 0x20) ? MEM32((MEM64(x22 + 0x450) + x29) + 0x20) : (((int)(f11)) == x19 ? x26 : x8)));
            x24 = ((((int)(f11)) == x19 ? x26 : x8) < MEM32((MEM64(x22 + 0x450) + x29) + 0x20) ? MEM32((MEM64(x22 + 0x450) + x29) + 0x20) : (((int)(f11)) == x19 ? x26 : x8));
            L_1F4310C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f11 = (f11 * f12);
                x0 = MEM64(x23);
                goto L_1F43120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f11 = (f11 * f12);
            L_1F43120:
            if (MEM64(x22 + 0x448) == 0) goto L_1F43318;
            if (x29 >= MEM32(MEM64(x22 + 0x448) + 0x18)) goto L_1F43314;
            t3 = UnityEngine.Random.Range(x24, (((((int)(f11)) == x19 ? x26 : x8) > MEM32((MEM64(x22 + 0x448) + x29) + 0x20) ? MEM32((MEM64(x22 + 0x448) + x29) + 0x20) : (((int)(f11)) == x19 ? x26 : x8)) + 1));
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(engine + 0x3F0));
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = t3;
                x25 = t4;
                goto L_1F4319C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = t3;
            x25 = t4;
            L_1F4319C:
            t5 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F431C8;
            }
            x0 = t5;
            L_1F431B0:
            if (MEM64(x22 + 0x438) != 0) {
                x8 = MEM64(x22 + 0x438);
                goto L_1F43020;
            }
            goto L_1F43318;
            L_1F431C0:
            x21 = 0;
            goto L_1F432E8;
            L_1F431C8:
            if (x25 == 0) goto L_1F43318;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x25 + 0xC8);
                goto L_1F431E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x25 + 0xC8);
            L_1F431E4:
            t6 = UnityEngine.Object.Instantiate<object>(x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F43318;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (x19 == 0) {
                x0 = t7;
                goto L_1F43318;
            }
            t8 = UnityEngine.Component.get_transform(x19);
            if (t7 == 0) {
                x0 = t8;
                goto L_1F43318;
            }
            UnityEngine.Transform.SetParent(t7, t8, 1);
            t9 = UnityEngine.Component.get_transform(t6);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F43318;
            }
            UnityEngine.Transform.set_localPosition(t9, 0);
            t10 = UnityEngine.Component.get_transform(t6);
            t11 = UnityEngine.Random.get_rotation();
            if (t10 == 0) {
                x0 = t11;
                goto L_1F43318;
            }
            UnityEngine.Transform.set_rotation(t10, 0);
            Pixelfactor.IP.Engine.Unit.Init(t6, 0);
            t12 = UnityEngine.Component.GetComponent<object>(t6);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F43318;
            }
            MEM64(t12 + 0x30) = this;
            IL2CPP_WRITE_BARRIER((t12 + 0x30), this);
            if (MEM64((t12 + 0x30) + 0x10) == 0) {
                x0 = MEM64((t12 + 0x30) + 0x10);
                goto L_1F43318;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64((t12 + 0x30) + 0x10), x19);
            MEM32(t12 + 0x38) = x24;
            MEM8(t12 + 0x20) = 1;
            Pixelfactor.IP.Engine.UnitDebris.UpdateName(t12);
            x21 = t12;
            L_1F432E8:
            return x21;
            L_1F43314:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F43318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F49104 Offset: 0x1F49104
        private static bool IsPowerOfTwo(ulong x)
        {
            return ((x & (x - 1)) == 0 ? 1 : 0);
        }

        // RVA: 0x1F49114 Offset: 0x1F49114
        public void Validate()
        {
            if ((*(0x3B0AD5B) & 1) != 0) {
                x19 = this;
                goto L_1F4931C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DestructableUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBay>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: no UnitPrefab" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Station unit class {0} should have a PowerGenerator" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} DestructableUnit has maxHealth <= 0" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit validation error: Class {0} has an ActiveUnit with a null ActiveUnitClass" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} has a damage collider that isn't a child" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} has an unknown ship strategy: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} has a negative ship effectiveness: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: UnitClass of prefab differs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit validation error: Class {0} has an unrecognised ActiveUnit name \"{1}\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Barebones ships should only have PowerGenerator / Capacitor / Engine / Shield. Found a {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} should have a DestructableUnit component" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(": Ships/stations should no longer have IP product assigned" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} is missing a damage collider" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} does not have any component bays. Ensure component bays root transform is assigned." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("A" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0}: has className but no description" /* string literal */);
            *(0x3B0AD5B) = 1;
            L_1F4931C:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.IsUsable == 0) goto L_1F49E90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.UnitPrefab;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F49350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.UnitPrefab;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F49350:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F493E0;
            }
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F49EB4;
            }
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) {
                x20 = x0;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F49EC0;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x20 = x0;
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F49EB8;
            }
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot("{0}: no UnitPrefab" /* string literal */);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1F493CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = x0;
            x21 = &slot("{0}: no UnitPrefab" /* string literal */);
            x22 = &slot(typeof(UnityEngine.Debug));
            L_1F493CC:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x21), x20);
            L_1F493E0:
            Pixelfactor.IP.Engine.UnitClass.ValidateNestedUnits(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.RequiredProduct;
                goto L_1F493FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.RequiredProduct;
            L_1F493FC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F49458;
            }
            t3 = UnityEngine.Object.get_name(this);
            t4 = System.String.Concat(t3, ": Ships/stations should no longer have IP product assigned" /* string literal */);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_1F49448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_1F49448:
            UnityEngine.Debug.LogError(x20, this);
            L_1F49458:
            if ((this.UnitType - 1) > 1) goto L_1F49608;
            if (this.UnitPrefab == 0) goto L_1F49EB4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.UnitPrefab + 0x68);
                goto L_1F49484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.UnitPrefab + 0x68);
            L_1F49484:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F494D8;
            }
            t6 = System.String.Format("Unit class {0} is missing a damage collider" /* string literal */, this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t6;
                goto L_1F494C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t6;
            L_1F494C8:
            UnityEngine.Debug.LogError(x20, this);
            L_1F494D8:
            if (this.UnitPrefab == 0) goto L_1F49EB4;
            if (MEM64(this.UnitPrefab + 0x68) == 0) {
                x0 = MEM64(this.UnitPrefab + 0x68);
                goto L_1F49EB4;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(this.UnitPrefab + 0x68));
            if (this.UnitPrefab == 0) {
                x0 = t7;
                goto L_1F49EB4;
            }
            t8 = UnityEngine.Component.get_transform(this.UnitPrefab);
            if (t7 == 0) {
                x0 = t8;
                x20 = t7;
                goto L_1F49EB4;
            }
            t9 = UnityEngine.Transform.IsChildOf(t7, t8);
            if ((t9 & 1) != 0) {
                x20 = t7;
                goto L_1F49560;
            }
            t10 = System.String.Format("Unit class {0} has a damage collider that isn't a child" /* string literal */, this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_1F49550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_1F49550:
            UnityEngine.Debug.LogError(x20, this);
            L_1F49560:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F49EB4;
            }
            t11 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t11;
                goto L_1F49590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t11;
            L_1F49590:
            t12 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1F495B0;
            }
            x8 = &slot("Unit class {0} should have a DestructableUnit component" /* string literal */);
            goto L_1F495C8;
            L_1F495B0:
            if (x20 == 0) goto L_1F49EB4;
            if (MEM32(x20 + 0x3C) > 0) goto L_1F49600;
            x8 = &slot("Unit class {0} DestructableUnit has maxHealth <= 0" /* string literal */);
            L_1F495C8:
            t13 = System.String.Format(MEM64(x8), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t13;
                goto L_1F495F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t13;
            L_1F495F0:
            UnityEngine.Debug.LogError(x20, this);
            L_1F49600:
            Pixelfactor.IP.Engine.UnitClass.ValidateIncorrectAmmo(this);
            L_1F49608:
            if (this.ShipPurposes == 0) {
                x0 = this.ShipPurposes;
                goto L_1F49EB4;
            }
            t14 = System.Collections.Generic.List<object>.GetEnumerator(this.ShipPurposes);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t14;
            x21 = &slot(typeof(float));
            x24 = &slot("Unit class {0} has a negative ship effectiveness: {1}" /* string literal */);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            x26 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionStrategy));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            L_1F49664:
            t15 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F4972C;
            }
            if (x28 == 0) {
                x0 = t15;
                goto L_1F49EB0;
            }
            if (MEM32(x28 + 0x14) >= 0) {
                x0 = t15;
                goto L_1F496D0;
            }
            local_8 = MEM32(x28 + 0x14);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t16 = System.String.Format(MEM64(x24), this, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t16;
                goto L_1F496C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t16;
            L_1F496C0:
            UnityEngine.Debug.LogError(x20, this);
            L_1F496D0:
            if ((MEM64(x28 + 0x10) & (MEM64(x28 + 0x10) - 1)) == 0) goto L_1F49664;
            local_8 = MEM64(x28 + 0x10);
            il2cpp_helper_0xB0EA88(MEM64(x26));
            t17 = System.String.Format(local_b0, this, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t17;
                goto L_1F49718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t17;
            L_1F49718:
            UnityEngine.Debug.LogError(x20, this);
            goto L_1F49664;
            L_1F4972C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1F49738:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitPrefab;
                x24 = &slot(typeof(object[]));
                x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
                x26 = &slot("Station unit class {0} should have a PowerGenerator" /* string literal */);
                goto L_1F49764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitPrefab;
            x24 = &slot(typeof(object[]));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBay>.MoveNext()));
            x26 = &slot("Station unit class {0} should have a PowerGenerator" /* string literal */);
            L_1F49764:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_1F49A40;
            }
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F49EB4;
            }
            t19 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t19;
                goto L_1F497A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t19;
            L_1F497A8:
            t20 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1F49A40;
            }
            if (x20 == 0) {
                x0 = t20;
                goto L_1F49EB4;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.ValidateDuplicateComponentBays(x20);
            t21 = Pixelfactor.IP.Engine.UnitComponentHolder.FindComponentBays(x20);
            if (t21 == 0) {
                x0 = t21;
                goto L_1F49EB4;
            }
            if (MEM32(t21 + 0x18) == 0) {
                x0 = t21;
                x20 = t21;
                goto L_1F499D0;
            }
            Pixelfactor.IP.Engine.UnitClass.ValidateComponentBays(this, t21);
            t22 = Pixelfactor.IP.Engine.UnitClass.get_IsBarebonesShip(this);
            if ((t22 & 1) == 0) {
                x0 = t22;
                x20 = t21;
                goto L_1F49A40;
            }
            t23 = System.Collections.Generic.List<object>.GetEnumerator(t21);
            local_20 = MEM64(x28 + 0x10);
            local_30 = local_18;
            x0 = t23;
            x20 = t21;
            L_1F49828:
            t24 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t24 & 1) == 0) {
                x0 = t24;
                goto L_1F49A2C;
            }
            if (x21 == 0) {
                x0 = t24;
                goto L_1F49EBC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0x30);
                goto L_1F49854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21 + 0x30);
            L_1F49854:
            t25 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t25 & 1) == 0) {
                x0 = t25;
                goto L_1F49828;
            }
            if (MEM64(x21 + 0x30) == 0) goto L_1F49928;
            if (MEM8(MEM64(MEM64(x21 + 0x30)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) {
                x0 = t25;
                x8 = MEM64(MEM64(x21 + 0x30));
                x9 = MEM8(MEM64(MEM64(x21 + 0x30)) + 0x12C);
                goto L_1F498A4;
            }
            if (MEM64((MEM64(MEM64(MEM64(x21 + 0x30)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.PwrGeneratorClass)) {
                x0 = t25;
                goto L_1F49828;
            }
            x0 = t25;
            x8 = MEM64(MEM64(x21 + 0x30));
            x9 = MEM8(MEM64(MEM64(x21 + 0x30)) + 0x12C);
            L_1F498A4:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) goto L_1F498D0;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.UnitEngineClass)) goto L_1F49828;
            L_1F498D0:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) goto L_1F498FC;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.CapacitorClass)) goto L_1F49828;
            L_1F498FC:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) goto L_1F49928;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.UnitComponents.ShieldClass)) goto L_1F49828;
            L_1F49928:
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49ECC;
            }
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49ED0;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x20 = x0;
                goto L_1F49EDC;
            }
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM64(x21 + 0x30) == 0) {
                x20 = x0;
                x21 = MEM64(x21 + 0x30);
                goto L_1F49984;
            }
            il2cpp_helper_0xB0EA84(MEM64(x21 + 0x30));
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49EE4;
            }
            x20 = x0;
            x21 = MEM64(x21 + 0x30);
            L_1F49984:
            if (MEM32(x20 + 0x18) <= 1) goto L_1F49EE0;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F499B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F499B0:
            UnityEngine.Debug.LogErrorFormat(this, "{0}: Barebones ships should only have PowerGenerator / Capacitor / Engine / Shield. Found a {1}" /* string literal */, x20);
            goto L_1F49828;
            L_1F499D0:
            if (this.UnitType != 1) goto L_1F499E8;
            if (this.ShipType == 1) goto L_1F49A40;
            L_1F499E8:
            t26 = System.String.Format("Unit class {0} does not have any component bays. Ensure component bays root transform is assigned." /* string literal */, this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t26;
                goto L_1F49A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t26;
            L_1F49A18:
            UnityEngine.Debug.LogError(x20, this);
            goto L_1F49A40;
            L_1F49A2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F49A40:
            if (this.UnitType != 1) {
                x8 = this.UnitType;
                goto L_1F49C28;
            }
            if (this.UnitPrefab == 0) goto L_1F49EB4;
            t27 = System.String.IsNullOrEmpty(MEM64(this.UnitPrefab + 0x28));
            if ((t27 & 1) != 0) goto L_1F49B04;
            if (this.UnitPrefab == 0) {
                x0 = t27;
                goto L_1F49EB4;
            }
            t28 = System.String.op_Inequality(MEM64(this.UnitPrefab + 0x28), "A" /* string literal */);
            if ((t28 & 1) == 0) goto L_1F49B04;
            t29 = System.String.IsNullOrEmpty(this.Description);
            if ((t29 & 1) == 0) goto L_1F49B04;
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1F49EB4;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49EC0;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x20 = x0;
                goto L_1F49EB8;
            }
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F49AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_1F49AE8:
            UnityEngine.Debug.LogWarningFormat(this, "{0}: has className but no description" /* string literal */, x20);
            L_1F49B04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitPrefab;
                goto L_1F49B18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitPrefab;
            L_1F49B18:
            t30 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t30 & 1) == 0) {
                x0 = t30;
                goto L_1F49B88;
            }
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1F49EB4;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49EC0;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x20 = x0;
                goto L_1F49EB8;
            }
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F49B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_1F49B7C:
            x8 = &slot("{0}: no UnitPrefab" /* string literal */);
            goto L_1F49C10;
            L_1F49B88:
            if (this.UnitPrefab == 0) goto L_1F49EB4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.UnitPrefab + 0xE0);
                goto L_1F49BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.UnitPrefab + 0xE0);
            L_1F49BA4:
            t31 = UnityEngine.Object.op_Inequality(x20, this);
            if ((t31 & 1) == 0) goto L_1F49C24;
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (x0 == 0) goto L_1F49EB4;
            il2cpp_helper_0xB0EA84(this);
            if (x0 == 0) {
                x20 = x0;
                goto L_1F49EC0;
            }
            if (MEM32(x0 + 0x18) == 0) {
                x20 = x0;
                goto L_1F49EB8;
            }
            MEM64(x0 + 0x20) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F49C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            L_1F49C08:
            x8 = &slot("{0}: UnitClass of prefab differs" /* string literal */);
            L_1F49C10:
            UnityEngine.Debug.LogErrorFormat(this, MEM64(x8), x20);
            L_1F49C24:
            x8 = this.UnitType;
            L_1F49C28:
            if (x8 != 2) goto L_1F49D28;
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F49EB4;
            }
            t32 = UnityEngine.Component.get_transform(this.UnitPrefab);
            if (t32 == 0) {
                x0 = t32;
                goto L_1F49EB4;
            }
            t33 = UnityEngine.Component.GetComponentsInChildren<object>(t32);
            if (t33 == 0) {
                x0 = t33;
                goto L_1F49EB4;
            }
            if (MEM32(t33 + 0x18) < 1) goto L_1F49D28;
            x0 = t33;
            x20 = t33;
            x24 = 0;
            x8 = MEM32(t33 + 0x18);
            L_1F49C6C:
            if (x24 >= x8) goto L_1F49EB8;
            if (MEM64((x20 + x24) + 0x20) == 0) {
                x25 = MEM64((x20 + x24) + 0x20);
                goto L_1F49EB4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64((x20 + x24) + 0x20) + 0x30);
                x25 = MEM64((x20 + x24) + 0x20);
                goto L_1F49C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64((x20 + x24) + 0x20) + 0x30);
            x25 = MEM64((x20 + x24) + 0x20);
            L_1F49C94:
            t34 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t34 & 1) == 0) {
                x0 = t34;
                goto L_1F49D18;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x25 + 0x18);
                goto L_1F49CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x25 + 0x18);
            L_1F49CBC:
            t35 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t35 & 1) == 0) {
                x0 = t35;
                goto L_1F49D18;
            }
            if (MEM64(x25 + 0x18) == 0) {
                x0 = t35;
                goto L_1F49EB4;
            }
            if (MEM32(MEM64(x25 + 0x18) + 0x20) != 7) {
                x0 = t35;
                goto L_1F49D18;
            }
            t36 = System.String.Format(MEM64(x26), this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t36;
                goto L_1F49D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t36;
            L_1F49D0C:
            UnityEngine.Debug.LogError(x21);
            L_1F49D18:
            if ((x24 + 1) < MEM32(x20 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F49C6C;
            }
            L_1F49D28:
            t37 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this);
            t38 = System.String.IsNullOrEmpty(t37);
            if ((t38 & 1) != 0) goto L_1F49E90;
            t39 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t39;
                goto L_1F49D64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t39;
            L_1F49D64:
            t40 = Pixelfactor.IP.Engine.EngineASX.LoadActiveUnit(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t40;
                goto L_1F49D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t40;
            L_1F49D88:
            t41 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t41 & 1) == 0) goto L_1F49E30;
            if (x20 == 0) {
                x0 = t41;
                goto L_1F49EB4;
            }
            t42 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t42;
                goto L_1F49DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t42;
            L_1F49DCC:
            t43 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t43 & 1) == 0) goto L_1F49E30;
            if (x20 == 0) {
                x0 = t43;
                goto L_1F49EB4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x30);
                goto L_1F49DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20 + 0x30);
            L_1F49DF8:
            t44 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t44 & 1) == 0) goto L_1F49E90;
            t45 = UnityEngine.Object.get_name(this);
            t46 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this);
            x0 = t46;
            x20 = t45;
            x8 = &slot("Unit validation error: Class {0} has an ActiveUnit with a null ActiveUnitClass" /* string literal */);
            goto L_1F49E50;
            L_1F49E30:
            t47 = UnityEngine.Object.get_name(this);
            t48 = Pixelfactor.IP.Engine.UnitClass.get_ActiveUnitClassName(this);
            x0 = t48;
            x20 = t47;
            x8 = &slot("Unit validation error: Class {0} has an unrecognised ActiveUnit name \"{1}\"" /* string literal */);
            L_1F49E50:
            t49 = System.String.Format(MEM64(x8), x20, x0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t49;
                goto L_1F49E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t49;
            L_1F49E80:
            UnityEngine.Debug.LogError(x20, this);
            L_1F49E90:
            return;
            L_1F49EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F49EB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F49EB8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F49EBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F49EC0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F49ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F49ED0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F49EDC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F49EE0:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F49EE4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            goto L_1F49F14;
            L_1F49F14:
            if (x1 != 1) {
                x24 = x0;
                goto L_1F49F60;
            }
            t50 = __cxa_begin_catch(x0);
            t51 = __cxa_end_catch(t50);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t50) == 0) {
                x24 = &slot(typeof(object[]));
                x26 = &slot("Station unit class {0} should have a PowerGenerator" /* string literal */);
                goto L_1F49A40;
            }
            il2cpp_helper_0xAF5570(MEM64(t50));
            x24 = &slot(typeof(object[]));
            L_1F49F60:
            x21 = 0;
            goto L_1F49F6C;
            L_1F49F6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_1F49FF0;
            il2cpp_helper_0xAF5570(x21);
            goto L_1F49F9C;
            L_1F49F9C:
            if (x1 != 1) {
                x24 = x0;
                goto L_1F49FD4;
            }
            t52 = __cxa_begin_catch(x0);
            t53 = __cxa_end_catch(t52);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t52) == 0) goto L_1F49738;
            il2cpp_helper_0xAF5570(MEM64(t52));
            x24 = x0;
            L_1F49FD4:
            x20 = 0;
            goto L_1F49FE0;
            L_1F49FE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1F49FF8;
            L_1F49FF0:
            _Unwind_Resume(x24);
            L_1F49FF8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4A004 Offset: 0x1F4A004
        private void ValidateNestedUnits()
        {
            if ((*(0x3B0AD5C) & 1) != 0) {
                x19 = this;
                goto L_1F4A070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitClass.<ValidateNestedUnits>b__81_0()));
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} - contains a nested unit" /* string literal */);
            *(0x3B0AD5C) = 1;
            L_1F4A070:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F4A13C;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this.UnitPrefab);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1F4A13C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.UnitClass.<ValidateNestedUnits>b__81_0()));
            t2 = System.Linq.Enumerable.Any<object>(t1, x0);
            if ((t2 & 1) == 0) goto L_1F4A12C;
            t3 = System.String.Format("Unit class {0} - contains a nested unit" /* string literal */, this);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F4A114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t3;
            L_1F4A114:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_1F4A12C:
            return;
            L_1F4A13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4A3D4 Offset: 0x1F4A3D4
        private void ValidateComponentBays(IEnumerable<ComponentBay> componentBays)
        {
            if ((*(0x3B0AD5D) & 1) != 0) {
                x0 = this;
                x1 = componentBays;
                x19 = componentBays;
                x20 = this;
                goto L_1F4A45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentBay>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Unit class {0} - component bay \"{1}\" does not have a bay type" /* string literal */);
            *(0x3B0AD5D) = 1;
            L_1F4A45C:
            if (componentBays == 0) goto L_1F4A698;
            if (MEM16(MEM64(componentBays) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBay>);
                goto L_1F4A498;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBay>);
            x10 = (MEM64(MEM64(componentBays) + 0xB0) + 8);
            x8 = MEM64(componentBays);
            x9 = MEM16(MEM64(componentBays) + 0x12A);
            L_1F4A480:
            if (MEM64(x10 - 0x8) == x1) goto L_1F4A4A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F4A480;
            }
            L_1F4A498:
            il2cpp_helper_0xB00148(componentBays);
            goto L_1F4A4B4;
            L_1F4A4A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F4A4B4:
            t1 = INDIRECT_CALL(MEM64(x0))(componentBays, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1F4A69C;
            }
            x0 = t1;
            x19 = t1;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<ComponentBay>));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot("Unit class {0} - component bay \"{1}\" does not have a bay type" /* string literal */);
            x28 = &slot(typeof(UnityEngine.Debug));
            L_1F4A4F8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F4A528;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F4A510:
            if (MEM64(x10 - 0x8) == x1) goto L_1F4A538;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F4A510;
            }
            L_1F4A528:
            il2cpp_helper_0xB00148(x19);
            goto L_1F4A544;
            L_1F4A538:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F4A544:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4A614;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F4A584;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F4A56C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F4A594;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F4A56C;
            }
            L_1F4A584:
            il2cpp_helper_0xB00148(x19);
            goto L_1F4A5A0;
            L_1F4A594:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F4A5A0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F4A694;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = t3;
                x22 = MEM64(t3 + 0x18);
                goto L_1F4A5C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = t3;
            x22 = MEM64(t3 + 0x18);
            L_1F4A5C8:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F4A4F8;
            }
            t5 = System.String.Format(MEM64(x27), this, x21);
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = t5;
                goto L_1F4A604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = t5;
            L_1F4A604:
            UnityEngine.Debug.LogError(x21);
            goto L_1F4A4F8;
            L_1F4A614:
            x20 = 0;
            L_1F4A618:
            if (x19 == 0) goto L_1F4A674;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F4A64C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F4A634:
            if (MEM64(x10 - 0x8) == x1) goto L_1F4A65C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F4A634;
            }
            L_1F4A64C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F4A668;
            L_1F4A65C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F4A668:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F4A674:
            if (x20 != 0) goto L_1F4A6A0;
            return;
            L_1F4A694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A69C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A6A0:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F4A6C0;
            L_1F4A6C0:
            if (x1 != 1) goto L_1F4A6D8;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1F4A618;
            L_1F4A6D8:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1F4A73C;
            }
            x20 = 0;
            L_1F4A6E4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F4A714;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F4A6FC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F4A724;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F4A6FC;
            }
            L_1F4A714:
            il2cpp_helper_0xB00148(x19);
            goto L_1F4A730;
            L_1F4A724:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F4A730:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F4A73C:
            if (x20 != 0) goto L_1F4A748;
            _Unwind_Resume(x0);
            L_1F4A748:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1F4A6E4;
            goto L_1F4A73C;
        }

        // RVA: 0x1F4A140 Offset: 0x1F4A140
        private void ValidateIncorrectAmmo()
        {
            if ((*(0x3B0AD5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
                x21 = 0x3b0a000;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4A1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCargoLoadoutItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("UnitClass {0} has cargo class {1} which isn't compatible with any component" /* string literal */);
            *(0x3B0AD5E) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
            x21 = 0x3b0a000;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F4A1E0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F4A20C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t1;
            L_1F4A20C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F4A328;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F4A350;
            }
            if (MEM64(x20 + 0x18) == 0) {
                x0 = t2;
                goto L_1F4A350;
            }
            if (MEM64(MEM64(x20 + 0x18) + 0x20) == 0) {
                x0 = MEM64(MEM64(x20 + 0x18) + 0x20);
                goto L_1F4A350;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x20 + 0x18) + 0x20));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitCargoLoadoutItem>.MoveNext()));
            x24 = &slot("UnitClass {0} has cargo class {1} which isn't compatible with any component" /* string literal */);
            x25 = &slot(typeof(UnityEngine.Debug));
            L_1F4A278:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F4A31C;
            }
            if (x26 == 0) {
                x0 = t4;
                goto L_1F4A344;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x26 + 0x10);
                goto L_1F4A2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x26 + 0x10);
            L_1F4A2A4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F4A278;
            }
            if (MEM64(x26 + 0x10) == 0) {
                x0 = t5;
                goto L_1F4A348;
            }
            if (MEM8(MEM64(x26 + 0x10) + 0x48) == 0) {
                x0 = t5;
                goto L_1F4A278;
            }
            t6 = Pixelfactor.IP.Engine.UnitClass.IsCargoClassCompatible(this, MEM64(x26 + 0x10));
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_1F4A278;
            }
            if (MEM64(x26 + 0x10) == 0) {
                x0 = t6;
                goto L_1F4A34C;
            }
            t7 = System.String.Format(MEM64(x24), this, MEM64(MEM64(x26 + 0x10) + 0x30));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t7;
                goto L_1F4A308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t7;
            L_1F4A308:
            UnityEngine.Debug.LogWarning(x20, this);
            goto L_1F4A278;
            L_1F4A31C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F4A328:
            return;
            L_1F4A344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4A350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4A370;
            L_1F4A370:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F4A3A4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1F4A328;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1F4A3A4:
            x20 = 0;
            goto L_1F4A3B0;
            L_1F4A3B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F4A3C8;
            _Unwind_Resume(x19);
            L_1F4A3C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4A760 Offset: 0x1F4A760
        public bool IsCargoClassCompatible(CargoClass cargoClass)
        {
            if ((*(0x3B0AD5F) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F4A800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            *(0x3B0AD5F) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F4A800:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.UnitPrefab;
                goto L_1F4A81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.UnitPrefab;
            L_1F4A81C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F4AA04;
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F4AA3C;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F4A860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_1F4A860:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F4AA04;
            if (x20 == 0) {
                x0 = t3;
                goto L_1F4AA3C;
            }
            t4 = UnityEngine.Component.GetComponentsInChildren<object>(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F4AA3C;
            }
            if (MEM32(t4 + 0x18) < 1) goto L_1F4AA04;
            x0 = t4;
            x20 = t4;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.Dispose()));
            x25 = 0;
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretClass));
            x27 = &slot(methodof(System.Collections.Generic.List<ProjectileClass>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ProjectileClass>.MoveNext()));
            x8 = MEM32(t4 + 0x18);
            L_1F4A8C4:
            if (x25 >= x8) goto L_1F4AA40;
            if (MEM64((x20 + x25) + 0x20) == 0) goto L_1F4AA3C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64((x20 + x25) + 0x20) + 0x30);
                x22 = MEM64((x20 + x25) + 0x20);
                goto L_1F4A8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64((x20 + x25) + 0x20) + 0x30);
            x22 = MEM64((x20 + x25) + 0x20);
            L_1F4A8EC:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F4A9A8;
            }
            if (MEM64(x22 + 0x30) == 0) {
                x0 = t5;
                goto L_1F4A9A8;
            }
            if (MEM8(MEM64(MEM64(x22 + 0x30)) + 0x12C) < MEM8(MEM64(x26) + 0x12C)) {
                x0 = t5;
                goto L_1F4A9A8;
            }
            if (MEM64((MEM64(MEM64(MEM64(x22 + 0x30)) + 0xC8) + MEM8(MEM64(x26) + 0x12C)) - 0x8) != MEM64(x26)) {
                x0 = t5;
                goto L_1F4A9A8;
            }
            if (MEM64(MEM64(x22 + 0x30) + 0x108) == 0) {
                x0 = MEM64(MEM64(x22 + 0x30) + 0x108);
                goto L_1F4AA3C;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x22 + 0x30) + 0x108));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1F4A958:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F4A99C;
            }
            if (local_18 == 0) {
                x0 = t7;
                goto L_1F4A9BC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(local_18 + 0x38);
                goto L_1F4A984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(local_18 + 0x38);
            L_1F4A984:
            t8 = UnityEngine.Object.op_Equality(x21, cargoClass);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F4A958;
            }
            x0 = t8;
            goto L_1F4AA28;
            L_1F4A99C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F4A9A8:
            if ((x25 + 1) < MEM32(x20 + 0x18)) {
                x25 = (x25 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F4A8C4;
            }
            goto L_1F4AA04;
            L_1F4A9BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4AA44;
            L_1F4AA04:
            x0 = 0;
            L_1F4AA08:
            return x0;
            L_1F4AA28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x0 = 1;
            goto L_1F4AA08;
            L_1F4AA3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4AA40:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F4AA44:
            x22 = 0;
            goto L_1F4AA50;
            L_1F4AA50:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1F4AA68;
            _Unwind_Resume(x21);
            L_1F4AA68:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4AA74 Offset: 0x1F4AA74
        public int CalculateDefaultHullValue(EngineEconomySettings economySettings)
        {
            Pixelfactor.IP.Engine.UnitClass.GetMaxHealth(this);
            return Pixelfactor.IP.Engine.UnitClass.CalculateHullValue(x0, economySettings, x2); // tail call
        }

        // RVA: 0x1F3AFA0 Offset: 0x1F3AFA0
        public int CalculateHullValue(float healthPoints, EngineEconomySettings economySettings)
        {
            if (healthPoints == 0) {
                x0 = this;
                x1 = healthPoints;
                x2 = economySettings;
                goto L_1F3B088;
            }
            if (*(0x3B06C10) != 0) {
                f8 = f0;
                f9 = MEM32(healthPoints + 0xDC);
                goto L_1F3AFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = f0;
            f9 = MEM32(healthPoints + 0xDC);
            L_1F3AFD8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_1F3AFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_1F3AFF4:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_1F3B024;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_1F3B04C;
            }
            f0 = local_8;
            f1 = ?;
            goto L_1F3B038;
            L_1F3B024:
            if (f0 != ?) {
                f1 = ?;
                goto L_1F3B058;
            }
            f0 = local_8;
            f1 = ?;
            L_1F3B038:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_1F3B060;
            L_1F3B04C:
            f0 = ((int)((f8 + f1)));
            goto L_1F3B060;
            L_1F3B058:
            f0 = ((int)((f8 + f1)));
            L_1F3B060:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1F3B088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4AA8C Offset: 0x1F4AA8C
        public bool StationPurposeRequiresDefence()
        {
            return ((this.StationPurpose != 0x100 ? 1 : 0) & (this.StationPurpose != 0x40 ? 1 : 0));
        }

        // RVA: 0x1F4AAA8 Offset: 0x1F4AAA8
        public bool IsMinorStation()
        {
            if (this.UnitType != 2) goto L_1F4AAD0;
            return ((this.StationPurpose == 0x100 ? 1 : 0) | (this.StationPurpose == 0x40 ? 1 : 0));
            L_1F4AAD0:
            return 0;
        }

        // RVA: 0x1F4AAD8 Offset: 0x1F4AAD8
        public bool HasStrategy(FactionStrategy strategy)
        {
            if ((*(0x3B0AD60) & 1) != 0) {
                x1 = strategy;
                x19 = strategy;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4AB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD60) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4AB14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F4AB24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4AB24:
            if (*(0x3B067FB) != 0) goto L_1F4AB44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4AB44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F4AB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F4AB58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F4AB88;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), this);
            return ((t1 & strategy) != 0 ? 1 : 0);
            L_1F4AB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4AB8C Offset: 0x1F4AB8C
        public float GetEffectivenessAtStrategy(FactionStrategy strategy)
        {
            if ((*(0x3B0AD61) & 1) != 0) {
                x1 = strategy;
                x19 = strategy;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4ABC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD61) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4ABC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F4ABD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4ABD8:
            if (*(0x3B067FB) != 0) goto L_1F4ABF8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4ABF8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F4AC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F4AC0C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F4AC34;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetUnitClassEffectivenessAtStrategy(MEM64(MEM64(x0 + 0xB8) + 0x10), this, strategy); // tail call
            L_1F4AC34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4AC38 Offset: 0x1F4AC38
        public Sprite GetThumbnailIconSprite()
        {
            if ((*(0x3B0AD62) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4AC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD62) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4AC6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4AC7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4AC7C:
            if (*(0x3B067FB) != 0) goto L_1F4AC9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4AC9C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4ACB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4ACB0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4ACD8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F4ACD8;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), this); // tail call
            L_1F4ACD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47DF4 Offset: 0x1F47DF4
        public Sprite GetRenderSprite()
        {
            if ((*(0x3B0AD63) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F47E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD63) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F47E28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F47E38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F47E38:
            if (*(0x3B067FB) != 0) goto L_1F47E58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F47E58:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F47E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F47E6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F47E94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F47E94;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), this); // tail call
            L_1F47E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F47EB0 Offset: 0x1F47EB0
        public Sprite GetIconSprite()
        {
            if ((*(0x3B0AD64) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F47EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD64) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F47EE4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F47EF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F47EF4:
            if (*(0x3B067FB) != 0) goto L_1F47F14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F47F14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F47F28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F47F28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F47F50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F47F50;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), this); // tail call
            L_1F47F50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4ACDC Offset: 0x1F4ACDC
        public UnitCargoLoadout GetDefaultCargoLoadout()
        {
            if ((*(0x3B0AD65) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4AD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadoutProfile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitCargoLoadout>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD65) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4AD28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitPrefab;
                goto L_1F4AD3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitPrefab;
            L_1F4AD3C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) {
                x20 = 0;
                goto L_1F4ADE0;
            }
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F4ADF0;
            }
            t2 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F4AD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F4AD84:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F4ADE0;
            t4 = UnityEngine.Component.GetComponent<object>(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                goto L_1F4ADC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            L_1F4ADC4:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) goto L_1F4ADE0;
            if (x19 == 0) {
                x0 = t5;
                goto L_1F4ADF0;
            }
            x20 = MEM64(x19 + 0x18);
            L_1F4ADE0:
            return x20;
            L_1F4ADF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4ADF4 Offset: 0x1F4ADF4
        public float GetTurnRate()
        {
            if ((*(0x3B0AD66) & 1) != 0) {
                x19 = this;
                goto L_1F4AE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD66) = 1;
            L_1F4AE2C:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F4AE94;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F4AE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1F4AE64:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4AE84;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1F4AE94;
            }
            x0 = t2;
            goto L_1F4AE88;
            L_1F4AE84:
            L_1F4AE88:
            return x0;
            L_1F4AE94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4AE98 Offset: 0x1F4AE98
        public float GetTurnAcceleration()
        {
            if ((*(0x3B0AD67) & 1) != 0) {
                x19 = this;
                goto L_1F4AED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitComponentHolder>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD67) = 1;
            L_1F4AED0:
            if (this.UnitPrefab == 0) {
                x0 = this.UnitPrefab;
                goto L_1F4AF38;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.UnitPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F4AF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1F4AF08:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4AF28;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1F4AF38;
            }
            x0 = t2;
            goto L_1F4AF2C;
            L_1F4AF28:
            L_1F4AF2C:
            return x0;
            L_1F4AF38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4AF3C Offset: 0x1F4AF3C
        public void .ctor()
        {
            if ((*(0x3B0AD68) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ShipPurposeItem>));
                goto L_1F4AF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ShipPurposeItem>));
            *(0x3B0AD68) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ShipPurposeItem>));
            L_1F4AF7C:
            this.CaptureLikelihood = 0x3d4c;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F4B030;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ShipPurposes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.AIMaxAttackDist = 0x43c82710;
            this.Drag = 0x3f000000;
            this.RepairCostMultiplier = 0x3f000000;
            this.AIBuildPreferenceMultiplierFudge = ?;
            this.RepairFacilitiesCostMultiplier = 0x3f800004;
            this.AllowBuildByPlayer = 0x101;
            this.SaleCost = 0x4e20;
            this.Legal = 1;
            this.CanFireAt = 1;
            this.IsUsable = 1;
            this.ConstructionRateMultiplier = 0x3f800000;
            this.UnitType = 1;
            this.ClaimRateMultiplier = *(0x2B42900);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F4B030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4B034 Offset: 0x1F4B034
        private bool <ValidateNestedUnits>b__81_0(Unit e)
        {
            if ((*(0x3B0AD69) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4B070;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD69) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4B070:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitPrefab;
                goto L_1F4B084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitPrefab;
            L_1F4B084:
            return UnityEngine.Object.op_Inequality(e, x20); // tail call
        }
    }
}
