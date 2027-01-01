// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 577
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class PatrolOrderCreatorNode
    {
        // ---- Fields ----
        private SectorTarget <SectorTarget>k__BackingField; // 0x10
        private int <Index>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x21D2D58 Offset: 0x21D2D58
        public SectorTarget get_SectorTarget()
        {
            return this.<SectorTarget>k__BackingField;
        }

        // RVA: 0x21D2D60 Offset: 0x21D2D60
        public void set_SectorTarget(SectorTarget value)
        {
            this.<SectorTarget>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21D2D68 Offset: 0x21D2D68
        public int get_Index()
        {
            return this.<Index>k__BackingField;
        }

        // RVA: 0x21D2D70 Offset: 0x21D2D70
        public void set_Index(int value)
        {
            this.<Index>k__BackingField = value;
            return;
        }

        // RVA: 0x21D2D78 Offset: 0x21D2D78
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
