// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: UnityEngine.UI
// TypeDefIndex: 11349
// ============================================================================
namespace UnityEngine.UI
{
    public class VerticalFlowLayoutGroup : AbstractFlowLayoutGroup
    {
        // ---- Methods ----

        // RVA: 0xBAD440 Offset: 0xBAD440
        protected void .ctor()
        {
            MEM16(this + 0x60) = 0x101;
            UnityEngine.UI.LayoutGroup.ctor(this); // tail call
            return;
        }

        // RVA: 0xBAD450 Offset: 0xBAD450
        public override Vector2 get_Spacing()
        {
            return this;
        }

        // RVA: 0xBAD458 Offset: 0xBAD458
        public override void CalculateLayoutInputHorizontal()
        {
            UnityEngine.UI.LayoutGroup.CalculateLayoutInputHorizontal(this);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 1, 1);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 0, 1); // tail call
            return;
        }

        // RVA: 0xBAD48C Offset: 0xBAD48C
        public override void CalculateLayoutInputVertical()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 1, 1);
            UnityEngine.UI.AbstractFlowLayoutGroup.CalcAlongAxis(this, 0, 1); // tail call
            return;
        }

        // RVA: 0xBAD4B4 Offset: 0xBAD4B4
        public override void SetLayoutHorizontal()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 1, 1);
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 0, 1); // tail call
            return;
        }

        // RVA: 0xBAD4DC Offset: 0xBAD4DC
        public override void SetLayoutVertical()
        {
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 1, 1);
            UnityEngine.UI.AbstractFlowLayoutGroup.SetChildrenAlongAxis(this, 0, 1); // tail call
            return;
        }
    }
}
