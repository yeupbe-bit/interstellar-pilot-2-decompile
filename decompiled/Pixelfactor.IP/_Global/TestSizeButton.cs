// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 3
// ============================================================================
public class TestSizeButton : MonoBehaviour
{
    // ---- Fields ----
    public Graphic Graphic; // 0x18

    // ---- Methods ----

    // RVA: 0x1D67B20 Offset: 0x1D67B20
    private void Start()
    {
        return;
    }

    // RVA: 0x1D67B24 Offset: 0x1D67B24
    private void Update()
    {
        return;
    }

    // RVA: 0x1D67B28 Offset: 0x1D67B28
    private void OnGui()
    {
        if ((*(0x3B09CAC) & 1) != 0) {
            x19 = this;
            goto L_1D67B64;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
        IL2CPP_RUNTIME_CLASS_INIT("Width: " /* string literal */);
        *(0x3B09CAC) = 1;
        L_1D67B64:
        local_10 = 0;
        local_18 = 0;
        local_2c = 0;
        local_0 = 0;
        local_8 = 0;
        UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
        if (this.Graphic == 0) {
            x0 = this.Graphic;
            goto L_1D67C30;
        }
        t1 = UnityEngine.UI.Graphic.get_rectTransform(this.Graphic);
        if (t1 == 0) {
            x0 = t1;
            goto L_1D67C30;
        }
        t2 = UnityEngine.RectTransform.get_rect(t1);
        local_10 = f0;
        local_18 = f1;
        local_18 = f2;
        local_20 = f3;
        t3 = UnityEngine.Rect.get_width((sp + 0x10));
        local_2c = t3;
        t4 = System.Single.ToString((sp + 0x2c));
        t5 = System.String.Concat("Width: " /* string literal */, t4);
        if (MEM32(typeof(UnityEngine.GUI) + 0xE0) != 0) {
            x19 = t5;
            goto L_1D67C0C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.GUI));
        x19 = t5;
        L_1D67C0C:
        UnityEngine.GUI.Label(x19, 0);
        return;
        L_1D67C30:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67C34 Offset: 0x1D67C34
    public void .ctor()
    {
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
