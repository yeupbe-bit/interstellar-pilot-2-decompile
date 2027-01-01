// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1243
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public struct WorldNavpoint
    {
        // ---- Fields ----
        public Sector Sector; // 0x0
        public Vector3 SectorPosition; // 0x8
        public SectorObject TargetSectorObject; // 0x18
        public WorldNavpointTargetType TargetType; // 0x20
        public float ArrivalThreshold; // 0x24

        // ---- Methods ----

        // RVA: 0x1F69428 Offset: 0x1F69428
        public static WorldNavpoint FromUnit(Unit unit)
        {
            local_0 = f0;
            local_8 = f0;
            local_18 = unit;
            local_20 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x18), unit);
            if (unit == 0) goto L_1F694A4;
            local_0 = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER(sp, MEM64(unit + 0x20));
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_8 = f0;
            local_10 = f1;
            local_10 = f2;
            MEM64(x8 + 0x20) = 0;
            MEM64(x8) = MEM64(unit + 0x20);
            MEM64(x8 + 0x8) = f0;
            return t1;
            L_1F694A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F694A8 Offset: 0x1F694A8
        public static WorldNavpoint FromSectorPosition(Sector sector, Vector3 sectorPosition)
        {
            local_8 = sector;
            local_10 = f0;
            local_18 = f0;
            IL2CPP_WRITE_BARRIER((sp + 8), sector);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            MEM64(x8 + 0x20) = local_28;
            MEM64(x8) = sector;
            MEM64(x8 + 0x8) = f2;
            return x0;
        }

        // RVA: 0x1F69510 Offset: 0x1F69510
        public Unit get_TargetRootSceneObject()
        {
            if ((*(0x3B0AEA8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F69550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0AEA8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F69550:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetSectorObject;
                goto L_1F69564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetSectorObject;
            L_1F69564:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F695F8;
            if (this.TargetSectorObject == 0) goto L_1F695A0;
            if (MEM8(MEM64(this.TargetSectorObject) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x10 = MEM64(this.TargetSectorObject);
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C);
                x8 = this.TargetSectorObject;
                x9 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1F695A8;
            }
            L_1F695A0:
            x19 = 0;
            goto L_1F695BC;
            L_1F695A8:
            x19 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1F695BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F695CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F695CC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F695F8;
            if (x19 == 0) {
                x0 = t2;
                goto L_1F69608;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(x19); // tail call
            L_1F695F8:
            return 0;
            L_1F69608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6960C Offset: 0x1F6960C
        public Vector3 GetTargetWorldPosition()
        {
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_1F69630;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(this.Sector, 0); // tail call
            L_1F69630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F69634 Offset: 0x1F69634
        public Vector3 GetTargetSectorPosition()
        {
            return this;
        }

        // RVA: 0x1F69640 Offset: 0x1F69640
        public Sector GetTargetSector()
        {
            return this.Sector;
        }

        // RVA: 0x1F69648 Offset: 0x1F69648
        public bool IsStaticTarget()
        {
            if ((*(0x3B0AEA9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F6967C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEA9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F6967C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetSectorObject;
                goto L_1F69690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetSectorObject;
            L_1F69690:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F696B4;
            return 1;
            L_1F696B4:
            if (this.TargetSectorObject == 0) {
                x0 = this.TargetSectorObject;
                goto L_1F696D0;
            }
            goto MEM64(MEM64(this.TargetSectorObject) + 0x178); // indirect jump / switch
            L_1F696D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
