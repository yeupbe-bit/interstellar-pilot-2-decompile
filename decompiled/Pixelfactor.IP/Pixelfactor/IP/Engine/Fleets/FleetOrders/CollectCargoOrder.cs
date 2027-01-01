// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1809
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class CollectCargoOrder : FleetOrder
    {
        // ---- Fields ----
        public Unit TargetUnit; // 0x58

        // ---- Methods ----

        // RVA: 0x20821F8 Offset: 0x20821F8
        public override FleetOrderType get_OrderType()
        {
            return 1;
        }

        // RVA: 0x2082200 Offset: 0x2082200
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B79F) & 1) != 0) {
                x19 = this;
                goto L_208222C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActiveCollectCargoOrder>()));
            *(0x3B0B79F) = 1;
            L_208222C:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2082270;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2082270;
            }
            MEM64(t2 + 0x50) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x50), this);
            return t2;
            L_2082270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2082274 Offset: 0x2082274
        public override string GetDescriptionForFaction(Faction faction, Sector currentSector)
        {
            if ((*(0x3B0B7A0) & 1) != 0) {
                x1 = faction;
                x19 = currentSector;
                x2 = currentSector;
                x20 = faction;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20822D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Collect " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Collect cargo" /* string literal */);
            *(0x3B0B7A0) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20822D8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20822E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20822E8:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_2082390;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = this.TargetUnit;
                goto L_2082310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = this.TargetUnit;
            L_2082310:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2082390;
            if (this.TargetUnit == 0) {
                x0 = t2;
                goto L_20823AC;
            }
            if (MEM8(this.TargetUnit + 0x30) == 0) goto L_2082390;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x21 = this.TargetUnit;
                x22 = &slot("Collect " /* string literal */);
                goto L_2082354;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x21 = this.TargetUnit;
            x22 = &slot("Collect " /* string literal */);
            L_2082354:
            t3 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(faction, currentSector, x21, 1, 0);
            return System.String.Concat(MEM64(x22), t3); // tail call
            L_2082390:
            return "Collect cargo" /* string literal */;
            L_20823AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20823B0 Offset: 0x20823B0
        public override string GetDescription()
        {
            if ((*(0x3B0B7A1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_208240C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Collect cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Collect {0}x {1} in {2}" /* string literal */);
            *(0x3B0B7A1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_208240C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2082420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetUnit;
            L_2082420:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20824AC;
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_20824C8;
            }
            if (MEM8(this.TargetUnit + 0x30) == 0) goto L_20824AC;
            if (MEM64(this.TargetUnit + 0x80) == 0) {
                x0 = t1;
                goto L_20824C8;
            }
            local_c = MEM32(MEM64(this.TargetUnit + 0x80) + 0x38);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.TargetUnit == 0) goto L_20824C8;
            if (MEM64(this.TargetUnit + 0x80) == 0) goto L_20824C8;
            if (MEM64(MEM64(this.TargetUnit + 0x80) + 0x18) == 0) goto L_20824C8;
            if (MEM64(this.TargetUnit + 0x20) == 0) goto L_20824C8;
            t2 = System.String.Format("Collect {0}x {1} in {2}" /* string literal */, x0, MEM64(MEM64(MEM64(this.TargetUnit + 0x80) + 0x18) + 0x30), MEM64(MEM64(this.TargetUnit + 0x20) + 0xB0));
            x0 = t2;
            goto L_20824B8;
            L_20824AC:
            x0 = "Collect cargo" /* string literal */;
            L_20824B8:
            return x0;
            L_20824C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20824CC Offset: 0x20824CC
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
