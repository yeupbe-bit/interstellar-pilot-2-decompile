// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
// TypeDefIndex: 1540
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
{
    public class FactionIntelSeederSpecificFactions : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> Exclusions; // 0x18
        public List<Faction> Factions; // 0x20
        public float IntelMultiplier; // 0x28

        // ---- Methods ----

        // RVA: 0x200BA90 Offset: 0x200BA90
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B449) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200BAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of other units" /* string literal */);
            *(0x3B0B449) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200BAD8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200BAE8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200BAE8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) goto L_200BB20;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of other units" /* string literal */);
                goto L_200BB0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of other units" /* string literal */);
            L_200BB0C:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200BB20:
        }

        // RVA: 0x200BB38 Offset: 0x200BB38
        private void SeedFactionIntel(WorldBase world)
        {
            if ((*(0x3B0B44A) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                goto L_200BBA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B44A) = 1;
            L_200BBA4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.Factions == 0) {
                x0 = this.Factions;
                goto L_200BC90;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Factions);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_200BBF0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_200BC68;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = 0x3b0b000;
                goto L_200BC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = 0x3b0b000;
            L_200BC14:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200BBF0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_200BC8C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x1A0);
                goto L_200BC40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x21 + 0x1A0);
            L_200BC40:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_200BBF0;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel.FactionIntelSeederSpecificFactions.SeedFactionIntel(this, world, x21);
            goto L_200BBF0;
            L_200BC68:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_200BC74:
            return;
            L_200BC8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200BC90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200BCAC;
            L_200BCAC:
            if (x1 != 1) {
                x19 = x0;
                goto L_200BCE0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_200BC74;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_200BCE0:
            x20 = 0;
            goto L_200BCEC;
            L_200BCEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_200BD04;
            _Unwind_Resume(x19);
            L_200BD04:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200BD10 Offset: 0x200BD10
        private void SeedFactionIntel(WorldBase world, Faction faction)
        {
            if ((*(0x3B0B44B) & 1) != 0) {
                x1 = world;
                x19 = faction;
                x2 = faction;
                x20 = this;
                x21 = world;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_200BD50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0B44B) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_200BD50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_200BD60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_200BD60:
            Pixelfactor.IP.Engine.FactionExtensions.DiscoverOwnUnits(faction);
            if (faction == 0) goto L_200BDC8;
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(faction);
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_200BDC8;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(faction + 0x1A0));
            if (world == 0) {
                x0 = t1;
                goto L_200BDC8;
            }
            if (MEM64(world + 0x70) == 0) {
                x0 = t1;
                goto L_200BDC8;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t1;
                goto L_200BDC8;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionUnitIntel(faction, t1, MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0), this.Exclusions, 0); // tail call
            return;
            L_200BDC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200BDCC Offset: 0x200BDCC
        public void .ctor()
        {
            this.IntelMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
