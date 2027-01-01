// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveUnitFx
// TypeDefIndex: 2298
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveUnitFx
{
    public class ActiveUnitFadeOutMeshController : MonoBehaviour
    {
        // ---- Fields ----
        private ActiveUnit activeUnit; // 0x18
        public float UpperDistance; // 0x20
        public float LowerDistance; // 0x24
        public float FadeOutRate; // 0x28
        public float FadeInRate; // 0x2C
        public bool Inverse; // 0x30
        public bool RecalculateUnitDistanceInUpdate; // 0x31
        public Color OriginalColor; // 0x34
        public bool UseRealTime; // 0x44
        private List<ActiveUnitFadeOutMeshController.FadeOutMesh> fadeOutMeshes; // 0x48

        // ---- Methods ----

        // RVA: 0x214E7C4 Offset: 0x214E7C4
        public float GetDeltaTime()
        {
            if (this.UseRealTime == 0) goto L_214E7D4;
            return RealTime.get_deltaTime(); // tail call
            L_214E7D4:
            return UnityEngine.Time.get_deltaTime(); // tail call
        }

        // RVA: 0x214E7DC Offset: 0x214E7DC
        private void Awake()
        {
            if ((*(0x3B0BF5D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
                goto L_214E88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.ActiveUnit_DrawDistanceChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<MeshRenderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.MaterialPropertyBlock));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Require active unit" /* string literal */);
            *(0x3B0BF5D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInParent<ActiveUnit>()));
            L_214E88C:
            t1 = UnityEngine.Component.GetComponentInParent<object>(this);
            this.activeUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            local_0 = (this + 0x18);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = MEM64((this + 0x18));
                goto L_214E8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = MEM64((this + 0x18));
            L_214E8C4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x20 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MeshRenderer>()));
                goto L_214E910;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MeshRenderer>()));
                x21 = &slot("Require active unit" /* string literal */);
                goto L_214E900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<MeshRenderer>()));
            x21 = &slot("Require active unit" /* string literal */);
            L_214E900:
            UnityEngine.Debug.LogError(MEM64(x21), this);
            L_214E910:
            t3 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_214EACC;
            }
            if (MEM64(t3 + 0x18) < 1) goto L_214EA60;
            x0 = t3;
            x21 = t3;
            x22 = ((sp + 8) + 8);
            x26 = 0;
            x27 = &slot(typeof(UnityEngine.MaterialPropertyBlock));
            x28 = &slot(methodof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.Add()));
            x8 = (MEM64(t3 + 0x18) & 0xffffffff);
            L_214E954:
            if (x26 >= x8) goto L_214EAD0;
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_214EACC;
            UnityEngine.MaterialPropertyBlock.ctor(x0);
            local_8 = 0;
            local_10 = MEM64(x29[x26]);
            local_18 = 0;
            IL2CPP_WRITE_BARRIER(x22, MEM64(x29[x26]));
            local_8 = x0;
            IL2CPP_WRITE_BARRIER((sp + 8), x0);
            local_18 = MEM32(this + 0x40);
            if (this.fadeOutMeshes == 0) goto L_214EACC;
            local_20 = x0;
            local_30 = MEM32(this + 0x40);
            MEM32(this.fadeOutMeshes + 0x1C) = (MEM32(this.fadeOutMeshes + 0x1C) + 1);
            if (MEM64(this.fadeOutMeshes + 0x10) == 0) goto L_214EACC;
            if (MEM64(this.fadeOutMeshes + 0x18) >= MEM32(MEM64(this.fadeOutMeshes + 0x10) + 0x18)) {
                x10 = MEM64(x28);
                x23 = MEM64(x29[x26]);
                x24 = x0;
                x25 = this.fadeOutMeshes;
                goto L_214EA14;
            }
            MEM32(this.fadeOutMeshes + 0x18) = (MEM64(this.fadeOutMeshes + 0x18) + 1);
            MEM64((MEM64(this.fadeOutMeshes + 0x10) + (MEM64(this.fadeOutMeshes + 0x18) * 0x18)) + 0x30) = MEM32(this + 0x40);
            MEM64((MEM64(this.fadeOutMeshes + 0x10) + (MEM64(this.fadeOutMeshes + 0x18) * 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.fadeOutMeshes + 0x10) + (MEM64(this.fadeOutMeshes + 0x18) * 0x18)) + 0x20), 0);
            x23 = MEM64(x29[x26]);
            x24 = x0;
            goto L_214EA3C;
            L_214EA14:
            local_40 = x0;
            local_50 = MEM32(this + 0x40);
            System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.AddWithResize(x25, (sp + 0x40));
            L_214EA3C:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.SetColour(x24, x23, x2);
            if ((x26 + 1) < MEM32(x21 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_214E954;
            }
            L_214EA60:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            if (x0 == 0) goto L_214EACC;
            Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged.ctor(x0, this, methodof(Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.ActiveUnit_DrawDistanceChanged()));
            if (MEM64((this + 0x18)) == 0) goto L_214EACC;
            Pixelfactor.IP.Engine.ActiveUnit.add_DrawDistanceChangedImmediate(MEM64((this + 0x18)), x0);
            return;
            L_214EACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214EAD0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x214EBBC Offset: 0x214EBBC
        private void OnDestroy()
        {
            if ((*(0x3B0BF5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_214EC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.ActiveUnit_DrawDistanceChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF5E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_214EC08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_214EC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.activeUnit;
            L_214EC1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214EC80;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            if (x0 == 0) goto L_214EC8C;
            Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged.ctor(x0, this, methodof(Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.ActiveUnit_DrawDistanceChanged()));
            if (this.activeUnit == 0) goto L_214EC8C;
            Pixelfactor.IP.Engine.ActiveUnit.remove_DrawDistanceChangedImmediate(this.activeUnit, x0); // tail call
            return;
            L_214EC80:
            return;
            L_214EC8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214EC90 Offset: 0x214EC90
        private void ActiveUnit_DrawDistanceChanged(ActiveUnit sender)
        {
        }

        // RVA: 0x214F12C Offset: 0x214F12C
        private void Update()
        {
            if ((*(0x3B0BF5F) & 1) != 0) {
                x19 = this;
                goto L_214F158;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF5F) = 1;
            L_214F158:
            if (this.RecalculateUnitDistanceInUpdate == 0) goto L_214F1A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.activeUnit;
                goto L_214F17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.activeUnit;
            L_214F17C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214F1A0;
            if (this.activeUnit == 0) {
                x0 = this.activeUnit;
                goto L_214F1B4;
            }
            Pixelfactor.IP.Engine.ActiveUnit.UpdateCameraDistance(this.activeUnit);
            L_214F1A0:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.Apply(this, 0); // tail call
            return;
            L_214F1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214EC98 Offset: 0x214EC98
        private void Apply(bool immediate)
        {
            if ((*(0x3B0BF60) & 1) != 0) {
                x1 = immediate;
                x19 = immediate;
                x20 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_214ED2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("_Color" /* string literal */);
            *(0x3B0BF60) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_214ED2C:
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = this.activeUnit;
                goto L_214ED4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = this.activeUnit;
            L_214ED4C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_214F044;
            if (this.activeUnit == 0) {
                x0 = t1;
                goto L_214F07C;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_214F044;
            if (this.fadeOutMeshes == 0) {
                x0 = this.fadeOutMeshes;
                goto L_214F07C;
            }
            t2 = System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.GetEnumerator(this.fadeOutMeshes);
            local_30 = local_8;
            local_38 = local_18;
            local_50 = local_28;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.MoveNext()));
            x26 = &slot("_Color" /* string literal */);
            L_214EDC4:
            t3 = System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_214F038;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_214F070;
            }
            UnityEngine.MaterialPropertyBlock.GetColor(x21, MEM64(x26));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = f0;
                f11 = f3;
                f8 = f2;
                f9 = f1;
                goto L_214EE14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = f0;
            f11 = f3;
            f8 = f2;
            f9 = f1;
            L_214EE14:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_214EDC4;
            }
            if (this.Inverse == 0) {
                x0 = t4;
                goto L_214EE9C;
            }
            if (f11 < 0) {
                x0 = t4;
                goto L_214EE70;
            }
            if (this.activeUnit == 0) {
                x0 = t4;
                goto L_214F078;
            }
            if (MEM32(this.activeUnit + 0x64) >= 0) {
                x0 = t4;
                goto L_214EE70;
            }
            if ((immediate & 1) != 0) {
                f12 = 0;
                goto L_214EF58;
            }
            if (this.UseRealTime == 0) {
                f12 = 0;
                f14 = this.FadeOutRate;
                goto L_214EF38;
            }
            t5 = RealTime.get_deltaTime();
            f0 = t5;
            f12 = 0;
            f14 = this.FadeOutRate;
            goto L_214EF40;
            L_214EE70:
            if (f11 >= 0) goto L_214EDC4;
            if (this.activeUnit == 0) goto L_214F074;
            if (MEM32(this.activeUnit + 0x64) <= this.UpperDistance) goto L_214EDC4;
            if ((immediate & 1) == 0) goto L_214EF08;
            goto L_214EF9C;
            L_214EE9C:
            if (f11 > f13) goto L_214EEC8;
            if (this.activeUnit == 0) goto L_214F080;
            if (MEM32(this.activeUnit + 0x64) >= 0) goto L_214EEC8;
            if ((immediate & 1) == 0) goto L_214EF20;
            goto L_214EFDC;
            L_214EEC8:
            if (f11 < 0) goto L_214EDC4;
            if (this.activeUnit == 0) goto L_214F084;
            if (MEM32(this.activeUnit + 0x64) <= this.UpperDistance) goto L_214EDC4;
            if ((immediate & 1) != 0) {
                f12 = 0;
                goto L_214F018;
            }
            if (this.UseRealTime == 0) {
                f12 = 0;
                f14 = this.FadeOutRate;
                goto L_214EFF8;
            }
            t6 = RealTime.get_deltaTime();
            f0 = t6;
            f12 = 0;
            f14 = this.FadeOutRate;
            goto L_214F000;
            L_214EF08:
            if (this.UseRealTime == 0) {
                f12 = this.FadeInRate;
                goto L_214EF78;
            }
            t7 = RealTime.get_deltaTime();
            f0 = t7;
            f12 = this.FadeInRate;
            goto L_214EF80;
            L_214EF20:
            if (this.UseRealTime == 0) {
                f12 = this.FadeInRate;
                goto L_214EFB8;
            }
            t8 = RealTime.get_deltaTime();
            f0 = t8;
            f12 = this.FadeInRate;
            goto L_214EFC0;
            L_214EF38:
            t9 = UnityEngine.Time.get_deltaTime();
            f0 = t9;
            L_214EF40:
            if ((f11 - (f14 * f0)) < 0) goto L_214EF58;
            f12 = ((f11 - (f14 * f0)) > f13 ? f13 : (f11 - (f14 * f0)));
            L_214EF58:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.SetColour(x21, x22, x2);
            goto L_214EDC4;
            L_214EF78:
            t10 = UnityEngine.Time.get_deltaTime();
            f0 = t10;
            L_214EF80:
            if ((f11 + (f12 * f0)) < 0) goto L_214EF9C;
            L_214EF9C:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.SetColour(x21, x22, x2);
            goto L_214EDC4;
            L_214EFB8:
            t11 = UnityEngine.Time.get_deltaTime();
            f0 = t11;
            L_214EFC0:
            if ((f11 + (f12 * f0)) < 0) goto L_214EFDC;
            L_214EFDC:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.SetColour(x21, x22, x2);
            goto L_214EDC4;
            L_214EFF8:
            t12 = UnityEngine.Time.get_deltaTime();
            f0 = t12;
            L_214F000:
            if ((f11 - (f14 * f0)) < 0) goto L_214F018;
            f12 = ((f11 - (f14 * f0)) > f13 ? f13 : (f11 - (f14 * f0)));
            L_214F018:
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitFadeOutMeshController.SetColour(x21, x22, x2);
            goto L_214EDC4;
            L_214F038:
            System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.Dispose((sp + 0x30));
            L_214F044:
            return;
            L_214F070:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214F084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_214F0C8;
            L_214F0C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_214F0FC;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.Dispose((sp + 0x30));
            if (MEM64(t13) == 0) goto L_214F044;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_214F0FC:
            x20 = 0;
            goto L_214F108;
            L_214F108:
            System.Collections.Generic.List.Enumerator<ActiveUnitFadeOutMeshController.FadeOutMesh>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_214F120;
            _Unwind_Resume(x19);
            L_214F120:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x214EB20 Offset: 0x214EB20
        private static void SetColour(MaterialPropertyBlock materialPropertyBlock, MeshRenderer meshRenderer, Color color)
        {
            if ((*(0x3B0BF61) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = materialPropertyBlock;
                x1 = meshRenderer;
                x19 = meshRenderer;
                x2 = color;
                x20 = materialPropertyBlock;
                goto L_214EB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT("_Color" /* string literal */);
            *(0x3B0BF61) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_214EB68:
            if (materialPropertyBlock == 0) goto L_214EBB8;
            UnityEngine.MaterialPropertyBlock.SetColor(materialPropertyBlock, "_Color" /* string literal */, 0);
            if (meshRenderer == 0) goto L_214EBB8;
            UnityEngine.Renderer.SetPropertyBlock(meshRenderer, materialPropertyBlock); // tail call
            return;
            L_214EBB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214F1B8 Offset: 0x214F1B8
        public void .ctor()
        {
            if ((*(0x3B0BF62) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>));
                goto L_214F1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>));
            *(0x3B0BF62) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>));
            L_214F1F8:
            this.RecalculateUnitDistanceInUpdate = 1;
            this.OriginalColor = ?;
            this.UpperDistance = *(0x2B45240);
            this.UseRealTime = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_214F25C;
            System.Collections.Generic.List<ActiveUnitFadeOutMeshController.FadeOutMesh>.ctor(x0);
            this.fadeOutMeshes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_214F25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
