// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization
// TypeDefIndex: 7748
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization
{
    public static class Logging
    {
        // ---- Methods ----

        // RVA: 0x1D7FCB8 Offset: 0x1D7FCB8
        public static void UnknownUnitMessage(int unitId, string message)
        {
            if ((*(0x3B09DA4) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = unitId;
                x21 = &slot("SaveGameReader: Unknown unit ID: {0} when {1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1D7FD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Unknown unit ID: {0} when {1}" /* string literal */);
            *(0x3B09DA4) = 1;
            x21 = &slot("SaveGameReader: Unknown unit ID: {0} when {1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1D7FD0C:
            local_c = unitId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, message);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t1);
            return;
        }

        // RVA: 0x1D7FDA4 Offset: 0x1D7FDA4
        public static void UnknownSectorMessage(int sectorId, string message)
        {
            if ((*(0x3B09DA5) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = sectorId;
                x21 = &slot("SaveGameReader: Unknown sector ID: {0} when {1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1D7FDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Unknown sector ID: {0} when {1}" /* string literal */);
            *(0x3B09DA5) = 1;
            x21 = &slot("SaveGameReader: Unknown sector ID: {0} when {1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1D7FDF8:
            local_c = sectorId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, message);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t1);
            return;
        }

        // RVA: 0x1D7FE38 Offset: 0x1D7FE38
        public static void MissingSectorMessage(string message)
        {
            if ((*(0x3B09DA6) & 1) != 0) {
                x19 = message;
                x21 = &slot("SaveGameReader: Missing sector when " /* string literal */);
                goto L_1D7FE6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Missing sector when " /* string literal */);
            *(0x3B09DA6) = 1;
            x21 = &slot("SaveGameReader: Missing sector when " /* string literal */);
            L_1D7FE6C:
            System.String.Concat(MEM64(x21), message);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(x0); // tail call
            return;
        }

        // RVA: 0x1D7FE88 Offset: 0x1D7FE88
        public static void UnknownFactionMessage(int factionId, string message)
        {
            if ((*(0x3B09DA7) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = factionId;
                x21 = &slot("SaveGameReader: Unknown faction ID: {0} when {1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1D7FEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Unknown faction ID: {0} when {1}" /* string literal */);
            *(0x3B09DA7) = 1;
            x21 = &slot("SaveGameReader: Unknown faction ID: {0} when {1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1D7FEDC:
            local_c = factionId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, message);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t1);
            return;
        }

        // RVA: 0x1D7FD4C Offset: 0x1D7FD4C
        public static void Warning(string message)
        {
            if ((*(0x3B09DA8) & 1) != 0) {
                x19 = message;
                x21 = &slot(typeof(System.Console));
                goto L_1D7FD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Console));
            *(0x3B09DA8) = 1;
            x21 = &slot(typeof(System.Console));
            L_1D7FD80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D7FD90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D7FD90:
            System.Console.WriteLine(message); // tail call
            return;
        }

        // RVA: 0x1D7FF1C Offset: 0x1D7FF1C
        internal static void UnknownPersonMessage(int personId, string message)
        {
            if ((*(0x3B09DA9) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = personId;
                x21 = &slot("SaveGameReader: Unknown person ID: {0} when {1}" /* string literal */);
                x22 = &slot(typeof(int));
                goto L_1D7FF70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("SaveGameReader: Unknown person ID: {0} when {1}" /* string literal */);
            *(0x3B09DA9) = 1;
            x21 = &slot("SaveGameReader: Unknown person ID: {0} when {1}" /* string literal */);
            x22 = &slot(typeof(int));
            L_1D7FF70:
            local_c = personId;
            il2cpp_helper_0xB0EA88(MEM64(x22));
            t1 = System.String.Format(MEM64(x21), x0, message);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Logging.Warning(t1);
            return;
        }
    }
}
