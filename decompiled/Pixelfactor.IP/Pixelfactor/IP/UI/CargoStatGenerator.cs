// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 87
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CargoStatGenerator : StatGeneratorUI<CargoClass>
    {
        // ---- Methods ----

        // RVA: 0x1D79E88 Offset: 0x1D79E88
        protected override void refresh()
        {
            if ((*(0x3B09D76) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.refresh()));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D7A018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Countermeasure>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Missile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Projectile>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveEffectBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Guidance" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Effectiveness" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Explosive Max Damage" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Speed" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Fuel Range" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Impact Damage" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Turn Rate" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Explosive Range" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Avg Price" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Effect" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Range" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Homing" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Volume" /* string literal */);
            *(0x3B09D76) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.refresh()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D7A018:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_1D7A040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x20);
            L_1D7A040:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D7A4C8;
            if (MEM64(this + 0x20) == 0) {
                x0 = t1;
                goto L_1D7A4E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM32(MEM64(this + 0x20) + 0x28);
                x21 = &slot("Avg Price" /* string literal */);
                x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
                goto L_1D7A088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM32(MEM64(this + 0x20) + 0x28);
            x21 = &slot("Avg Price" /* string literal */);
            x24 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            L_1D7A088:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 1);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x21), t2);
            if (MEM64(this + 0x20) == 0) goto L_1D7A4E4;
            t3 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Volume" /* string literal */, t3);
            if (MEM64(this + 0x20) == 0) {
                x20 = &slot("Volume" /* string literal */);
                goto L_1D7A4E4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x20) + 0x58);
                goto L_1D7A0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this + 0x20) + 0x58);
            L_1D7A0F8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1D7A4C8;
            if (MEM64(this + 0x20) == 0) {
                x0 = t4;
                goto L_1D7A4E4;
            }
            if (MEM64(MEM64(this + 0x20) + 0x58) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0x58);
                goto L_1D7A4E4;
            }
            t5 = UnityEngine.GameObject.GetComponent<object>(MEM64(MEM64(this + 0x20) + 0x58));
            if (MEM64(this + 0x20) == 0) {
                x0 = t5;
                goto L_1D7A4E4;
            }
            if (MEM64(MEM64(this + 0x20) + 0x58) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0x58);
                x20 = t5;
                goto L_1D7A4E4;
            }
            t6 = UnityEngine.GameObject.GetComponent<object>(MEM64(MEM64(this + 0x20) + 0x58));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                x21 = t6;
                goto L_1D7A168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            x21 = t6;
            L_1D7A168:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                x22 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
                x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
                goto L_1D7A238;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
                x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
                goto L_1D7A19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            x25 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>.AddStat()));
            L_1D7A19C:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1D7A400;
            }
            if (x20 == 0) {
                x0 = t8;
                goto L_1D7A4E4;
            }
            if (MEM64(x20 + 0x40) == 0) {
                x0 = t8;
                goto L_1D7A4E4;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Fuel Range" /* string literal */, MEM64(x22));
            t9 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t9;
                goto L_1D7A204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t9;
            L_1D7A204:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if (MEM64(x20 + 0x40) == 0) {
                x0 = t10;
                goto L_1D7A4E4;
            }
            if ((t10 & 1) == 0) {
                x21 = &slot("Speed" /* string literal */);
                x8 = MEM64(x20 + 0x40);
                goto L_1D7A28C;
            }
            Pixelfactor.IP.Engine.ProjectileClass.GetMissileMaxSpd(MEM64(x20 + 0x40));
            x21 = &slot("Speed" /* string literal */);
            goto L_1D7A290;
            L_1D7A238:
            if (x21 == 0) goto L_1D7A4E4;
            if (MEM64(x21 + 0x28) == 0) goto L_1D7A4E4;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Effectiveness" /* string literal */, 2, MEM64(x25));
            if (MEM64(x21 + 0x28) == 0) goto L_1D7A4E4;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Range" /* string literal */, MEM64(x22));
            goto L_1D7A4C8;
            L_1D7A28C:
            L_1D7A290:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x21), 1, MEM64(x25));
            if (MEM64(x20 + 0x40) == 0) goto L_1D7A4E4;
            if (MEM8(MEM64(x20 + 0x40) + 0x99) != 0) {
                x8 = MEM64(x20 + 0x40);
                goto L_1D7A2E8;
            }
            if (MEM8(MEM64(x20 + 0x40) + 0x7D) != 0) {
                x8 = MEM64(x20 + 0x40);
                goto L_1D7A2E8;
            }
            if (MEM8(MEM64(x20 + 0x40) + 0x4C) == 0) {
                x8 = MEM64(x20 + 0x40);
                goto L_1D7A2E8;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Impact Damage" /* string literal */, MEM64(x22));
            if (MEM64(x20 + 0x40) == 0) goto L_1D7A4E4;
            x8 = MEM64(x20 + 0x40);
            L_1D7A2E8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x8 + 0x68);
                goto L_1D7A2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x8 + 0x68);
            L_1D7A2FC:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1D7A400;
            }
            if (MEM64(x20 + 0x40) == 0) {
                x0 = t11;
                goto L_1D7A4E4;
            }
            if (MEM64(MEM64(x20 + 0x40) + 0x68) == 0) {
                x0 = t11;
                goto L_1D7A4E4;
            }
            if (MEM8(MEM64(MEM64(x20 + 0x40) + 0x68) + 0x28) == 0) {
                x0 = t11;
                goto L_1D7A400;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Explosive Max Damage" /* string literal */, MEM64(x22));
            if (MEM64(x20 + 0x40) == 0) goto L_1D7A4E4;
            if (MEM64(MEM64(x20 + 0x40) + 0x68) == 0) goto L_1D7A4E4;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Explosive Range" /* string literal */, MEM64(x22));
            if (MEM64(x20 + 0x40) == 0) goto L_1D7A4E4;
            if (MEM64(MEM64(x20 + 0x40) + 0x68) == 0) goto L_1D7A4E4;
            if (MEM64(MEM64(MEM64(x20 + 0x40) + 0x68) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x40) + 0x68) + 0x58);
                goto L_1D7A4E4;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x20 + 0x40) + 0x68) + 0x58));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t12;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ActiveEffectBase>.MoveNext()));
            x26 = &slot("Effect" /* string literal */);
            L_1D7A3C4:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1D7A3F4;
            }
            if (local_18 == 0) {
                x0 = t13;
                goto L_1D7A4E8;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, MEM64(x26), MEM64(local_18 + 0x18));
            goto L_1D7A3C4;
            L_1D7A3F4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1D7A400:
            if (MEM64(this + 0x20) == 0) goto L_1D7A4E4;
            if (MEM64(MEM64(this + 0x20) + 0x58) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0x58);
                goto L_1D7A4E4;
            }
            t14 = UnityEngine.GameObject.GetComponent<object>(MEM64(MEM64(this + 0x20) + 0x58));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t14;
                goto L_1D7A438;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t14;
            L_1D7A438:
            t15 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t15 & 1) == 0) goto L_1D7A4C8;
            if (x20 == 0) {
                x0 = t15;
                goto L_1D7A4E4;
            }
            if (MEM64(x20 + 0x40) == 0) {
                x0 = t15;
                goto L_1D7A4E4;
            }
            if (MEM8(MEM64(x20 + 0x40) + 0x7C) == 0) {
                x1 = "Guidance" /* string literal */;
                goto L_1D7A4B0;
            }
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Guidance" /* string literal */, "Homing" /* string literal */);
            if (MEM64(x20 + 0x40) == 0) goto L_1D7A4E4;
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, "Turn Rate" /* string literal */, 1, MEM64(x25));
            goto L_1D7A4C8;
            L_1D7A4B0:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.AddStat(this, x1, "None" /* string literal */);
            L_1D7A4C8:
            return;
            L_1D7A4E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D7A4E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D7A4F4;
            L_1D7A4F4:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D7A530;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t16) == 0) goto L_1D7A400;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x21 = x0;
            L_1D7A530:
            x22 = 0;
            goto L_1D7A53C;
            L_1D7A53C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 != 0) goto L_1D7A55C;
            _Unwind_Resume(x21);
            L_1D7A55C:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D7A568 Offset: 0x1D7A568
        public void .ctor()
        {
            if ((*(0x3B09D77) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>..ctor()));
                goto L_1D7A59C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>..ctor()));
            *(0x3B09D77) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.StatGeneratorUI<CargoClass>..ctor()));
            L_1D7A59C:
            Pixelfactor.IP.UI.StatGeneratorUI<object>.ctor(this); // tail call
            return;
        }
    }
}
