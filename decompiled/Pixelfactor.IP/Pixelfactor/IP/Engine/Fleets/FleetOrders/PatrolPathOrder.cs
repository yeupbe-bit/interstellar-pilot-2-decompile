// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1828
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class PatrolPathOrder : PatrolOrderBase
    {
        // ---- Fields ----
        public AIPatrolPath PatrolPath; // 0x60

        // ---- Methods ----

        // RVA: 0x2085314 Offset: 0x2085314
        public override FleetOrderType get_OrderType()
        {
            return 4;
        }

        // RVA: 0x208531C Offset: 0x208531C
        public override int get_NodeCount()
        {
            if (this.PatrolPath == 0) {
                x0 = this.PatrolPath;
                goto L_2085334;
            }
            return Pixelfactor.IP.Engine.AIPatrolPath.get_NodeCount(this.PatrolPath); // tail call
            L_2085334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085338 Offset: 0x2085338
        public override bool get_IsPathALoop()
        {
            if (this.PatrolPath == 0) {
                x0 = this;
                goto L_2085350;
            }
            return MEM8(this.PatrolPath + 0x20);
            L_2085350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085354 Offset: 0x2085354
        public override IPatrolPathNode GetNodeAtIndex(int index)
        {
            if (this.PatrolPath == 0) {
                x0 = this.PatrolPath;
                x1 = index;
                goto L_208536C;
            }
            return Pixelfactor.IP.Engine.AIPatrolPath.GetNodeAtIndex(this.PatrolPath, index); // tail call
            L_208536C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2085370 Offset: 0x2085370
        public override string GetDescription()
        {
            if ((*(0x3B0B7D5) & 1) != 0) {
                x20 = &slot("Patrolling" /* string literal */);
                goto L_20853A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Patrolling" /* string literal */);
            *(0x3B0B7D5) = 1;
            x20 = &slot("Patrolling" /* string literal */);
            L_20853A0:
            return MEM64(x20);
        }

        // RVA: 0x20853B0 Offset: 0x20853B0
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x20853B8 Offset: 0x20853B8
        public void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            MEM8(this + 0x54) = 1;
            MEM32(this + 0x58) = 1;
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
