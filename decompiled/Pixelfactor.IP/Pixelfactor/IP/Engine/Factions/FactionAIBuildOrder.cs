// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1931
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIBuildOrder
    {
        // ---- Fields ----
        public double CreationTime; // 0x10
        public int RpCost; // 0x18
        public UnitShipTrader ShipTrader; // 0x20
        public Unit ShipyardUnit; // 0x28
        public int CreditsCost; // 0x30
        public UnitClass UnitClass; // 0x38

        // ---- Methods ----

        // RVA: 0x20E3F94 Offset: 0x20E3F94
        public static FactionAIBuildOrder Create(EngineASX engine)
        {
            if ((*(0x3B0BB69) & 1) != 0) {
                x19 = engine;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder));
                goto L_20E3FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder));
            *(0x3B0BB69) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder));
            L_20E3FC8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20E3FFC;
            System.Object.ctor(x0);
            if (engine == 0) goto L_20E3FFC;
            MEM64(x0 + 0x10) = MEM64(engine + 0x600);
            return x0;
            L_20E3FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4008 Offset: 0x20E4008
        public bool IsValid(Faction builder)
        {
            if ((*(0x3B0BB6A) & 1) != 0) {
                x1 = builder;
                x19 = builder;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E4044;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB6A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20E4044:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.ShipTrader;
                goto L_20E4058;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.ShipTrader;
            L_20E4058:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20E4114;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.ShipyardUnit;
                goto L_20E4080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.ShipyardUnit;
            L_20E4080:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E4114;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.UnitClass;
                goto L_20E40A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.UnitClass;
            L_20E40A8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E4114;
            }
            if (this.ShipyardUnit == 0) {
                x0 = t3;
                goto L_20E4150;
            }
            if (MEM8(this.ShipyardUnit + 0x30) == 0) {
                x0 = t3;
                goto L_20E4114;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.ShipyardUnit + 0xA8);
                goto L_20E40E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.ShipyardUnit + 0xA8);
            L_20E40E0:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E4114;
            }
            if (this.ShipyardUnit == 0) {
                x0 = t4;
                goto L_20E4150;
            }
            if (MEM64(this.ShipyardUnit + 0xA8) == 0) {
                x0 = MEM64(this.ShipyardUnit + 0xA8);
                goto L_20E4150;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this.ShipyardUnit + 0xA8), builder);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20E412C;
            }
            x0 = t5;
            L_20E4114:
            x8 = 0;
            L_20E4118:
            return (x8 & 1);
            L_20E412C:
            if (this.ShipyardUnit == 0) goto L_20E4150;
            if (builder == 0) goto L_20E4150;
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(builder, MEM64(this.ShipyardUnit + 0xA8));
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_20E4118;
            L_20E4150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E4000 Offset: 0x20E4000
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
