// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Sandbox
// TypeDefIndex: 1717
// ============================================================================
namespace Pixelfactor.IP.Engine.Sandbox
{
    public class SandboxSectorCount : MonoBehaviour
    {
        // ---- Fields ----
        public string Name; // 0x18
        public int MinCount; // 0x20
        public int MaxCount; // 0x24

        // ---- Methods ----

        // RVA: 0x2063A40 Offset: 0x2063A40
        public void .ctor()
        {
            if ((*(0x3B0B679) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(string));
                goto L_2063A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0B679) = 1;
            x21 = &slot(typeof(string));
            L_2063A74:
            this.Name = MEM64(MEM64(MEM64(x21) + 0xB8));
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(x21) + 0xB8)));
            this.MinCount = *(0x2B43F30);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
