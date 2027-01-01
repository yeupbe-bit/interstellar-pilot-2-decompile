// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1991
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public static class FactionPersonalityDescriber
    {
        // ---- Methods ----

        // RVA: 0x20FE248 Offset: 0x20FE248
        public static string GetDescription(Faction faction)
        {
            if ((*(0x3B0BC56) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20FE2E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Crooked" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Normal" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Virtuous" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Paragon" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Evil" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Gentle" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Aggressive" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Immoral" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Honourable" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Saintly" /* string literal */);
            *(0x3B0BC56) = 1;
            L_20FE2E0:
            if (faction == 0) goto L_20FE3E8;
            if (MEM32(faction + 0x150) >= 0) {
                f0 = MEM32(faction + 0x150);
                goto L_20FE304;
            }
            x8 = &slot("Evil" /* string literal */);
            goto L_20FE384;
            L_20FE304:
            if (f0 >= 0) goto L_20FE320;
            x8 = &slot("Immoral" /* string literal */);
            goto L_20FE384;
            L_20FE320:
            if (f0 >= 0) goto L_20FE33C;
            x8 = &slot("Crooked" /* string literal */);
            goto L_20FE384;
            L_20FE33C:
            if (f0 >= ?) goto L_20FE370;
            if (f0 >= *(0x2ADE7A0)) goto L_20FE37C;
            if (f0 <= ?) {
                f1 = ?;
                goto L_20FE394;
            }
            x8 = &slot("Virtuous" /* string literal */);
            goto L_20FE384;
            L_20FE370:
            x8 = &slot("Paragon" /* string literal */);
            goto L_20FE384;
            L_20FE37C:
            x8 = &slot("Saintly" /* string literal */);
            L_20FE384:
            return MEM64(x8);
            L_20FE394:
            if (f0 <= *(0x2B42588)) goto L_20FE3B0;
            x8 = &slot("Honourable" /* string literal */);
            goto L_20FE384;
            L_20FE3B0:
            if (MEM32(faction + 0x14C) <= f1) {
                f0 = MEM32(faction + 0x14C);
                goto L_20FE3C8;
            }
            x8 = &slot("Aggressive" /* string literal */);
            goto L_20FE384;
            L_20FE3C8:
            x8 = (f0 < 0 ? &slot("Gentle" /* string literal */) : &slot("Normal" /* string literal */));
            goto L_20FE384;
            L_20FE3E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
