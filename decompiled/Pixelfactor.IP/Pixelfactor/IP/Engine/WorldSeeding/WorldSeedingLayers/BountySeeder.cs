// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1444
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class BountySeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x1FEAD7C Offset: 0x1FEAD7C
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B384) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEAE00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction bounties..." /* string literal */);
            *(0x3B0B384) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEAE00:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEAE18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEAE18:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEAE50;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction bounties..." /* string literal */);
                goto L_1FEAE3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction bounties..." /* string literal */);
            L_1FEAE3C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEAE50:
            if (world == 0) goto L_1FEAF40;
            if (MEM64(world + 0xE0) == 0) goto L_1FEAF40;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FEAF40;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            f8 = *(0x2B421D8);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_1FEAEA0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FEAF0C;
            }
            if (world == 0) {
                x0 = t3;
                goto L_1FEAF34;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(world);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FEAEA0;
            }
            if (MEM64(world + 0x110) == 0) {
                x0 = t4;
                goto L_1FEAF38;
            }
            if (MEM64(world + 0x68) == 0) {
                x0 = t4;
                goto L_1FEAF3C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(world);
            Pixelfactor.IP.Engine.Factions.Bounty.FactionBountySeeder.Seed(world, 0);
            goto L_1FEAEA0;
            L_1FEAF0C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FEAF18:
            return;
            L_1FEAF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEAF38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEAF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FEAF40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FEAF5C;
            L_1FEAF5C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FEAF98;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1FEAF18;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            L_1FEAF98:
            x20 = 0;
            goto L_1FEAFA4;
            L_1FEAFA4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FEAFC4;
            _Unwind_Resume(x19);
            L_1FEAFC4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FEAFD0 Offset: 0x1FEAFD0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
