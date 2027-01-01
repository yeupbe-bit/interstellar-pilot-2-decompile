// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2017
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FleetHomeBaseFinder
    {
        // ---- Fields ----
        private static FleetHomeBaseFinder.FleetHomeBaseSearchOperation unitSearchOperation; // 0x0

        // ---- Methods ----

        // RVA: 0x21075A8 Offset: 0x21075A8
        private static void .cctor()
        {
            if ((*(0x3B0BCA0) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder.FleetHomeBaseSearchOperation));
                goto L_21075E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder.FleetHomeBaseSearchOperation));
            *(0x3B0BCA0) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder.FleetHomeBaseSearchOperation));
            L_21075E4:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2107630;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ctor(x0);
            MEM8(x0 + 0xA0) = 1;
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder) + 0xB8), x0); // tail call
            return;
            L_2107630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210763C Offset: 0x210763C
        public static SectorTarget FindBestHomeBaseForNpcFleetSlow(Fleet fleet, Sector startSector, int maxJumpDistanceFromStartSector = 8)
        {
            if ((*(0x3B0BCA1) & 1) != 0) {
                x1 = startSector;
                x19 = startSector;
                x2 = maxJumpDistanceFromStartSector;
                x20 = fleet;
                x21 = maxJumpDistanceFromStartSector;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21076CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Start sector is required" /* string literal */);
            *(0x3B0BCA1) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21076CC:
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21076E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21076E0:
            t1 = UnityEngine.Object.op_Equality(startSector, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2107728;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Start sector is required" /* string literal */);
                goto L_2107714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Start sector is required" /* string literal */);
            L_2107714:
            UnityEngine.Debug.LogError(MEM64(x19));
            x0 = 0;
            goto L_2107ABC;
            L_2107728:
            if (fleet == 0) goto L_2107AE0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (maxJumpDistanceFromStartSector >= 0 ? maxJumpDistanceFromStartSector : 8);
                x22 = MEM64(fleet + 0x148);
                goto L_210774C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (maxJumpDistanceFromStartSector >= 0 ? maxJumpDistanceFromStartSector : 8);
            x22 = MEM64(fleet + 0x148);
            L_210774C:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) {
                x0 = 0;
                goto L_2107ABC;
            }
            if (MEM64(fleet + 0x148) == 0) {
                x0 = 0;
                goto L_2107AE0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_2107784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
            L_2107784:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) {
                x0 = 0;
                goto L_2107ABC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21077B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21077B0:
            t4 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t4 & 1) != 0) {
                x0 = 0;
                goto L_2107ABC;
            }
            if (*(0x3B0666F) != 0) goto L_21077EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_21077EC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x22 = MEM64(fleet + 0x20);
                goto L_2107818;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x22 = MEM64(fleet + 0x20);
            L_2107818:
            t5 = UnityEngine.Object.op_Equality(x22, x19);
            if ((t5 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
                goto L_2107850;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FleetHomeBaseFinder));
            L_2107850:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2107864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2107864:
            if (MEM64(fleet + 0x148) == 0) goto L_2107AE0;
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2107AE0;
            }
            MEM64(MEM64(MEM64(x0 + 0xB8)) + 0xA8) = MEM64(MEM64(fleet + 0x148) + 0x1A0);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8)) + 0xA8), MEM64(MEM64(fleet + 0x148) + 0x1A0));
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_2107AE0;
            }
            MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0xB0) = fleet;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(MEM64(x24) + 0xB8)) + 0xB0), fleet);
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_2107AE0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(MEM64(MEM64(MEM64(x24) + 0xB8)), x19, x19, MEM64(fleet + 0x148), x21, 0);
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x24) + 0xB8));
                goto L_2107AE0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ProcessUntilCompletion(MEM64(MEM64(MEM64(x24) + 0xB8)));
            if (MEM64(MEM64(MEM64(x24) + 0xB8)) == 0) goto L_2107AE0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x20);
                goto L_2107910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(MEM64(x24) + 0xB8)) + 0x20);
            L_2107910:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2107954;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2107938;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2107938:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2107AE0;
            t8 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x20));
            x0 = t8;
            goto L_2107ABC;
            L_2107954:
            if (MEM64(fleet + 0x148) == 0) goto L_2107AE0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(fleet + 0x148) + 0x70);
                goto L_2107970;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(fleet + 0x148) + 0x70);
            L_2107970:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_2107A14;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t9;
                goto L_2107AE0;
            }
            if (MEM64(MEM64(fleet + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0xA0);
                goto L_2107AE0;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.AreSectorsConnected(MEM64(MEM64(fleet + 0x148) + 0xA0), MEM64(fleet + 0x20), MEM64(MEM64(fleet + 0x148) + 0x70));
            if ((t10 & 1) == 0) {
                x0 = 0;
                goto L_2107ABC;
            }
            if (MEM64(fleet + 0x148) == 0) {
                x0 = 0;
                goto L_2107AE0;
            }
            local_0 = MEM64(MEM64(fleet + 0x148) + 0x78);
            if ((MEM64(MEM64(fleet + 0x148) + 0x78) & 0xff) != 0) {
                x8 = MEM64(fleet + 0x148);
                goto L_21079E4;
            }
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_2107AE0;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.AutoSetHomeSectorPosition(MEM64(MEM64(fleet + 0x148) + 0x1A0));
            if (MEM64(fleet + 0x148) == 0) goto L_2107AE0;
            x8 = MEM64(fleet + 0x148);
            L_21079E4:
            local_0 = MEM64(x8 + 0x78);
            local_8 = MEM64(x8 + 0x80);
            if ((MEM64(x8 + 0x78) & 0xff) == 0) goto L_2107A14;
            local_0 = MEM64(x8 + 0x78);
            local_8 = MEM64(x8 + 0x80);
            System.Nullable<Vector3>.get_Value(sp);
            x19 = MEM64(x8 + 0x70);
            goto L_2107A4C;
            L_2107A14:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x20);
                goto L_2107A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(fleet + 0x20);
            L_2107A28:
            t11 = UnityEngine.Object.op_Equality(x21, x19);
            if ((t11 & 1) == 0) goto L_2107AA0;
            t12 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            L_2107A4C:
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t13 = UnityEngine.Random.Range(0, x1);
            goto L_2107AB0;
            L_2107AA0:
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSectorPositionWithinBounds(x19, 0);
            L_2107AB0:
            t14 = Pixelfactor.IP.Engine.SectorTarget.FromSectorPosition(x19, 0);
            x0 = t14;
            L_2107ABC:
            return x0;
            L_2107AE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
