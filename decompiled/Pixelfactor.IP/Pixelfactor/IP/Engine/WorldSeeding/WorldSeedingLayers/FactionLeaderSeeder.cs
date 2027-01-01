// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1485
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionLeaderSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FFA7E0 Offset: 0x1FFA7E0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3D5) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FFA868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction leaders..." /* string literal */);
            *(0x3B0B3D5) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FFA868:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FFA880;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FFA880:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FFA8B8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction leaders..." /* string literal */);
                goto L_1FFA8A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction leaders..." /* string literal */);
            L_1FFA8A4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FFA8B8:
            if (world == 0) goto L_1FFA9B4;
            if (MEM64(world + 0xE0) == 0) goto L_1FFA9B4;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FFA9B4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FFA908:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FFA984;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1FFA9A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x88);
                goto L_1FFA934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x88);
            L_1FFA934:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FFA908;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x23 + 0x1A0);
                goto L_1FFA95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x23 + 0x1A0);
            L_1FFA95C:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FFA908;
            }
            if (MEM64(x23 + 0x1A0) == 0) {
                x0 = MEM64(x23 + 0x1A0);
                goto L_1FFA9AC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.TryCreateOrPickLeaderIfNone(MEM64(x23 + 0x1A0));
            goto L_1FFA908;
            L_1FFA984:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFA990:
            return;
            L_1FFA9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFA9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_1FFA9B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFA9D8;
            L_1FFA9D8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFAA0C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FFA990;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FFAA0C:
            x20 = 0;
            goto L_1FFAA18;
            L_1FFAA18:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFAA30;
            _Unwind_Resume(x19);
            L_1FFAA30:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFAA3C Offset: 0x1FFAA3C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
