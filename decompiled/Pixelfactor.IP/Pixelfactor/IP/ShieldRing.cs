// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 45
// ============================================================================
namespace Pixelfactor.IP
{
    public class ShieldRing : MonoBehaviour
    {
        // ---- Fields ----
        public const float SideLengthMultiplier = 0.95;
        public const int vertexCount = 24;
        private static Color depletedShieldColor; // 0x0
        public float BarAlpha; // 0x18
        private float lastTotalShieldPoints; // 0x1C
        public Material LineMaterial; // 0x20
        public float LineThickness; // 0x28
        public float RadiusMultiplier; // 0x2C
        public bool RecreateMesh; // 0x30
        private Mesh ringMesh; // 0x38
        public Vector3 TranslationFromUnit; // 0x40
        public Unit Unit; // 0x50
        private Color[] vertexColors; // 0x58

        // ---- Methods ----

        // RVA: 0x1D6D94C Offset: 0x1D6D94C
        public static float PolygonInRadiusSideLength(float radius, int sides)
        {
            t1 = tanf((*(0x2ADDBEC) / (float)(radius)));
            return x0;
        }

        // RVA: 0x1D6D980 Offset: 0x1D6D980
        public static float PolygonCircumRadiusSideLength(float radius, int sides)
        {
            return radius;
        }

