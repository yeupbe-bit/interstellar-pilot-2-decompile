// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1137
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SectorTarget
    {
        // ---- Fields ----
        public bool HadSceneObject; // 0x10
        public Vector3 SectorPosition; // 0x14
        public Vector3 RelativeTargetPosition; // 0x20
        public Sector Sector; // 0x30
        public Fleet TargetFleet; // 0x38
        public Unit TargetUnit; // 0x40

        // ---- Methods ----

        // RVA: 0x1F2DD58 Offset: 0x1F2DD58
        public SectorObject get_TargetObject()
        {
            if ((*(0x3B0AC29) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2DD8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC29) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2DD8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_1F2DDA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetUnit;
            L_1F2DDA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            return MEM64(this[((t1 & 1) != 0 ? 0x40 : 0x38)]);
        }

        // RVA: 0x1F2DDD0 Offset: 0x1F2DDD0
        public static SectorTarget FromUnit(Unit unit)
        {
            if ((*(0x3B0AC2A) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_1F2DE10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0AC2A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_1F2DE10:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2DEA0;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                goto L_1F2DE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            L_1F2DE3C:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            MEM64(x20 + 0x40) = unit;
            MEM8((x20 + 0x40) - 0x30) = (t1 & 1);
            IL2CPP_WRITE_BARRIER((x20 + 0x40), unit);
            if (unit == 0) goto L_1F2DEA0;
            MEM64(x20 + 0x30) = MEM64(unit + 0x20);
            IL2CPP_WRITE_BARRIER((x20 + 0x30), MEM64(unit + 0x20));
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            MEM64(x20 + 0x14) = f0;
            MEM64(x20 + 0x1C) = f1;
            MEM32(x20 + 0x1C) = f2;
            return x20;
            L_1F2DEA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DF04 Offset: 0x1F2DF04
        public static SectorTarget FromSectorPosition(Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0AC2B) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = sectorPosition;
                x19 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_1F2DF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0AC2B) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_1F2DF4C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2DF90;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x30) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), sector);
            MEM64(x0 + 0x14) = f10;
            MEM64(x0 + 0x1C) = f9;
            MEM32(x0 + 0x1C) = f8;
            return x0;
            L_1F2DF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DF94 Offset: 0x1F2DF94
        public bool get_IsMovingTarget()
        {
            if ((*(0x3B0AC2C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F2DFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC2C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F2DFC8:
            t1 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2DFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F2DFE8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2E018;
            t3 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F2E0B4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x178))(t3, MEM64(MEM64(t3) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_1F2E028;
            L_1F2E018:
            x0 = 0;
            L_1F2E01C:
            return x0;
            L_1F2E028:
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_1F2E0B4;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(this.TargetUnit);
            if (t5 != 1) goto L_1F2E0AC;
            if (this.TargetUnit == 0) {
                x0 = t5;
                goto L_1F2E0B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x88);
                goto L_1F2E05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetUnit + 0x88);
            L_1F2E05C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F2E018;
            if (this.TargetUnit == 0) {
                x0 = t6;
                goto L_1F2E0B4;
            }
            if (MEM64(this.TargetUnit + 0x88) == 0) {
                x0 = t6;
                goto L_1F2E0B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.TargetUnit + 0x88) + 0x140);
                goto L_1F2E094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.TargetUnit + 0x88) + 0x140);
            L_1F2E094:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F2E0AC:
            x0 = 1;
            goto L_1F2E01C;
            L_1F2E0B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E0B8 Offset: 0x1F2E0B8
        public Vector3 GetTargetWorldPosition()
        {
            t1 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this);
            t2 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F2E0E8;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(t1, x1); // tail call
            L_1F2E0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E180 Offset: 0x1F2E180
        public Vector3 GetTargetSectorPosition()
        {
            if ((*(0x3B0AC2D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2E1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC2D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2E1BC:
            t1 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2E1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F2E1DC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F2E254;
            }
            t3 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F2E270;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x1B8))(t3, MEM64(MEM64(t3) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F2E270;
            }
            t6 = UnityEngine.Component.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F2E270;
            }
            UnityEngine.Transform.get_localRotation(t6);
            t7 = UnityEngine.Quaternion.op_Multiply(0, x1);
            x0 = t7;
            goto L_1F2E25C;
            L_1F2E254:
            L_1F2E25C:
            return x0;
            L_1F2E270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E0EC Offset: 0x1F2E0EC
        public Sector GetTargetSector()
        {
            if ((*(0x3B0AC2E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2E120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC2E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2E120:
            t1 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2E140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1F2E140:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2E168;
            t3 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F2E17C;
            }
            x8 = (t3 + 0x20);
            goto L_1F2E16C;
            L_1F2E168:
            x8 = (this + 0x30);
            L_1F2E16C:
            return MEM64(x8);
            L_1F2E17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E274 Offset: 0x1F2E274
        public float GetTargetRadius()
        {
            if ((*(0x3B0AC2F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F2E2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC2F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F2E2A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_1F2E2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetUnit;
            L_1F2E2BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F2E2F0;
            }
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_1F2E300;
            }
            if (MEM64(this.TargetUnit + 0xE0) == 0) {
                x0 = MEM64(this.TargetUnit + 0xE0);
                goto L_1F2E300;
            }
            return Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.TargetUnit + 0xE0)); // tail call
            L_1F2E2F0:
            return x0;
            L_1F2E300:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E304 Offset: 0x1F2E304
        public bool IsValid()
        {
            if ((*(0x3B0AC30) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F2E338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC30) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F2E338:
            t1 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F2E358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F2E358:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F2E3D8;
            if (this.HadSceneObject == 0) goto L_1F2E3D0;
            t3 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F2E394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1F2E394:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F2E3D8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_1F2E3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_1F2E3BC:
            t5 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F2E3E8;
            }
            L_1F2E3D0:
            x0 = 1;
            goto L_1F2E3DC;
            L_1F2E3D8:
            x0 = 0;
            L_1F2E3DC:
            return x0;
            L_1F2E3E8:
            if (this.TargetUnit == 0) goto L_1F2E400;
            x0 = (MEM8(this.TargetUnit + 0x30) != 0 ? 1 : 0);
            goto L_1F2E3DC;
            L_1F2E400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E404 Offset: 0x1F2E404
        public void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.Write(writer, 0);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteSceneId(writer, this.Sector);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteAIGroupId(writer, this.TargetFleet);
            if (writer == 0) goto L_1F2E478;
            goto MEM64(MEM64(writer) + 0x1D8); // indirect jump / switch
            L_1F2E478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E47C Offset: 0x1F2E47C
        public void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadVector3(reader);
            this.SectorPosition = f0;
            MEM64(this + 0x1C) = f1;
            MEM32(this + 0x1C) = f2;
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadSectorFromId(reader, engine);
            this.Sector = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x40), t2);
            t3 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadFleetFromId(reader, engine);
            this.TargetFleet = t3;
            IL2CPP_WRITE_BARRIER((this + 0x38), t3);
            if (reader == 0) goto L_1F2E52C;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            this.HadSceneObject = (t4 & 1);
            return;
            L_1F2E52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E530 Offset: 0x1F2E530
        public SectorTarget Copy()
        {
            if ((*(0x3B0AC31) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_1F2E564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0AC31) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_1F2E564:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F2E5E0;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM8(x0 + 0x10) = this.HadSceneObject;
            MEM32(x0 + 0x28) = MEM32(this + 0x28);
            MEM64(x0 + 0x20) = this.RelativeTargetPosition;
            MEM64(x0 + 0x30) = this.Sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), this.Sector);
            MEM32(x0 + 0x1C) = MEM32(this + 0x1C);
            MEM64(x0 + 0x14) = this.SectorPosition;
            MEM64(x0 + 0x38) = this.TargetFleet;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), this.TargetFleet);
            MEM64(x0 + 0x40) = this.TargetUnit;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), this.TargetUnit);
            return x0;
            L_1F2E5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2E5E4 Offset: 0x1F2E5E4
        public bool IsSameTargetAs(SectorTarget homeBase)
        {
            if ((*(0x3B0AC32) & 1) != 0) {
                x0 = this;
                x1 = homeBase;
                x19 = homeBase;
                x20 = this;
                goto L_1F2E620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC32) = 1;
            L_1F2E620:
            if (homeBase == 0) goto L_1F2E704;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.TargetUnit;
                x22 = MEM64(homeBase + 0x40);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F2E644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.TargetUnit;
            x22 = MEM64(homeBase + 0x40);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F2E644:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) goto L_1F2E6E8;
            t2 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this);
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(homeBase);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t2;
                x22 = t3;
                goto L_1F2E684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t2;
            x22 = t3;
            L_1F2E684:
            t4 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t4 & 1) == 0) goto L_1F2E6E8;
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(this);
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(homeBase);
            x0 = ((((f2 - f2) * (f2 - f2)) + (((f0 - f0) * (f0 - f0)) + ((f1 - f1) * (f1 - f1)))) < 0 ? 1 : 0);
            goto L_1F2E6EC;
            L_1F2E6E8:
            x0 = 0;
            L_1F2E6EC:
            return x0;
            L_1F2E704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F2DEA4 Offset: 0x1F2DEA4
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1F2DED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F2DED0:
            this.RelativeTargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x28) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
