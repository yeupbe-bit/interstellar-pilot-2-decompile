// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scratchcard.Model
// TypeDefIndex: 977
// ============================================================================
namespace Pixelfactor.IP.Scratchcard.Model
{
    public class ScratchcardPrize : MonoBehaviour
    {
        // ---- Fields ----
        public int PrizeValue; // 0x18
        public int TicketCount; // 0x1C

        // ---- Methods ----

        // RVA: 0x1ED2338 Offset: 0x1ED2338
        public bool get_IsWinner()
        {
            return (this.PrizeValue > 0 ? 1 : 0);
        }

        // RVA: 0x1ED27E8 Offset: 0x1ED27E8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
