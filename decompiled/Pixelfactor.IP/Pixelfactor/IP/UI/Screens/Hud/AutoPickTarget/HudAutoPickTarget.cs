// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget
// TypeDefIndex: 724
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget
{
    public class HudAutoPickTarget : MonoBehaviour
    {
        // ---- Fields ----
        public float CooldownTime; // 0x18
        private float lastAutoPickTargetTime; // 0x1C
        public HudScreen HudScreen; // 0x20
        public HudUnitTargetScorer TargetScorer; // 0x28

        // ---- Methods ----

        // RVA: 0x1E7B0EC Offset: 0x1E7B0EC
        private void Awake()
        {
            if ((*(0x3B0A4E9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E7B124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.HudScreen_ScanComplete()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            *(0x3B0A4E9) = 1;
            L_1E7B124:
            if (this.HudScreen == 0) goto L_1E7B17C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler));
            if (x0 == 0) goto L_1E7B17C;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.ScanCompleteHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.HudScreen_ScanComplete()));
            if (MEM64(this.HudScreen + 0x128) == 0) goto L_1E7B17C;
            Pixelfactor.IP.UI.Screens.Hud.HudAutoScanner.add_ScanComplete(MEM64(this.HudScreen + 0x128), x0); // tail call
            return;
            L_1E7B17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7B180 Offset: 0x1E7B180
        private void HudScreen_ScanComplete(HudAutoScanner sender)
        {
            if ((*(0x3B0A4EA) & 1) != 0) {
                x1 = sender;
                x19 = this;
                x20 = sender;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E7B1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4EA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E7B1D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7B1E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7B1E4:
            if (*(0x3B07B16) != 0) goto L_1E7B204;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E7B204:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7B218;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7B218:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7B368;
            if (MEM8(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x360) == 0) goto L_1E7B358;
            if (this.HudScreen == 0) goto L_1E7B368;
            if (MEM8(this.HudScreen + 0x142) == 0) goto L_1E7B358;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastAutoPickTargetTime + this.CooldownTime)) goto L_1E7B358;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7B26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7B26C:
            if (*(0x3B067FB) != 0) goto L_1E7B28C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7B28C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7B2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7B2A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7B368;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7B2C4;
            }
            t3 = Pixelfactor.IP.Engine.HudCamera.get_HasChangeTargetCooldownExpired(t2);
            if ((t3 & 1) == 0) goto L_1E7B358;
            x0 = t3;
            L_1E7B2C4:
            if (this.HudScreen == 0) goto L_1E7B368;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.HudScreen + 0x178);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E7B2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.HudScreen + 0x178);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E7B2E8:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1E7B358;
            if (sender == 0) {
                x0 = t4;
                goto L_1E7B368;
            }
            t5 = Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.AutopickTarget(this, MEM64(sender + 0x18));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_1E7B324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_1E7B324:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E7B358;
            if (this.HudScreen == 0) {
                x0 = this.HudScreen;
                goto L_1E7B368;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.set_CurrentTarget(this.HudScreen, x20);
            t7 = UnityEngine.Time.get_time();
            this.lastAutoPickTargetTime = t7;
            L_1E7B358:
            return;
            L_1E7B368:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7B36C Offset: 0x1E7B36C
        public Unit AutopickTarget(List<HudScannerUnit> cache)
        {
            if ((*(0x3B0A4EB) & 1) != 0) {
                x0 = this;
                x1 = cache;
                x19 = cache;
                x20 = this;
                goto L_1E7B3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4EB) = 1;
            L_1E7B3F0:
            local_20 = f0;
            local_28 = f0;
            if (cache == 0) goto L_1E7B57C;
            t1 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(cache);
            local_20 = local_0;
            local_28 = local_8;
            f9 = 0;
            x0 = t1;
            x19 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b06000;
            x27 = 1;
            L_1E7B44C:
            t2 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E7B538;
            }
            t3 = Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.IsValidAutoPickTarget(this, x22);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E7B44C;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1E7B56C;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(x22);
            if (t4 != 0x80) {
                f10 = 0;
                goto L_1E7B4E4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7B49C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7B49C:
            if (MEM8(x26 + 0x7FB) != 0) goto L_1E7B4B0;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x26 + 0x7FB) = x27;
            L_1E7B4B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7B4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7B4C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7B570;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_1E7B574;
            }
            f10 = (MEM32(t5 + 0x4AC) + f9);
            L_1E7B4E4:
            if (this.TargetScorer == 0) {
                x0 = this.TargetScorer;
                goto L_1E7B578;
            }
            t6 = Pixelfactor.IP.UI.Screens.Hud.TargetScorer.HudUnitTargetScorer.GetSelectTargetScore(this.TargetScorer, x22);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = t6;
                goto L_1E7B50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = t6;
            L_1E7B50C:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            x0 = t7;
            x19 = (((((f10 + f8) > 0 ? 1 : 0) | t7) & 1) != 0 ? x22 : x19);
            goto L_1E7B44C;
            L_1E7B538:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            L_1E7B544:
            return x19;
            L_1E7B56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7B570:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7B574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7B578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7B57C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E7B5B0;
            L_1E7B5B0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1E7B5E4;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1E7B544;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_1E7B5E4:
            x21 = 0;
            goto L_1E7B5F0;
            L_1E7B5F0:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1E7B608;
            _Unwind_Resume(x20);
            L_1E7B608:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1E7B614 Offset: 0x1E7B614
        private bool IsValidAutoPickTarget(Unit unit)
        {
            if ((*(0x3B0A4EC) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1E7B678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4EC) = 1;
            L_1E7B678:
            if (unit == 0) goto L_1E7B8D4;
            if (MEM8(unit + 0x30) == 0) goto L_1E7B89C;
            t1 = Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.get_Eng(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7B8D4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(t1);
            t3 = Pixelfactor.IP.Engine.Unit.IsHostileTo(unit, t2);
            if ((t3 & 1) == 0) goto L_1E7B89C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1E7B6C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E7B6C0:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t4 & 1) != 0) goto L_1E7B6E4;
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t5 != 0x80) goto L_1E7B89C;
            L_1E7B6E4:
            t6 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t6 != 2) goto L_1E7B830;
            t7 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t7 & 1) != 0) goto L_1E7B830;
            t8 = UnityEngine.Component.get_transform(unit);
            if (t8 == 0) {
                x0 = t8;
                goto L_1E7B8D4;
            }
            t9 = UnityEngine.Transform.get_position(t8);
            t10 = Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.get_Eng(t9);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E7B8D4;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_1E7B8D4;
            }
            t12 = UnityEngine.Component.get_transform(t11);
            if (t12 == 0) {
                x0 = t12;
                goto L_1E7B8D4;
            }
            UnityEngine.Transform.get_position(t12);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1E7B780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1E7B780:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1E7B7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1E7B7A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7B7B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7B7B0:
            if (*(0x3B07B16) != 0) goto L_1E7B7D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1E7B7D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7B7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7B7E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1E7B8D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1E7B8D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) == 0) goto L_1E7B8D4;
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) > MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) + 0x1C)) goto L_1E7B89C;
            L_1E7B830:
            t13 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t13 != 0x80) goto L_1E7B8BC;
            t14 = UnityEngine.Component.GetComponent<object>(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t14;
                goto L_1E7B878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t14;
            L_1E7B878:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_1E7B89C;
            t16 = Pixelfactor.IP.UI.Screens.Hud.AutoPickTarget.HudAutoPickTarget.IsProjectileValidAutoTarget(this, x20);
            if ((t16 & 1) != 0) goto L_1E7B8CC;
            L_1E7B89C:
            x0 = 0;
            L_1E7B8A0:
            return x0;
            L_1E7B8BC:
            t17 = Pixelfactor.IP.Engine.Unit.get_IsArmed(x20);
            if ((t17 & 1) == 0) goto L_1E7B89C;
            L_1E7B8CC:
            x0 = 1;
            goto L_1E7B8A0;
            L_1E7B8D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7B960 Offset: 0x1E7B960
        private bool IsProjectileValidAutoTarget(Projectile projectile)
        {
            if ((*(0x3B0A4ED) & 1) != 0) {
                x0 = this;
                x1 = projectile;
                x19 = projectile;
                x20 = this;
                goto L_1E7B99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4ED) = 1;
            L_1E7B99C:
            if (projectile == 0) goto L_1E7BA48;
            t1 = Pixelfactor.IP.Engine.Projectile.get_IsMissile(projectile);
            if ((t1 & 1) == 0) goto L_1E7BA28;
            t2 = UnityEngine.Component.GetComponent<object>(projectile);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E7BA48;
            }
            t3 = Pixelfactor.IP.Engine.Missile.get_Target(t2);
            if (this.HudScreen == 0) {
                x0 = t3;
                goto L_1E7BA48;
            }
            t4 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(this.HudScreen);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                x20 = t3;
                x21 = t4;
                goto L_1E7BA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            x20 = t3;
            x21 = t4;
            L_1E7BA0C:
            t5 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t5 & 1) == 0) goto L_1E7BA28;
            if (MEM8(x19 + 0x18) == 0) goto L_1E7BA38;
            L_1E7BA28:
            x0 = 0;
            L_1E7BA2C:
            return x0;
            L_1E7BA38:
            if (MEM8(x19 + 0x19) == 0) goto L_1E7BA28;
            x0 = 1;
            goto L_1E7BA2C;
            L_1E7BA48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7B8D8 Offset: 0x1E7B8D8
        public EngineASX get_Eng()
        {
            if ((*(0x3B0A4EE) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7B908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4EE) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7B908:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1E7B918;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1E7B918:
            if (*(0x3B067FB) != 0) goto L_1E7B938;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7B938:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1E7B94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1E7B94C:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x1E7BA4C Offset: 0x1E7BA4C
        public void .ctor()
        {
            this.CooldownTime = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
