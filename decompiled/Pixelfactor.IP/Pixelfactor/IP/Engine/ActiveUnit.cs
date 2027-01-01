// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1149
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveUnit : MonoBehaviour
    {
        // ---- Fields ----
        public Color CloakDrawColor; // 0x18
        private bool shouldEffectsBeDrawn; // 0x28
        private ActiveUnitRenderMode activeUnitRenderMode; // 0x2C
        private const float cameraDistanceCheckFrequency = 2;
        private static List<UnitDamageParticlesInfo> inactiveParticleCache; // 0x0
        public ActiveUnitClass ActiveUnitClass; // 0x30
        private List<AmbientSound> ambientSounds; // 0x38
        public GameObject CommsDialogPositioner; // 0x40
        private List<UnitDamageParticlesInfo> damageParticlesInfo; // 0x48
        public AnimatedUnitExplosion DestructionAnimGameObject; // 0x50
        public List<GameObject> DrawRangeObjects; // 0x58
        private bool inAudioRange; // 0x60
        private bool inDrawRange; // 0x61
        private float lastDistanceFromCamera; // 0x64
        private float nextCameraDistanceChk; // 0x68
        private float nextDamageParticlesGen; // 0x6C
        private Unit unit; // 0x70
        public MeshRenderer CloakOutlineRenderer; // 0x78
        public List<MeshRenderer> CloakOutlineRenderers; // 0x80
        public MeshRenderer UnitRenderer; // 0x88
        public List<MeshRenderer> UnitRenderers; // 0x90
        private ActiveUnit.ActiveUnitDrawDistanceChanged DrawDistanceChangedImmediate; // 0x98
        public MeshRenderer CloakRenderer; // 0xA0
        public List<MeshRenderer> CloakRenderers; // 0xA8
        private MaterialPropertyBlock cloakMaterialPropertyBlock; // 0xB0
        public bool ApplyTeamColours; // 0xB8
        public bool LevelOfDetail; // 0xB9
        private List<ActiveUnitThrusterAudio> activeUnitThrusterAudios; // 0xC0
        private ActiveUnitShip <ActiveUnitShip>k__BackingField; // 0xC8
        private Color lastAppliedOpaqueColor; // 0xD0
        private float lastFadeAlpha; // 0xE0

        // ---- Methods ----

        // RVA: 0x1F30B64 Offset: 0x1F30B64
        public void add_DrawDistanceChangedImmediate(ActiveUnit.ActiveUnitDrawDistanceChanged value)
        {
            if ((*(0x3B0AC51) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F30B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            *(0x3B0AC51) = 1;
            L_1F30B98:
            x20 = (this + 0x98);
            x21 = this.DrawDistanceChangedImmediate;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            L_1F30BA4:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F30BCC;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F30BF8;
            }
            x8 = t1;
            L_1F30BCC:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F30BA4;
            }
            return;
            L_1F30BF8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F30C00 Offset: 0x1F30C00
        public void remove_DrawDistanceChangedImmediate(ActiveUnit.ActiveUnitDrawDistanceChanged value)
        {
            if ((*(0x3B0AC52) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F30C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            *(0x3B0AC52) = 1;
            L_1F30C34:
            x20 = (this + 0x98);
            x21 = this.DrawDistanceChangedImmediate;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveUnit.ActiveUnitDrawDistanceChanged));
            L_1F30C40:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F30C68;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F30C94;
            }
            x8 = t1;
            L_1F30C68:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F30C40;
            }
            return;
            L_1F30C94:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F30C9C Offset: 0x1F30C9C
        public void Awake()
        {
            if ((*(0x3B0AC53) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F30CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.MaterialPropertyBlock));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC53) = 1;
            L_1F30CE0:
            if (this.LevelOfDetail == 0) {
                x21 = &slot(typeof(UnityEngine.MaterialPropertyBlock));
                goto L_1F30D08;
            }
            if (this.CloakRenderers == 0) goto L_1F30D7C;
            if (MEM32(this.CloakRenderers + 0x18) >= 1) {
                x21 = &slot(typeof(UnityEngine.MaterialPropertyBlock));
                goto L_1F30D38;
            }
            goto L_1F30D60;
            L_1F30D08:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.CloakRenderer;
                goto L_1F30D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.CloakRenderer;
            L_1F30D24:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F30D60;
            L_1F30D38:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F30D7C;
            UnityEngine.MaterialPropertyBlock.ctor(x0);
            this.cloakMaterialPropertyBlock = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            L_1F30D60:
            Pixelfactor.IP.Engine.ActiveUnit.SetCloakOutlineRendererEnabled(this, 0);
            Pixelfactor.IP.Engine.ActiveUnit.ApplyRenderMode(this); // tail call
            return;
            L_1F30D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F30D80 Offset: 0x1F30D80
        private void SetCloakOutlineRendererEnabled(bool enabled)
        {
            if ((*(0x3B0AC54) & 1) != 0) {
                x1 = enabled;
                x19 = enabled;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F30DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC54) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F30DFC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.CloakOutlineRenderer;
                goto L_1F30E18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.CloakOutlineRenderer;
            L_1F30E18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F30E44;
            if (this.CloakOutlineRenderer == 0) {
                x0 = this.CloakOutlineRenderer;
                goto L_1F30EC8;
            }
            UnityEngine.Renderer.set_enabled(this.CloakOutlineRenderer, (enabled & 1));
            goto L_1F30EB0;
            L_1F30E44:
            if (this.CloakOutlineRenderers == 0) {
                x0 = this.CloakOutlineRenderers;
                goto L_1F30EC8;
            }
            if (MEM32(this.CloakOutlineRenderers + 0x18) < 1) goto L_1F30EB0;
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.CloakOutlineRenderers);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            L_1F30E7C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F30EA4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F30EC4;
            }
            UnityEngine.Renderer.set_enabled(0, (enabled & 1));
            goto L_1F30E7C;
            L_1F30EA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F30EB0:
            return;
            L_1F30EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F30EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F30ED4;
            L_1F30ED4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F30F08;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F30EB0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F30F08:
            x20 = 0;
            goto L_1F30F14;
            L_1F30F14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F30F2C;
            _Unwind_Resume(x19);
            L_1F30F2C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F3121C Offset: 0x1F3121C
        public void Init()
        {
            if ((*(0x3B0AC55) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F312AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.TryGetComponent<ActiveUnitShip>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrusterAudio>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrusterAudio>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrusterAudio>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitThrusterAudio>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Must set unit before initialising ActiveUnit" /* string literal */);
            *(0x3B0AC55) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F312AC:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F312C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F312C8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x22 = &slot(methodof(UnityEngine.Component.TryGetComponent<ActiveUnitShip>()));
                goto L_1F31314;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Must set unit before initialising ActiveUnit" /* string literal */);
                x22 = &slot(methodof(UnityEngine.Component.TryGetComponent<ActiveUnitShip>()));
                goto L_1F31304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Must set unit before initialising ActiveUnit" /* string literal */);
            x22 = &slot(methodof(UnityEngine.Component.TryGetComponent<ActiveUnitShip>()));
            L_1F31304:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_1F31314:
            Pixelfactor.IP.Engine.ActiveUnit.SetDrawObjectsActive(this);
            t2 = UnityEngine.Component.TryGetComponent<object>(this, (sp + 0x38));
            if ((t2 & 1) == 0) goto L_1F31354;
            this.<ActiveUnitShip>k__BackingField = 0;
            IL2CPP_WRITE_BARRIER((this + 0xC8), 0);
            if (MEM64((this + 0xC8)) == 0) {
                x0 = MEM64((this + 0xC8));
                goto L_1F3140C;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.Init(MEM64((this + 0xC8)));
            L_1F31354:
            if (this.activeUnitThrusterAudios == 0) {
                x0 = this.activeUnitThrusterAudios;
                goto L_1F3140C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.activeUnitThrusterAudios);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrusterAudio>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveUnitThrusterAudio>.MoveNext()));
            L_1F31390:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F313E0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0xC8);
                goto L_1F313B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0xC8);
            L_1F313B4:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F31390;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1F31408;
            }
            Pixelfactor.IP.Engine.ActiveUnitFx.ActiveUnitThrusterAudio.Init(x20, this);
            goto L_1F31390;
            L_1F313E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F313EC:
            Pixelfactor.IP.Engine.ActiveUnit.ApplyRenderMode(this);
            return;
            L_1F31408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3140C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F31420;
            L_1F31420:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F31454;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F313EC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F31454:
            x21 = 0;
            goto L_1F31460;
            L_1F31460:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F31478;
            _Unwind_Resume(x20);
            L_1F31478:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F3157C Offset: 0x1F3157C
        private void Update()
        {
            if ((*(0x3B0AC56) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F315C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC56) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F315C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F315D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F315D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F316B0;
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t2 <= this.nextCameraDistanceChk) goto L_1F31688;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F31614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F31614:
            if (*(0x3B07B16) != 0) goto L_1F31634;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F31634:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F31648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F31648:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F316D4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F31668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1F31668:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F31688;
            Pixelfactor.IP.Engine.ActiveUnit.UpdateVisibility(this, 0);
            L_1F31688:
            if (this.inDrawRange == 0) goto L_1F316B0;
            Pixelfactor.IP.Engine.ActiveUnit.UpdateRenderMode(this);
            if (this.activeUnitRenderMode == 1) goto L_1F316C0;
            if (this.activeUnitRenderMode != 0) goto L_1F316B0;
            if (this.unit == 0) goto L_1F316D4;
            L_1F316B0:
            return;
            L_1F316C0:
            Pixelfactor.IP.Engine.ActiveUnit.UpdateFadeMaterial(this); // tail call
            return;
            L_1F316D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31A54 Offset: 0x1F31A54
        public bool get_IsInDrawRange()
        {
            return this.inDrawRange;
        }

        // RVA: 0x1F31A5C Offset: 0x1F31A5C
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F31A64 Offset: 0x1F31A64
        public void set_Unit(Unit value)
        {
            if ((*(0x3B0AC57) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F31AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC57) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F31AA0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x70);
                x22 = this.unit;
                goto L_1F31AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x70);
            x22 = this.unit;
            L_1F31AB8:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F31B24;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_1F31AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_1F31AF0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F31B24;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1F31B34;
            }
            MEM64(MEM64(x20) + 0x70) = this;
            IL2CPP_WRITE_BARRIER((MEM64(x20) + 0x70), this); // tail call
            return;
            L_1F31B24:
            return;
            L_1F31B34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31B38 Offset: 0x1F31B38
        public EngineASX get_Engine()
        {
            if ((*(0x3B0AC58) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F31B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AC58) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F31B68:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F31B78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F31B78:
            if (*(0x3B067FB) != 0) goto L_1F31B98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F31B98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F31BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F31BAC:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1F31BC0 Offset: 0x1F31BC0
        public Rigidbody get_UnitRigidBody()
        {
            if ((*(0x3B0AC59) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F31BF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC59) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F31BF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F31C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1F31C08:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F31C30;
            }
            if (this.unit == 0) {
                x0 = 0;
                goto L_1F31C3C;
            }
            x0 = MEM64(this.unit + 0xC0);
            L_1F31C30:
            return x0;
            L_1F31C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31C40 Offset: 0x1F31C40
        internal Vector3 GetRandomHullTargetLocalPosition()
        {
            if ((*(0x3B0AC5A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F31C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC5A) = 1;
            L_1F31C80:
            if (this.unit == 0) goto L_1F31DC0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x88);
                goto L_1F31CA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x88);
            L_1F31CA4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F31CF8;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F31DC0;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F31DC0;
            }
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(this.unit + 0x88) + 0xB8));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F31DC0;
            }
            t3 = UnityEngine.Component.get_transform(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F31DC0;
            }
            t4 = UnityEngine.Transform.get_localPosition(t3);
            x0 = t4;
            goto L_1F31DAC;
            L_1F31CF8:
            UnityEngine.Random.get_rotation();
            if (*(0x3B0666E) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                goto L_1F31D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            L_1F31D30:
            t5 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (this.unit == 0) {
                x0 = t5;
                goto L_1F31DC0;
            }
            if (MEM64(this.unit + 0xE0) == 0) {
                x0 = t5;
                goto L_1F31DC0;
            }
            if (MEM64(MEM64(this.unit + 0xE0) + 0x40) == 0) {
                x0 = t5;
                goto L_1F31DC0;
            }
            t6 = UnityEngine.Random.Range(0, x1);
            L_1F31DAC:
            return x0;
            L_1F31DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31DC4 Offset: 0x1F31DC4
        public List<UnitDamageParticlesInfo> get_DamageParticlesInfo()
        {
            return this.damageParticlesInfo;
        }

        // RVA: 0x1F31DCC Offset: 0x1F31DCC
        public float get_LastDistanceFromCamera()
        {
            return this;
        }

        // RVA: 0x1F31DD4 Offset: 0x1F31DD4
        public ActiveUnitShip get_ActiveUnitShip()
        {
            return this.<ActiveUnitShip>k__BackingField;
        }

        // RVA: 0x1F31DDC Offset: 0x1F31DDC
        public void set_ActiveUnitShip(ActiveUnitShip value)
        {
            this.<ActiveUnitShip>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC8), value); // tail call
            return;
        }

        // RVA: 0x1F31738 Offset: 0x1F31738
        public void UpdateOpaqueMaterial(Faction owner)
        {
            return;
        }

        // RVA: 0x1F31DE4 Offset: 0x1F31DE4
        public void UpdateFadeForConstructionProgressValue(float constructionProgress, Faction owner)
        {
            if ((*(0x3B0AC5B) & 1) != 0) {
                f8 = f0;
                x1 = constructionProgress;
                x19 = constructionProgress;
                x2 = owner;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F31E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AC5B) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F31E2C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F31E3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F31E3C:
            if (*(0x3B07B16) != 0) goto L_1F31E5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F31E5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F31E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F31E70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F31EE8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F31EE8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F31EE8;
            t1 = sinf((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x34) * f8));
            Pixelfactor.IP.Engine.ActiveUnit.SetFadeAlpha(this, constructionProgress, x2); // tail call
            return;
            L_1F31EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31EEC Offset: 0x1F31EEC
        public void SetFadeAlpha(float alpha, Faction owner)
        {
            if ((*(0x3B0AC5C) & 1) != 0) {
                f8 = f0;
                x1 = alpha;
                x19 = this;
                x2 = owner;
                goto L_1F31F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC5C) = 1;
            f8 = f0;
            L_1F31F54:
            local_30 = 0;
            local_38 = 0;
            local_20 = 0;
            local_28 = 0;
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.LevelOfDetail == 0) goto L_1F31FF0;
            if (this.lastFadeAlpha == f8) goto L_1F32044;
            local_3c = f8;
            local_30 = this.CloakDrawColor;
            local_38 = MEM32(this + 0x20);
            if (this.CloakRenderers == 0) {
                x0 = this.CloakRenderers;
                goto L_1F32058;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.CloakRenderers);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            L_1F31FB8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F31FDC;
            }
            Pixelfactor.IP.Engine.ActiveUnit.ApplyCloakColorMaterialPropertyBlock(this, 0, (sp + 0x30));
            goto L_1F31FB8;
            L_1F31FDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_1F31FE8:
            this.lastFadeAlpha = f8;
            goto L_1F32044;
            L_1F31FF0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.CloakRenderer;
                goto L_1F3200C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.CloakRenderer;
            L_1F3200C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F32044;
            local_14 = f8;
            local_8 = this.CloakDrawColor;
            local_10 = MEM32(this + 0x20);
            Pixelfactor.IP.Engine.ActiveUnit.ApplyCloakColorMaterialPropertyBlock(this, this.CloakRenderer, (sp + 8));
            L_1F32044:
            return;
            L_1F32058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F32060:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F3209C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t4) == 0) goto L_1F31FE8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x21 = x0;
            L_1F3209C:
            x20 = 0;
            goto L_1F320A8;
            L_1F320A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_1F320C8;
            _Unwind_Resume(x21);
            L_1F320C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F320D4 Offset: 0x1F320D4
        private Color CalculateCloakColor(float alpha, Faction owner)
        {
            return this;
        }

        // RVA: 0x1F320EC Offset: 0x1F320EC
        private void ApplyCloakColorMaterialPropertyBlock(MeshRenderer meshRenderer, ref Color color)
        {
            if ((*(0x3B0AC5D) & 1) != 0) {
                x0 = this;
                x1 = meshRenderer;
                x19 = meshRenderer;
                x2 = color;
                x20 = this;
                x21 = color;
                goto L_1F32124;
            }
            IL2CPP_RUNTIME_CLASS_INIT("_Color" /* string literal */);
            *(0x3B0AC5D) = 1;
            L_1F32124:
            if (meshRenderer == 0) goto L_1F32178;
            UnityEngine.Renderer.GetPropertyBlock(meshRenderer, this.cloakMaterialPropertyBlock);
            if (this.cloakMaterialPropertyBlock == 0) {
                x0 = this.cloakMaterialPropertyBlock;
                goto L_1F32178;
            }
            UnityEngine.MaterialPropertyBlock.SetColor(this.cloakMaterialPropertyBlock, "_Color" /* string literal */, 0);
            UnityEngine.Renderer.SetPropertyBlock(meshRenderer, this.cloakMaterialPropertyBlock); // tail call
            return;
            L_1F32178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F316D8 Offset: 0x1F316D8
        public void UpdateRenderMode()
        {
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31734;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsFullyDecloaked(this.unit);
            if ((t1 & 1) == 0) {
                x19 = this;
                goto L_1F3170C;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31734;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.unit);
            x8 = (t2 & 1);
            goto L_1F31710;
            L_1F3170C:
            x8 = 1;
            L_1F31710:
            if (this.activeUnitRenderMode != x8) goto L_1F31724;
            return;
            L_1F31724:
            this.activeUnitRenderMode = x8;
            Pixelfactor.IP.Engine.ActiveUnit.ApplyRenderMode(this); // tail call
            return;
            L_1F31734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3173C Offset: 0x1F3173C
        private void UpdateFadeMaterial()
        {
            if ((*(0x3B0AC5E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F31794;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC5E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F31794:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CloakOutlineRenderer;
                goto L_1F317A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CloakOutlineRenderer;
            L_1F317A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                goto L_1F317DC;
            }
            if (this.CloakOutlineRenderers == 0) {
                x0 = t1;
                goto L_1F31A50;
            }
            if (MEM32(this.CloakOutlineRenderers + 0x18) < 1) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                goto L_1F31884;
            }
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = 0x3b07000;
            L_1F317DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F317EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F317EC:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F31808;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F31808:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F3181C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F3181C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F31A50;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x3CC) == 0) goto L_1F31878;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31A50;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CloakState(this.unit);
            if (t2 != 2) goto L_1F31878;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31A50;
            }
            t3 = Pixelfactor.IP.Engine.Unit.IsPlayerOrAllied(this.unit);
            if ((t3 & 1) == 0) goto L_1F31878;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31A50;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.unit);
            if ((t4 & 1) == 0) goto L_1F31A38;
            x1 = 1;
            goto L_1F3187C;
            L_1F31878:
            x1 = 0;
            L_1F3187C:
            Pixelfactor.IP.Engine.ActiveUnit.SetCloakOutlineRendererEnabled(this, x1);
            L_1F31884:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F31A50;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.unit);
            if (this.unit == 0) {
                x0 = t5;
                goto L_1F31A50;
            }
            if ((t5 & 1) == 0) {
                x8 = this.unit;
                goto L_1F318E4;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t5;
                goto L_1F31A50;
            }
            t6 = Pixelfactor.IP.Engine.Unit.GetMaxHealth(this.unit);
            if (this.unit == 0) goto L_1F31A50;
            Pixelfactor.IP.Engine.ActiveUnit.UpdateFadeForConstructionProgressValue(this, MEM64(this.unit + 0xA8), x2); // tail call
            return;
            L_1F318E4:
            t7 = Pixelfactor.IP.Engine.Unit.get_IsFullyDecloaked(x8);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F3190C;
            }
            return;
            L_1F3190C:
            if (this.unit == 0) goto L_1F31A50;
            if (MEM64(this.unit + 0x88) == 0) goto L_1F31A50;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0x88) + 0xD8);
                goto L_1F31930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0x88) + 0xD8);
            L_1F31930:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F3194C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F3194C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F31960;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F31960:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F31A50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F31A50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F31A50;
            if (x20 == 0) goto L_1F31A50;
            t8 = Pixelfactor.IP.Engine.UnitComponents.CloakComponent.GetCloakMinAlpha(x20);
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x38);
                f8 = t8;
                f9 = MEM32(x20 + 0x88);
                goto L_1F319B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x38);
            f8 = t8;
            f9 = MEM32(x20 + 0x88);
            L_1F319B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F319C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F319C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F31A50;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F31A50;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F31A50;
            t9 = powf(f9, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x44));
            if (this.unit == 0) goto L_1F31A50;
            Pixelfactor.IP.Engine.ActiveUnit.SetFadeAlpha(this, MEM64(this.unit + 0xA8), x2); // tail call
            return;
            L_1F31A38:
            x1 = (this.lastDistanceFromCamera < 0 ? 1 : 0);
            goto L_1F3187C;
            L_1F31A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F25CBC Offset: 0x1F25CBC
        public void UpdateVisibility(bool immediate)
        {
            t1 = Pixelfactor.IP.Engine.ActiveUnit.GetShouldEffectsBeDrawn(this);
            this.shouldEffectsBeDrawn = (t1 & 1);
            t2 = UnityEngine.Time.get_realtimeSinceStartup();
            this.nextCameraDistanceChk = (t2 + ?);
            Pixelfactor.IP.Engine.ActiveUnit.UpdateCameraDistance(this);
            Pixelfactor.IP.Engine.ActiveUnit.UpdateInCameraRangeChanged(this);
            Pixelfactor.IP.Engine.ActiveUnit.UpdateAdaptiveCollisionColliders(this, x1);
            if ((immediate & 1) == 0) goto L_1F25D30;
            if (this.DrawDistanceChangedImmediate == 0) goto L_1F25D30;
            goto MEM64(this.DrawDistanceChangedImmediate + 0x18); // indirect jump / switch
            L_1F25D30:
            return;
        }

        // RVA: 0x1F32434 Offset: 0x1F32434
        private void UpdateAdaptiveCollisionColliders(float cameraDistance)
        {
            if ((*(0x3B0AC5F) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = cameraDistance;
                x19 = this;
                goto L_1F32478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC5F) = 1;
            f8 = f0;
            L_1F32478:
            if (this.unit == 0) goto L_1F32638;
            if (MEM64(this.unit + 0xE0) == 0) goto L_1F32638;
            if (MEM64(MEM64(this.unit + 0xE0) + 0x40) == 0) goto L_1F32638;
            if (MEM8(MEM64(MEM64(this.unit + 0xE0) + 0x40) + 0x6A) == 0) goto L_1F324AC;
            L_1F32498:
            return;
            L_1F324AC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F324C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F324C4:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1F324E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1F324E4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F324F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F324F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F32638;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F32638;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1F32638;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x8C) == 0) goto L_1F32498;
            if (this.unit == 0) goto L_1F32638;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x50);
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200);
                goto L_1F32540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x50);
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200);
            L_1F32540:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F32498;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F32564;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F32564:
            if (MEM8(x23 + 0xB16) != 0) goto L_1F32580;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1F32580:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F32594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F32594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F32638;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F32638;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_1F32638;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x32) == 0) goto L_1F325D0;
            t2 = UnityEngine.Time.get_timeScale();
            x20 = (t2 <= ? ? 1 : 0);
            goto L_1F325D4;
            L_1F325D0:
            x20 = 0;
            L_1F325D4:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32638;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetCollisionColliderEnabled(this.unit);
            if (x20 == 0) goto L_1F325F8;
            if ((t3 & 1) == 0) goto L_1F3261C;
            if (MEM32(x21 + 0x94) >= 0) goto L_1F32498;
            L_1F325F8:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32638;
            }
            L_1F32604:
            Pixelfactor.IP.Engine.Unit.SetCollisionColliderEnabled(this.unit, 0); // tail call
            return;
            L_1F3261C:
            if (MEM32(x21 + 0x90) <= f8) goto L_1F32498;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32638;
            }
            goto L_1F32604;
            L_1F32638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3263C Offset: 0x1F3263C
        public AnimatedUnitExplosion StartDeathAnimation()
        {
            if ((*(0x3B0AC60) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1F32688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: StartDeathAnimation" /* string literal */);
            *(0x3B0AC60) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1F32688:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F32698;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F32698:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F326E8;
            }
            t2 = System.String.Format("{0}: StartDeathAnimation" /* string literal */, this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F326D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            L_1F326D4:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 3);
            L_1F326E8:
            if (this.ActiveUnitClass == 0) goto L_1F327E8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ActiveUnitClass + 0x48);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F3270C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ActiveUnitClass + 0x48);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F3270C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x20 = 0;
                goto L_1F3279C;
            }
            if (this.unit == 0) {
                x0 = t3;
                goto L_1F327E8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x20);
                goto L_1F32740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x20);
            L_1F32740:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x20 = 0;
                goto L_1F3279C;
            }
            if (this.ActiveUnitClass == 0) {
                x0 = t4;
                goto L_1F327E8;
            }
            if (this.lastDistanceFromCamera >= 0) goto L_1F32798;
            t5 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(t4);
            if (this.ActiveUnitClass == 0) {
                x0 = t5;
                goto L_1F327E8;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_1F327E8;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.PlayPooledAnimatedUnitExplosion(t5, MEM64(this.ActiveUnitClass + 0x48), this.unit);
            x20 = t6;
            goto L_1F3279C;
            L_1F32798:
            x20 = 0;
            L_1F3279C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.<ActiveUnitShip>k__BackingField;
                goto L_1F327B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.<ActiveUnitShip>k__BackingField;
            L_1F327B0:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1F327D8;
            if (this.<ActiveUnitShip>k__BackingField == 0) {
                x0 = this.<ActiveUnitShip>k__BackingField;
                goto L_1F327E8;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(this.<ActiveUnitShip>k__BackingField, 0);
            L_1F327D8:
            return x20;
            L_1F327E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32194 Offset: 0x1F32194
        public bool GetShouldEffectsBeDrawn()
        {
            if ((*(0x3B0AC61) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F321C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC61) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F321C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F321DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1F321DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F32218;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32244;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(this.unit);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_1F32218;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32244;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this.unit);
            if ((t3 & 1) == 0) goto L_1F3222C;
            x0 = t3;
            L_1F32218:
            x8 = 0;
            L_1F3221C:
            return (x8 & 1);
            L_1F3222C:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32244;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(this.unit);
            x0 = t4;
            x8 = (t4 ^ 1);
            goto L_1F3221C;
            L_1F32244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F327EC Offset: 0x1F327EC
        public bool get_ShouldEffectsBeDrawn()
        {
            return this.shouldEffectsBeDrawn;
        }

        // RVA: 0x1F327F4 Offset: 0x1F327F4
        public void CreateDamageParticles(float damage)
        {
            if ((*(0x3B0AC62) & 1) != 0) {
                f8 = f0;
                x1 = damage;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3284C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC62) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3284C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F3285C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F3285C:
            if (*(0x3B07B16) != 0) goto L_1F3287C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F3287C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F32890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F32890:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F329FC;
            if (f8 <= 0) goto L_1F329E8;
            if (this.unit == 0) goto L_1F329FC;
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_1F329FC;
            }
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(this.unit + 0x90));
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F329FC;
            if (t1 >= 0) goto L_1F329E8;
            t2 = Pixelfactor.IP.Engine.ActiveUnit.GetActiveDamageParticles(this);
            if (this.damageParticlesInfo == 0) {
                x0 = t2;
                goto L_1F329FC;
            }
            if (t2 >= MEM32(this.damageParticlesInfo + 0x18)) goto L_1F329E8;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F329FC;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetMaxHealth(this.unit);
            this.nextDamageParticlesGen = (this.nextDamageParticlesGen + ((f8 / *(0x2B4258C)) / t3));
            if ((this.nextDamageParticlesGen + ((f8 / *(0x2B4258C)) / t3)) > 0) goto L_1F329E8;
            t4 = Pixelfactor.IP.Engine.ActiveUnit.CountActiveDamageParticles(this);
            if (t4 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x3D8)) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1F32980;
            }
            t5 = Pixelfactor.IP.Engine.ActiveUnit.GetInactiveDamageParticles(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t5;
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1F3295C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t5;
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
            L_1F3295C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F32980;
            if (x20 == 0) {
                x0 = t6;
                goto L_1F329FC;
            }
            Pixelfactor.IP.Engine.UnitDamageParticlesInfo.Play(x20);
            L_1F32980:
            t7 = UnityEngine.Random.get_value();
            if (this.unit == 0) goto L_1F329FC;
            if (MEM64(this.unit + 0x90) == 0) {
                x0 = MEM64(this.unit + 0x90);
                goto L_1F329FC;
            }
            t8 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(this.unit + 0x90));
            t9 = powf(t7, (((? - t8) * ?) + ?));
            this.nextDamageParticlesGen = (MEM32(x21 + 0x3E0) + ((MEM32(x21 + 0x3DC) - MEM32(x21 + 0x3E0)) * (t9 >= 0 ? min(t9, ?) : 0)));
            L_1F329E8:
            return;
            L_1F329FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32D10 Offset: 0x1F32D10
        public void UpdateFxVisibility()
        {
            Pixelfactor.IP.Engine.ActiveUnit.UpdateCameraDistance(this);
            Pixelfactor.IP.Engine.ActiveUnit.UpdateInCameraRangeChanged(this); // tail call
            return;
        }

        // RVA: 0x1F32A00 Offset: 0x1F32A00
        public int GetActiveDamageParticles()
        {
            if ((*(0x3B0AC63) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F32A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            *(0x3B0AC63) = 1;
            x20 = 0x3b0a000;
            L_1F32A3C:
            if (this.damageParticlesInfo == 0) {
                x0 = this.damageParticlesInfo;
                goto L_1F32A84;
            }
            x0 = this.damageParticlesInfo;
            x20 = 0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            L_1F32A54:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F32A88;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F32A84;
            }
            if (this.damageParticlesInfo != 0) {
                x0 = this.damageParticlesInfo;
                x20 = (x20 + MEM8(t1 + 0x28));
                x21 = (x21 + 1);
                goto L_1F32A54;
            }
            x0 = this.damageParticlesInfo;
            x20 = (x20 + MEM8(t1 + 0x28));
            L_1F32A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F32A88:
            return x20;
        }

        // RVA: 0x1F32D28 Offset: 0x1F32D28
        public void OnUnitDestroyed()
        {
            if ((*(0x3B0AC64) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F32D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC64) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F32D5C:
            Pixelfactor.IP.Engine.ActiveUnit.UpdateCameraDistance(this);
            Pixelfactor.IP.Engine.ActiveUnit.UpdateInCameraRangeChanged(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<ActiveUnitShip>k__BackingField;
                goto L_1F32D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<ActiveUnitShip>k__BackingField;
            L_1F32D80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F32DB0;
            if (this.<ActiveUnitShip>k__BackingField == 0) {
                x0 = this.<ActiveUnitShip>k__BackingField;
                goto L_1F32DBC;
            }
            Pixelfactor.IP.Engine.ActiveUnitShip.set_DesiredTurn(this.<ActiveUnitShip>k__BackingField, 0); // tail call
            return;
            L_1F32DB0:
            return;
            L_1F32DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32DC0 Offset: 0x1F32DC0
        public AnimatedUnitExplosion RequestAnimatedExplosion()
        {
            if (this.unit == 0) {
                x0 = this;
                goto L_1F32DE8;
            }
            if (MEM8(this.unit + 0xB1) == 0) goto L_1F32DDC;
            return Pixelfactor.IP.Engine.ActiveUnit.StartDeathAnimation(this); // tail call
            L_1F32DDC:
            return 0;
            L_1F32DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32DEC Offset: 0x1F32DEC
        public void PropelFromWormhole()
        {
            if ((*(0x3B0AC65) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                goto L_1F32E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC65) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_1F32E20:
            t1 = Pixelfactor.IP.Engine.ActiveUnit.get_UnitRigidBody(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F32E40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            L_1F32E40:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F32E98;
            t3 = UnityEngine.Component.get_transform(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F32EA4;
            }
            t4 = UnityEngine.Transform.get_forward(t3);
            if (x19 == 0) {
                x0 = t4;
                goto L_1F32EA4;
            }
            UnityEngine.Rigidbody.set_velocity(x19, 0); // tail call
            return;
            L_1F32E98:
            return;
            L_1F32EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32EA8 Offset: 0x1F32EA8
        private void PlayAmbientSounds()
        {
            if ((*(0x3B0AC66) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F32F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AudioSource>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AudioSource>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AudioSource>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.GetEnumerator()));
            *(0x3B0AC66) = 1;
            L_1F32F18:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            t1 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F330AC;
            }
            if (MEM8(t1 + 0x298) == 0) goto L_1F33074;
            Pixelfactor.IP.Engine.ActiveUnit.RecycleAmbientSounds(this);
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F330AC;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(this.unit);
            if (this.ActiveUnitClass == 0) {
                x0 = t2;
                goto L_1F330AC;
            }
            if (MEM64(this.ActiveUnitClass + 0x28) == 0) {
                x0 = MEM64(this.ActiveUnitClass + 0x28);
                goto L_1F330AC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.ActiveUnitClass + 0x28));
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t3;
            x20 = t2;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<AudioSource>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<AudioSource>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<AmbientSound>.Add()));
            L_1F32F9C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F33068;
            }
            t5 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F3309C;
            }
            t6 = UnityEngine.Component.get_transform(this);
            if ((x20 & 1) == 0) {
                x0 = t6;
                x22 = MEM64(t5 + 0x240);
                x23 = t6;
                goto L_1F32FEC;
            }
            t7 = Pixelfactor.IP.Engine.ActiveUnit.get_Engine(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F330A4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(t7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F330A8;
            }
            x0 = t8;
            x22 = MEM64(t5 + 0x240);
            x23 = t6;
            L_1F32FEC:
            if (x22 == 0) goto L_1F330A0;
            t9 = Pixelfactor.IP.Engine.AmbientSounds.EngineAmbientSoundManager.PlayAmbientSound(x22, x21, x23, 0);
            if (this.ambientSounds == 0) {
                x0 = this.ambientSounds;
                x1 = t9;
                goto L_1F33094;
            }
            MEM32(this.ambientSounds + 0x1C) = (MEM32(this.ambientSounds + 0x1C) + 1);
            if (MEM64(this.ambientSounds + 0x10) == 0) {
                x0 = this.ambientSounds;
                x1 = t9;
                goto L_1F33098;
            }
            if (MEM64(this.ambientSounds + 0x18) >= MEM32(MEM64(this.ambientSounds + 0x10) + 0x18)) {
                x0 = this.ambientSounds;
                x1 = t9;
                x9 = MEM64(x26);
                goto L_1F33054;
            }
            MEM32(this.ambientSounds + 0x18) = (MEM64(this.ambientSounds + 0x18) + 1);
            MEM64((MEM64(this.ambientSounds + 0x10) + MEM64(this.ambientSounds + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(this.ambientSounds + 0x10) + MEM64(this.ambientSounds + 0x18)) + 0x20), t9);
            goto L_1F32F9C;
            L_1F33054:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_1F32F9C;
            L_1F33068:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F33074:
            return;
            L_1F33094:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F33098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3309C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F330A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F330A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F330A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F330AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F330DC;
            L_1F330DC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F33110;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_1F33074;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_1F33110:
            x20 = 0;
            goto L_1F3311C;
            L_1F3311C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F33134;
            _Unwind_Resume(x19);
            L_1F33134:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F33140 Offset: 0x1F33140
        private void RecycleAmbientSounds()
        {
            if ((*(0x3B0AC67) & 1) != 0) {
                x19 = this;
                goto L_1F331A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AmbientSound>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AmbientSound>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<AmbientSound>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>.GetEnumerator()));
            *(0x3B0AC67) = 1;
            L_1F331A0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.ambientSounds == 0) {
                x0 = this.ambientSounds;
                goto L_1F33244;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.ambientSounds);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<AmbientSound>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<AmbientSound>.MoveNext()));
            L_1F331D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F331FC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F331D4;
            }
            *(0x20) = 0;
            IL2CPP_WRITE_BARRIER(0x20, 0);
            goto L_1F331D4;
            L_1F331FC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F33208:
            if (this.ambientSounds == 0) goto L_1F33244;
            MEM32(this.ambientSounds + 0x18) = 0;
            MEM32(this.ambientSounds + 0x1C) = (MEM32(this.ambientSounds + 0x1C) + 1);
            if (MEM32(this.ambientSounds + 0x18) < 1) goto L_1F33234;
            System.Array.Clear(MEM64(this.ambientSounds + 0x10), 0, MEM32(this.ambientSounds + 0x18));
            L_1F33234:
            return;
            L_1F33244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3324C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F33288;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1F33208;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x21 = x0;
            L_1F33288:
            x20 = 0;
            goto L_1F33294;
            L_1F33294:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F332B4;
            _Unwind_Resume(x21);
            L_1F332B4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F332C0 Offset: 0x1F332C0
        public void SafeDestroy()
        {
            if ((*(0x3B0AC68) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F332F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC68) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F332F4:
            Pixelfactor.IP.Engine.ActiveUnit.RecycleAmbientSounds(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F33310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F33310:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F33368;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F333A0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x70);
                goto L_1F33340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x70);
            L_1F33340:
            t2 = UnityEngine.Object.op_Equality(x20, this);
            if ((t2 & 1) == 0) goto L_1F33368;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F333A0;
            }
            MEM64(this.unit + 0x70) = 0;
            IL2CPP_WRITE_BARRIER((this.unit + 0x70), 0);
            L_1F33368:
            t3 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F3338C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            L_1F3338C:
            UnityEngine.Object.Destroy(x19); // tail call
            return;
            L_1F333A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F333A4 Offset: 0x1F333A4
        private void OnJointBreak(float breakForce)
        {
            if ((*(0x3B0AC69) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<ActiveTractorTurret>()));
                goto L_1F333F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<ActiveTractorTurret>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC69) = 1;
            f8 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Component.GetComponentInChildren<ActiveTractorTurret>()));
            L_1F333F8:
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F3341C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F3341C:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F33454;
            if (x19 == 0) {
                x0 = t2;
                goto L_1F33468;
            }
            Pixelfactor.IP.Engine.ActiveTractorTurret.NotifyJointBroken(x19, 0); // tail call
            return;
            L_1F33454:
            return;
            L_1F33468:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F32B38 Offset: 0x1F32B38
        private UnitDamageParticlesInfo GetInactiveDamageParticles()
        {
            if ((*(0x3B0AC6A) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveUnit));
                goto L_1F32BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitDamageParticlesInfo>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            *(0x3B0AC6A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.ActiveUnit));
            L_1F32BB0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F32BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F32BC4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F32CD8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_1F32BF4;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_1F32BF4:
            if (this.damageParticlesInfo == 0) {
                x0 = this.damageParticlesInfo;
                goto L_1F32CD8;
            }
            x0 = this.damageParticlesInfo;
            x20 = 0;
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitDamageParticlesInfo>()));
            x24 = &slot(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.Add()));
            L_1F32C18:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F32CDC;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F32CD8;
            }
            if (MEM8(t1 + 0x28) != 0) goto L_1F32CCC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F32C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F32C50:
            if (this.damageParticlesInfo == 0) goto L_1F32CD8;
            t2 = System.Collections.Generic.List<object>.get_Item(this.damageParticlesInfo, x20);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t2;
                goto L_1F32CD8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = t2;
                goto L_1F32CD8;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x1 = t2;
                x21 = MEM64(MEM64(x0 + 0xB8));
                x9 = MEM64(x25);
                goto L_1F32CB8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), t2);
            goto L_1F32CCC;
            L_1F32CB8:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            L_1F32CCC:
            if (this.damageParticlesInfo != 0) {
                x0 = this.damageParticlesInfo;
                x20 = (x20 + 1);
                goto L_1F32C18;
            }
            x0 = this.damageParticlesInfo;
            L_1F32CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F32CDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F32CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F32CF0:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(x0 + 0xB8))); // tail call
        }

        // RVA: 0x1F32A9C Offset: 0x1F32A9C
        private int CountActiveDamageParticles()
        {
            if ((*(0x3B0AC6B) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F32AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            *(0x3B0AC6B) = 1;
            x20 = 0x3b0a000;
            L_1F32AD8:
            if (this.damageParticlesInfo == 0) {
                x0 = this.damageParticlesInfo;
                goto L_1F32B20;
            }
            x0 = this.damageParticlesInfo;
            x20 = 0;
            x21 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>.get_Item()));
            L_1F32AF0:
            if (x21 >= MEM32(x0 + 0x18)) goto L_1F32B24;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F32B20;
            }
            if (this.damageParticlesInfo != 0) {
                x0 = this.damageParticlesInfo;
                x20 = (x20 + MEM8(t1 + 0x28));
                x21 = (x21 + 1);
                goto L_1F32AF0;
            }
            x0 = this.damageParticlesInfo;
            x20 = (x20 + MEM8(t1 + 0x28));
            L_1F32B20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F32B24:
            return x20;
        }

        // RVA: 0x1F32248 Offset: 0x1F32248
        public void UpdateCameraDistance()
        {
            if ((*(0x3B0AC6C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F3228C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC6C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F3228C:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F322AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F322AC:
            if (*(0x3B07B16) != 0) goto L_1F322CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F322CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F322E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F322E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F32388;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F32308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            L_1F32308:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F32378;
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1F32388;
            }
            t2 = UnityEngine.Component.get_transform(this.unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F32388;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            if (x20 == 0) {
                x0 = t3;
                goto L_1F32388;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F32388;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            t6 = Pixelfactor.Maths.GetDistanceIgnoreY((sp + 0x10), sp);
            this.lastDistanceFromCamera = t6;
            L_1F32378:
            return;
            L_1F32388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F3238C Offset: 0x1F3238C
        private void UpdateInCameraRangeChanged()
        {
            if (this.ActiveUnitClass == 0) {
                x0 = this;
                goto L_1F32430;
            }
            if (this.inAudioRange == 0) {
                f0 = this.lastDistanceFromCamera;
                x19 = this;
                x8 = this.ActiveUnitClass;
                goto L_1F323C4;
            }
            if (this.lastDistanceFromCamera <= MEM32(this.ActiveUnitClass + 0x20)) goto L_1F323E0;
            this.inAudioRange = 0;
            Pixelfactor.IP.Engine.ActiveUnit.RecycleAmbientSounds(this);
            goto L_1F323E0;
            L_1F323C4:
            if (f0 >= 0) goto L_1F323E0;
            this.inAudioRange = 1;
            Pixelfactor.IP.Engine.ActiveUnit.PlayAmbientSounds(this);
            L_1F323E0:
            if (this.ActiveUnitClass == 0) goto L_1F32430;
            if (this.inDrawRange == 0) {
                f0 = this.lastDistanceFromCamera;
                x8 = this.ActiveUnitClass;
                goto L_1F32408;
            }
            if (this.lastDistanceFromCamera <= MEM32(this.ActiveUnitClass + 0x60)) goto L_1F32428;
            this.inDrawRange = 0;
            goto L_1F3241C;
            L_1F32408:
            if (f0 >= 0) goto L_1F32428;
            this.inDrawRange = 1;
            L_1F3241C:
            Pixelfactor.IP.Engine.ActiveUnit.SetDrawObjectsActive(this); // tail call
            return;
            L_1F32428:
            return;
            L_1F32430:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F31484 Offset: 0x1F31484
        private void SetDrawObjectsActive()
        {
            if ((*(0x3B0AC6D) & 1) != 0) {
                x19 = this;
                goto L_1F314CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC6D) = 1;
            L_1F314CC:
            if (this.DrawRangeObjects == 0) {
                x0 = this.DrawRangeObjects;
                goto L_1F31568;
            }
            x0 = this.DrawRangeObjects;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F314E8:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F3156C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F31518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1F31518:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F3155C;
            if (this.DrawRangeObjects == 0) {
                x0 = this.DrawRangeObjects;
                goto L_1F31568;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(this.DrawRangeObjects, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F31568;
            }
            t4 = UnityEngine.GameObject.get_gameObject(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F31568;
            }
            UnityEngine.GameObject.SetActive(t4, this.inDrawRange);
            L_1F3155C:
            if (this.DrawRangeObjects != 0) {
                x0 = this.DrawRangeObjects;
                x20 = (x20 + 1);
                goto L_1F314E8;
            }
            x0 = this.DrawRangeObjects;
            L_1F31568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F3156C:
            return;
        }

        // RVA: 0x1F3346C Offset: 0x1F3346C
        public ActiveUnitRenderMode get_ActiveUnitRenderMode()
        {
            return this.activeUnitRenderMode;
        }

        // RVA: 0x1F3217C Offset: 0x1F3217C
        public void set_ActiveUnitRenderMode(ActiveUnitRenderMode value)
        {
            if (this.activeUnitRenderMode != value) {
                x0 = this;
                x1 = value;
                goto L_1F3218C;
            }
            return;
            L_1F3218C:
            this.activeUnitRenderMode = value;
            Pixelfactor.IP.Engine.ActiveUnit.ApplyRenderMode(this); // tail call
            return;
        }

        // RVA: 0x1F30F38 Offset: 0x1F30F38
        public void ApplyRenderMode()
        {
            if ((*(0x3B0AC6E) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1F30FA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MeshRenderer>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC6E) = 1;
            x20 = 0x3b0a000;
            L_1F30FA0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.LevelOfDetail == 0) goto L_1F310D0;
            if (this.CloakRenderers == 0) {
                x0 = this.CloakRenderers;
                goto L_1F31190;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.CloakRenderers);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<MeshRenderer>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<MeshRenderer>.GetEnumerator()));
            L_1F30FEC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F3101C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F3108C;
            }
            UnityEngine.Renderer.set_enabled(local_18, (this.activeUnitRenderMode == 1 ? 1 : 0));
            goto L_1F30FEC;
            L_1F3101C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F31028:
            if (this.UnitRenderers == 0) {
                x0 = this.UnitRenderers;
                goto L_1F31190;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.UnitRenderers);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_1F3104C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F3107C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F31090;
            }
            UnityEngine.Renderer.set_enabled(local_18, (this.activeUnitRenderMode == 0 ? 1 : 0));
            goto L_1F3104C;
            L_1F3107C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_1F31160;
            L_1F3108C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F31090:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F310A4;
            L_1F310A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F31194;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = x0;
                x21 = MEM64(t5);
                goto L_1F311E4;
            }
            L_1F310D0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.CloakRenderer;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F310EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.CloakRenderer;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F310EC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1F3111C;
            if (this.CloakRenderer == 0) {
                x0 = this.CloakRenderer;
                goto L_1F31190;
            }
            UnityEngine.Renderer.set_enabled(this.CloakRenderer, (this.activeUnitRenderMode == 1 ? 1 : 0));
            L_1F3111C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitRenderer;
                goto L_1F31130;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitRenderer;
            L_1F31130:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1F31160;
            if (this.UnitRenderer == 0) {
                x0 = this.UnitRenderer;
                goto L_1F31190;
            }
            UnityEngine.Renderer.set_enabled(this.UnitRenderer, (this.activeUnitRenderMode == 0 ? 1 : 0));
            L_1F31160:
            if (this.activeUnitRenderMode == 1) goto L_1F31178;
            Pixelfactor.IP.Engine.ActiveUnit.SetCloakOutlineRendererEnabled(this, 0);
            L_1F31178:
            return;
            L_1F31190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F31194:
            x21 = 0;
            goto L_1F311A0;
            L_1F311A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_1F31208;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_1F311EC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) {
                x20 = x0;
                goto L_1F31028;
            }
            x20 = x0;
            x21 = MEM64(t9);
            L_1F311E4:
            il2cpp_helper_0xAF5570(x21);
            L_1F311EC:
            x21 = 0;
            goto L_1F311F8;
            L_1F311F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F31210;
            L_1F31208:
            _Unwind_Resume(x20);
            L_1F31210:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F33474 Offset: 0x1F33474
        public float GetEffectiveThrottle()
        {
            if ((*(0x3B0AC6F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F334A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC6F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F334A8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F334BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1F334BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F3356C;
            }
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F3357C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x88);
                goto L_1F334EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.unit + 0x88);
            L_1F334EC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F3356C;
            }
            if (this.unit == 0) {
                x0 = t2;
                goto L_1F3357C;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F3357C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
                goto L_1F33524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.unit + 0x88) + 0x100);
            L_1F33524:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F3356C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F3357C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_IsPoweredAndEnergySupplied(x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F3356C;
            }
            if (this.unit == 0) {
                x0 = t4;
                goto L_1F3357C;
            }
            if (MEM64(this.unit + 0x88) == 0) {
                x0 = MEM64(this.unit + 0x88);
                goto L_1F3357C;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_EngineThrottle(MEM64(this.unit + 0x88)); // tail call
            L_1F3356C:
            return x0;
            L_1F3357C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F33580 Offset: 0x1F33580
        public float GetCurrentTurn()
        {
            if ((*(0x3B0AC70) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F335B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AC70) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F335B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<ActiveUnitShip>k__BackingField;
                goto L_1F335C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<ActiveUnitShip>k__BackingField;
            L_1F335C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F335EC;
            }
            if (this.<ActiveUnitShip>k__BackingField == 0) {
                x0 = t1;
                goto L_1F335F8;
            }
            x0 = t1;
            L_1F335EC:
            return x0;
            L_1F335F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F335FC Offset: 0x1F335FC
        public void .ctor()
        {
            if ((*(0x3B0AC71) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<AmbientSound>));
                goto L_1F33674;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveUnitThrusterAudio>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AmbientSound>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitDamageParticlesInfo>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ActiveUnitThrusterAudio>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AmbientSound>));
            *(0x3B0AC71) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<AmbientSound>));
            L_1F33674:
            this.CloakDrawColor = ?;
            local_0 = ?;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F33764;
            System.Collections.Generic.List<object>.ctor(x0);
            this.ambientSounds = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UnitDamageParticlesInfo>));
            if (x0 == 0) goto L_1F33764;
            System.Collections.Generic.List<object>.ctor(x0);
            this.damageParticlesInfo = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            MEM32((this + 0x48) + 0x1C) = 0x7f7fffff;
            MEM32((this + 0x48) + 0x24) = 0x3dcc;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<ActiveUnitThrusterAudio>));
            if (x0 == 0) goto L_1F33764;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeUnitThrusterAudios = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            this.lastFadeAlpha = -0x40800000;
            this.lastAppliedOpaqueColor = ?;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F33764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F33768 Offset: 0x1F33768
        private static void .cctor()
        {
            if ((*(0x3B0AC72) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<UnitDamageParticlesInfo>));
                goto L_1F337B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.ActiveUnit));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitDamageParticlesInfo>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitDamageParticlesInfo>));
            *(0x3B0AC72) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitDamageParticlesInfo>));
            L_1F337B0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F33800;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.ActiveUnit) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.ActiveUnit) + 0xB8), x0); // tail call
            return;
            L_1F33800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
