// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2307
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public class IPProduct : MonoBehaviour
    {
        // ---- Fields ----
        public string Id; // 0x18
        public string InternalDescription; // 0x20
        public string Name; // 0x28
        public string FullDescription; // 0x30

        // ---- Methods ----

        // RVA: 0x21506D8 Offset: 0x21506D8
        public bool get_IsPurchased()
        {
            if (this == 0) {
                x0 = this;
                goto L_21506EC;
            }
            return Pixelfactor.IP.billing.Products.HasProduct(this.Id); // tail call
            L_21506EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2150AF0 Offset: 0x2150AF0
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
