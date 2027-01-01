// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1827
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public abstract class PatrolOrderBase : FleetOrder
    {
        // ---- Fields ----
        public bool IsLooping; // 0x54
        public int PathDirection; // 0x58

        // ---- Methods ----

        public abstract bool get_IsPathALoop();

        public abstract int get_NodeCount();

        // RVA: 0x2084FFC Offset: 0x2084FFC
        public int FindNearestNodeIndex(Sector sector, Vector3 sectorPosition)
        {
            local_4c = f2;
            if ((*(0x3B0B7D2) & 1) != 0) {
                f10 = f0;
                f9 = f1;
                x19 = sector;
                x2 = sectorPosition;
                x20 = this;
                goto L_2085058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            *(0x3B0B7D2) = 1;
            f10 = f0;
            f9 = f1;
            L_2085058:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x238))(this, MEM64(MEM64(this) + 0x240), x2, x3, x4, x5, x6, x7);
            if (t1 < 1) goto L_2085224;
            f14 = 0;
            f15 = *(0x2B42E24);
            x21 = t1;
            x22 = 0;
            x23 = -1;
            x24 = &slot(typeof(System.Math));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.IPatrolPathNode));
            x27 = 0x3b06000;
            x28 = 1;
            L_20850A4:
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x248))(this, x22, MEM64(MEM64(this) + 0x250), x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085258;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x25 = t2;
                goto L_20850F4;
            }
            x0 = t2;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x25 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_20850DC:
            if (MEM64(x10 - 0x8) == x1) goto L_2085104;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20850DC;
            }
            L_20850F4:
            il2cpp_helper_0xB00148(x25);
            goto L_2085114;
            L_2085104:
            x0 = ((x8 + (MEM32(x10) + 2)) + 0x138);
            L_2085114:
            t3 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (sector == 0) {
                x0 = t3;
                goto L_2085258;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_2085144;
            }
            f0 = ((float)(t4) * f15);
            goto L_20851F4;
            L_2085144:
            if (MEM16(MEM64(x25) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_2085174;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x25) + 0xB0) + 8);
            x8 = MEM64(x25);
            x9 = MEM16(MEM64(x25) + 0x12A);
            L_208515C:
            if (MEM64(x10 - 0x8) == x1) goto L_2085184;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_208515C;
            }
            L_2085174:
            il2cpp_helper_0xB00148(x25);
            goto L_2085190;
            L_2085184:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2085190:
            t5 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM8(x27 + 0x710) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                goto L_20851BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x27 + 0x710) = x28;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            L_20851BC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f11 = (f2 - f13);
                f12 = (f9 - f12);
                f8 = (f10 - f11);
                goto L_20851DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f11 = (f2 - f13);
            f12 = (f9 - f12);
            f8 = (f10 - f11);
            L_20851DC:
            f0 = sqrt(((f11 * f11) + ((f8 * f8) + (f12 * f12))));
            L_20851F4:
            if ((x22 + 1) != x21) {
                f14 = (((x23 == 1 ? 1 : 0) | (f0 < 0 ? 1 : 0)) != 0 ? f0 : f14);
                x22 = (x22 + 1);
                x23 = (((x23 == 1 ? 1 : 0) | (f0 < 0 ? 1 : 0)) != 0 ? x22 : x23);
                goto L_20850A4;
            }
            x23 = (((x23 == 1 ? 1 : 0) | (f0 < 0 ? 1 : 0)) != 0 ? x22 : x23);
            goto L_2085228;
            L_2085224:
            x23 = -1;
            L_2085228:
            return x23;
            L_2085258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208525C Offset: 0x208525C
        public bool IsValidIndex(int index)
        {
            if (((index >> 31) & 1) != 0) goto L_2085288;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x238))(this, MEM64(MEM64(this) + 0x240), x2, x3, x4, x5, x6, x7);
            return (t1 > index ? 1 : 0);
            L_2085288:
            return 0;
        }

        public abstract IPatrolPathNode GetNodeAtIndex(int index);

        // RVA: 0x2085290 Offset: 0x2085290
        protected override ActiveFleetOrder createActiveFleetOrder()
        {
            if ((*(0x3B0B7D3) & 1) != 0) {
                x19 = this;
                goto L_20852BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<ActivePatrolOrder>()));
            *(0x3B0B7D3) = 1;
            L_20852BC:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2085300;
            }
            t2 = UnityEngine.GameObject.AddComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2085300;
            }
            MEM64(t2 + 0x58) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), this);
            return t2;
            L_2085300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2084E0C Offset: 0x2084E0C
        public override string GetDescription()
        {
            if ((*(0x3B0B7D4) & 1) != 0) {
                x20 = &slot("Patrol" /* string literal */);
                goto L_2084E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Patrol" /* string literal */);
            *(0x3B0B7D4) = 1;
            x20 = &slot("Patrol" /* string literal */);
            L_2084E3C:
            return MEM64(x20);
        }

        // RVA: 0x2085304 Offset: 0x2085304
        public override bool get_IsOffensive()
        {
            return 1;
        }

        // RVA: 0x208530C Offset: 0x208530C
        public override bool IsRepeatable()
        {
            return 1;
        }

        // RVA: 0x2084F10 Offset: 0x2084F10
        protected void .ctor()
        {
            MEM32(this + 0x24) = 0x3f000000;
            MEM32(this + 0x2C) = 0x43340000;
            this.IsLooping = 1;
            this.PathDirection = 1;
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
