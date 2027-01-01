// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1386
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class StatsCargo
    {
        // ---- Fields ----
        public double BoughtByAIVolume; // 0x10
        public long BoughtByAIValue; // 0x18
        public double SoldByAIVolume; // 0x20
        public long SoldByAIValue; // 0x28
        public CargoClass CargoType; // 0x30
        public double ConsumedVolume; // 0x38
        public long ConsumedValue; // 0x40
        public double MinedVolume; // 0x48
        public long MinedValue; // 0x50
        public double ProducedVolume; // 0x58
        public long ProducedValue; // 0x60
        public double TrimmedVolume; // 0x68
        public long TrimmedValue; // 0x70

        // ---- Methods ----

        // RVA: 0x1FD6D6C Offset: 0x1FD6D6C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
