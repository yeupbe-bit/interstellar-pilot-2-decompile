// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2163
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class AutoSpectator : MonoBehaviour
    {
        // ---- Fields ----
        private double lastSwitchTime; // 0x18
        private double maxSwitchTime; // 0x20
        public double MinStateTimeUntilChange; // 0x28

        // ---- Methods ----

        // RVA: 0x2129C40 Offset: 0x2129C40
        private void FindAndSpectateTarget()
        {
            if ((*(0x3B0BDEB) & 1) != 0) {
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2129C90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDEB) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2129C90:
            t1 = Pixelfactor.IP.Engine.Core.AutoSpectator.FindSpectateTransform(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = t1;
                goto L_2129CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            L_2129CB8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = t2;
                goto L_2129CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = t2;
            L_2129CE0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2129D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2129D00:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2129D14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2129D14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2129E88;
            }
            if ((x21 & 1) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2129D8C;
            }
            Pixelfactor.IP.Engine.EngineASX.CameraStartSpectateTransform(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, 1, 0, 1);
            if (MEM8(x22 + 0x7FB) != 0) goto L_2129D58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2129D58:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2129D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2129D6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2129E88;
            }
            Pixelfactor.IP.Engine.EngineASX.OnCameraMoved(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_2129D8C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x0 + 0x2C8);
                goto L_2129DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x0 + 0x2C8);
            L_2129DA4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_2129DFC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2129DC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2129DC8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2129DE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2129DE4:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_2129E0C;
            }
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_2129E38;
            L_2129DFC:
            return;
            L_2129E0C:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x22 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_2129E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x20 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_2129E38:
            if (MEM32(x0 + 0xE0) != 0) goto L_2129E48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_2129E48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2129E88;
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            if (x20 == 0) {
                x0 = t4;
                goto L_2129E88;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(x20, t4); // tail call
            return;
            L_2129E88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2129E8C Offset: 0x2129E8C
        private Transform FindSpectateTransform()
        {
            if ((*(0x3B0BDEC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2129EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDEC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2129EE4:
            t1 = Pixelfactor.IP.Engine.Core.AutoSpectator.FindSpecateTargetUnit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_2129F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_2129F04:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_2129F20;
            if (x19 != 0) goto L_2129FF0;
            x0 = t2;
            goto L_212A014;
            L_2129F20:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2129F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2129F38:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_2129F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_2129F58:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2129F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2129F6C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212A014;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_212A014;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) < 1) goto L_212A004;
            if (MEM32(x0 + 0xE0) != 0) goto L_2129F98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2129F98:
            if (MEM8(x20 + 0x7FB) != 0) goto L_2129FB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x20 + 0x7FB) = 1;
            L_2129FB4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2129FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2129FC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212A014;
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            if (t3 == 0) {
                x0 = t3;
                goto L_212A014;
            }
            x19 = t3;
            L_2129FF0:
            return UnityEngine.Component.get_transform(x19); // tail call
            L_212A004:
            return 0;
            L_212A014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A018 Offset: 0x212A018
        private Unit FindSpecateTargetUnit()
        {
            if ((*(0x3B0BDED) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c__DisplayClass5_0));
                goto L_212A0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c.<FindSpecateTargetUnit>b__5_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c__DisplayClass5_0.<FindSpecateTargetUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c__DisplayClass5_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
            *(0x3B0BDED) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c__DisplayClass5_0));
            L_212A0D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_212A2A0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            if (x0 == 0) goto L_212A2A0;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x14);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = (x0 + 0x10);
                x20 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212A158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = (x0 + 0x10);
            x20 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212A158:
            if (*(0x3B067FB) != 0) goto L_212A178;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212A178:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(typeof(System.Action<Unit>));
                goto L_212A194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Action<Unit>));
            L_212A194:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_212A2A0;
            System.Action<object>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c__DisplayClass5_0.<FindSpecateTargetUnit>b__0()));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x22 = x0;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
                goto L_212A1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x22 = x0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c));
            L_212A1E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_212A248;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_212A204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_212A204:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_212A2A0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Core.AutoSpectator.<>c.<FindSpecateTargetUnit>b__5_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_212A248:
            if (x21 == 0) goto L_212A2A0;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(x21, x22, x20);
            if (MEM64(x19) == 0) {
                x0 = MEM64(x19);
                goto L_212A2A0;
            }
            if (MEM32(MEM64(x19) + 0x28) < 1) goto L_212A288;
            t1 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(MEM64(x19));
            x0 = t1;
            goto L_212A28C;
            L_212A288:
            x0 = 0;
            L_212A28C:
            return x0;
            L_212A2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A2AC Offset: 0x212A2AC
        private float GetSpectateScore(Unit unit)
        {
            if ((*(0x3B0BDEE) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_212A304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BDEE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_212A304:
            t1 = Pixelfactor.IP.Engine.Core.AutoSpectator.get_SpectatingUnit(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_212A320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_212A320:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                f10 = 0;
                f9 = ?;
                x0 = t2;
                goto L_212A37C;
            }
            t3 = Pixelfactor.IP.Engine.Core.AutoSpectator.get_SpectatingUnit(t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f9 = ?;
                x20 = t3;
                goto L_212A360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f9 = ?;
            x20 = t3;
            L_212A360:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(unit, x20);
            f10 = ((t4 & 1) != 0 ? f9 : 0);
            x0 = t4;
            L_212A37C:
            t5 = Pixelfactor.IP.Engine.Core.AutoSpectator.GetSpectateScoreFromUnitType(x0, unit);
            if (unit == 0) goto L_212A440;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = t5;
                x19 = MEM64(unit + 0x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212A3A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = t5;
            x19 = MEM64(unit + 0x20);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212A3A8:
            if (*(0x3B067FB) != 0) goto L_212A3C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_212A3C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212A3DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212A3DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_212A440;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = (f10 + f8);
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_212A400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = (f10 + f8);
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_212A400:
            t6 = UnityEngine.Object.op_Inequality(x19, x20);
            t7 = UnityEngine.Random.get_value();
            return x0;
            L_212A440:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A570 Offset: 0x212A570
        private float GetSpectateScoreFromUnitType(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_212A5F4;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 > 3) {
                x0 = t1;
                goto L_212A5AC;
            }
            if (t1 == 1) {
                x0 = t1;
                x19 = unit;
                goto L_212A5CC;
            }
            if (t1 != 2) {
                x0 = t1;
                goto L_212A5C4;
            }
            x0 = t1;
            goto L_212A5EC;
            L_212A5AC:
            if (x0 == 4) goto L_212A5EC;
            if (x0 == 0x10) goto L_212A5EC;
            L_212A5C4:
            goto L_212A5EC;
            L_212A5CC:
            if (MEM64(unit + 0xE0) == 0) goto L_212A5F4;
            L_212A5EC:
            return x0;
            L_212A5F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A5F8 Offset: 0x212A5F8
        private void Update()
        {
            if ((*(0x3B0BDEF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212A62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BDEF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212A62C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212A640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212A640:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_212A670;
            t1 = Pixelfactor.IP.Engine.Core.AutoSpectator.IsReadyToSwitchUnit(this);
            if ((t1 & 1) == 0) goto L_212A670;
            Pixelfactor.IP.Engine.Core.AutoSpectator.get_SpectatingUnit(t1);
            Pixelfactor.IP.Engine.Core.AutoSpectator.FindAndSpectateTarget(this);
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastSwitchTime = t2;
            L_212A670:
            return;
        }

        // RVA: 0x212A67C Offset: 0x212A67C
        private bool IsReadyToSwitchUnit()
        {
            if ((*(0x3B0BDF0) & 1) != 0) {
                x19 = this;
                goto L_212A6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BDF0) = 1;
            L_212A6AC:
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t1 <= (this.lastSwitchTime + this.maxSwitchTime)) goto L_212A7B0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212A6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212A6DC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_212A6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_212A6FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212A710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212A710:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_212A7CC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_CameraSpectator(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_212A7CC;
            }
            if (MEM64(t2 + 0xF0) <= 0) goto L_212A7B8;
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t3;
                goto L_212A750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t3;
            L_212A750:
            if (MEM8(x21 + 0x7FB) != 0) goto L_212A76C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_212A76C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212A780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212A780:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_212A7CC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_CameraSpectator(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_212A7CC;
            }
            x0 = ((f8 - MEM64(t4 + 0xF0)) > this.MinStateTimeUntilChange ? 1 : 0);
            goto L_212A7BC;
            L_212A7B0:
            x0 = 0;
            goto L_212A7BC;
            L_212A7B8:
            x0 = 1;
            L_212A7BC:
            return x0;
            L_212A7CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A444 Offset: 0x212A444
        public Unit get_SpectatingUnit()
        {
            if ((*(0x3B0BDF1) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_212A480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BDF1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_212A480:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_212A490;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_212A490:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_212A4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_212A4B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x19 = &slot(typeof(UnityEngine.Object));
                goto L_212A4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x19 = &slot(typeof(UnityEngine.Object));
            L_212A4CC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_212A4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_212A4E8:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_212A560;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_212A514;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_212A514:
            if (MEM8(x21 + 0x7FB) != 0) goto L_212A530;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_212A530:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_212A544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_212A544:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_212A56C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_CameraSpectator(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_212A56C;
            }
            x0 = MEM64(t2 + 0xE0);
            L_212A560:
            return x0;
            L_212A56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x212A7D0 Offset: 0x212A7D0
        public void .ctor()
        {
            this.MinStateTimeUntilChange = 0x4014000000000000;
            this.lastSwitchTime = *(0x2B44E90);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
