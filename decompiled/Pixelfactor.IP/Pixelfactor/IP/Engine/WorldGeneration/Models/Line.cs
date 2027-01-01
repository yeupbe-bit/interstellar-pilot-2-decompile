// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Models
// TypeDefIndex: 1593
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Models
{
    public class Line
    {
        // ---- Fields ----
        protected Vector2 p1; // 0x10
        protected Vector2 p2; // 0x18
        protected bool isVertical; // 0x20
        protected bool isHorizontal; // 0x21
        protected float length; // 0x24
        protected Nullable<float> gradiant; // 0x28

        // ---- Methods ----

        // RVA: 0x201B454 Offset: 0x201B454
        public static Nullable<Vector2> Intersection(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
        {
            if ((*(0x3B0B4CD) & 1) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f7;
                f13 = f6;
                f14 = f5;
                f15 = f4;
                f8 = f1;
                f9 = f3;
                x0 = p1;
                x1 = p2;
                x2 = q1;
                x3 = q2;
                goto L_201B4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0B4CD) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f7;
            f13 = f6;
            f14 = f5;
            f15 = f4;
            f8 = f1;
            f9 = f3;
            L_201B4C8:
            t1 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(x0, x1, x2, x3);
            local_58 = t1;
            if ((t1 & 0xff) == 0) goto L_201B554;
            t2 = System.Nullable<float>.get_Value((sp + 0x58));
            t3 = System.Nullable<float>.get_Value((sp + 0x58));
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector2>.ctor(sp, methodof(System.Nullable<Vector2>..ctor()));
            goto L_201B55C;
            L_201B554:
            local_8 = 0;
            local_0 = 0;
            L_201B55C:
            return 0;
        }

        // RVA: 0x201D434 Offset: 0x201D434
        public static Nullable<float> IntersectionDist(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)
        {
            if ((*(0x3B0B4CE) & 1) != 0) {
                f10 = f6;
                f11 = f1;
                f12 = f3;
                f13 = f7;
                f14 = f0;
                f15 = f2;
                f8 = f4;
                f9 = f5;
                x2 = q1;
                x3 = q2;
                goto L_201D48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B4CE) = 1;
            f10 = f6;
            f11 = f1;
            f12 = f3;
            f13 = f7;
            f14 = f0;
            f15 = f2;
            f8 = f4;
            f9 = f5;
            L_201D48C:
            if ((((f14 - f15) * (f14 - f15)) + ((f11 - f12) * (f11 - f12))) < 0) goto L_201D4CC;
            if ((((f8 - f10) * (f8 - f10)) + ((f9 - f13) * (f9 - f13))) >= 0) goto L_201D4F0;
            L_201D4CC:
            local_8 = 0;
            x0 = 0;
            L_201D4D4:
            return x0;
            L_201D4F0:
            local_8 = 0;
            if (((f16 - ((f12 - f11) * (f14 - f8))) / (((f15 - f14) * (f13 - f9)) - ((f12 - f11) * (f10 - f8)))) >= 0) {
                x0 = 0;
                goto L_201D4D4;
            }
            if (((f16 - ((f12 - f11) * (f14 - f8))) / (((f15 - f14) * (f13 - f9)) - ((f12 - f11) * (f10 - f8)))) <= 0) {
                x0 = 0;
                goto L_201D4D4;
            }
            if (((((f11 - f9) * (f10 - f8)) - ((f14 - f8) * (f13 - f9))) / (((f15 - f14) * (f13 - f9)) - ((f12 - f11) * (f10 - f8)))) <= 0) {
                x0 = 0;
                goto L_201D4D4;
            }
            if (((((f11 - f9) * (f10 - f8)) - ((f14 - f8) * (f13 - f9))) / (((f15 - f14) * (f13 - f9)) - ((f12 - f11) * (f10 - f8)))) >= 0) {
                x0 = 0;
                goto L_201D4D4;
            }
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_201D4D4;
        }

        // RVA: 0x201D57C Offset: 0x201D57C
        public static Nullable<Vector2> Intersection(Line line1, Line line2, bool line1Infinite, bool line2Infinite)
        {
            if ((*(0x3B0B4CF) & 1) != 0) {
                x0 = line1;
                x1 = line2;
                x19 = line2;
                x2 = line1Infinite;
                x20 = line2Infinite;
                x21 = line1Infinite;
                x22 = line1;
                x3 = line2Infinite;
                goto L_201D5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0B4CF) = 1;
            L_201D5F4:
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (line1 == 0) goto L_201D8DC;
            if (((MEM64(line1 + 0x10) - MEM64(line1 + 0x18)) * (MEM64(line1 + 0x10) - MEM64(line1 + 0x18))) < 0) goto L_201D640;
            if (line2 == 0) goto L_201D8DC;
            if (((MEM64(line2 + 0x10) - MEM64(line2 + 0x18)) * (MEM64(line2 + 0x10) - MEM64(line2 + 0x18))) >= 0) {
                f1 = MEM64(line2 + 0x10);
                goto L_201D66C;
            }
            L_201D640:
            local_38 = 0;
            local_30 = 0;
            L_201D648:
            return 0;
            L_201D66C:
            local_28 = MEM64(line1 + 0x28);
            local_10 = 0;
            local_18 = 0;
            local_20 = MEM64(line2 + 0x28);
            local_8 = MEM64(line2 + 0x28);
            if ((MEM64(line1 + 0x28) >> 32) != (MEM64(line2 + 0x28) >> 32)) {
                x10 = MEM64(line2 + 0x28);
                goto L_201D6D0;
            }
            if ((((MEM64(line1 + 0x28) & 0xff) == 0 ? 1 : 0) ^ ((MEM64(line2 + 0x28) & 0xff) != 0 ? 1 : 0)) == 0) {
                x10 = MEM64(line2 + 0x28);
                goto L_201D6D0;
            }
            if (MEM8(line1 + 0x21) == 0) goto L_201D640;
            if (MEM8(line2 + 0x20) != 0) {
                x10 = MEM64(line2 + 0x28);
                goto L_201D6D0;
            }
            if (MEM8(line1 + 0x21) == 0) goto L_201D640;
            if (MEM8(line1 + 0x20) == 0) goto L_201D640;
            x10 = MEM64(line2 + 0x28);
            L_201D6D0:
            if (MEM8(line1 + 0x20) != 0) {
                x24 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_201D6EC;
            }
            if (MEM8(line2 + 0x20) == 0) {
                x24 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_201D6F8;
            }
            x24 = &slot(methodof(System.Nullable<float>..ctor()));
            L_201D6EC:
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x24));
            L_201D6F8:
            if (MEM8(line1 + 0x21) != 0) {
                x8 = line1;
                goto L_201D710;
            }
            if (MEM8(line2 + 0x21) == 0) {
                x9 = MEM8(line2 + 0x21);
                goto L_201D720;
            }
            x8 = line2;
            L_201D710:
            System.Nullable<float>.ctor((sp + 0x10), MEM64(x24));
            L_201D720:
            if (0 != 0) {
                x25 = &slot(methodof(System.Nullable<float>.get_Value()));
                goto L_201D798;
            }
            t1 = System.Nullable<float>.get_Value((sp + 0x28));
            t2 = System.Nullable<float>.get_Value((sp + 0x20));
            t3 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.get_YIntersect(line2);
            local_8 = t3;
            t4 = System.Nullable<float>.get_Value((sp + 8));
            t5 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.get_YIntersect(line1);
            local_8 = t5;
            t6 = System.Nullable<float>.get_Value((sp + 8));
            System.Nullable<float>.ctor((sp + 0x18), MEM64(x24));
            x25 = &slot(methodof(System.Nullable<float>.get_Value()));
            L_201D798:
            if (0 != 0) goto L_201D7FC;
            t7 = System.Nullable<float>.get_Value((MEM64(line1 + 0x28) == 0 ? (sp + 0x20) : (sp + 0x28)));
            t8 = System.Nullable<float>.get_Value((sp + 0x18));
            t9 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.get_YIntersect((MEM64(line1 + 0x28) == 0 ? line2 : line1));
            local_8 = t9;
            t10 = System.Nullable<float>.get_Value((sp + 8));
            System.Nullable<float>.ctor((sp + 0x10), MEM64(x24));
            L_201D7FC:
            t11 = System.Nullable<float>.get_Value((sp + 0x18));
            t12 = System.Nullable<float>.get_Value((sp + 0x10));
            if ((line1Infinite & 1) == 0) {
                f8 = t11;
                f9 = t12;
                goto L_201D84C;
            }
            f8 = t11;
            f9 = t12;
            L_201D820:
            if ((line2Infinite & 1) == 0) goto L_201D894;
            L_201D824:
            local_38 = 0;
            local_30 = 0;
            System.Nullable<Vector2>.ctor((sp + 0x30), methodof(System.Nullable<Vector2>..ctor()));
            goto L_201D648;
            L_201D84C:
            t13 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.ToRectangle(line1);
            if (t13 == 0) {
                x0 = t13;
                goto L_201D8DC;
            }
            if (f8 < MEM32(t13 + 0x10)) goto L_201D640;
            if (f8 > (MEM32(t13 + 0x10) + MEM32(t13 + 0x18))) goto L_201D640;
            if (f9 > MEM32(t13 + 0x14)) goto L_201D640;
            if (f9 >= (MEM32(t13 + 0x14) - MEM32(t13 + 0x1C))) {
                x0 = t13;
                goto L_201D820;
            }
            goto L_201D640;
            L_201D894:
            t14 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.ToRectangle(line2);
            if (t14 == 0) {
                x0 = t14;
                goto L_201D8DC;
            }
            if (f8 < MEM32(t14 + 0x10)) goto L_201D640;
            if (f8 > (MEM32(t14 + 0x10) + MEM32(t14 + 0x18))) goto L_201D640;
            if (f9 > MEM32(t14 + 0x14)) goto L_201D640;
            if (f9 >= (MEM32(t14 + 0x14) - MEM32(t14 + 0x1C))) {
                x0 = t14;
                goto L_201D824;
            }
            goto L_201D640;
            L_201D8DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201D9C4 Offset: 0x201D9C4
        public PrecisionRectangle ToRectangle()
        {
            if ((*(0x3B0B4D0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
                goto L_201DA00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            *(0x3B0B4D0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            L_201DA00:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_201DA44;
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.ctor(x0, x1, x2);
            return x0;
            L_201DA44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201DB68 Offset: 0x201DB68
        public Vector2 get_P1()
        {
            return this;
        }

        // RVA: 0x201DB70 Offset: 0x201DB70
        public void set_P1(Vector2 value)
        {
            this.p1 = f0;
            this.p2 = f1;
        }

        // RVA: 0x201DC74 Offset: 0x201DC74
        public Vector2 get_P2()
        {
            return this;
        }

        // RVA: 0x201DC7C Offset: 0x201DC7C
        public void set_P2(Vector2 value)
        {
            this.p2 = f0;
            this.isVertical = f1;
            Pixelfactor.IP.Engine.WorldGeneration.Models.Line.Recalculate(this); // tail call
            return;
        }

        // RVA: 0x201DC84 Offset: 0x201DC84
        public Vector2 get_Direction()
        {
            return this;
        }

        // RVA: 0x201DB78 Offset: 0x201DB78
        protected void Recalculate()
        {
            if ((*(0x3B0B4D1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_201DBAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B4D1) = 1;
            L_201DBAC:
            this.isHorizontal = (MEM32(this + 0x14) == MEM32(this + 0x1C) ? 1 : 0);
            this.isVertical = (this.p1 == this.p2 ? 1 : 0);
            if (this.p1 != this.p2) {
                f10 = this.p1;
                f11 = this.p2;
                f8 = MEM32(this + 0x14);
                f9 = MEM32(this + 0x1C);
                goto L_201DBD8;
            }
            this.gradiant = 0;
            f10 = this.p1;
            f11 = this.p2;
            f8 = MEM32(this + 0x14);
            f9 = MEM32(this + 0x1C);
            goto L_201DC0C;
            L_201DBD8:
            local_28 = 0;
            System.Nullable<float>.ctor((sp + 0x28), methodof(System.Nullable<float>..ctor()));
            this.gradiant = 0;
            f10 = this.p1;
            f11 = this.p2;
            f8 = MEM32(this + 0x14);
            f9 = MEM32(this + 0x1C);
            L_201DC0C:
            if (*(0x3B067AE) != 0) goto L_201DC2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            L_201DC2C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f11);
                f8 = (f8 - f9);
                goto L_201DC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f11);
            f8 = (f8 - f9);
            L_201DC4C:
            this.length = sqrt(((f10 * f10) + (f8 * f8)));
            return;
        }

        // RVA: 0x201DC94 Offset: 0x201DC94
        public void .ctor()
        {
            if (*(0x3B0670E) != 0) {
                x19 = this;
                goto L_201DCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            L_201DCC0:
            this.p1 = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            this.p2 = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x201B068 Offset: 0x201B068
        public void .ctor(Vector2 point1, Vector2 point2)
        {
            if (*(0x3B0670E) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x19 = this;
                x2 = point2;
                goto L_201B0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_201B0AC:
            this.p1 = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            this.p2 = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            System.Object.ctor(this);
            this.p1 = f11;
            this.p2 = f10;
            Pixelfactor.IP.Engine.WorldGeneration.Models.Line.Recalculate(this);
            this.p2 = f9;
            this.isVertical = f8;
            Pixelfactor.IP.Engine.WorldGeneration.Models.Line.Recalculate(this); // tail call
            return;
        }

        // RVA: 0x201DCF8 Offset: 0x201DCF8
        public bool get_IsVertical()
        {
            return this.isVertical;
        }

        // RVA: 0x201DD00 Offset: 0x201DD00
        public bool get_IsHorizontal()
        {
            return this.isHorizontal;
        }

        // RVA: 0x201D8E0 Offset: 0x201D8E0
        public bool get_IsZerolLength()
        {
            return (((this.p1 - this.p2) * (this.p1 - this.p2)) < 0 ? 1 : 0);
        }

        // RVA: 0x201D904 Offset: 0x201D904
        public Nullable<float> get_YIntersect()
        {
            if ((*(0x3B0B4D2) & 1) != 0) {
                x19 = this;
                goto L_201D950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0B4D2) = 1;
            L_201D950:
            local_0 = 0;
            if (this.gradiant == 0) goto L_201D9A8;
            local_0 = this.gradiant;
            t1 = System.Nullable<float>.get_Value(sp);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_201D9B0;
            L_201D9A8:
            local_0 = 0;
            local_8 = 0;
            x0 = 0;
            L_201D9B0:
            return x0;
        }

        // RVA: 0x201DD08 Offset: 0x201DD08
        public Nullable<float> get_Gradiant()
        {
            return this.gradiant;
        }

        // RVA: 0x201DD10 Offset: 0x201DD10
        public float get_Length()
        {
            return this;
        }
    }
}
