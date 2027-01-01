// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 457
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public static class SectorControlUtils
    {
        // ---- Methods ----

        // RVA: 0x219CF20 Offset: 0x219CF20
        public static void ForceControlOfSector(Sector sector, Faction faction)
        {
            if ((*(0x3B0C27C) & 1) != 0) {
                x0 = sector;
                x1 = faction;
                x19 = faction;
                x20 = sector;
                goto L_219CF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C27C) = 1;
            L_219CF54:
            if (sector == 0) goto L_219D088;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_219CF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            x22 = &slot(typeof(UnityEngine.Object));
            L_219CF74:
            t1 = UnityEngine.Object.op_Inequality(x21, faction);
            if ((t1 & 1) == 0) goto L_219D038;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                goto L_219CF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(sector + 0x110);
            L_219CF9C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_219D048;
            t3 = Pixelfactor.IP.Engine.SectorExtensions.GetSectorHQ(sector);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_219CFD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_219CFD4:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_219D048;
            if (x21 == 0) {
                x0 = t4;
                goto L_219D088;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x21 + 0xA8);
                goto L_219D000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x21 + 0xA8);
            L_219D000:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if (faction == 0) {
                x0 = t5;
                goto L_219D088;
            }
            if ((t5 & 1) == 0) goto L_219D060;
            Pixelfactor.IP.Engine.Factions.Faction.CaptureUnit(faction, x21, 1); // tail call
            return;
            L_219D038:
            return;
            L_219D048:
            return Pixelfactor.IP.UI.Screens.Test.SectorControlUtils.SpawnSectorHQ(x20, faction); // tail call
            L_219D060:
            Pixelfactor.IP.Engine.Factions.Faction.ClaimUnit(faction, x21, 0, 1, 1); // tail call
            return;
            L_219D088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A07BC Offset: 0x21A07BC
        public static Unit SpawnSectorHQ(Sector sector, Faction faction)
        {
            if ((*(0x3B0C27D) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21A0800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C27D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21A0800:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21A0810;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21A0810:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_21A0830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_21A0830:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A0844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A0844:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A0904;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(sector, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C4), 0, x3);
            if (MEM8(x22 + 0xB16) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21A0894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_21A0894:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21A08A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21A08A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21A0904;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) == 0) goto L_21A0904;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178) == 0) goto L_21A0904;
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnUnitWithDefaultComponentsAtSafePosition(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x168) + 0x178) + 0xC8), sector, faction, 1, 0, 1, 0); // tail call
            L_21A0904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