        // RVA: 0x1D6D9AC Offset: 0x1D6D9AC
        public void FindUnit()
        {
            if ((*(0x3B09CE1) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
                goto L_1D6D9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            *(0x3B09CE1) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            L_1D6D9E0:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.Unit = t2;
            IL2CPP_WRITE_BARRIER((this + 0x50), t2); // tail call
            return;
        }

        // RVA: 0x1D6DA0C Offset: 0x1D6DA0C
        private static Mesh CreateRingMesh(float radius, float lineThickness)
        {
            if ((*(0x3B09CE2) & 1) != 0) {
                f14 = f1;
                f9 = f0;
                x1 = lineThickness;
                x19 = &slot(typeof(UnityEngine.Mesh));
                goto L_1D6DA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Mesh));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShieldRing));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3[]));
            *(0x3B09CE2) = 1;
            f14 = f1;
            f9 = f0;
            x19 = &slot(typeof(UnityEngine.Mesh));
            L_1D6DA90:
            local_98 = 0;
            local_94 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1D6DC68;
            UnityEngine.Mesh.ctor(x0);
            il2cpp_helper_0xB0E9F0(typeof(UnityEngine.Vector3[]));
            il2cpp_helper_0xB0E9F0(typeof(UnityEngine.Vector2[]));
            il2cpp_helper_0xB0E9F0(typeof(int[]));
            local_98 = 0;
            local_94 = 0;
            if (MEM32(typeof(Pixelfactor.IP.ShieldRing) + 0xE0) != 0) {
                x19 = x0;
                x20 = x0;
                x21 = x0;
                x22 = x0;
                goto L_1D6DB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.ShieldRing));
            x19 = x0;
            x20 = x0;
            x21 = x0;
            x22 = x0;
            L_1D6DB30:
            f15 = *(0x2ADDBE8);
            f8 = (((f9 + f9) * *(0x2B4179C)) * *(0x2B417A0));
            x23 = 0;
            x24 = 0x42700000;
            L_1D6DB5C:
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_4 = ?;
            local_c = f14;
            local_0 = f8;
            t1 = UnityEngine.Matrix4x4.TRS(0, x1, x2);
            local_60 = local_20;
            local_68 = local_28;
            local_50 = local_10;
            local_80 = local_40;
            Pixelfactor.IP.MeshHelper.CreatePlaneMesh((sp + 0x50), x20, x21, x22, (sp + 0x9c), (sp + 0x98), (sp + 0x94));
            if ((x23 + 1) != 6) {
                x23 = (x23 + 1);
                goto L_1D6DB5C;
            }
            UnityEngine.Mesh.set_vertices(x19, x20);
            UnityEngine.Mesh.set_uv(x19, x21);
            UnityEngine.Mesh.set_triangles(x19, x22);
            return x19;
            L_1D6DC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6DC6C Offset: 0x1D6DC6C
        private void CreateRingMesh()
        {
            if ((*(0x3B09CE3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.ShieldRing));
                goto L_1D6DCA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShieldRing));
            *(0x3B09CE3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ShieldRing));
            L_1D6DCA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = this.LineThickness;
                f9 = this.RadiusMultiplier;
                x0 = MEM64(x20);
                goto L_1D6DCB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = this.LineThickness;
            f9 = this.RadiusMultiplier;
            L_1D6DCB8:
            t1 = Pixelfactor.IP.ShieldRing.CreateRingMesh(x0, x1);
            this.ringMesh = t1;
            IL2CPP_WRITE_BARRIER((this + 0x38), t1);
            MEM8((this + 0x38) - 0x8) = 0;
            return;
        }

        // RVA: 0x1D6DCE8 Offset: 0x1D6DCE8
        private void LateUpdate()
        {
            if ((*(0x3B09CE4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D6DD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09CE4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D6DD1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_1D6DD30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Unit;
            L_1D6DD30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6DDE8;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1D6DDF4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.Unit);
            if ((t2 & 1) != 0) goto L_1D6DDE8;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1D6DDF4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_ShieldEnabled(this.Unit);
            if ((t3 & 1) == 0) goto L_1D6DDE8;
            if (this.RecreateMesh == 0) goto L_1D6DD7C;
            Pixelfactor.IP.ShieldRing.CreateRingMesh(this);
            L_1D6DD7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ringMesh;
                goto L_1D6DD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ringMesh;
            L_1D6DD90:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1D6DDE8;
            if (this.Unit == 0) {
                x0 = t4;
                goto L_1D6DDF4;
            }
            if (MEM64(this.Unit + 0x88) == 0) {
                x0 = t4;
                goto L_1D6DDF4;
            }
            if (MEM64(MEM64(this.Unit + 0x88) + 0x158) == 0) {
                x0 = t4;
                goto L_1D6DDF4;
            }
            if (MEM32(MEM64(MEM64(this.Unit + 0x88) + 0x158) + 0x70) == this.lastTotalShieldPoints) goto L_1D6DDD8;
            this.lastTotalShieldPoints = MEM32(MEM64(MEM64(this.Unit + 0x88) + 0x158) + 0x70);
            Pixelfactor.IP.ShieldRing.setColors(this);
            L_1D6DDD8:
            Pixelfactor.IP.ShieldRing.drawShieldRing(this); // tail call
            return;
            L_1D6DDE8:
            return;
            L_1D6DDF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6DF94 Offset: 0x1D6DF94
        private void drawShieldRing()
        {
            if ((*(0x3B09CE5) & 1) != 0) {
                x19 = this;
                goto L_1D6DFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Graphics));
            *(0x3B09CE5) = 1;
            L_1D6DFD8:
            local_b0 = f0;
            local_b8 = f0;
            local_90 = f0;
            local_98 = f0;
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1D6E150;
            }
            t1 = UnityEngine.Component.get_transform(this.Unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1D6E150;
            }
            UnityEngine.Transform.TransformPoint(t1, 0);
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_1D6E150;
            }
            t2 = UnityEngine.Component.get_transform(this.Unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1D6E150;
            }
            UnityEngine.Transform.get_eulerAngles(t2);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B07B17) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f8 = f0;
                f9 = f1;
                x20 = &slot(typeof(UnityEngine.Graphics));
                goto L_1D6E084;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(UnityEngine.Graphics));
            L_1D6E084:
            local_8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14);
            local_0 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC);
            UnityEngine.Matrix4x4.TRS(0, x1, x2);
            local_b0 = local_70;
            local_b8 = local_78;
            local_90 = local_50;
            local_98 = local_58;
            local_50 = local_50;
            local_58 = local_58;
            local_70 = local_70;
            local_78 = local_78;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.LineMaterial;
                x20 = this.ringMesh;
                goto L_1D6E0FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.LineMaterial;
            x20 = this.ringMesh;
            L_1D6E0FC:
            local_20 = local_60;
            local_28 = local_68;
            local_10 = local_50;
            local_40 = local_80;
            UnityEngine.Graphics.DrawMesh(x20, (sp + 0x10), x19, 0);
            return;
            L_1D6E150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6DDF8 Offset: 0x1D6DDF8
        private void setColors()
        {
            if ((*(0x3B09CE6) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D6DE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShieldRing));
            *(0x3B09CE6) = 1;
            L_1D6DE3C:
            x20 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = 0;
            x23 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.ShieldRing));
            x25 = (this + 0x18);
            x26 = 0x3b06000;
            x27 = 1;
            L_1D6DE64:
            if (this.Unit == 0) goto L_1D6DF90;
            if (MEM64(this.Unit + 0x88) == 0) goto L_1D6DF90;
            if (MEM64(MEM64(this.Unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x88) + 0x158);
                goto L_1D6DF90;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsShieldDepleted(MEM64(MEM64(this.Unit + 0x88) + 0x158), x20);
            if ((t1 & 1) == 0) goto L_1D6DEB4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1D6DEA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1D6DEA0:
            f0 = MEM32(MEM64(x0 + 0xB8));
            f1 = MEM32(MEM64(x0 + 0xB8) + 0x4);
            f2 = MEM32(MEM64(x0 + 0xB8) + 0x8);
            x9 = (MEM64(x0 + 0xB8) + 12);
            goto L_1D6DF0C;
            L_1D6DEB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D6DEC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D6DEC4:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1D6DED8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = x27;
            L_1D6DED8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D6DEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D6DEEC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D6DF90;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetUnitShieldColor(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Unit, x20);
            x0 = t2;
            x9 = x25;
            L_1D6DF0C:
            x10 = x23;
            x8 = 0;
            x9 = MEM32(x9);
            L_1D6DF18:
            if (this.vertexColors == 0) goto L_1D6DF90;
            if ((x22 + x8) >= MEM32(this.vertexColors + 0x18)) goto L_1D6DF8C;
            MEM64((this.vertexColors + x10) + 0x20) = f0;
            MEM64((this.vertexColors + x10) + 0x28) = f1;
            MEM32((this.vertexColors + x10) + 0x28) = f2;
            MEM32((this.vertexColors + x10) + 0x2C) = x9;
            if ((x8 + 1) != 4) {
                x10 = (x10 + 0x10);
                x13 = (x22 + x8);
                x8 = (x8 + 1);
                goto L_1D6DF18;
            }
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                x22 = (x22 + 4);
                x23 = (x23 + 0x40);
                goto L_1D6DE64;
            }
            if (this.ringMesh == 0) {
                x0 = this.ringMesh;
                goto L_1D6DF90;
            }
            UnityEngine.Mesh.set_colors(this.ringMesh, this.vertexColors); // tail call
            return;
            L_1D6DF8C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D6DF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6E154 Offset: 0x1D6E154
        public void .ctor()
        {
            if ((*(0x3B09CE7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Color[]));
                goto L_1D6E188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Color[]));
            *(0x3B09CE7) = 1;
            x20 = &slot(typeof(UnityEngine.Color[]));
            L_1D6E188:
            this.TranslationFromUnit = 0;
            this.RecreateMesh = 1;
            this.BarAlpha = *(0x2B41770);
            this.LineThickness = *(0x2B41778);
            MEM32(this + 0x48) = 0xbf99;
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            this.vertexColors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1D6E1E8 Offset: 0x1D6E1E8
        private static void .cctor()
        {
            if ((*(0x3B09CE8) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.ShieldRing));
                goto L_1D6E218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShieldRing));
            *(0x3B09CE8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ShieldRing));
            L_1D6E218:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = 0;
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = 0;
            return;
        }
    }
}
