// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionGenerators
// TypeDefIndex: 1770
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionGenerators
{
    public class BreakdownMissionGenerator : MissionGenerator
    {
        // ---- Fields ----
        public int MinFactionShips; // 0x18
        public BreakdownMissionSpec MissionSpecPrefab; // 0x20

        // ---- Methods ----

        // RVA: 0x2077118 Offset: 0x2077118
        public override MissionManagerMissionType get_MissionType()
        {
            return 3;
        }

        // RVA: 0x2077120 Offset: 0x2077120
        protected override MissionSpec generateMissionSpec(Unit missionLocationUnit, Faction faction, EngineASX engine)
        {
            if ((*(0x3B0B730) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = faction;
                x20 = faction;
                x21 = missionLocationUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = engine;
                goto L_2077198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<BreakdownMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate courier mission for faction: {0}. No breakdown unitClasses found." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot generate courier mission for faction: {0}. Failed to find sector position." /* string literal */);
            *(0x3B0B730) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2077198:
            local_18 = 0;
            local_8 = 0;
            local_10 = 0;
            t1 = Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.GetBreakdownUnitClass(x0, missionLocationUnit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = t1;
                goto L_20771C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = t1;
            L_20771C0:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) {
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2077298;
            }
            if (missionLocationUnit == 0) {
                x0 = t2;
                goto L_2077304;
            }
            t3 = UnityEngine.Component.get_transform(missionLocationUnit);
            t4 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.MissionSpecPrefab, t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_2077304;
            }
            MEM64(t4 + 0x60) = x23;
            IL2CPP_WRITE_BARRIER((t4 + 0x60), x23);
            if (*(0x3B0666F) != 0) {
                x22 = t4;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_207723C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = t4;
            x24 = &slot(typeof(UnityEngine.Debug));
            L_207723C:
            local_8 = 0;
            local_10 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_18 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            t5 = Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.GetBreakdownSectorAndPosition(this, missionLocationUnit, (sp + 8), (sp + 0x10));
            if ((t5 & 1) == 0) goto L_20772A4;
            MEM64(x22 + 0x68) = 0;
            IL2CPP_WRITE_BARRIER((x22 + 0x68), 0);
            MEM32(x22 + 0x78) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64(x22 + 0x70) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            goto L_20772E8;
            L_2077298:
            x8 = &slot("Cannot generate courier mission for faction: {0}. No breakdown unitClasses found." /* string literal */);
            goto L_20772AC;
            L_20772A4:
            x8 = &slot("Cannot generate courier mission for faction: {0}. Failed to find sector position." /* string literal */);
            L_20772AC:
            t6 = System.String.Format(MEM64(x8), faction);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t6;
                goto L_20772D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t6;
            L_20772D4:
            UnityEngine.Debug.LogWarning(x20, this);
            x22 = 0;
            L_20772E8:
            return x22;
            L_2077304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077768 Offset: 0x2077768
        public override bool CanGenerateMission(Unit missionLocationUnit, Faction missionLocationFaction)
        {
            if ((*(0x3B0B731) & 1) != 0) {
                x0 = this;
                x1 = missionLocationUnit;
                x19 = this;
                x2 = missionLocationFaction;
                x20 = missionLocationFaction;
                goto L_20777A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B731) = 1;
            L_20777A4:
            if (missionLocationFaction == 0) goto L_2077810;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(missionLocationFaction + 0x1A0);
                goto L_20777C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(missionLocationFaction + 0x1A0);
            L_20777C4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2077800;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(missionLocationFaction, 1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2077804;
            }
            x0 = (MEM32(t2 + 0x18) > this.MinFactionShips ? 1 : 0);
            goto L_2077804;
            L_2077800:
            x0 = 0;
            L_2077804:
            return x0;
            L_2077810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077450 Offset: 0x2077450
        private bool GetBreakdownSectorAndPosition(Unit missionLocationUnit, out Sector sector, out Vector3 sectorPosition)
        {
            if ((*(0x3B0B732) & 1) != 0) {
                x1 = missionLocationUnit;
                x19 = sectorPosition;
                x2 = sector;
                x20 = sector;
                x21 = missionLocationUnit;
                x3 = sectorPosition;
                goto L_20774F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorFinder.SectorResult, Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorFinder.SectorResult, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c.<GetBreakdownSectorAndPosition>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            *(0x3B0B732) = 1;
            L_20774F0:
            local_0 = 0;
            local_8 = 0;
            if (*(0x3B0666F) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207751C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207751C:
            MEM64(sectorPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(sectorPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_207754C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_207754C:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_207756C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_207756C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2077580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2077580:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) == 0) goto L_2077764;
            if (MEM8(x24 + 0xB16) != 0) {
                x23 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x24);
                goto L_20775C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            x0 = MEM64(x22);
            x23 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x24);
            L_20775C4:
            if (MEM32(x0 + 0xE0) != 0) goto L_20775D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_20775D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2077764;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) == 0) goto L_2077764;
            t1 = Pixelfactor.Maths.RandomIntWithPower(0, x23, 0);
            if (missionLocationUnit == 0) {
                x0 = t1;
                goto L_2077764;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x22 = t1;
                x23 = MEM64(missionLocationUnit + 0x20);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
                goto L_2077638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x22 = t1;
            x23 = MEM64(missionLocationUnit + 0x20);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            L_2077638:
            Pixelfactor.IP.Engine.SectorFinder.FindSectorsWithinJumpDistanceOfSimple(x23, x22, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x22 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_207766C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = MEM64(MEM64(MEM64(x24) + 0xB8));
            L_207766C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20776D4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<SectorFinder.SectorResult, Sector>));
                goto L_2077690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x23 = &slot(typeof(System.Func<SectorFinder.SectorResult, Sector>));
            L_2077690:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2077764;
            System.Func<SectorFinder.SectorResult, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c.<GetBreakdownSectorAndPosition>b__6_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_20776D4:
            t2 = System.Linq.Enumerable.Select<SectorFinder.SectorResult, object>(x22, x23);
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            MEM64(sector) = t3;
            IL2CPP_WRITE_BARRIER(sector, t3);
            t4 = Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.GetRandomBreakdownPositionInSector(x0, missionLocationUnit, MEM64(sector));
            local_0 = t4;
            local_8 = x1;
            if ((t4 & 0xff) == 0) goto L_2077748;
            System.Nullable<Vector3>.get_Value(sp);
            MEM64(sectorPosition) = f0;
            MEM64(sectorPosition + 0x8) = f1;
            MEM32(sectorPosition + 0x8) = f2;
            x0 = 1;
            goto L_207774C;
            L_2077748:
            x0 = 0;
            L_207774C:
            return x0;
            L_2077764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077814 Offset: 0x2077814
        private Nullable<Vector3> GetRandomBreakdownPositionInSector(Unit missionLocationUnit, Sector sector)
        {
            if ((*(0x3B0B733) & 1) != 0) {
                x0 = this;
                x1 = missionLocationUnit;
                x19 = sector;
                x2 = sector;
                x20 = missionLocationUnit;
                goto L_20778A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            *(0x3B0B733) = 1;
            L_20778A4:
            local_0 = 0;
            local_8 = 0;
            if (missionLocationUnit == 0) goto L_2077BC8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(missionLocationUnit + 0x20);
                goto L_20778C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(missionLocationUnit + 0x20);
            L_20778C8:
            t1 = UnityEngine.Object.op_Equality(sector, x22);
            if ((t1 & 1) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = 0x3b07000;
                goto L_20779A0;
            }
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = 0x3b07000;
                goto L_2077918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = 0x3b07000;
            L_2077918:
            if (MEM8(x25 + 0xB16) != 0) goto L_2077934;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_2077934:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2077948;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2077948:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2077BC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2077970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2077970:
            t2 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x20, 4, 0, x4);
            local_10 = t2;
            local_18 = x1;
            goto L_2077B94;
            L_20779A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20779B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20779B0:
            if (MEM8(x25 + 0xB16) != 0) goto L_20779CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x25 + 0xB16) = 1;
            L_20779CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20779E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20779E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2077BC8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2077BC8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2077BC8;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) == 0) goto L_2077BC8;
            f15 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x20);
            f8 = *(0x2B417A0);
            x22 = &slot(typeof(System.Math));
            x24 = 0x3b06000;
            x26 = 0x42480000;
            x27 = &slot(methodof(System.Nullable<Vector3>.get_Value()));
            x28 = 5;
            L_2077A30:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(sector, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                goto L_2077A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            L_2077A5C:
            if (MEM8(x25 + 0xB16) != 0) goto L_2077A70;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0xB16) = x29;
            L_2077A70:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2077A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2077A84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2077BC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_2077AAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x23 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_2077AAC:
            t3 = Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPositionOrNull(sector, x23, 4, 0, x4);
            local_0 = t3;
            local_8 = x1;
            if ((t3 & 0xff) == 0) goto L_2077B60;
            System.Nullable<Vector3>.get_Value(sp);
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM8(x24 + 0x710) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f9 = f0;
                goto L_2077B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0x710) = x29;
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f9 = f0;
            L_2077B24:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f12 = (f9 - f12);
                f9 = (f11 - f14);
                goto L_2077B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = (f10 - f13);
            f12 = (f9 - f12);
            f9 = (f11 - f14);
            L_2077B40:
            if (sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))) > f15) goto L_2077B70;
            L_2077B60:
            if (sqrt(((f9 * f9) + ((f12 * f12) + (f10 * f10)))) != f15) {
                x28 = (x28 - 1);
                goto L_2077A30;
            }
            local_10 = 0;
            local_18 = 0;
            goto L_2077B94;
            L_2077B70:
            t5 = System.Nullable<Vector3>.get_Value(sp);
            local_10 = 0;
            local_18 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x10), methodof(System.Nullable<Vector3>..ctor()));
            L_2077B94:
            return 0;
            L_2077BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077308 Offset: 0x2077308
        private UnitClass GetBreakdownUnitClass(Unit destination)
        {
            if ((*(0x3B0B734) & 1) != 0) {
                x0 = this;
                x1 = destination;
                x19 = destination;
                goto L_2077368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c.<GetBreakdownUnitClass>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            *(0x3B0B734) = 1;
            L_2077368:
            if (destination == 0) goto L_207744C;
            if (MEM64(destination + 0xA8) == 0) {
                x0 = MEM64(destination + 0xA8);
                goto L_207744C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(MEM64(destination + 0xA8), 1);
            if (t1 == 0) {
                x0 = t1;
                goto L_207743C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c);
                x19 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
                goto L_20773A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c);
            x19 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c));
            L_20773A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207740C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Unit, bool>));
                goto L_20773C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Unit, bool>));
            L_20773C8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_207744C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.MissionGenerators.BreakdownMissionGenerator.<>c.<GetBreakdownUnitClass>b__8_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_207740C:
            t2 = System.Linq.Enumerable.Where<object>(x19, x20);
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_207744C;
            }
            x0 = MEM64(t3 + 0xE0);
            L_207743C:
            return x0;
            L_207744C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2077BCC Offset: 0x2077BCC
        public void .ctor()
        {
            this.MinFactionShips = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
