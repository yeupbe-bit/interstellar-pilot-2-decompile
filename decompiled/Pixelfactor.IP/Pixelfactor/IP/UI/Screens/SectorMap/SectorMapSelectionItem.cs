// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 532
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public struct SectorMapSelectionItem
    {
        // ---- Fields ----
        public Unit Unit; // 0x0
        public Sector Sector; // 0x8
        public Vector3 SectorPosition; // 0x10
        public bool HadUnit; // 0x1C

        // ---- Methods ----

        // RVA: 0x21C2838 Offset: 0x21C2838
        public void .ctor(Unit unit, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0C3CB) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = this;
                x2 = sector;
                x20 = sector;
                x21 = unit;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = sectorPosition;
                goto L_21C288C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3CB) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21C288C:
            this.SectorPosition = 0;
            MEM64(this + 0x18) = 0;
            this.Sector = 0;
            this.Unit = unit;
            IL2CPP_WRITE_BARRIER(this, unit);
            MEM64((this + 0x8)) = sector;
            IL2CPP_WRITE_BARRIER((this + 0x8), sector);
            this.SectorPosition = f10;
            MEM64(this + 0x18) = f9;
            MEM32(this + 0x18) = f8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21C28D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_21C28D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            this.HadUnit = (t1 & 1);
            return;
        }

        // RVA: 0x21BAC2C Offset: 0x21BAC2C
        public static SectorMapSelectionItem FromUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_21BAC70;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x8) = f3;
            MEM64(x8 + 0x8) = f3;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ctor(x8, unit, MEM64(unit + 0x20), x3); // tail call
            return x0;
            L_21BAC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BAD1C Offset: 0x21BAD1C
        public static SectorMapSelectionItem FromSectorPosition(Sector sector, Vector3 sectorPosition)
        {
            MEM64(x8) = f3;
            MEM64(x8 + 0x8) = f3;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ctor(x8, 0, sector, x3); // tail call
            return x0;
        }

        // RVA: 0x21BD2C8 Offset: 0x21BD2C8
        public SectorTarget ToSectorTargetPosition()
        {
            return Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(this.Sector, 0); // tail call
        }

        // RVA: 0x21C2904 Offset: 0x21C2904
        public SectorTarget ToSectorTarget()
        {
            if ((*(0x3B0C3CC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21C2938;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3CC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21C2938:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21C294C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21C294C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C2974;
            return Pixelfactor.IP.Engine.SectorTarget.FromUnit(this.Unit); // tail call
            L_21C2974:
            return Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(this.Sector, 0); // tail call
        }

        // RVA: 0x21BD960 Offset: 0x21BD960
        public Vector3 get_ActualWorldPosition()
        {
            if ((*(0x3B0C3CD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BD994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3CD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BD994:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21BD9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21BD9A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BD9E0;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21BDA00;
            }
            t2 = UnityEngine.Component.get_transform(this.Unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_21BDA00;
            }
            return UnityEngine.Transform.get_position(t2); // tail call
            L_21BD9E0:
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21BDA00;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(this.Sector, 0); // tail call
            L_21BDA00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
