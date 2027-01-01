// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1480
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionFullIntelSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public List<Faction> Factions; // 0x18
        public bool StaticOnly; // 0x20

        // ---- Methods ----

        // RVA: 0x1FF9D84 Offset: 0x1FF9D84
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3CA) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x21 = 0x3b0b000;
                goto L_1FF9E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding full intel" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Null faction in full intel seeder" /* string literal */);
            *(0x3B0B3CA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x21 = 0x3b0b000;
            L_1FF9E24:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF9E3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF9E3C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_1FF9E74;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot("Seeding full intel" /* string literal */);
                goto L_1FF9E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot("Seeding full intel" /* string literal */);
            L_1FF9E60:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x20), this, 1);
            L_1FF9E74:
            if (this.Factions == 0) {
                x0 = this.Factions;
                goto L_1FF9FCC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.Factions);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(typeof(UnityEngine.Debug));
            x25 = &slot("Null faction in full intel seeder" /* string literal */);
            L_1FF9EC8:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF9F90;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FF9EEC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FF9EEC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1FF9F48;
            if (this.StaticOnly == 0) {
                x0 = t4;
                goto L_1FF9F6C;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1FF9FB8;
            }
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1FF9FC0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllSectors(MEM64(x20 + 0xA0));
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1FF9FB4;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterAllWormholes(MEM64(x20 + 0xA0), 1);
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1FF9FBC;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverAllUnits(MEM64(x20 + 0xA0), 1);
            goto L_1FF9F80;
            L_1FF9F48:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FF9F58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FF9F58:
            UnityEngine.Debug.LogWarning(MEM64(x25), this);
            goto L_1FF9EC8;
            L_1FF9F6C:
            if (x20 == 0) goto L_1FF9FC4;
            if (MEM64(x20 + 0xA0) == 0) {
                x0 = MEM64(x20 + 0xA0);
                goto L_1FF9FC8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverEverything(MEM64(x20 + 0xA0));
            L_1FF9F80:
            Pixelfactor.IP.Engine.Factions.Faction.OnIntelDatabaseChanged(x20);
            goto L_1FF9EC8;
            L_1FF9F90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF9F9C:
            return;
            L_1FF9FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF9FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFA008;
            L_1FFA008:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFA03C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1FF9F9C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FFA03C:
            x20 = 0;
            goto L_1FFA048;
            L_1FFA048:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFA060;
            _Unwind_Resume(x19);
            L_1FFA060:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFA06C Offset: 0x1FFA06C
        public void .ctor()
        {
            if ((*(0x3B0B3CB) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_1FFA0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0B3CB) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_1FFA0AC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFA0F0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Factions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFA0F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
