// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 4
// ============================================================================
public class TranslateTextureOffset : MonoBehaviour
{
    // ---- Fields ----
    private Material material; // 0x18
    public Vector2 ScrollRate; // 0x20
    private Vector2 textureOffset; // 0x28
    public bool UseRealTime; // 0x30

    // ---- Methods ----

    // RVA: 0x1D67C3C Offset: 0x1D67C3C
    private void Start()
    {
        if ((*(0x3B09CAD) & 1) != 0) {
            x19 = this;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<Renderer>()));
            goto L_1D67C70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Renderer>()));
        *(0x3B09CAD) = 1;
        x21 = &slot(methodof(UnityEngine.Component.GetComponent<Renderer>()));
        L_1D67C70:
        t1 = UnityEngine.Component.GetComponent<object>(this);
        if (t1 == 0) {
            x0 = t1;
            goto L_1D67CA0;
        }
        t2 = UnityEngine.Renderer.get_material(t1);
        this.material = t2;
        IL2CPP_WRITE_BARRIER((this + 0x18), t2); // tail call
        return;
        L_1D67CA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67CA4 Offset: 0x1D67CA4
    private void Update()
    {
        if ((*(0x3B09CAE) & 1) != 0) {
            x0 = this;
            x19 = this;
            goto L_1D67CD0;
        }
        IL2CPP_RUNTIME_CLASS_INIT("_MainTex" /* string literal */);
        *(0x3B09CAE) = 1;
        L_1D67CD0:
        if (this.UseRealTime == 0) goto L_1D67CE0;
        t1 = RealTime.get_deltaTime();
        f0 = t1;
        goto L_1D67CE8;
        L_1D67CE0:
        t2 = UnityEngine.Time.get_deltaTime();
        f0 = t2;
        L_1D67CE8:
        this.textureOffset = (this.textureOffset + (this.ScrollRate * f0));
        if (this.material == 0) {
            x0 = this.material;
            goto L_1D67D20;
        }
        UnityEngine.Material.SetTextureOffset(this.material, "_MainTex" /* string literal */, 0); // tail call
        return;
        L_1D67D20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D67D24 Offset: 0x1D67D24
    public void .ctor()
    {
        if (*(0x3B0670E) != 0) {
            x19 = this;
            goto L_1D67D50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
        *(0x3B0670E) = 1;
        L_1D67D50:
        this.ScrollRate = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
        this.textureOffset = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
