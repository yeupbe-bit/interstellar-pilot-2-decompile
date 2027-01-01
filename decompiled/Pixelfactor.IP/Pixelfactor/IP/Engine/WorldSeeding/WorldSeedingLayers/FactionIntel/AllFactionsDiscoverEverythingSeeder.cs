// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
// TypeDefIndex: 1539
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
{
    public class AllFactionsDiscoverEverythingSeeder : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x200B804 Offset: 0x200B804
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B448) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200B894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction full intel" /* string literal */);
            *(0x3B0B448) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200B894:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200B8AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200B8AC:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200B8EC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding faction full intel" /* string literal */);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200B8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding faction full intel" /* string literal */);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200B8D8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_200B8EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200B8FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200B8FC:
            if (*(0x3B067FB) != 0) goto L_200B91C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_200B91C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_200B930;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_200B930:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200BA08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_200BA08;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_200B980:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200B9E0;
            }
            if (0x3b06000 == 0) {
                x0 = t3;
                goto L_200BA00;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = 0x3b06000;
                x20 = *(0x3B060A0);
                goto L_200B9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = 0x3b06000;
            x20 = *(0x3B060A0);
            L_200B9AC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_200B980;
            }
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = MEM64(x19 + 0xA0);
                goto L_200BA04;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverEverything(MEM64(x19 + 0xA0));
            Pixelfactor.IP.Engine.Factions.Faction.InvalidateTraderTargets(x19);
            goto L_200B980;
            L_200B9E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_200B9EC:
            return;
            L_200BA00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200BA04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200BA08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200BA24;
            L_200BA24:
            if (x1 != 1) {
                x19 = x0;
                goto L_200BA58;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_200B9EC;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_200BA58:
            x20 = 0;
            goto L_200BA64;
            L_200BA64:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_200BA7C;
            _Unwind_Resume(x19);
            L_200BA7C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200BA88 Offset: 0x200BA88
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
