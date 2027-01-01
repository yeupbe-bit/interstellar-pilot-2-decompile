// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1807
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class BuildStationOrder : FleetOrder
    {
        // ---- Fields ----
        public InsufficientCreditsMode InsufficientCreditsMode; // 0x54
        public UnitClass UnitClass; // 0x58
        public CustomUnitVariant CustomUnitVariant; // 0x60
        public Sector Sector; // 0x68
        public Vector3 SectorPosition; // 0x70

        // ---- Methods ----

        // RVA: 0x2081D8C Offset: 0x2081D8C
        public override string GetDescription()
        {
            if ((*(0x3B0B79B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2081DE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(" in " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Build " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Build station" /* string literal */);
            *(0x3B0B79B) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2081DE8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitClass;
                goto L_2081DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitClass;
            L_2081DFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2081E88;
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetClassAndSeriesName(this.UnitClass, this.CustomUnitVariant);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.Sector;
                goto L_2081E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            x21 = this.Sector;
            L_2081E38:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x22 = &slot("Build " /* string literal */);
                goto L_2081EA4;
            }
            if (this.Sector == 0) {
                x0 = t3;
                goto L_2081EC0;
            }
            return System.String.Concat("Build " /* string literal */, x20, " in " /* string literal */, MEM64(this.Sector + 0xB0)); // tail call
            L_2081E88:
            return "Build station" /* string literal */;
            L_2081EA4:
            return System.String.Concat(MEM64(x22), x20); // tail call
            L_2081EC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081EC4 Offset: 0x2081EC4
        public int GetCost(Faction faction)
        {
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, faction, this.UnitClass, this.CustomUnitVariant); // tail call
        }

        // RVA: 0x2081ED4 Offset: 0x2081ED4
        public override FleetOrderType get_OrderType()
        {
            return 0x22;
        }

        // RVA: 0x2081EDC Offset: 0x2081EDC
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B79C) & 1) != 0) {
                x19 = this;
                goto L_2081F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveBuildStationOrder>()));
            *(0x3B0B79C) = 1;
            L_2081F08:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2081F4C;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2081F4C;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2081F4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081F50 Offset: 0x2081F50
        public override bool IsRepeatable()
        {
            return 0;
        }

        // RVA: 0x2081F58 Offset: 0x2081F58
        public override bool get_CanSpendCredits()
        {
            return 1;
        }

        // RVA: 0x2081F60 Offset: 0x2081F60
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_2081F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2081F8C:
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            this.SectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x78) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
