// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 204
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class RepeatableButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        // ---- Fields ----
        private bool pressed; // 0x18

        // ---- Methods ----

        // RVA: 0x1F99F18 Offset: 0x1F99F18
        public void OnPointerDown(PointerEventData eventData)
        {
            this.pressed = 1;
            return;
        }

        // RVA: 0x1F99F24 Offset: 0x1F99F24
        public void OnPointerUp(PointerEventData eventData)
        {
            this.pressed = 0;
            return;
        }

        // RVA: 0x1F99F2C Offset: 0x1F99F2C
        private void OnDisable()
        {
            this.pressed = 0;
            return;
        }

        // RVA: 0x1F99F34 Offset: 0x1F99F34
        public bool get_IsPressed()
        {
            return this.pressed;
        }

        // RVA: 0x1F99F3C Offset: 0x1F99F3C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
