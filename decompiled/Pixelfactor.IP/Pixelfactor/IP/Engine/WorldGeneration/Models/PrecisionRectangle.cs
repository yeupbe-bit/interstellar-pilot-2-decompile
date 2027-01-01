// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Models
// TypeDefIndex: 1594
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Models
{
    public class PrecisionRectangle
    {
        // ---- Fields ----
        public float X; // 0x10
        public float Y; // 0x14
        protected float width; // 0x18
        protected float height; // 0x1C

        // ---- Methods ----

        // RVA: 0x201DD18 Offset: 0x201DD18
        public void set_Width(float value)
        {
            this.width = f0;
            if (f0 < 0) {
                x1 = value;
                goto L_201DD30;
            }
            return;
            L_201DD30:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.ArgumentException.ctor(x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Width()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x201DD6C Offset: 0x201DD6C
        public float get_Width()
        {
            return this;
        }

        // RVA: 0x201DD74 Offset: 0x201DD74
        public void set_Height(float value)
        {
            this.height = f0;
            if (f0 < 0) {
                x1 = value;
                goto L_201DD8C;
            }
            return;
            L_201DD8C:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.ArgumentException.ctor(x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Height()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x201DDC8 Offset: 0x201DDC8
        public float get_Height()
        {
            return this;
        }

        // RVA: 0x201DDD0 Offset: 0x201DDD0
        public void set_Top(float value)
        {
            this.Y = f0;
            return;
        }

        // RVA: 0x201DDD8 Offset: 0x201DDD8
        public float get_Top()
        {
            return this;
        }

        // RVA: 0x201DDE0 Offset: 0x201DDE0
        public void set_Bottom(float value)
        {
            this.Y = (this.height + f0);
            return;
        }

        // RVA: 0x201DDF0 Offset: 0x201DDF0
        public float get_Bottom()
        {
            return this;
        }

        // RVA: 0x201DE00 Offset: 0x201DE00
        public void set_Left(float value)
        {
            this.X = f0;
            return;
        }

        // RVA: 0x201DE08 Offset: 0x201DE08
        public float get_Left()
        {
            return this;
        }

        // RVA: 0x201DE10 Offset: 0x201DE10
        public void set_Right(float value)
        {
            this.X = (f0 - this.width);
            return;
        }

        // RVA: 0x201DE20 Offset: 0x201DE20
        public float get_Right()
        {
            return this;
        }

        // RVA: 0x201DE30 Offset: 0x201DE30
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x201DE38 Offset: 0x201DE38
        public void .ctor(float x, float y, float width, float height)
        {
            System.Object.ctor(this);
            this.X = f0;
            this.width = f1;
            if (f2 < 0) goto L_201DE98;
            if (f3 < 0) goto L_201DE98;
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Width(this, x1);
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Height(this, x1); // tail call
            return;
            L_201DE98:
            il2cpp_helper_0xB0E95C(typeof(System.ArgumentException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Negative parameter" /* string literal */);
            System.ArgumentException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle..ctor()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x201DA90 Offset: 0x201DA90
        public void .ctor(Vector2 p1, Vector2 p2)
        {
            if ((*(0x3B0B4D3) & 1) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f3;
                f9 = f1;
                x19 = this;
                x2 = p2;
                x20 = &slot(typeof(System.Math));
                goto L_201DADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0B4D3) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f3;
            f9 = f1;
            x20 = &slot(typeof(System.Math));
            L_201DADC:
            System.Object.ctor(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_201DAF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_201DAF8:
            t1 = System.Math.Min(0, x1);
            this.X = t1;
            t2 = System.Math.Max(0, x1);
            this.Y = t2;
            t3 = System.Math.Max(0, x1);
            this.width = (t3 - this.X);
            t4 = System.Math.Min(0, x1);
            this.height = (this.Y - t4);
            return;
        }

        // RVA: 0x201DEE4 Offset: 0x201DEE4
        public bool Intersects(PrecisionRectangle rect2)
        {
            if (rect2 == 0) {
                x0 = this;
                x1 = rect2;
                goto L_201DFA0;
            }
            if (this.X < MEM32(rect2 + 0x10)) {
                f0 = MEM32(rect2 + 0x10);
                f1 = this.X;
                goto L_201DF0C;
            }
            if (this.X <= (MEM32(rect2 + 0x10) + MEM32(rect2 + 0x18))) goto L_201DF44;
            f0 = MEM32(rect2 + 0x10);
            f1 = this.X;
            L_201DF0C:
            if ((f1 + this.width) < f0) {
                f2 = (f1 + this.width);
                goto L_201DF2C;
            }
            if ((f1 + this.width) <= (f0 + MEM32(rect2 + 0x18))) goto L_201DF44;
            f2 = (f1 + this.width);
            L_201DF2C:
            if (f1 > f0) goto L_201DF94;
            if (f2 < (f0 + MEM32(rect2 + 0x18))) goto L_201DF94;
            L_201DF44:
            if (this.Y > MEM32(rect2 + 0x14)) {
                f0 = this.Y;
                f1 = (MEM32(rect2 + 0x14) - MEM32(rect2 + 0x1C));
                f2 = MEM32(rect2 + 0x14);
                goto L_201DF64;
            }
            if (this.Y >= (MEM32(rect2 + 0x14) - MEM32(rect2 + 0x1C))) goto L_201DF8C;
            f0 = this.Y;
            f1 = (MEM32(rect2 + 0x14) - MEM32(rect2 + 0x1C));
            f2 = MEM32(rect2 + 0x14);
            L_201DF64:
            if ((f0 - this.height) < f1) {
                f3 = (f0 - this.height);
                goto L_201DF7C;
            }
            if ((f0 - this.height) <= f2) goto L_201DF8C;
            f3 = (f0 - this.height);
            L_201DF7C:
            if (f0 < f2) goto L_201DF94;
            if (f3 > f1) goto L_201DF94;
            L_201DF8C:
            x0 = 1;
            goto L_201DF98;
            L_201DF94:
            x0 = 0;
            L_201DF98:
            return x0;
            L_201DFA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201DFA4 Offset: 0x201DFA4
        public bool Contains(PrecisionRectangle obj2)
        {
            if (obj2 == 0) {
                x0 = this;
                x1 = obj2;
                goto L_201E010;
            }
            if (MEM32(obj2 + 0x10) < this.X) goto L_201DFD4;
            if ((MEM32(obj2 + 0x10) + MEM32(obj2 + 0x18)) <= (this.X + this.width)) goto L_201DFE0;
            L_201DFD4:
            x0 = 0;
            L_201DFD8:
            return x0;
            L_201DFE0:
            if (MEM32(obj2 + 0x14) > MEM32(x0 + 0x14)) goto L_201DFD4;
            if ((MEM32(obj2 + 0x14) - MEM32(obj2 + 0x1C)) < (MEM32(x0 + 0x14) - MEM32(x0 + 0x1C))) goto L_201DFD4;
            x0 = 1;
            goto L_201DFD8;
            L_201E010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201DA48 Offset: 0x201DA48
        public bool Contains(Vector2 position)
        {
            if (f0 < this.X) goto L_201DA88;
            if (f0 > (this.X + this.width)) goto L_201DA88;
            if (f1 > this.Y) goto L_201DA88;
            if (f1 < (this.Y - this.height)) goto L_201DA88;
            return 1;
            L_201DA88:
            return 0;
        }

        // RVA: 0x201E014 Offset: 0x201E014
        public PrecisionRectangle Merge(PrecisionRectangle obj2)
        {
            if ((*(0x3B0B4D4) & 1) != 0) {
                x0 = this;
                x1 = obj2;
                x19 = obj2;
                x20 = this;
                goto L_201E058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            *(0x3B0B4D4) = 1;
            L_201E058:
            if (obj2 == 0) goto L_201E134;
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = MEM32(obj2 + 0x10);
                f9 = this.X;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
                goto L_201E084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = MEM32(obj2 + 0x10);
            f9 = this.X;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            L_201E084:
            t1 = System.Math.Min(0, x1);
            t2 = System.Math.Max(0, x1);
            t3 = System.Math.Max(0, x1);
            t4 = System.Math.Min(0, x1);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201E134;
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.ctor(x0, x1, x2, x3, x4);
            return x0;
            L_201E134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201E138 Offset: 0x201E138
        public Vector2 get_Center()
        {
            return this;
        }

        // RVA: 0x201E160 Offset: 0x201E160
        public PrecisionRectangle CalcIntersectingRectangle(PrecisionRectangle rect2)
        {
            if ((*(0x3B0B4D5) & 1) != 0) {
                x1 = rect2;
                x19 = rect2;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
                goto L_201E19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            *(0x3B0B4D5) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle));
            L_201E19C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_201E28C;
            System.Object.ctor(x0);
            t1 = Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.Intersects(this, rect2);
            if ((t1 & 1) == 0) {
                x21 = x0;
                goto L_201E278;
            }
            if (rect2 == 0) {
                x0 = t1;
                goto L_201E28C;
            }
            if (this.X < MEM32(rect2 + 0x10)) {
                f1 = MEM32(rect2 + 0x10);
                x21 = x0;
                goto L_201E1E8;
            }
            if (this.X <= (MEM32(rect2 + 0x10) + MEM32(rect2 + 0x18))) {
                f0 = this.X;
                x21 = x0;
                goto L_201E1EC;
            }
            f1 = MEM32(rect2 + 0x10);
            x21 = x0;
            L_201E1E8:
            f0 = f1;
            L_201E1EC:
            MEM32(x21 + 0x10) = f0;
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Width(x21, x1);
            if (this.Y > MEM32(rect2 + 0x14)) {
                f1 = MEM32(rect2 + 0x14);
                goto L_201E240;
            }
            if (this.Y >= (MEM32(rect2 + 0x14) - MEM32(rect2 + 0x1C))) {
                f0 = this.Y;
                goto L_201E244;
            }
            f1 = MEM32(rect2 + 0x14);
            L_201E240:
            f0 = f1;
            L_201E244:
            MEM32(x21 + 0x14) = f0;
            Pixelfactor.IP.Engine.WorldGeneration.Models.PrecisionRectangle.set_Height(x21, x1);
            L_201E278:
            return x21;
            L_201E28C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
