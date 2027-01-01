// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: UnityEngine.UI
// TypeDefIndex: 11348
// ============================================================================
namespace UnityEngine.UI
{
    public class HorizontalFlowLayoutGroup : AbstractFlowLayoutGroup
    {
        // ---- Methods ----

        // RVA: 0xBAD384 Offset: 0xBAD384
        protected void .ctor()
        {
            MEM16(this + 0x60) = 0x101;
            UnityEngine.UI.LayoutGroup.ctor(this); // tail call
            return;
        }

        // RVA: 0xBAD394 Offset: 0xBAD394
        public override void CalculateLayoutInputHorizontal()
        {
            UnityEngine.UI.LayoutGroup.CalculateLayoutInputHorizontal(this);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 0, 0);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 1, 0); // tail call
            return;
        }

        // RVA: 0xBAD3C8 Offset: 0xBAD3C8
        public override void CalculateLayoutInputVertical()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 0, 0);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 1, 0); // tail call
            return;
        }

        // RVA: 0xBAD3F0 Offset: 0xBAD3F0
        public override void SetLayoutHorizontal()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 0, 0);
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 1, 0); // tail call
            return;
        }

        // RVA: 0xBAD418 Offset: 0xBAD418
        public override void SetLayoutVertical()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 0, 0);
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 1, 0); // tail call
            return;
        }
    }
}
