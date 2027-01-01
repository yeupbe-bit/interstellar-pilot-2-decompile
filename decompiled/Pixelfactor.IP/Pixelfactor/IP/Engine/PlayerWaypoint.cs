// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1348
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public struct PlayerWaypoint
    {
        // ---- Fields ----
        private bool <HadSceneObject>k__BackingField; // 0x0
        private Sector <Sector>k__BackingField; // 0x8
        private Vector3 <SectorPosition>k__BackingField; // 0x10
        private Unit <TargetUnit>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1FBE160 Offset: 0x1FBE160
        public bool get_HadSceneObject()
        {
            return this.<HadSceneObject>k__BackingField;
        }

        // RVA: 0x1FBE168 Offset: 0x1FBE168
        public void set_HadSceneObject(bool value)
        {
            this.<HadSceneObject>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1FBE174 Offset: 0x1FBE174
        public static PlayerWaypoint FromUnit(Unit unit)
        {
            local_0 = f0;
            local_8 = f0;
            local_20 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x20), unit);
            local_0 = 1;
            MEM64(x8 + 0x20) = unit;
            MEM64(x8) = 1;
            MEM64(x8 + 0x8) = f0;
            return x0;
        }

        // RVA: 0x1FBE1C0 Offset: 0x1FBE1C0
        public static PlayerWaypoint FromSectorPosition(Sector sector, Vector3 sectorPosition)
        {
            local_20 = 0;
            local_0 = f0;
            local_8 = f0;
            local_8 = sector;
            IL2CPP_WRITE_BARRIER((sp | 8), sector);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            MEM64(x8 + 0x20) = 0;
            MEM64(x8) = f0;
            MEM64(x8 + 0x8) = sector;
            return x0;
        }

        // RVA: 0x1FBE22C Offset: 0x1FBE22C
        public static PlayerWaypoint FromWorldNavpoint(WorldNavpoint navpoint)
        {
            if ((*(0x3B0B216) & 1) != 0) {
                x19 = x8;
                x20 = navpoint;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE278;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0B216) = 1;
            x19 = x8;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBE278:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(navpoint + 0x18);
                goto L_1FBE28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(navpoint + 0x18);
            L_1FBE28C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FBE300;
            }
            if (MEM64(navpoint + 0x18) == 0) {
                x0 = t1;
                x1 = MEM64(navpoint + 0x18);
                goto L_1FBE2DC;
            }
            if (MEM8(MEM64(MEM64(navpoint + 0x18)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x1 = MEM64(navpoint + 0x18);
                x8 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1FBE350;
            }
            if (MEM64((MEM64(MEM64(MEM64(navpoint + 0x18)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) {
                x1 = MEM64(navpoint + 0x18);
                x8 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_1FBE350;
            }
            x0 = t1;
            x1 = MEM64(navpoint + 0x18);
            L_1FBE2DC:
            local_0 = f0;
            local_8 = f0;
            local_20 = x1;
            IL2CPP_WRITE_BARRIER((sp + 0x20), x1);
            local_0 = 1;
            x20 = sp;
            goto L_1FBE32C;
            L_1FBE300:
            local_0 = f0;
            local_8 = f0;
            local_20 = 0;
            local_8 = MEM64(x20);
            IL2CPP_WRITE_BARRIER((sp | 8), MEM64(x20));
            local_10 = MEM64(x20 + 0x8);
            local_18 = MEM32(x20 + 0x10);
            x20 = sp;
            L_1FBE32C:
            MEM64(x19 + 0x20) = MEM64(x20 + 0x20);
            MEM64(x19) = MEM64(x20);
            MEM64(x19 + 0x8) = MEM64(x20 + 0x8);
            return x0;
            L_1FBE350:
            il2cpp_helper_0xB0EE7C(x1);
        }

        // RVA: 0x1FBE35C Offset: 0x1FBE35C
        public Sector get_Sector()
        {
            return this.<Sector>k__BackingField;
        }

        // RVA: 0x1FBE364 Offset: 0x1FBE364
        public void set_Sector(Sector value)
        {
            this.<Sector>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x8), value); // tail call
            return;
        }

        // RVA: 0x1FBE36C Offset: 0x1FBE36C
        public Vector3 get_SectorPosition()
        {
            return this;
        }

        // RVA: 0x1FBE378 Offset: 0x1FBE378
        public void set_SectorPosition(Vector3 value)
        {
            this.<SectorPosition>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1FBE384 Offset: 0x1FBE384
        public Unit get_TargetUnit()
        {
            return this.<TargetUnit>k__BackingField;
        }

        // RVA: 0x1FBE38C Offset: 0x1FBE38C
        public void set_TargetUnit(Unit value)
        {
            this.<TargetUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1FBE394 Offset: 0x1FBE394
        public Vector3 GetTargetWorldPosition()
        {
            t1 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector(this);
            t2 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSectorPosition(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1FBE3C8;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(t1, 0); // tail call
            L_1FBE3C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE450 Offset: 0x1FBE450
        public Vector3 GetTargetSectorPosition()
        {
            if ((*(0x3B0B217) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B217) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBE484:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<TargetUnit>k__BackingField;
                goto L_1FBE498;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<TargetUnit>k__BackingField;
            L_1FBE498:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FBE4C4;
            }
            if (this.<TargetUnit>k__BackingField == 0) {
                x0 = this.<TargetUnit>k__BackingField;
                goto L_1FBE4D8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.<TargetUnit>k__BackingField) + 0x1B8))(this.<TargetUnit>k__BackingField, MEM64(MEM64(this.<TargetUnit>k__BackingField) + 0x1C0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            goto L_1FBE4CC;
            L_1FBE4C4:
            L_1FBE4CC:
            return x0;
            L_1FBE4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE3CC Offset: 0x1FBE3CC
        public Sector GetTargetSector()
        {
            if ((*(0x3B0B218) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B218) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBE400:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<TargetUnit>k__BackingField;
                goto L_1FBE414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<TargetUnit>k__BackingField;
            L_1FBE414:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBE438;
            if (this.<TargetUnit>k__BackingField == 0) {
                x0 = t1;
                goto L_1FBE44C;
            }
            x8 = (this.<TargetUnit>k__BackingField + 0x20);
            goto L_1FBE43C;
            L_1FBE438:
            x8 = (this + 8);
            L_1FBE43C:
            return MEM64(x8);
            L_1FBE44C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE4DC Offset: 0x1FBE4DC
        public bool get_IsMovingTarget()
        {
            if ((*(0x3B0B219) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE510;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B219) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBE510:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<TargetUnit>k__BackingField;
                goto L_1FBE524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<TargetUnit>k__BackingField;
            L_1FBE524:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FBE554;
            }
            if (this.<TargetUnit>k__BackingField == 0) {
                x0 = this.<TargetUnit>k__BackingField;
                goto L_1FBE568;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.<TargetUnit>k__BackingField) + 0x178))(this.<TargetUnit>k__BackingField, MEM64(MEM64(this.<TargetUnit>k__BackingField) + 0x180), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_1FBE558;
            L_1FBE554:
            x8 = 0;
            L_1FBE558:
            return (x8 & 1);
            L_1FBE568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE56C Offset: 0x1FBE56C
        public bool IsValid()
        {
            if ((*(0x3B0B21A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B21A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBE5A0:
            t1 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FBE5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1FBE5C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FBE608;
            if (this.<HadSceneObject>k__BackingField == 0) goto L_1FBE610;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.<TargetUnit>k__BackingField;
                goto L_1FBE5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.<TargetUnit>k__BackingField;
            L_1FBE5F0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1FBE608:
            x0 = 0;
            goto L_1FBE614;
            L_1FBE610:
            x0 = 1;
            L_1FBE614:
            return x0;
        }

        // RVA: 0x1FBE620 Offset: 0x1FBE620
        public SectorTarget CreateSectorTarget()
        {
            if ((*(0x3B0B21B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBE654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B21B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBE654:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<TargetUnit>k__BackingField;
                goto L_1FBE668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<TargetUnit>k__BackingField;
            L_1FBE668:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBE690;
            return Pixelfactor.IP.Engine.SectorTarget.FromUnit(this.<TargetUnit>k__BackingField); // tail call
            L_1FBE690:
            return Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(this.<Sector>k__BackingField, 0); // tail call
        }
    }
}
