// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9860
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelComponentBayUpgrade
    {
        // ---- Fields ----
        private int <BayId>k__BackingField; // 0x10
        private ModelComponentClass <NewComponentClass>k__BackingField; // 0x14
        private float <Progress>k__BackingField; // 0x18
        private int <NewComponentPrice>k__BackingField; // 0x1C
        private int <ExistingComponentPrice>k__BackingField; // 0x20

        // ---- Methods ----

        // RVA: 0x1E59710 Offset: 0x1E59710
        public int get_BayId()
        {
            return this.<BayId>k__BackingField;
        }

        // RVA: 0x1E59718 Offset: 0x1E59718
        public void set_BayId(int value)
        {
            this.<BayId>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59720 Offset: 0x1E59720
        public ModelComponentClass get_NewComponentClass()
        {
            return this.<NewComponentClass>k__BackingField;
        }

        // RVA: 0x1E59728 Offset: 0x1E59728
        public void set_NewComponentClass(ModelComponentClass value)
        {
            this.<NewComponentClass>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59730 Offset: 0x1E59730
        public float get_Progress()
        {
            return this;
        }

        // RVA: 0x1E59738 Offset: 0x1E59738
        public void set_Progress(float value)
        {
            this.<Progress>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E59740 Offset: 0x1E59740
        public int get_NewComponentPrice()
        {
            return this.<NewComponentPrice>k__BackingField;
        }

        // RVA: 0x1E59748 Offset: 0x1E59748
        public void set_NewComponentPrice(int value)
        {
            this.<NewComponentPrice>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59750 Offset: 0x1E59750
        public int get_ExistingComponentPrice()
        {
            return this.<ExistingComponentPrice>k__BackingField;
        }

        // RVA: 0x1E59758 Offset: 0x1E59758
        public void set_ExistingComponentPrice(int value)
        {
            this.<ExistingComponentPrice>k__BackingField = value;
            return;
        }

        // RVA: 0x1E59760 Offset: 0x1E59760
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
