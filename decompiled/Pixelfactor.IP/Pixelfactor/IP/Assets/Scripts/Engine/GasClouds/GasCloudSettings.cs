// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Assets.Scripts.Engine.GasClouds
// TypeDefIndex: 1049
// ============================================================================
namespace Pixelfactor.IP.Assets.Scripts.Engine.GasClouds
{
    public class GasCloudSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float TransitionRate; // 0x18
        public float BilboardMaxScale; // 0x1C
        public float BilboardMaxScaleReferenceRadius; // 0x20

        // ---- Methods ----

        // RVA: 0x1F062B0 Offset: 0x1F062B0
        public void .ctor()
        {
            this.BilboardMaxScaleReferenceRadius = 0x457a0000;
            this.TransitionRate = *(0x2B424B0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
