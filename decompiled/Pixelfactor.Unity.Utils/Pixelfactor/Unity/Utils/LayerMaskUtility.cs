// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.Unity.Utils
// TypeDefIndex: 11596
// ============================================================================
namespace Pixelfactor.Unity.Utils
{
    public class LayerMaskUtility
    {
        // ---- Methods ----

        // RVA: 0x21FF938 Offset: 0x21FF938
        public static int CombineMasks(LayerMask m1, LayerMask m2)
        {
            t1 = UnityEngine.LayerMask.op_Implicit((m1 & 0xffffffff));
            t2 = UnityEngine.LayerMask.op_Implicit((m2 & 0xffffffff));
            return (t2 | t1);
        }

        // RVA: 0x21FF970 Offset: 0x21FF970
        public static int CombineMasks(int maskValue, LayerMask m2)
        {
            t1 = UnityEngine.LayerMask.op_Implicit((m2 & 0xffffffff));
            return (t1 | maskValue);
        }

        // RVA: 0x21FF990 Offset: 0x21FF990
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
