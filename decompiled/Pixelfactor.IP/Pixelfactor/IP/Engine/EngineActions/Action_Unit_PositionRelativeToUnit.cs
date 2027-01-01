// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2091
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Unit_PositionRelativeToUnit : EngineAction
    {
        // ---- Fields ----
        public Vector3 RelativePosition; // 0x18
        public Unit RelativeToUnit; // 0x28
        public Unit TargetUnit; // 0x30
        public bool UseSafePos; // 0x38
        public bool UseYRotOnly; // 0x39

        // ---- Methods ----

        // RVA: 0x2116098 Offset: 0x2116098
        public override ActionType get_Type()
        {
            return 0x77ec;
        }

        // RVA: 0x21160A0 Offset: 0x21160A0
        public override void Execute()
        {
            if ((*(0x3B0BD13) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_211610C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BD13) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_211610C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_2116120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.TargetUnit;
            L_2116120:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_211644C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.RelativeToUnit;
                goto L_2116148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.RelativeToUnit;
            L_2116148:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_211644C;
            if (this.RelativeToUnit == 0) {
                x0 = t2;
                goto L_211646C;
            }
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_211646C;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(this.TargetUnit, MEM64(this.RelativeToUnit + 0x20));
            if (*(0x3B0666F) != 0) goto L_2116198;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2116198:
            if (this.RelativeToUnit == 0) {
                x0 = this.RelativeToUnit;
                goto L_211646C;
            }
            if (this.UseYRotOnly == 0) {
                x0 = this.RelativeToUnit;
                goto L_211620C;
            }
            t3 = UnityEngine.Component.get_transform(this.RelativeToUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_211646C;
            }
            UnityEngine.Transform.get_eulerAngles(t3);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (this.RelativeToUnit == 0) {
                x0 = this.RelativeToUnit;
                goto L_211646C;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.RelativeToUnit) + 0x1B8))(this.RelativeToUnit, MEM64(MEM64(this.RelativeToUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            f10 = f0;
            f11 = f2;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            goto L_2116250;
            L_211620C:
            t5 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1B8))(x0, MEM64(MEM64(x0) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.RelativeToUnit == 0) {
                x0 = this.RelativeToUnit;
                goto L_211646C;
            }
            t6 = UnityEngine.Component.get_transform(this.RelativeToUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_211646C;
            }
            UnityEngine.Transform.get_localRotation(t6);
            f10 = f0;
            f11 = f2;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            L_2116250:
            t7 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (this.UseSafePos == 0) {
                f10 = (f8 + f0);
                f8 = (f11 + f2);
                f9 = (f9 + f1);
                goto L_2116368;
            }
            if (this.RelativeToUnit == 0) {
                x0 = t7;
                goto L_211646C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = (f8 + f0);
                f8 = (f11 + f2);
                f9 = (f9 + f1);
                x20 = MEM64(this.RelativeToUnit + 0x20);
                goto L_21162A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = (f8 + f0);
            f8 = (f11 + f2);
            f9 = (f9 + f1);
            x20 = MEM64(this.RelativeToUnit + 0x20);
            L_21162A0:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_2116368;
            if (this.TargetUnit == 0) {
                x0 = t8;
                goto L_211646C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21162D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM64(this.TargetUnit + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21162D8:
            if (*(0x3B07B16) != 0) goto L_21162F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21162F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_211630C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_211630C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_211646C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2116334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2116334:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x20, x21, 4, 0, x4);
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2116368:
            if (this.TargetUnit == 0) {
                x0 = this.TargetUnit;
                goto L_211646C;
            }
            t9 = UnityEngine.Component.get_transform(this.TargetUnit);
            if (t9 == 0) {
                x0 = t9;
                goto L_211646C;
            }
            UnityEngine.Transform.set_localPosition(t9, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_21163AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = this.TargetUnit;
            L_21163AC:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t10;
                goto L_21163D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t10;
            L_21163D0:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_211644C;
            if (x20 == 0) {
                x0 = t11;
                goto L_211646C;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.TargetUnit;
                x21 = t12;
                goto L_2116410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.TargetUnit;
            x21 = t12;
            L_2116410:
            t13 = UnityEngine.Object.op_Equality(x21, x19);
            if ((t13 & 1) == 0) goto L_211644C;
            Pixelfactor.IP.Engine.Fleet.SetPositionToLeaderShipPosition(x20); // tail call
            return;
            L_211644C:
            return;
            L_211646C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2116470 Offset: 0x2116470
        public override void WriteBinary(BinaryWriter writer, EngineASX engine)
        {
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.TargetUnit);
            Pixelfactor.IP.Engine.SaveGame.BinaryWriterExtensions.WriteUnitId(writer, this.RelativeToUnit); // tail call
            return;
        }

        // RVA: 0x21164AC Offset: 0x21164AC
        public override void ReadBinary(BinaryReader reader, EngineASX engine)
        {
            t1 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.TargetUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x30), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitFromId(reader, engine);
            this.RelativeToUnit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x28), t2); // tail call
            return;
        }

        // RVA: 0x2116508 Offset: 0x2116508
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_2116534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2116534:
            this.UseSafePos = 0x101;
            this.RelativePosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
