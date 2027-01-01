// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
// TypeDefIndex: 1541
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntel
{
    public class FactionStaticIntelSeederSpecificFactions : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> UnitExclusions; // 0x18
        public FactionIntelSeederSettings FactionIntelSeederSettings; // 0x20
        public List<Faction> SpecificFactions; // 0x28
        public float IntelMultiplier; // 0x30

        // ---- Methods ----

        // RVA: 0x200BDDC Offset: 0x200BDDC
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B44C) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_200BE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
            *(0x3B0B44C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_200BE68:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_200BE80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_200BE80:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200BEB8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
                goto L_200BEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
            L_200BEA4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200BEB8:
            if (world == 0) goto L_200C028;
            if (MEM64(world + 0x70) == 0) goto L_200C028;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200C028;
            this.FactionIntelSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0));
            if (MEM64((this + 0x20) + 0x8) == 0) {
                x0 = MEM64((this + 0x20) + 0x8);
                goto L_200C028;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64((this + 0x20) + 0x8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_200BF24:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_200BFF8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = (this + 0x20);
                goto L_200BF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = (this + 0x20);
            L_200BF48:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_200BF24;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_200C01C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x1A0);
                goto L_200BF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x1A0);
            L_200BF74:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_200BF24;
            }
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = MEM64(x20 + 0x1A0);
                goto L_200C020;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(x20 + 0x1A0));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                goto L_200BFAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            L_200BFAC:
            t7 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t7 & 1) == 0) goto L_200BFCC;
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(x20);
            L_200BFCC:
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = MEM64(x20 + 0x1A0);
                goto L_200C024;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(x20 + 0x1A0));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionStaticIntel(x20, t8, this.FactionIntelSeederSettings, this.UnitExclusions, 0);
            goto L_200BF24;
            L_200BFF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_200C004:
            return;
            L_200C01C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200C020:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200C024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200C028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200C05C;
            L_200C05C:
            if (x1 != 1) {
                x19 = x0;
                goto L_200C090;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_200C004;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_200C090:
            x20 = 0;
            goto L_200C09C;
            L_200C09C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_200C0B4;
            _Unwind_Resume(x19);
            L_200C0B4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200C0C0 Offset: 0x200C0C0
        public void .ctor()
        {
            if ((*(0x3B0B44D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_200C100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0B44D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_200C100:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_200C14C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.SpecificFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.IntelMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_200C14C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
