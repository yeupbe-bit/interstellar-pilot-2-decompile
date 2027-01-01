// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9900
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelPassengerGroup
    {
        // ---- Fields ----
        private int <Id>k__BackingField; // 0x10
        private ModelUnit <Unit>k__BackingField; // 0x18
        private ModelUnit <SourceUnit>k__BackingField; // 0x20
        private ModelUnit <DestinationUnit>k__BackingField; // 0x28
        private int <PassengerCount>k__BackingField; // 0x30
        private double <ExpiryTime>k__BackingField; // 0x38
        private int <Revenue>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x1E5B6E0 Offset: 0x1E5B6E0
        public int get_Id()
        {
            return this.<Id>k__BackingField;
        }

        // RVA: 0x1E5B6E8 Offset: 0x1E5B6E8
        public void set_Id(int value)
        {
            this.<Id>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B6F0 Offset: 0x1E5B6F0
        public ModelUnit get_Unit()
        {
            return this.<Unit>k__BackingField;
        }

        // RVA: 0x1E5B6F8 Offset: 0x1E5B6F8
        public void set_Unit(ModelUnit value)
        {
            this.<Unit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1E5B700 Offset: 0x1E5B700
        public ModelUnit get_SourceUnit()
        {
            return this.<SourceUnit>k__BackingField;
        }

        // RVA: 0x1E5B708 Offset: 0x1E5B708
        public void set_SourceUnit(ModelUnit value)
        {
            this.<SourceUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1E5B710 Offset: 0x1E5B710
        public ModelUnit get_DestinationUnit()
        {
            return this.<DestinationUnit>k__BackingField;
        }

        // RVA: 0x1E5B718 Offset: 0x1E5B718
        public void set_DestinationUnit(ModelUnit value)
        {
            this.<DestinationUnit>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1E5B720 Offset: 0x1E5B720
        public int get_PassengerCount()
        {
            return this.<PassengerCount>k__BackingField;
        }

        // RVA: 0x1E5B728 Offset: 0x1E5B728
        public void set_PassengerCount(int value)
        {
            this.<PassengerCount>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B730 Offset: 0x1E5B730
        public double get_ExpiryTime()
        {
            return this;
        }

        // RVA: 0x1E5B738 Offset: 0x1E5B738
        public void set_ExpiryTime(double value)
        {
            this.<ExpiryTime>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5B740 Offset: 0x1E5B740
        public int get_Revenue()
        {
            return this.<Revenue>k__BackingField;
        }

        // RVA: 0x1E5B748 Offset: 0x1E5B748
        public void set_Revenue(int value)
        {
            this.<Revenue>k__BackingField = value;
            return;
        }

        // RVA: 0x1E5B750 Offset: 0x1E5B750
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
