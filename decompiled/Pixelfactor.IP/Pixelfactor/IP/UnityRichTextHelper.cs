// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 62
// ============================================================================
namespace Pixelfactor.IP
{
    public static class UnityRichTextHelper
    {
        // ---- Methods ----

        // RVA: 0x1D73390 Offset: 0x1D73390
        public static string InlineSprite(string spriteName)
        {
            if ((*(0x3B09D21) & 1) != 0) {
                x19 = spriteName;
                x21 = &slot("<sprite name=\"" /* string literal */);
                x22 = &slot("\">" /* string literal */);
                goto L_1D733DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("<sprite name=\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\">" /* string literal */);
            *(0x3B09D21) = 1;
            x21 = &slot("<sprite name=\"" /* string literal */);
            x22 = &slot("\">" /* string literal */);
            L_1D733DC:
            return System.String.Concat(MEM64(x21), spriteName, MEM64(x22)); // tail call
        }

        // RVA: 0x1D733FC Offset: 0x1D733FC
        public static string GetColoredFriendlyNameForLocalFaction(Unit unit, bool shortName = False)
        {
            if ((*(0x3B09D22) & 1) != 0) {
                x1 = shortName;
                x19 = unit;
                x20 = shortName;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1D73438;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B09D22) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1D73438:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D73448;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D73448:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (shortName & 1));
            if (unit == 0) {
                x0 = t1;
                goto L_1D73470;
            }
            return Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinionOfLocal(t1, MEM64(unit + 0xA8)); // tail call
            L_1D73470:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D73578 Offset: 0x1D73578
        public static string GetColoredFriendlyNameForLocalFaction(Faction otherFaction, bool shortName = False)
        {
            if ((*(0x3B09D23) & 1) != 0) {
                x1 = shortName;
                x19 = otherFaction;
                x20 = shortName;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D735C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("None" /* string literal */);
            *(0x3B09D23) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D735C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D735D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D735D0:
            t1 = UnityEngine.Object.op_Inequality(otherFaction, 0);
            if ((t1 & 1) == 0) goto L_1D735FC;
            if (otherFaction == 0) {
                x0 = t1;
                goto L_1D7361C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetFriendlyName(otherFaction, (shortName & 1));
            goto L_1D73608;
            L_1D735FC:
            L_1D73608:
            return Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinionOfLocal("None" /* string literal */, otherFaction); // tail call
            L_1D7361C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D73620 Offset: 0x1D73620
        public static string ColorFromOpinionOfLocal(string text, Unit unit)
        {
            if ((*(0x3B09D24) & 1) != 0) {
                x1 = unit;
                x19 = text;
                x20 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D7366C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D24) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D7366C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D7367C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D7367C:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1D7369C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1D7369C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D736B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D736B8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D736D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_1D736D4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x22 = 0;
                goto L_1D736F4;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1D73778;
            }
            x22 = MEM64(unit + 0xA8);
            L_1D736F4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D73704;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D73704:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1D73720;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1D73720:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D73734;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D73734:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D73778;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t2;
                goto L_1D73778;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, x22, t2);
            return Pixelfactor.IP.UnityRichTextHelper.Color(text, x1); // tail call
            L_1D73778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D73474 Offset: 0x1D73474
        public static string ColorFromOpinionOfLocal(string text, Faction otherFaction)
        {
            if ((*(0x3B09D25) & 1) != 0) {
                x1 = otherFaction;
                x19 = text;
                x20 = otherFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D734B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D25) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D734B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D734C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D734C0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1D734E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1D734E0:
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x0 = MEM64(x21);
                goto L_1D734F8;
            }
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            goto L_1D73524;
            L_1D734F8:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x21);
                x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
                goto L_1D73524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x21);
            x22 = MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10);
            L_1D73524:
            if (MEM32(x0 + 0xE0) != 0) goto L_1D73534;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1D73534:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D73574;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t1;
                goto L_1D73574;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x22, otherFaction, t1);
            return Pixelfactor.IP.UnityRichTextHelper.Color(text, x1); // tail call
            L_1D73574:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D72B28 Offset: 0x1D72B28
        public static string ColorFromOpinion(string text, Faction ourFaction, Faction otherFaction)
        {
            if ((*(0x3B09D26) & 1) != 0) {
                x1 = ourFaction;
                x19 = text;
                x2 = otherFaction;
                x20 = ourFaction;
                x21 = otherFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D72B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D26) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D72B68:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1D72B78;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1D72B78:
            if (*(0x3B067FB) != 0) goto L_1D72B98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D72B98:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D72BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D72BAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D72BDC;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), otherFaction, ourFaction);
            return Pixelfactor.IP.UnityRichTextHelper.Color(text, x1); // tail call
            L_1D72BDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7377C Offset: 0x1D7377C
        public static string Color(string text, Color color)
        {
            if ((*(0x3B09D27) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = text;
                x1 = color;
                x19 = text;
                x20 = &slot("<color=#{0}>{1}</color>" /* string literal */);
                goto L_1D737C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("<color=#{0}>{1}</color>" /* string literal */);
            *(0x3B09D27) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            x20 = &slot("<color=#{0}>{1}</color>" /* string literal */);
            L_1D737C8:
            t1 = Pixelfactor.IP.UnityRichTextHelper.ColorToHex(x0);
            return System.String.Format(MEM64(x20), t1, text); // tail call
        }

        // RVA: 0x1D73918 Offset: 0x1D73918
        public static string ColoredSectorNameForPlayer(Sector sector)
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector);
            if (sector == 0) {
                x0 = t1;
                goto L_1D73938;
            }
            return Pixelfactor.IP.UnityRichTextHelper.Color(MEM64(sector + 0xB0), x1); // tail call
            L_1D73938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D7393C Offset: 0x1D7393C
        public static string SizeMultiplier(string v1, float v2)
        {
            if ((*(0x3B09D28) & 1) != 0) {
                f8 = f0;
                x1 = v2;
                x19 = v1;
                goto L_1D73980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("<size={0}%>{1}" /* string literal */);
            *(0x3B09D28) = 1;
            f8 = f0;
            L_1D73980:
            if (*(0x3B0729D) != 0) {
                f9 = 0x42c80000;
                goto L_1D739A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = 0x42c80000;
            L_1D739A8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                x20 = &slot("<size={0}%>{1}" /* string literal */);
                x21 = &slot(typeof(int));
                goto L_1D739D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            x20 = &slot("<size={0}%>{1}" /* string literal */);
            x21 = &slot(typeof(int));
            L_1D739D4:
            local_c = (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8);
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t1 = System.String.Format(MEM64(x20), x0, v1);
            return t1;
        }

        // RVA: 0x1D73A2C Offset: 0x1D73A2C
        public static string Bold(string text)
        {
            if ((*(0x3B09D29) & 1) != 0) {
                x19 = text;
                x21 = &slot("<b>{0}</b>" /* string literal */);
                goto L_1D73A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT("<b>{0}</b>" /* string literal */);
            *(0x3B09D29) = 1;
            x21 = &slot("<b>{0}</b>" /* string literal */);
            L_1D73A60:
            return System.String.Format(MEM64(x21), text); // tail call
        }

        // RVA: 0x1D73804 Offset: 0x1D73804
        private static string ColorToHex(Color color)
        {
            if ((*(0x3B09D2A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x21 = &slot("{0:X2}{1:X2}{2:X2}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1D73864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0:X2}{1:X2}{2:X2}" /* string literal */);
            *(0x3B09D2A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x21 = &slot("{0:X2}{1:X2}{2:X2}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1D73864:
            local_1c = ((f10 * 0x437f0000) == 0x7f800000 ? -0x80000000 : ((int)((f10 * 0x437f0000))));
            il2cpp_helper_0xB0EA88(MEM64(x22));
            local_18 = ((f9 * 0x437f0000) == 0x7f800000 ? -0x80000000 : ((int)((f9 * 0x437f0000))));
            il2cpp_helper_0xB0EA88(MEM64(x22));
            local_c = ((f8 * 0x437f0000) == 0x7f800000 ? -0x80000000 : ((int)((f8 * 0x437f0000))));
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, x0, x0);
            return t1;
        }
    }
}
