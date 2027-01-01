// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2169
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public class GameData : MonoBehaviour
    {
        // ---- Fields ----
        public TextAsset BarTypeNamesTextAsset; // 0x18
        public string[] BarTypeNames; // 0x20

        // ---- Methods ----

        // RVA: 0x213019C Offset: 0x213019C
        public void Init()
        {
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.BarTypeNamesTextAsset);
            this.BarTypeNames = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1); // tail call
            return;
        }

        // RVA: 0x21301C4 Offset: 0x21301C4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
