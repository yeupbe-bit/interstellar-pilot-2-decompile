// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits
// TypeDefIndex: 1550
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits
{
    public class BanditSprinklerSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public BanditSprinklerSeederSettings BanditSprinklerSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x200E7C0 Offset: 0x200E7C0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B459) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                goto L_200E894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c.<SeedLayer>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding stations..." /* string literal */);
            *(0x3B0B459) = 1;
            L_200E894:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (world == 0) goto L_200EC1C;
            if (MEM64(world + 0x70) == 0) goto L_200EC1C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200EC1C;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_200EC1C;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x19) == 0) goto L_200EBD4;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_200E8D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_200E8D8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_200E910;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding stations..." /* string literal */);
                goto L_200E8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding stations..." /* string literal */);
            L_200E8FC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_200E910:
            if (MEM64(world + 0x70) == 0) goto L_200EC1C;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_200EC1C;
            this.BanditSprinklerSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xF0);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xF0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = (this + 0x18);
                goto L_200E94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = (this + 0x18);
            L_200E94C:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_200E96C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_200E96C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200E980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200E980:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200EC1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c);
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
                goto L_200E9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c);
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c));
            L_200E9AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_200EA14;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<UnitClass, bool>));
                goto L_200E9D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x26);
            x23 = &slot(typeof(System.Func<UnitClass, bool>));
            L_200E9D0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) {
                x24 = MEM64(MEM64(x0 + 0xB8));
                goto L_200EC1C;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c.<SeedLayer>b__1_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_200EA14:
            t2 = System.Linq.Enumerable.Where<object>(x22, x23);
            t3 = System.Linq.Enumerable.ToList<object>(t2);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = t3;
                x24 = &slot(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
                goto L_200EA54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = t3;
            x24 = &slot(methodof(System.Linq.Enumerable.ToList<UnitClass>()));
            L_200EA54:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200EA70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_200EA70:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200EA84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200EA84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200EC1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_200EC1C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_20 = local_8;
            local_30 = local_18;
            f10 = *(0x2B437D0);
            f11 = 0;
            f8 = ?;
            f9 = ?;
            x0 = t4;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = 1;
            L_200EAE4:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_200EBC8;
            }
            if (MEM64(x21) == 0) {
                x0 = t5;
                goto L_200EC0C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f12 = MEM32(MEM64(x21) + 0x40);
                f13 = MEM32(MEM64(x21) + 0x44);
                goto L_200EB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f12 = MEM32(MEM64(x21) + 0x40);
            f13 = MEM32(MEM64(x21) + 0x44);
            L_200EB14:
            if (MEM8(x25 + 0x7FB) != 0) goto L_200EB28;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7FB) = x27;
            L_200EB28:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_200EB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_200EB3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_200EC10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_200EC04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_200EC08;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_200EC00;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xA8) == 0) goto L_200EC14;
            if (x23 == 0) goto L_200EC18;
            t6 = UnityEngine.Random.get_value();
            if (t6 >= 0) goto L_200EAE4;
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.SeedInSector(this, x23, x22);
            goto L_200EAE4;
            L_200EBC8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_200EBD4:
            return;
            L_200EC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_200EC1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_200EC4C;
            L_200EC4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_200EC80;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_200EBD4;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_200EC80:
            x20 = 0;
            goto L_200EC8C;
            L_200EC8C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_200ECA4;
            _Unwind_Resume(x19);
            L_200ECA4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x200ECB0 Offset: 0x200ECB0
        public void SeedInSector(Sector sector, IEnumerable<UnitClass> possibleShipClasses)
        {
            if ((*(0x3B0B45A) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x2 = possibleShipClasses;
                x20 = sector;
                x21 = this;
                x28 = possibleShipClasses;
                goto L_200EDA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c__DisplayClass2_0.<SeedInSector>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c__DisplayClass2_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" Bandits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Bandits" /* string literal */);
            *(0x3B0B45A) = 1;
            L_200EDA4:
            local_40 = 0;
            local_48 = 0;
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(MEM64(this.BanditSprinklerSeederSettings + 0x20));
            if (sector == 0) {
                x0 = t1;
                goto L_200F370;
            }
            t2 = System.String.Concat(MEM64(sector + 0xB0), " Bandits" /* string literal */);
            if (t1 == 0) {
                x0 = t2;
                goto L_200F370;
            }
            MEM64(t1 + 0x1C0) = t2;
            IL2CPP_WRITE_BARRIER((t1 + 0x1c0), t2);
            MEM64(t1 + 0x1E8) = "Bandits" /* string literal */;
            IL2CPP_WRITE_BARRIER((t1 + 0x1e8), "Bandits" /* string literal */);
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(t1, sector);
            if (MEM64(t1 + 0x1A0) == 0) {
                x0 = MEM64(t1 + 0x1A0);
                goto L_200F370;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AssignStrategyIfNull(MEM64(t1 + 0x1A0));
            if (MEM64(t1 + 0x1A0) == 0) goto L_200F370;
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            if (MEM64(MEM64(t1 + 0x1A0) + 0xE0) == 0) goto L_200F370;
            MEM8(MEM64(MEM64(t1 + 0x1A0) + 0xE0) + 0x4C) = MEM8(this.BanditSprinklerSeederSettings + 0x50);
            t3 = Pixelfactor.Maths.RandomIntWithPower(MEM32(this.BanditSprinklerSeederSettings + 0x34), MEM32(this.BanditSprinklerSeederSettings + 0x38), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = t1;
                x23 = t3;
                goto L_200EE78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = t1;
            x23 = t3;
            L_200EE78:
            if (*(0x3B067FB) != 0) goto L_200EE98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_200EE98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_200EEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_200EEAC:
            t4 = Pixelfactor.IP.Engine.EngineExtensions.GetNearestBountyBoardToSector(MEM64(MEM64(x0 + 0xB8) + 0x10), sector);
            local_18 = t4;
            if (x23 < 1) goto L_200F340;
            f8 = *(0x2ADDF9C);
            f9 = *(0x2B4232C);
            x19 = 1;
            x24 = 0x3b07000;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_200EEF0:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c__DisplayClass2_0));
            if (x0 == 0) goto L_200F370;
            System.Object.ctor(x0);
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            UnityEngine.Random.Range(0, x1);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x26 = x0;
                goto L_200EF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x26 = x0;
            L_200EF34:
            if (MEM8(x24 + 0xB16) != 0) goto L_200EF48;
            IL2CPP_RUNTIME_CLASS_INIT(x25);
            MEM8(x24 + 0xB16) = x19;
            L_200EF48:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_200EF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_200EF5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200F370;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_200F370;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_200F370;
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            local_40 = 0;
            local_48 = 0;
            x27 = 3;
            L_200EF88:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionOutsideGateDistance(sector, 0);
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f0;
                f15 = f1;
                goto L_200EFCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f0;
            f15 = f1;
            L_200EFCC:
            if (MEM8(x24 + 0xB16) != 0) goto L_200EFE0;
            IL2CPP_RUNTIME_CLASS_INIT(x25);
            MEM8(x24 + 0xB16) = x19;
            L_200EFE0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_200EFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_200EFF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_200F370;
            t5 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC));
            t6 = UnityEngine.Physics.CheckSphere(t5, 2, 0, x3);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_200F038;
            }
            if (x23 != 1) {
                x27 = (x27 - 1);
                goto L_200EF88;
            }
            x0 = t6;
            goto L_200F058;
            L_200F038:
            System.Nullable<Vector3>.ctor((sp + 0x40), methodof(System.Nullable<Vector3>..ctor()));
            L_200F058:
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            t7 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            MEM32(x26 + 0x10) = t7;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_200F370;
            System.Func<object, bool>.ctor(x0, x26, methodof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.<>c__DisplayClass2_0.<SeedInSector>b__0()));
            t8 = System.Linq.Enumerable.Where<object>(possibleShipClasses, x0);
            t9 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t8);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x26 = t9;
                goto L_200F0EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x26 = t9;
            L_200F0EC:
            t10 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t10 & 1) == 0) goto L_200F334;
            if (0 == 0) goto L_200F334;
            t11 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.Bandits.BanditSprinklerSeeder.SprinkleAtPosition(t10, sector, x22, 0, 0);
            t12 = UnityEngine.Random.get_value();
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            if (t12 >= 0) goto L_200F334;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x26 = t11;
                goto L_200F154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x26 = t11;
            L_200F154:
            t13 = UnityEngine.Object.op_Inequality(t4, 0);
            if ((t13 & 1) == 0) goto L_200F334;
            if (t4 == 0) {
                x0 = t13;
                goto L_200F370;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x27 = MEM64(t4 + 0x20);
                goto L_200F18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x27 = MEM64(t4 + 0x20);
            L_200F18C:
            t14 = UnityEngine.Object.op_Inequality(x27, x22);
            if ((t14 & 1) == 0) goto L_200F334;
            if (MEM64(t4 + 0x20) == 0) {
                x0 = t14;
                goto L_200F370;
            }
            if (MEM32(MEM64(t4 + 0x20) + 0x1B4) == 0x40) goto L_200F334;
            local_10 = possibleShipClasses;
            t15 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountySeeder.GetBountyValueToPlaceOnUnit(x26);
            local_c = t15;
            t16 = UnityEngine.Random.Range(0, x1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f10 = (-((int)(t16)));
                x28 = MEM64(x27 + 0x20);
                goto L_200F208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f10 = (-((int)(t16)));
            x28 = MEM64(x27 + 0x20);
            L_200F208:
            t17 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x26);
            t18 = Pixelfactor.IP.Engine.BountyHelper.AddBountyWithRounding(x28, x27, t17, 0, 0, x5);
            if (t18 == 0) goto L_200F334;
            MEM64(t18 + 0x28) = sector;
            IL2CPP_WRITE_BARRIER((t18 + 0x28), sector);
            t19 = UnityEngine.Random.get_value();
            if (this.BanditSprinklerSeederSettings == 0) goto L_200F370;
            if (t19 >= 0) goto L_200F334;
            if (x26 == 0) goto L_200F370;
            t20 = UnityEngine.Component.get_transform(x26);
            if (t20 == 0) {
                x0 = t20;
                goto L_200F370;
            }
            UnityEngine.Transform.get_localPosition(t20);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t21 = UnityEngine.Random.Range(0, x1);
            local_30 = 0;
            local_38 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x30), methodof(System.Nullable<Vector3>..ctor()));
            MEM64(t18 + 0x30) = 0;
            t22 = UnityEngine.Random.Range(0, x1);
            local_20 = 0;
            local_28 = 0;
            System.Nullable<double>.ctor((sp + 0x20), methodof(System.Nullable<double>..ctor()));
            MEM64(t18 + 0x48) = 0;
            L_200F334:
            if (x29 != x23) goto L_200EEF0;
            L_200F340:
            return;
            L_200F370:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200F37C Offset: 0x200F37C
        private Unit SprinkleAtPosition(Sector sector, Faction faction, Nullable<Vector3> position, UnitClass shipClass)
        {
            local_0 = position;
            local_8 = shipClass;
            if ((*(0x3B0B45B) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = faction;
                x20 = x5;
                x21 = faction;
                x3 = position;
                x4 = shipClass;
                goto L_200F3D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B45B) = 1;
            x20 = x5;
            L_200F3D0:
            if (x20 == 0) goto L_200F53C;
            System.Nullable<Vector3>.get_Value(sp);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = MEM64(x20 + 0xC8);
                x23 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
                goto L_200F410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = MEM64(x20 + 0xC8);
            x23 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            L_200F410:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x20, sector, 1, 0, 0, x5);
            if (t1 == 0) {
                x0 = t1;
                goto L_200F53C;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            t3 = Pixelfactor.IP.Geometry.RandomYRotation();
            if (t2 == 0) {
                x0 = t3;
                goto L_200F53C;
            }
            UnityEngine.Transform.set_localRotation(t2, 0);
            if (faction == 0) goto L_200F53C;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_200F53C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CreateFleetAndNpcForUnit(MEM64(faction + 0x1A0), t1);
            if (t4 == 0) {
                x0 = t4;
                goto L_200F53C;
            }
            MEM32(t4 + 0x40) = 1;
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) {
                x20 = t1;
                x22 = t4;
                goto L_200F4E4;
            }
            System.Nullable<Vector3>.get_Value(sp);
            t6 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(sector, 0);
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = t6;
                goto L_200F53C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.OrderFleetToProtectSectorTarget(MEM64(faction + 0x1A0), t4, t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_200F53C;
            }
            MEM32(t7 + 0x30) = 0;
            MEM8(t7 + 0x28) = 0;
            x0 = t7;
            x20 = t1;
            x22 = t4;
            L_200F4E4:
            if (MEM64(x22 + 0xC8) == 0) goto L_200F53C;
            MEM64(MEM64(x22 + 0xC8) + 0x24) = *(0x2B437F8);
            MEM8(x22 + 0xB8) = 1;
            System.Nullable<Vector3>.get_Value(sp);
            Pixelfactor.IP.Engine.Fleet.SetHomeBaseToSectorPosition(x22, sector, 0);
            return x20;
            L_200F53C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200F540 Offset: 0x200F540
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
