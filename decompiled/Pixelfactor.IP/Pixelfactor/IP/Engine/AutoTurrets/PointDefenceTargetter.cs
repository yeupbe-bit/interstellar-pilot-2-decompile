// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2291
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class PointDefenceTargetter
    {
        // ---- Fields ----
        private PointDefenceAutoTurret autoTurret; // 0x10
        private bool isSearching; // 0x18
        private Unit bestTarget; // 0x20
        private float bestScore; // 0x28
        private Queue<PointDefenceTargetter.ProjectileTarget> targetQueue; // 0x30

        // ---- Methods ----

        // RVA: 0x214C498 Offset: 0x214C498
        public bool get_IsSearching()
        {
            return this.isSearching;
        }

        // RVA: 0x214C4A0 Offset: 0x214C4A0
        public Unit get_BestTarget()
        {
            return this.bestTarget;
        }

        // RVA: 0x214C4A8 Offset: 0x214C4A8
        public float get_BestTargetScore()
        {
            return this;
        }

        // RVA: 0x214B7D4 Offset: 0x214B7D4
        public void .ctor(PointDefenceAutoTurret autoTurret)
        {
            if ((*(0x3B0BF43) & 1) != 0) {
                x1 = autoTurret;
                x19 = autoTurret;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>));
                goto L_214B81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>));
            *(0x3B0BF43) = 1;
            x22 = &slot(typeof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>));
            L_214B81C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_214B878;
            System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.ctor(x0, 0x10);
            this.targetQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this);
            this.autoTurret = autoTurret;
            IL2CPP_WRITE_BARRIER((this + 0x10), autoTurret); // tail call
            return;
            L_214B878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214C4B0 Offset: 0x214C4B0
        private void CheckHostileTarget(ref Unit bestTarget, ref float bestScore, ref Vector3 ourSectorPosition, ref PointDefenceTargetter.ProjectileTarget target)
        {
            if ((*(0x3B0BF44) & 1) != 0) {
                x1 = bestTarget;
                x19 = bestTarget;
                x2 = bestScore;
                x20 = target;
                x21 = bestScore;
                x22 = ourSectorPosition;
                x23 = this;
                x3 = ourSectorPosition;
                x4 = target;
                goto L_214C508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0BF44) = 1;
            L_214C508:
            local_18 = 0;
            local_10 = 0;
            local_c = 0;
            local_0 = 0;
            if (this.autoTurret == 0) {
                x0 = this.autoTurret;
                goto L_214C664;
            }
            t1 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceAutoTurret.IsTargetValid(this.autoTurret, MEM64(target + 0x10), x2);
            if ((t1 & 1) == 0) goto L_214C648;
            if (this.autoTurret == 0) {
                x0 = t1;
                goto L_214C664;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214C664;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_214C664;
            }
            t3 = Pixelfactor.IP.Engine.Unit.IsHostileTo(t2, MEM64(target + 0x10));
            if ((t3 & 1) == 0) goto L_214C648;
            if (MEM64(target + 0x10) == 0) {
                x0 = MEM64(target + 0x10);
                goto L_214C664;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(target + 0x10)) + 0x1B8))(MEM64(target + 0x10), MEM64(MEM64(MEM64(target + 0x10)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            t5 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.GetDistance2D(ourSectorPosition, (sp + 0x10));
            if (this.autoTurret == 0) goto L_214C664;
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214C664;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(MEM64(this.autoTurret + 0x10), MEM64(target + 0x10), (sp + 12));
            if ((t6 & 1) == 0) goto L_214C648;
            if (this.autoTurret == 0) {
                x0 = t6;
                goto L_214C664;
            }
            if (MEM64(target + 0x10) == 0) {
                x0 = MEM64(target + 0x10);
                goto L_214C664;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(target + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_214C664;
            }
            t8 = UnityEngine.Transform.get_position(t7);
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = t8;
                goto L_214C664;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(MEM64(this.autoTurret + 0x10), 0);
            if ((t9 & 1) == 0) goto L_214C648;
            t10 = Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.GetHostileTargetScore(t9, MEM64(target + 0x10), x2, x3);
            local_0 = t10;
            if ((t10 & 0xff) == 0) goto L_214C648;
            t11 = System.Nullable<float>.get_Value(sp);
            if ((MEM32(target + 0x8) + t11) <= MEM32(bestScore)) goto L_214C648;
            MEM32(bestScore) = (MEM32(target + 0x8) + t11);
            MEM64(bestTarget) = MEM64(target + 0x10);
            IL2CPP_WRITE_BARRIER(bestTarget, MEM64(target + 0x10));
            L_214C648:
            return;
            L_214C664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214BF4C Offset: 0x214BF4C
        internal void StartNewSearch()
        {
            if ((*(0x3B0BF45) & 1) != 0) {
                x19 = this;
                goto L_214BFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Projectile>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Projectile>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Projectile>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Projectile>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Enqueue()));
            *(0x3B0BF45) = 1;
            L_214BFC0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            this.bestTarget = 0;
            MEM8((this + 0x20) - 0x8) = 1;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            MEM32((this + 0x20) + 0x8) = -0x800001;
            if (MEM64((this + 0x20) + 0x10) == 0) {
                x0 = MEM64((this + 0x20) + 0x10);
                goto L_214C150;
            }
            System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Clear(MEM64((this + 0x20) + 0x10));
            if (this.autoTurret == 0) goto L_214C150;
            if (MEM64(this.autoTurret + 0x10) == 0) goto L_214C150;
            if (MEM64(MEM64(this.autoTurret + 0x10) + 0x40) == 0) goto L_214C150;
            if (MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A8) == 0) goto L_214C124;
            if (MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A8) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A8) + 0x20);
                goto L_214C150;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A8) + 0x20));
            local_20 = local_40;
            local_30 = local_50;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Projectile>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Projectile>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Enqueue()));
            L_214C068:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214C118;
            }
            if ((this + 0x20) == 0) {
                x0 = t2;
                goto L_214C140;
            }
            t3 = Pixelfactor.IP.Engine.Projectile.get_IsMissile((this + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                x20 = (this + 0x20);
                goto L_214C0D4;
            }
            if (this.autoTurret == 0) {
                x0 = t3;
                goto L_214C144;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214C148;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (MEM64((this + 0x20) + 0x38) == 0) {
                x0 = t4;
                x1 = t4;
                goto L_214C14C;
            }
            t5 = Pixelfactor.IP.Engine.Missile.IsLockedOnTo(MEM64((this + 0x20) + 0x38), t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                x20 = (this + 0x20);
                x21 = this.targetQueue;
                goto L_214C0D8;
            }
            x0 = t5;
            x20 = (this + 0x20);
            x21 = this.targetQueue;
            goto L_214C0DC;
            L_214C0D4:
            x21 = this.targetQueue;
            L_214C0D8:
            L_214C0DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.ProjectileTarget.ctor((sp + 8), x20, x2);
            if (x21 == 0) goto L_214C13C;
            local_40 = 0;
            local_50 = 0;
            System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Enqueue(x21, (sp + 0x40));
            goto L_214C068;
            L_214C118:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_214C124:
            return;
            L_214C13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214C140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214C144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214C148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214C14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214C150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_214C174;
            L_214C174:
            if (x1 != 1) {
                x19 = x0;
                goto L_214C1AC;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_214C124;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_214C1AC:
            x20 = 0;
            goto L_214C1B8;
            L_214C1B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_214C1D0;
            _Unwind_Resume(x19);
            L_214C1D0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x214BCDC Offset: 0x214BCDC
        public void ProcessSearch(float elapsedTime)
        {
            if ((*(0x3B0BF46) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_214BD34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.get_Count()));
            *(0x3B0BF46) = 1;
            f8 = f0;
            L_214BD34:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            local_28 = 0;
            local_20 = 0;
            if (this.targetQueue == 0) goto L_214BEE8;
            if (MEM32(this.targetQueue + 0x20) < 1) goto L_214BEB4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.targetQueue + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214BD70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.targetQueue + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214BD70:
            if (*(0x3B067FB) != 0) goto L_214BD90;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214BD90:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214BDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214BDA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214BEE8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_214BEE8;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x9C);
                x21 = 0x3b07000;
                goto L_214BDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x9C);
            x21 = 0x3b07000;
            L_214BDE0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_214BDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_214BDFC:
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9)) < 1) goto L_214BEB4;
            x20 = (this + 0x20);
            x21 = (this + 0x28);
            x22 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Dequeue()));
            x8 = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_214BE3C:
            if (this.targetQueue == 0) {
                x0 = this.targetQueue;
                goto L_214BEE8;
            }
            t2 = System.Collections.Generic.Queue<PointDefenceTargetter.ProjectileTarget>.Dequeue(this.targetQueue);
            local_30 = local_8;
            local_40 = local_18;
            if (this.autoTurret == 0) {
                x0 = t2;
                goto L_214BEE8;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214BEE8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_214BEE8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x1B8))(t3, MEM64(MEM64(t3) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_20 = f0;
            local_28 = f1;
            local_28 = f2;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.CheckHostileTarget(this, x20, x21, (sp + 0x20), (sp + 0x30));
            if ((x23 + 1) < x22) {
                x23 = (x23 + 1);
                goto L_214BE3C;
            }
            L_214BEB4:
            if (this.targetQueue == 0) goto L_214BEE8;
            if (MEM32(this.targetQueue + 0x20) != 0) goto L_214BECC;
            Pixelfactor.IP.Engine.AutoTurrets.PointDefenceTargetter.OnSearchFinished(this);
            L_214BECC:
            return;
            L_214BEE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214C970 Offset: 0x214C970
        private void OnSearchFinished()
        {
            if ((*(0x3B0BF47) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_214C9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AutoTurret Found best target: {1} Score: {2}" /* string literal */);
            *(0x3B0BF47) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_214C9CC:
            this.isSearching = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bestTarget;
                goto L_214C9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bestTarget;
            L_214C9E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214CAA8;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_214CA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_214CA10:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_214CAA8;
            local_c = this.bestScore;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("{0}: AutoTurret Found best target: {1} Score: {2}" /* string literal */, this, this.bestTarget, x0);
            if (this.autoTurret == 0) {
                x0 = t3;
                goto L_214CAB8;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214CAB8;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t4;
                goto L_214CA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t4;
            L_214CA94:
            Pixelfactor.IP.LogWrapper.Log(x19, x20, 2);
            L_214CAA8:
            return;
            L_214CAB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214CABC Offset: 0x214CABC
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_214CAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_214CAF8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_214CB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_214CB18:
            return x0;
        }

        // RVA: 0x214C668 Offset: 0x214C668
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_214C6A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_214C6A4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_214C6C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_214C6C4:
            return x0;
        }

        // RVA: 0x214C6E4 Offset: 0x214C6E4
        public Nullable<float> GetHostileTargetScore(Unit target, Vector3 ourSectorPosition, float targetDistance)
        {
            if ((*(0x3B0BF48) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = target;
                x19 = target;
                x2 = ourSectorPosition;
                x3 = targetDistance;
                goto L_214C740;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BF48) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_214C740:
            if (target == 0) goto L_214C928;
            t1 = INDIRECT_CALL(MEM64(MEM64(target) + 0x1B8))(target, MEM64(MEM64(target) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B0670F) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                goto L_214C780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            L_214C780:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f10 - f13);
                f12 = (f11 - f12);
                f9 = (f9 - f14);
                goto L_214C7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f10 - f13);
            f12 = (f11 - f12);
            f9 = (f9 - f14);
            L_214C7A4:
            if (sqrt(((f9 * f9) + ((f12 * f12) + (f11 * f11)))) <= *(0x2ADDC54)) goto L_214C7DC;
            f10 = (f12 / sqrt(((f9 * f9) + ((f12 * f12) + (f11 * f11)))));
            f11 = (f11 / sqrt(((f9 * f9) + ((f12 * f12) + (f11 * f11)))));
            f9 = (f9 / sqrt(((f9 * f9) + ((f12 * f12) + (f11 * f11)))));
            goto L_214C814;
            L_214C7DC:
            if (*(0x3B0666F) != 0) goto L_214C7FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_214C7FC:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f11 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_214C814:
            t2 = UnityEngine.Component.get_transform(target);
            if (t2 == 0) {
                x0 = t2;
                goto L_214C928;
            }
            UnityEngine.Transform.get_forward(t2);
            if (((f9 * f2) + ((f10 * f0) + (f11 * f1))) >= 0) goto L_214C85C;
            local_8 = 0;
            x0 = 0;
            goto L_214C908;
            L_214C85C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214C874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214C874:
            if (*(0x3B067FB) != 0) goto L_214C894;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214C894:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_214C8A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_214C8A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214C928;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_214C928;
            }
            if (MEM64(t3 + 0x70) == 0) {
                x0 = t3;
                goto L_214C928;
            }
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            L_214C908:
            return x0;
            L_214C928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
