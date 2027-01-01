// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
// TypeDefIndex: 1520
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Tooling
{
    public class NpcsAutoPilotShips : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x20072B0 Offset: 0x20072B0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B42E) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2007390;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Npcs taking control of ships..." /* string literal */);
            *(0x3B0B42E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2007390:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20073B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20073B0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20073F0;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Npcs taking control of ships..." /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20073DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Npcs taking control of ships..." /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20073DC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_20073F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2007400;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2007400:
            if (*(0x3B067FB) != 0) goto L_2007420;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2007420:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2007434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2007434:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2007668;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2007668;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.List<Person>.get_Item()));
            L_20074A4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200760C;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_200765C;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t4 == 0) {
                x0 = t4;
                goto L_20074A4;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20074E8:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2007580;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_20075A8;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t6;
                goto L_20075B0;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = MEM64(MEM64(x20 + 0x88) + 0x140);
                goto L_200751C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = MEM64(MEM64(x20 + 0x88) + 0x140);
            L_200751C:
            t7 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20074E8;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t7;
                goto L_20075B8;
            }
            if (MEM8(MEM64(x20 + 0xE0) + 0xA7) == 0) {
                x0 = t7;
                goto L_20074E8;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t7;
                goto L_20075C0;
            }
            if (MEM64(MEM64(x20 + 0x88) + 0xE0) == 0) {
                x0 = t7;
                goto L_20075C8;
            }
            if (MEM32(MEM64(MEM64(x20 + 0x88) + 0xE0) + 0x18) < 1) {
                x0 = t7;
                goto L_20074E8;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(x20 + 0x88) + 0xE0), 0);
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(x20 + 0x88), t8);
            goto L_20074E8;
            L_2007580:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x20 = 0;
                goto L_2007660;
            }
            if (3 == 3) {
                x20 = 0;
                goto L_20074A4;
            }
            if (3 == 0) {
                x20 = 0;
                goto L_20074A4;
            }
            goto L_200760C;
            L_20075A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200765C;
            L_20075B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200765C;
            L_20075B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200765C;
            L_20075C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200765C;
            L_20075C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200765C;
            L_200760C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2007618:
            return;
            L_200765C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2007660:
            il2cpp_helper_0xAF5570(x20);
            L_2007668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200768C;
            L_200768C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20076C0;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_2007618;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_20076C0:
            x20 = 0;
            goto L_20076CC;
            L_20076CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_20076E4;
            _Unwind_Resume(x19);
            L_20076E4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20076F0 Offset: 0x20076F0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
