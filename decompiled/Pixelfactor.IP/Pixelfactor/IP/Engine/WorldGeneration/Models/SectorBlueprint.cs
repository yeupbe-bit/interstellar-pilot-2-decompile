// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Models
// TypeDefIndex: 1595
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Models
{
    public class SectorBlueprint
    {
        // ---- Fields ----
        public int Id; // 0x10
        public Vector3 Position; // 0x14
        public float GateDistanceMultiplier; // 0x20
        public List<SectorConnection> Connections; // 0x28
        public SectorType SectorType; // 0x30
        public AsteroidType AsteroidType; // 0x38
        public string Name; // 0x40
        public float SecurityLevel; // 0x48

        // ---- Methods ----

        // RVA: 0x201B72C Offset: 0x201B72C
        public bool ConnectionExistsAtDirection(SectorBlueprint targetNode, float tolerance)
        {
            if (targetNode == 0) {
                x0 = this;
                x1 = targetNode;
                x2 = tolerance;
                goto L_201B838;
            }
            if (*(0x3B0670F) != 0) {
                f10 = MEM32(targetNode + 0x18);
                f11 = MEM32(targetNode + 0x1C);
                f12 = this.Position;
                f13 = MEM32(this + 0x18);
                f14 = MEM32(this + 0x1C);
                f8 = f0;
                f9 = MEM32(targetNode + 0x14);
                x19 = this;
                goto L_201B780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = MEM32(targetNode + 0x18);
            f11 = MEM32(targetNode + 0x1C);
            f12 = this.Position;
            f13 = MEM32(this + 0x18);
            f14 = MEM32(this + 0x1C);
            f8 = f0;
            f9 = MEM32(targetNode + 0x14);
            L_201B780:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f12 = (f9 - f12);
                f9 = (f11 - f14);
                goto L_201B7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f12 = (f9 - f12);
            f9 = (f11 - f14);
            L_201B7A4:
            if (sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))) <= *(0x2ADDC54)) goto L_201B7DC;
            goto L_201B814;
            L_201B7DC:
            if (*(0x3B0666F) != 0) goto L_201B7FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_201B7FC:
            L_201B814:
            return Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ConnectionExistsAtDirection(this, x1, x2); // tail call
            L_201B838:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201A328 Offset: 0x201A328
        public bool ConnectionExistsAtDirection(Vector3 targetDirection, float toleranceRadians)
        {
            local_58 = f1;
            local_60 = f2;
            local_c = f0;
            if ((*(0x3B0B4D6) & 1) != 0) {
                f11 = f3;
                x1 = targetDirection;
                x19 = this;
                x2 = toleranceRadians;
                goto L_201A388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.get_Item()));
            *(0x3B0B4D6) = 1;
            f11 = f3;
            L_201A388:
            if (this.Connections == 0) {
                x0 = this.Connections;
                goto L_201A4E4;
            }
            local_8 = *(0x2ADDC48);
            f10 = ((local_5c * local_5c) + ((f0 * f0) + (f1 * f1)));
            f14 = *(0x2B437DC);
            f8 = (f11 * ?);
            f9 = *(0x2ADDBE8);
            x0 = this.Connections;
            x20 = 0;
            x21 = &slot(typeof(System.Math));
            x22 = &slot(methodof(System.Collections.Generic.List<SectorConnection>.get_Item()));
            x23 = 0x3b0b000;
            x24 = 1;
            L_201A3EC:
            if (x20 >= MEM32(x0 + 0x18)) goto L_201A4E8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_201A4E4;
            }
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorConnection.GetDirection(t1, this);
            if (MEM8(x23 + 0x4D8) != 0) {
                f11 = f2;
                f12 = f0;
                f13 = f1;
                goto L_201A434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x4D8) = x24;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            L_201A434:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f15 = ((f11 * f11) + ((f12 * f12) + (f13 * f13)));
                goto L_201A458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f15 = ((f11 * f11) + ((f12 * f12) + (f13 * f13)));
            L_201A458:
            if (sqrt((f10 * f15)) < 0) {
                f1 = 0;
                goto L_201A4C8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f11 = ((((local_5c * f11) + ((f0 * f12) + (f1 * f13))) / sqrt((f10 * f15))) >= 0 ? min((((local_5c * f11) + ((f0 * f12) + (f1 * f13))) / sqrt((f10 * f15))), ?) : ?);
                x0 = MEM64(x21);
                goto L_201A4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f11 = ((((local_5c * f11) + ((f0 * f12) + (f1 * f13))) / sqrt((f10 * f15))) >= 0 ? min((((local_5c * f11) + ((f0 * f12) + (f1 * f13))) / sqrt((f10 * f15))), ?) : ?);
            L_201A4B4:
            acos(x0);
            f1 = (((int)(f0)) * *(0x2ADDC48));
            L_201A4C8:
            if (abs((f1 * f9)) < 0) goto L_201A4F0;
            if (this.Connections != 0) {
                x0 = this.Connections;
                x20 = (x20 + 1);
                goto L_201A3EC;
            }
            x0 = this.Connections;
            L_201A4E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_201A4E8:
            x0 = 0;
            goto L_201A4F4;
            L_201A4F0:
            x0 = 1;
            L_201A4F4:
            return x0;
        }

        // RVA: 0x201CE20 Offset: 0x201CE20
        public bool get_HasPlanets()
        {
            return ((this.SectorType >> 1) & 0x1);
        }

        // RVA: 0x2008134 Offset: 0x2008134
        public bool get_HasAsteroids()
        {
            return ((this.SectorType >> 2) & 0x1);
        }

        // RVA: 0x201E290 Offset: 0x201E290
        public bool get_HasGasClouds()
        {
            return ((this.SectorType >> 3) & 0x1);
        }

        // RVA: 0x2007D94 Offset: 0x2007D94
        public void .ctor()
        {
            if ((*(0x3B0B4D7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<SectorConnection>));
                goto L_2007DD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorConnection>));
            *(0x3B0B4D7) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<SectorConnection>));
            L_2007DD4:
            this.GateDistanceMultiplier = 0x3f800000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2007E28;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Connections = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.SecurityLevel = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
            L_2007E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
