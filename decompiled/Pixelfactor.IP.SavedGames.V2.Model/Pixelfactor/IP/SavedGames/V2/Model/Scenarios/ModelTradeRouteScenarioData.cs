// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model.Scenarios
// TypeDefIndex: 9965
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model.Scenarios
{
    public class ModelTradeRouteScenarioData
    {
        // ---- Fields ----
        private int <NumBlackSailShipsDestroyed>k__BackingField; // 0x10
        private ModelFaction <PirateFaction>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1E5DC3C Offset: 0x1E5DC3C
        public int get_NumBlackSailShipsDestroyed()
        {
            return this.<NumBlackSailShipsDestroyed>k__BackingField;
        }

        // RVA: 0x1E5DC44 Offset: 0x1E5DC44
        public void set_NumBlackSailShipsDestroyed(int value)
        {
            this.<NumBlackSailShipsDestroyed>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5DC4C Offset: 0x1E5DC4C
        public ModelFaction get_PirateFaction()
        {
            return this.<PirateFaction>k__BackingField;
        }

        // RVA: 0x1E5DC54 Offset: 0x1E5DC54
        public void set_PirateFaction(ModelFaction value)
        {
            this.<PirateFaction>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5DC5C Offset: 0x1E5DC5C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
