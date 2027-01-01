// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1954
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionAIStrategyModule
    {
        // ---- Fields ----
        private static Dictionary<FactionStrategy, float> fleetStrategyWeight; // 0x0

        // ---- Methods ----

        // RVA: 0x20EC3EC Offset: 0x20EC3EC
        public static FactionAIStrategy BuildStrategy(FactionAIBase factionAI)
        {
            if ((*(0x3B0BBB8) & 1) != 0) {
                x20 = factionAI;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategy));
                goto L_20EC430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategy));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
            *(0x3B0BBB8) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategy));
            L_20EC430:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20ED5B4;
            Pixelfactor.IP.Engine.Factions.FactionAIStrategy.ctor(x0);
            if (factionAI == 0) goto L_20ED5B4;
            if (MEM64(factionAI + 0xA8) == 0) goto L_20ED5B4;
            if (MEM32(MEM64(factionAI + 0xA8) + 0x1B4) <= 0x100) {
                x19 = x0;
                x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
                x8 = MEM32(MEM64(factionAI + 0xA8) + 0x1B4);
                goto L_20EC4D4;
            }
            if (MEM32(MEM64(factionAI + 0xA8) + 0x1B4) <= 0x800) {
                x19 = x0;
                x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
                x8 = MEM32(MEM64(factionAI + 0xA8) + 0x1B4);
                goto L_20EC538;
            }
            if (MEM32(MEM64(factionAI + 0xA8) + 0x1B4) == 8) {
                x19 = x0;
                x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
                goto L_20EC624;
            }
            if (MEM32(MEM64(factionAI + 0xA8) + 0x1B4) != 2) {
                x19 = x0;
                x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
                goto L_20EC834;
            }
            if (MEM64(x0 + 0x30) == 0) {
                x0 = MEM64(x0 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x0 + 0x30) + 0x1C) = (MEM32(MEM64(x0 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x0 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x0 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x0 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x0 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x0 + 0x30);
                x10 = methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add());
                x19 = x0;
                x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
                goto L_20EC9A0;
            }
            MEM32(MEM64(x0 + 0x30) + 0x18) = (MEM64(MEM64(x0 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x0 + 0x30) + 0x10) + (MEM64(MEM64(x0 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f40;
            MEM32((MEM64(MEM64(x0 + 0x30) + 0x10) + (MEM64(MEM64(x0 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x19 = x0;
            x21 = &slot(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.Add()));
            goto L_20EC9BC;
            L_20EC4D4:
            if (x8 <= 0x20) goto L_20EC5A8;
            if (x8 == 0x40) goto L_20EC67C;
            if (x8 == 0x80) goto L_20EC6D4;
            if (x8 != 0x100) goto L_20EC834;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECCAC;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3f80;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED314;
            L_20EC538:
            if (x8 == 0x200) goto L_20EC730;
            if (x8 == 0x400) goto L_20EC78C;
            if (x8 != 0x800) goto L_20EC834;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECCB8;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f80;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECCD4;
            L_20EC5A8:
            if ((x8 - 1) > 7) goto L_20EC7D0;
            goto (0x20ec5cc + MEM8(0x2b44710[(x8 - 1)])); // indirect jump / switch
            L_20EC624:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                x20 = 0x3f80;
                goto L_20ECA04;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f80;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x20 = 0x3f80;
            goto L_20ECA20;
            L_20EC67C:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECD30;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f80;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECD4C;
            L_20EC6D4:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECDAC;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f66;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECDCC;
            L_20EC730:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECE3C;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f7c;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECE58;
            L_20EC78C:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECE9C;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3f80;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED1DC;
            L_20EC7D0:
            if (x8 != 0x20) goto L_20EC834;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ED2B0;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f4c;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ED2D0;
            L_20EC834:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20EC87C;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3f4c;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED1DC;
            L_20EC87C:
            x1 = 0x3f4c;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED588;
            L_20EC9A0:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f40);
            L_20EC9BC:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECA78;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3e4c;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED1DC;
            L_20ECA04:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECA20:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECA84;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3f00;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x12 = 0x3f00;
            goto L_20ECAA0;
            L_20ECA78:
            x1 = 1;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED344;
            L_20ECA84:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f00);
            L_20ECAA0:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECAF4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = (x20 + 7);
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x12 = (x20 + 7);
            goto L_20ECB10;
            L_20ECAF4:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECB10:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECB64;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = (x20 + 3);
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x12 = (x20 + 3);
            goto L_20ECB80;
            L_20ECB64:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECB80:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECBD4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = (x20 + 0x7f);
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x12 = (x20 + 0x7f);
            goto L_20ECBF0;
            L_20ECBD4:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECBF0:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECC44;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = (x20 + 0x1ff);
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            x12 = (x20 + 0x1ff);
            goto L_20ECC60;
            L_20ECC44:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECC60:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECCA0;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = (x20 + 15);
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED1DC;
            L_20ECCA0:
            x1 = 0x10;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED2A8;
            L_20ECCAC:
            x1 = 2;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED2A8;
            L_20ECCB8:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECCD4:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECEA8;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3c82;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECEC4;
            L_20ECD30:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f80);
            L_20ECD4C:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECF24;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3dcd;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECF44;
            L_20ECDAC:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f66);
            L_20ECDCC:
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = MEM64(x20 + 0xA8);
                goto L_20ED5B4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(x20 + 0xA8));
            if ((t1 & 1) != 0) goto L_20ED598;
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ED330;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x13 = 1;
            x8 = (MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12));
            x9 = 0x3fcb;
            goto L_20ED324;
            L_20ECE3C:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f40);
            L_20ECE58:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECFB8;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3e80;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            goto L_20ED1DC;
            L_20ECE9C:
            x1 = 1;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED2A8;
            L_20ECEA8:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3e80);
            L_20ECEC4:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ECFC8;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x3dd3;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            goto L_20ECFE8;
            L_20ECF24:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3dcc);
            L_20ECF44:
            t2 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x19 + 0x30) == 0) goto L_20ED5B4;
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) goto L_20ED5B4;
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                f8 = *(0x2ADDD84);
                x1 = 0x10;
                x20 = MEM64(x19 + 0x30);
                x9 = MEM64(x21);
                goto L_20ED044;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x20) = 0x10;
            MEM32((MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12)) + 0x28) = 1;
            f8 = *(0x2ADDD84);
            x1 = 0x10;
            goto L_20ED05C;
            L_20ECFB8:
            x1 = 0x3e80;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED588;
            L_20ECFC8:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3dcc);
            L_20ECFE8:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ED0BC;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x13 = 1;
            x8 = (MEM64(MEM64(x19 + 0x30) + 0x10) + (MEM64(MEM64(x19 + 0x30) + 0x18) * 12));
            x9 = 0x3dcf;
            goto L_20ED324;
            L_20ED044:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x20, x1);
            L_20ED05C:
            t3 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x19 + 0x30) == 0) goto L_20ED5B4;
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) goto L_20ED5B4;
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x1 = 4;
                x20 = MEM64(x19 + 0x30);
                x9 = MEM64(x21);
                goto L_20ED0C8;
            }
            MEM32(MEM64(x19 + 0x30) + 0x18) = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x1 = 4;
            x10 = MEM64(MEM64(x19 + 0x30) + 0x18);
            x11 = 12;
            x12 = 1;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            goto L_20ED574;
            L_20ED0BC:
            x1 = 4;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED3D0;
            L_20ED0C8:
            x0 = x20;
            x2 = 1;
            x3 = MEM64(MEM64(MEM64(x9 + 0x20) + 0xC0) + 0x70);
            goto L_20ED594;
            L_20ED1DC:
            MEM32(x0 + 0x18) = x10;
            MEM64((x8 + (x9 * x11)) + 0x20) = x12;
            x13 = 1;
            x8 = (x8 + (x9 * x11));
            goto L_20ED328;
            L_20ED2A8:
            x1 = ((x1 & ~0xFFFF) | 0x3F80);
            goto L_20ED588;
            L_20ED2B0:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, 0x3f4c);
            L_20ED2D0:
            if (MEM64(x19 + 0x30) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            MEM32(MEM64(x19 + 0x30) + 0x1C) = (MEM32(MEM64(x19 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x19 + 0x30) + 0x10) == 0) {
                x0 = MEM64(x19 + 0x30);
                goto L_20ED5B4;
            }
            if (MEM64(MEM64(x19 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x19 + 0x30) + 0x10) + 0x18)) {
                x0 = MEM64(x19 + 0x30);
                x10 = MEM64(x21);
                goto L_20ED33C;
            }
            x0 = MEM64(x19 + 0x30);
            x10 = (MEM64(MEM64(x19 + 0x30) + 0x18) + 1);
            x11 = 12;
            x12 = 0x3e4c;
            x8 = MEM64(MEM64(x19 + 0x30) + 0x10);
            x9 = MEM64(MEM64(x19 + 0x30) + 0x18);
            L_20ED314:
            MEM32(x0 + 0x18) = x10;
            x13 = 1;
            x8 = (x8 + (x9 * x11));
            x9 = (x12 + 1);
            L_20ED324:
            MEM64(x8 + 0x20) = x9;
            L_20ED328:
            MEM32(x8 + 0x28) = x13;
            goto L_20ED598;
            L_20ED330:
            x1 = 0x200;
            x8 = MEM64(x10 + 0x20);
            goto L_20ED3D0;
            L_20ED33C:
            x1 = 2;
            x8 = MEM64(x10 + 0x20);
            L_20ED344:
            x1 = ((((x1 & ~0xFFFF) | 0xCCCD) & ~0xFFFF) | 0x3E4C);
            goto L_20ED588;
            L_20ED3D0:
            x1 = ((((x1 & ~0xFFFF) | 0xCCCD) & ~0xFFFF) | 0x3DCC);
            goto L_20ED588;
            L_20ED574:
            MEM64((x8 + (x10 * x11)) + 0x20) = x1;
            MEM32((x8 + (x10 * x11)) + 0x28) = x12;
            goto L_20ED598;
            L_20ED588:
            x2 = 1;
            x3 = MEM64(MEM64(x8 + 0xC0) + 0x70);
            L_20ED594:
            System.Collections.Generic.List<FactionAIStrategyItem>.AddWithResize(x0, x1);
            L_20ED598:
            Pixelfactor.IP.Engine.Factions.FactionAIStrategy.Compile(x19);
            return x19;
            L_20ED5B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20ED5B8 Offset: 0x20ED5B8
        public static FactionStrategy GetBestStrategyForFleet(Fleet fleet, FactionAIBase factionAIBase)
        {
            if ((*(0x3B0BBB9) & 1) != 0) {
                x1 = factionAIBase;
                x19 = factionAIBase;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c__DisplayClass2_0));
                x21 = fleet;
                x22 = 0x3b0b000;
                goto L_20ED788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, float>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<FactionStrategy>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<KeyValuePair<FactionStrategy, float>, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<KeyValuePair<FactionStrategy, float>, FactionStrategy>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<KeyValuePair<FactionStrategy, float>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<KeyValuePair<FactionStrategy, float>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<FactionStrategy, float>, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<FactionStrategy, float>, FactionStrategy>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<KeyValuePair<FactionStrategy, float>, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ShipPurposeItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<KeyValuePair<FactionStrategy, float>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c.<GetBestStrategyForFleet>b__2_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c.<GetBestStrategyForFleet>b__2_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c__DisplayClass2_0.<GetBestStrategyForFleet>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c__DisplayClass2_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
            *(0x3B0BBB9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c__DisplayClass2_0));
            x22 = 0x3b0b000;
            L_20ED788:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_58 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20EDF84;
            System.Object.ctor(x0);
            if (fleet == 0) {
                x20 = x0;
                goto L_20EDF84;
            }
            if (MEM64(fleet + 0x128) == 0) {
                x20 = x0;
                goto L_20EDF84;
            }
            if (MEM32(MEM64(fleet + 0x128) + 0x18) == 0) goto L_20EDF0C;
            if (factionAIBase == 0) {
                x20 = x0;
                goto L_20EDF84;
            }
            if (MEM64(factionAIBase + 0x48) == 0) goto L_20EDF0C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20ED7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20ED7F4:
            if (*(0x3B07B16) != 0) goto L_20ED814;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20ED814:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20ED828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20ED828:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EDF84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EDF84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20EDF84;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_20EDF84;
            }
            if (MEM32(MEM64(fleet + 0x128) + 0x18) != 1) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD0);
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD4);
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xCC);
                x27 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.TryGetValue()));
                x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
                goto L_20EDA08;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(fleet + 0x128), 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20EDF84;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD0);
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD4);
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xCC);
                x20 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.TryGetValue()));
                x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
                goto L_20ED8B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD0);
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xD4);
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xCC);
            x20 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, FactionAIStrategyItem>.TryGetValue()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<ShipPurposeItem>.MoveNext()));
            L_20ED8B0:
            if (*(0x3B067FB) != 0) goto L_20ED8D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20ED8D0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20ED8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20ED8E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20EDF84;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), x20);
            if (MEM64(factionAIBase + 0x48) == 0) {
                x0 = t3;
                goto L_20EDF84;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20EDF84;
            }
            if (MEM64(x20 + 0x20) == 0) {
                x0 = t3;
                goto L_20EDF84;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(x20 + 0x20));
            local_60 = local_8;
            local_70 = local_18;
            f12 = 0;
            f8 = ?;
            x0 = t4;
            x20 = 0;
            x22 = (MEM32(MEM64(factionAIBase + 0x48) + 0x28) & t3);
            L_20ED94C:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20EDCFC;
            }
            if (0x3b06000 == 0) {
                x0 = t5;
                goto L_20EDF88;
            }
            if (MEM64(factionAIBase + 0x48) == 0) {
                x0 = t5;
                goto L_20EDF8C;
            }
            if (MEM64(MEM64(factionAIBase + 0x48) + 0x18) == 0) {
                x0 = MEM64(MEM64(factionAIBase + 0x48) + 0x18);
                goto L_20EDF90;
            }
            t6 = System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.TryGetValue(MEM64(MEM64(factionAIBase + 0x48) + 0x18), &UnityEngine.UI.Extensions.Tweens.FloatTween.Finished, (sp + 0x50));
            if ((t6 & 1) == 0) {
                f13 = (f10 * *(0x3B06014));
                x0 = t6;
                x23 = 0x3b06000;
                goto L_20ED9B0;
            }
            if (MEM64(factionAIBase + 0x48) == 0) {
                x0 = t6;
                goto L_20EDF98;
            }
            f13 = ((f10 * *(0x3B06014)) + (f11 * (local_54 / MEM32(MEM64(factionAIBase + 0x48) + 0x20))));
            x23 = 0x3b06000;
            goto L_20ED9B4;
            L_20ED9B0:
            if (x22 != 0) goto L_20ED94C;
            L_20ED9B4:
            if (MEM64(fleet + 0x148) == 0) {
                x0 = MEM64(fleet + 0x148);
                goto L_20EDF94;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(fleet + 0x148));
            if ((t7 & 1) == 0) goto L_20ED9E4;
            if (MEM64(factionAIBase + 0x48) == 0) {
                x0 = t7;
                goto L_20EDF9C;
            }
            f13 = (MEM32(x23 + 0x10) == MEM32(MEM64(factionAIBase + 0x48) + 0x10) ? (f13 + f8) : f13);
            L_20ED9E4:
            t8 = UnityEngine.Random.get_value();
            if ((f13 + (f9 * t8)) <= f12) goto L_20ED94C;
            f12 = (f13 + (f9 * t8));
            x20 = MEM32(x23 + 0x10);
            goto L_20ED94C;
            L_20EDA08:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
                goto L_20EDA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            L_20EDA24:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20EDF84;
            }
            System.Collections.Generic.Dictionary<Int32Enum, float>.Clear(MEM64(MEM64(x0 + 0xB8)));
            MEM32(x20 + 0x10) = 0;
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_20EDF84;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_30 = local_8;
            local_40 = local_18;
            f12 = 0;
            x0 = t9;
            x23 = &slot(methodof(System.Collections.Generic.Dictionary<FactionStrategy, float>.TryGetValue()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_20EDA94:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_20EDD14;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20EDAB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20EDAB8:
            t11 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_20EDA94;
            }
            if (fleet == 0) {
                x0 = t11;
                goto L_20EDFA0;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(fleet);
            if (t12 == 0) {
                x0 = t12;
                goto L_20EDFA4;
            }
            if (MEM64(t12 + 0x20) == 0) {
                x0 = MEM64(t12 + 0x20);
                goto L_20EDFA8;
            }
            t13 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t12 + 0x20));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t13;
            L_20EDB0C:
            t14 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20EDC38;
            }
            if (x22 == 0) {
                x0 = t14;
                goto L_20EDC68;
            }
            if (MEM32(x22 + 0x14) <= 0) {
                x0 = t14;
                goto L_20EDC24;
            }
            local_2c = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20EDB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20EDB48:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20EDC70;
            }
            t15 = System.Collections.Generic.Dictionary<Int32Enum, float>.TryGetValue(MEM64(MEM64(x0 + 0xB8)), MEM32(x22 + 0x10), (sp + 0x2c));
            if ((t15 & 1) != 0) {
                x0 = t15;
                goto L_20EDB6C;
            }
            local_2c = 0;
            x0 = t15;
            L_20EDB6C:
            if (MEM64(factionAIBase + 0x48) == 0) goto L_20EDC78;
            if (MEM64(MEM64(factionAIBase + 0x48) + 0x18) == 0) {
                x0 = MEM64(MEM64(factionAIBase + 0x48) + 0x18);
                goto L_20EDC80;
            }
            t16 = System.Collections.Generic.Dictionary<Int32Enum, FactionAIStrategyItem>.TryGetValue(MEM64(MEM64(factionAIBase + 0x48) + 0x18), MEM32(x22 + 0x10), (sp + 0x20));
            if ((t16 & 1) == 0) {
                f13 = 0;
                goto L_20EDBB0;
            }
            if (MEM64(factionAIBase + 0x48) == 0) {
                x0 = t16;
                goto L_20EDC98;
            }
            f13 = ((f11 * (local_24 / MEM32(MEM64(factionAIBase + 0x48) + 0x20))) + f12);
            L_20EDBB0:
            t17 = UnityEngine.Random.get_value();
            t18 = Pixelfactor.IP.Engine.UnitComponentHolder.get_UnitClass(fleet);
            if (t18 == 0) {
                x0 = t18;
                goto L_20EDC88;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f14 = MEM32(x22 + 0x14);
                f15 = MEM32(t18 + 0x18);
                f8 = t17;
                x0 = MEM64(x24);
                goto L_20EDBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f14 = MEM32(x22 + 0x14);
            f15 = MEM32(t18 + 0x18);
            f8 = t17;
            x0 = MEM64(x24);
            L_20EDBEC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20EDC90;
            }
            System.Collections.Generic.Dictionary<Int32Enum, float>.set_Item(MEM64(MEM64(x0 + 0xB8)), MEM32(x22 + 0x10), local_b0);
            goto L_20EDB0C;
            L_20EDC24:
            MEM32(x20 + 0x10) = (MEM32(x22 + 0x10) | MEM32(x20 + 0x10));
            goto L_20EDB0C;
            L_20EDC38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (0 != 0) {
                x22 = 0;
                goto L_20EDFAC;
            }
            if (12 == 12) {
                x22 = 0;
                goto L_20EDA94;
            }
            if (12 == 0) {
                x22 = 0;
                goto L_20EDA94;
            }
            goto L_20EDF44;
            L_20EDC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDC98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EDF84;
            L_20EDCFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            goto L_20EDF10;
            L_20EDD14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_20EDD28:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20EDD3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20EDD3C:
            t19 = System.Linq.Enumerable.ToList<KeyValuePair<Int32Enum, float>>(MEM64(MEM64(x0 + 0xB8)));
            if (t19 == 0) {
                x0 = t19;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
                goto L_20EDF84;
            }
            if (MEM32(t19 + 0x18) == 0) goto L_20EDF0C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<KeyValuePair<FactionStrategy, float>, bool>));
            if (x0 == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
                goto L_20EDF84;
            }
            System.Func<KeyValuePair<Int32Enum, float>, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c__DisplayClass2_0.<GetBestStrategyForFleet>b__0()));
            t20 = System.Linq.Enumerable.Where<KeyValuePair<Int32Enum, float>>(t19, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c) + 0xE0) != 0) {
                x19 = t20;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c);
                goto L_20EDDD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
            x19 = t20;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c);
            L_20EDDD0:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_20EDE3C;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_20EDDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x8);
            x8 = MEM64(x22);
            L_20EDDF0:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<KeyValuePair<FactionStrategy, float>, float>));
            if (x0 == 0) goto L_20EDF84;
            System.Func<KeyValuePair<Int32Enum, float>, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c.<GetBestStrategyForFleet>b__2_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_20EDE3C:
            t21 = System.Linq.Enumerable.OrderByDescending<KeyValuePair<Int32Enum, float>, float>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t21;
                x8 = MEM64(x22);
                goto L_20EDE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t21;
            x8 = MEM64(x22);
            L_20EDE70:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20EDEDC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20EDE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
            x8 = MEM64(x22);
            L_20EDE90:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<KeyValuePair<FactionStrategy, float>, FactionStrategy>));
            if (x0 == 0) goto L_20EDF84;
            System.Func<KeyValuePair<Int32Enum, float>, Int32Enum>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule.<>c.<GetBestStrategyForFleet>b__2_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_20EDEDC:
            t22 = System.Linq.Enumerable.Select<KeyValuePair<Int32Enum, float>, Int32Enum>(x19, x20);
            t23 = System.Linq.Enumerable.FirstOrDefault<Int32Enum>(t22);
            x20 = t23;
            goto L_20EDF10;
            L_20EDF0C:
            x20 = 0;
            L_20EDF10:
            return x20;
            L_20EDF44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            goto L_20EDF10;
            L_20EDF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDF9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDFA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDFA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDFA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EDFAC:
            il2cpp_helper_0xAF5570(x22);
            goto L_20EDFFC;
            L_20EDFFC:
            if (x1 != 1) {
                x21 = x0;
                goto L_20EE038;
            }
            t24 = __cxa_begin_catch(x0);
            t25 = __cxa_end_catch(t24);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t24) == 0) goto L_20EDD28;
            x19 = MEM64(t24);
            x21 = x0;
            goto L_20EE0A4;
            L_20EE038:
            x19 = 0;
            goto L_20EE044;
            L_20EE044:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 == 0) goto L_20EE0D0;
            il2cpp_helper_0xAF5570(x19);
            goto L_20EE070;
            L_20EE070:
            if (x1 != 1) {
                x21 = x0;
                goto L_20EE0AC;
            }
            t26 = __cxa_begin_catch(x0);
            t27 = __cxa_end_catch(t26);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t26) == 0) goto L_20EDF10;
            x19 = MEM64(t26);
            x21 = x0;
            L_20EE0A4:
            il2cpp_helper_0xAF5570(x19);
            L_20EE0AC:
            x19 = 0;
            goto L_20EE0B8;
            L_20EE0B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_20EE0D8;
            L_20EE0D0:
            _Unwind_Resume(x21);
            L_20EE0D8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EE0EC Offset: 0x20EE0EC
        private static void .cctor()
        {
            if ((*(0x3B0BBBA) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, float>));
                goto L_20EE134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<FactionStrategy, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<FactionStrategy, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule));
            *(0x3B0BBBA) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<FactionStrategy, float>));
            L_20EE134:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20EE184;
            System.Collections.Generic.Dictionary<Int32Enum, float>.ctor(x0, 8);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIStrategyModule) + 0xB8), x0); // tail call
            return;
            L_20EE184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
