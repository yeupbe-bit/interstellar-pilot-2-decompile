// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1812
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class EnterWormholeOrder : FleetOrder
    {
        // ---- Fields ----
        public Wormhole TargetWormhole; // 0x58

        // ---- Methods ----

        // RVA: 0x2082828 Offset: 0x2082828
        public override FleetOrderType get_OrderType()
        {
            return 0x1a;
        }

        // RVA: 0x2082830 Offset: 0x2082830
        public override string GetDescription()
        {
            if ((*(0x3B0B7A6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2082888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Enter Wormhole" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Enter " /* string literal */);
            *(0x3B0B7A6) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2082888:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetWormhole;
                goto L_208289C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetWormhole;
            L_208289C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2082904;
            if (this.TargetWormhole == 0) {
                x0 = t1;
                goto L_208291C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x19 = MEM64(this.TargetWormhole + 0x68);
                x20 = &slot("Enter " /* string literal */);
                goto L_20828DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x19 = MEM64(this.TargetWormhole + 0x68);
            x20 = &slot("Enter " /* string literal */);
            L_20828DC:
            t2 = Pixelfactor.IP.UnitNamer.GetFriendlyNameAndFactionShortNameAndSector(x19);
            return System.String.Concat(MEM64(x20), t2); // tail call
            L_2082904:
            return "Enter Wormhole" /* string literal */;
            L_208291C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082920 Offset: 0x2082920
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7A7) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2082978;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Enter " /* string literal */);
            *(0x3B0B7A7) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2082978:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2082988;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2082988:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_2082A50;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.TargetWormhole;
                goto L_20829B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.TargetWormhole;
            L_20829B0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2082A50;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20829D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20829D4:
            t3 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t3 & 1) == 0) goto L_2082A50;
            if (this.TargetWormhole == 0) {
                x0 = t3;
                goto L_2082A6C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = MEM64(this.TargetWormhole + 0x68);
                x22 = &slot("Enter " /* string literal */);
                goto L_2082A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = MEM64(this.TargetWormhole + 0x68);
            x22 = &slot("Enter " /* string literal */);
            L_2082A14:
            t4 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            return System.String.Concat(MEM64(x22), t4); // tail call
            L_2082A50:
            goto MEM64(MEM64(x21) + 0x1A8); // indirect jump / switch
            L_2082A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082A70 Offset: 0x2082A70
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7A8) & 1) != 0) {
                x19 = this;
                goto L_2082A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveEnterWormholeOrder>()));
            *(0x3B0B7A8) = 1;
            L_2082A9C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2082AE0;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2082AE0;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2082AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082AE4 Offset: 0x2082AE4
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2082AEC Offset: 0x2082AEC
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x18) = 1;
            MEM8(this + 0x20) = 1;
            MEM8(this + 0x28) = 1;
            MEM8(this + 0x34) = 1;
            MEM32(this + 0x38) = 1;
            MEM32(this + 0x48) = -1;
            MEM32(this + 0x50) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
