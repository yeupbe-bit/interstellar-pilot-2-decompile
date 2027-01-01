// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1164
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoRepairUnit : MonoBehaviour
    {
        // ---- Fields ----
        private Unit unit; // 0x18
        private float nextCheckRequiresRepair; // 0x20
        private bool requiresRepair; // 0x24

        // ---- Methods ----

        // RVA: 0x1F36FE0 Offset: 0x1F36FE0
        public void Init(Unit unit)
        {
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x18), unit); // tail call
            return;
        }

        // RVA: 0x1F36FE8 Offset: 0x1F36FE8
        public void Tick(float elapsedTime)
        {
            if (this.requiresRepair == 0) {
                x1 = elapsedTime;
                x19 = this;
                goto L_1F37004;
            }
            Pixelfactor.IP.Engine.AutoRepairUnit.AutoRepair(this, elapsedTime); // tail call
            return;
            L_1F37004:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextCheckRequiresRepair) goto L_1F37078;
            if (this.unit == 0) goto L_1F37080;
            if (MEM64(this.unit + 0x90) == 0) goto L_1F37080;
            if (MEM32(MEM64(this.unit + 0x90) + 0x3C) <= 0) {
                x8 = this.unit;
                goto L_1F37050;
            }
            if ((MEM32(MEM64(this.unit + 0x90) + 0x38) / MEM32(MEM64(this.unit + 0x90) + 0x3C)) >= 0) {
                x8 = this.unit;
                goto L_1F37050;
            }
            x8 = 1;
            goto L_1F37060;
            L_1F37050:
            t2 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.AnyComponentDamaged(MEM64(x8 + 0x88));
            x8 = (t2 & 1);
            L_1F37060:
            this.requiresRepair = x8;
            t3 = UnityEngine.Time.get_time();
            this.nextCheckRequiresRepair = (t3 + ?);
            L_1F37078:
            return;
            L_1F37080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F37084 Offset: 0x1F37084
        private void AutoRepair(float deltaTime)
        {
            if ((*(0x3B0AC92) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = deltaTime;
                x19 = this;
                goto L_1F370F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            *(0x3B0AC92) = 1;
            f8 = f0;
            L_1F370F4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.unit == 0) goto L_1F372E0;
            if (MEM64(this.unit + 0x90) == 0) goto L_1F372E0;
            if (MEM32(MEM64(this.unit + 0x90) + 0x38) >= 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = 0x3b07000;
                x8 = this.unit;
                goto L_1F371A4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f9 = MEM32(MEM64(this.unit + 0x90) + 0x38);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x21 = MEM64(this.unit + 0x90);
                x22 = 0x3b07000;
                goto L_1F37134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f9 = MEM32(MEM64(this.unit + 0x90) + 0x38);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = MEM64(this.unit + 0x90);
            x22 = 0x3b07000;
            L_1F37134:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F37150;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F37150:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F37164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F37164:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F372E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F372E0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x80) == 0) goto L_1F372E0;
            MEM32(x21 + 0x38) = (f9 + (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x80) + 0x18) * f8));
            if (f9 <= MEM32(x21 + 0x3C)) goto L_1F372C0;
            MEM32(x21 + 0x38) = MEM32(x21 + 0x3C);
            goto L_1F372C0;
            L_1F371A4:
            if (MEM64(x8 + 0x88) == 0) goto L_1F372E0;
            if (MEM64(MEM64(x8 + 0x88) + 0x190) == 0) goto L_1F372BC;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F371C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F371C4:
            if (MEM8(x22 + 0xB16) != 0) goto L_1F371E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_1F371E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F371F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F371F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F372E0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F372E0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x80) == 0) goto L_1F372E0;
            if (this.unit == 0) goto L_1F372E0;
            if (MEM64(this.unit + 0x88) == 0) goto L_1F372E0;
            if (MEM64(MEM64(this.unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(this.unit + 0x88) + 0x190);
                goto L_1F372E0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.unit + 0x88) + 0x190));
            f8 = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x80) + 0x1C) * f8);
            f9 = ?;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            x24 = 0;
            L_1F3725C:
            x22 = x24;
            L_1F37260:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F372A8;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_1F372DC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(x20);
            if (t3 >= 0) goto L_1F37260;
            Pixelfactor.IP.Engine.UnitComponents.ComponentBase.set_HealthPoints(x20, 0);
            x24 = 1;
            goto L_1F3725C;
            L_1F372A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F372B4:
            if ((x22 & 0xff) != 0) goto L_1F372C0;
            L_1F372BC:
            this.requiresRepair = 0;
            L_1F372C0:
            return;
            L_1F372DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F372E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F372F0;
            L_1F372F0:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F3732C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F372B4;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1F3732C:
            x21 = 0;
            goto L_1F37338;
            L_1F37338:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F37358;
            _Unwind_Resume(x20);
            L_1F37358:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F37390 Offset: 0x1F37390
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
