// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AutoTurrets
// TypeDefIndex: 2287
// ============================================================================
namespace Pixelfactor.IP.Engine.AutoTurrets
{
    public class AutoTurretTargetter
    {
        // ---- Fields ----
        private AutoTurret autoTurret; // 0x10
        private bool isSearching; // 0x18
        private Unit bestTarget; // 0x20
        private float bestScore; // 0x28
        private Queue<AutoTurretTargetter.UnitTarget> targetQueue; // 0x30

        // ---- Methods ----

        // RVA: 0x214B1F8 Offset: 0x214B1F8
        public bool get_IsSearching()
        {
            return this.isSearching;
        }

        // RVA: 0x214B200 Offset: 0x214B200
        public Unit get_BestTarget()
        {
            return this.bestTarget;
        }

        // RVA: 0x214B208 Offset: 0x214B208
        public float get_BestTargetScore()
        {
            return this;
        }

        // RVA: 0x214A448 Offset: 0x214A448
        public void .ctor(AutoTurret autoTurret)
        {
            if ((*(0x3B0BF3B) & 1) != 0) {
                x1 = autoTurret;
                x19 = autoTurret;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>));
                goto L_214A490;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>));
            *(0x3B0BF3B) = 1;
            x22 = &slot(typeof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>));
            L_214A490:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_214A4EC;
            System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.ctor(x0, 0x10);
            this.targetQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            System.Object.ctor(this);
            this.autoTurret = autoTurret;
            IL2CPP_WRITE_BARRIER((this + 0x10), autoTurret); // tail call
            return;
            L_214A4EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B210 Offset: 0x214B210
        private void CheckHostileTarget(ref Unit bestTarget, ref float bestScore, ref Vector3 ourSectorPosition, ref AutoTurretTargetter.UnitTarget target)
        {
            local_18 = 0;
            local_10 = 0;
            local_c = 0;
            if (this.autoTurret == 0) {
                x0 = this.autoTurret;
                x1 = bestTarget;
                x2 = bestScore;
                x3 = ourSectorPosition;
                x4 = target;
                goto L_214B360;
            }
            t1 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurret.IsTargetValid(this.autoTurret, MEM64(target));
            if ((t1 & 1) == 0) goto L_214B348;
            if (this.autoTurret == 0) {
                x0 = t1;
                goto L_214B360;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214B360;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_214B360;
            }
            t3 = Pixelfactor.IP.Engine.Unit.IsHostileTo(t2, MEM64(target));
            if ((t3 & 1) == 0) goto L_214B348;
            if (MEM64(target) == 0) {
                x0 = MEM64(target);
                goto L_214B360;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(target)) + 0x1B8))(MEM64(target), MEM64(MEM64(MEM64(target)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_10 = f0;
            local_18 = f1;
            local_18 = f2;
            t5 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.GetDistance2D(ourSectorPosition, (sp + 0x10));
            if (this.autoTurret == 0) goto L_214B360;
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214B360;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsTargetInFiringRange(MEM64(this.autoTurret + 0x10), MEM64(target), (sp + 12));
            if ((t6 & 1) == 0) goto L_214B348;
            if (this.autoTurret == 0) {
                x0 = t6;
                goto L_214B360;
            }
            if (MEM64(target) == 0) {
                x0 = MEM64(target);
                goto L_214B360;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(target));
            if (t7 == 0) {
                x0 = t7;
                goto L_214B360;
            }
            t8 = UnityEngine.Transform.get_position(t7);
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = t8;
                goto L_214B360;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.TurretComponent.IsPositionInFiringArc(MEM64(this.autoTurret + 0x10), 0);
            if ((t9 & 1) == 0) goto L_214B348;
            t10 = Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.GetHostileTargetScore(this, MEM64(target), x2);
            if ((MEM32(target + 0x8) + t10) <= MEM32(bestScore)) goto L_214B348;
            MEM32(bestScore) = (MEM32(target + 0x8) + t10);
            MEM64(bestTarget) = MEM64(target);
            IL2CPP_WRITE_BARRIER(bestTarget, MEM64(target));
            L_214B348:
            return;
            L_214B360:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214AE24 Offset: 0x214AE24
        internal void StartNewSearch()
        {
            if ((*(0x3B0BF3C) & 1) != 0) {
                x19 = this;
                goto L_214AE94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Enqueue()));
            *(0x3B0BF3C) = 1;
            L_214AE94:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            this.bestTarget = 0;
            MEM8((this + 0x20) - 0x8) = 1;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            MEM32((this + 0x20) + 0x8) = -0x800001;
            if (MEM64((this + 0x20) + 0x10) == 0) {
                x0 = MEM64((this + 0x20) + 0x10);
                goto L_214AF94;
            }
            System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Clear(MEM64((this + 0x20) + 0x10));
            if (this.autoTurret == 0) goto L_214AF94;
            if (MEM64(this.autoTurret + 0x10) == 0) goto L_214AF94;
            if (MEM64(MEM64(this.autoTurret + 0x10) + 0x40) == 0) goto L_214AF94;
            if (MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) == 0) goto L_214AF7C;
            if (MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) + 0x30) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) + 0x30);
                goto L_214AF94;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) + 0x30));
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Enqueue()));
            L_214AF2C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214AF70;
            }
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.UnitTarget.ctor((sp + 8), 0, 0);
            if (this.targetQueue == 0) goto L_214AF90;
            System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Enqueue(this.targetQueue, 0);
            goto L_214AF2C;
            L_214AF70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_214AF7C:
            return;
            L_214AF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_214AF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_214AFA0;
            L_214AFA0:
            if (x1 != 1) {
                x19 = x0;
                goto L_214AFD8;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t3) == 0) goto L_214AF7C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_214AFD8:
            x20 = 0;
            goto L_214AFE4;
            L_214AFE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x20 != 0) goto L_214AFFC;
            _Unwind_Resume(x19);
            L_214AFFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x214AABC Offset: 0x214AABC
        public void ProcessSearch(float elapsedTime)
        {
            if ((*(0x3B0BF3D) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_214AB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.get_Count()));
            *(0x3B0BF3D) = 1;
            f8 = f0;
            L_214AB14:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            local_0 = 0;
            if (this.targetQueue == 0) goto L_214ACB4;
            if (MEM32(this.targetQueue + 0x20) < 1) goto L_214AC80;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.targetQueue + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214AB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.targetQueue + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214AB4C:
            if (*(0x3B067FB) != 0) goto L_214AB6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214AB6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214AB80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214AB80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214ACB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_214ACB4;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x9C);
                x21 = 0x3b07000;
                goto L_214ABBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x9C);
            x21 = 0x3b07000;
            L_214ABBC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_214ABD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_214ABD8:
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9)) < 1) goto L_214AC80;
            x20 = (this + 0x20);
            x21 = (this + 0x28);
            x22 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Dequeue()));
            L_214AC18:
            if (this.targetQueue == 0) {
                x0 = this.targetQueue;
                goto L_214ACB4;
            }
            t2 = System.Collections.Generic.Queue<AutoTurretTargetter.UnitTarget>.Dequeue(this.targetQueue);
            local_10 = t2;
            local_18 = x1;
            if (this.autoTurret == 0) {
                x0 = t2;
                goto L_214ACB4;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214ACB4;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_214ACB4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x1B8))(t3, MEM64(MEM64(t3) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.CheckHostileTarget(this, x20, x21, sp, (sp + 0x10));
            if ((x23 + 1) < x22) {
                x23 = (x23 + 1);
                goto L_214AC18;
            }
            L_214AC80:
            if (this.targetQueue == 0) goto L_214ACB4;
            if (MEM32(this.targetQueue + 0x20) != 0) goto L_214AC98;
            Pixelfactor.IP.Engine.AutoTurrets.AutoTurretTargetter.OnSearchFinished(this);
            L_214AC98:
            return;
            L_214ACB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B534 Offset: 0x214B534
        private void OnSearchFinished()
        {
            if ((*(0x3B0BF3E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_214B590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: AutoTurret Found best target: {1} Score: {2}" /* string literal */);
            *(0x3B0BF3E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_214B590:
            this.isSearching = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.bestTarget;
                goto L_214B5A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.bestTarget;
            L_214B5A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_214B66C;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_214B5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_214B5D4:
            t2 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t2 & 1) == 0) goto L_214B66C;
            local_c = this.bestScore;
            il2cpp_helper_0xB0EA88(typeof(float));
            t3 = System.String.Format("{0}: AutoTurret Found best target: {1} Score: {2}" /* string literal */, this, this.bestTarget, x0);
            if (this.autoTurret == 0) {
                x0 = t3;
                goto L_214B67C;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = MEM64(this.autoTurret + 0x10);
                goto L_214B67C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_Unit(MEM64(this.autoTurret + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t4;
                goto L_214B658;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t4;
            L_214B658:
            Pixelfactor.IP.LogWrapper.Log(x19, x20, 2);
            L_214B66C:
            return;
            L_214B67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214B680 Offset: 0x214B680
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_214B6BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_214B6BC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_214B6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_214B6DC:
            return x0;
        }

        // RVA: 0x214B364 Offset: 0x214B364
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_214B3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_214B3A0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_214B3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_214B3C0:
            return x0;
        }

        // RVA: 0x214B3E0 Offset: 0x214B3E0
        public float GetHostileTargetScore(Unit target, float targetDistance)
        {
            if ((*(0x3B0BF3F) & 1) != 0) {
                f8 = f0;
                x1 = target;
                x19 = target;
                x2 = targetDistance;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214B430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF3F) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214B430:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_214B440;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_214B440:
            if (*(0x3B067FB) != 0) goto L_214B460;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214B460:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_214B474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_214B474:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_214B530;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_214B530;
            }
            if (this.autoTurret == 0) {
                x0 = t1;
                goto L_214B530;
            }
            if (MEM64(this.autoTurret + 0x10) == 0) {
                x0 = t1;
                goto L_214B530;
            }
            if (MEM64(MEM64(this.autoTurret + 0x10) + 0x40) == 0) {
                x0 = t1;
                goto L_214B530;
            }
            if (MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) == 0) {
                x0 = t1;
                goto L_214B530;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) + 0x20);
                x21 = MEM64(t1 + 0x70);
                goto L_214B4D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(this.autoTurret + 0x10) + 0x40) + 0x1A0) + 0x20);
            x21 = MEM64(t1 + 0x70);
            L_214B4D0:
            t2 = UnityEngine.Object.op_Equality(target, x20);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_214B4F0;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_214B530;
            }
            f0 = MEM32(x21 + 0x18);
            x0 = t2;
            goto L_214B4F8;
            L_214B4F0:
            if (x21 == 0) goto L_214B530;
            f0 = 0;
            L_214B4F8:
            return x0;
            L_214B530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
