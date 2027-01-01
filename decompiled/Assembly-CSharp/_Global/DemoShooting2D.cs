// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11339
// ============================================================================
public class DemoShooting2D : MonoBehaviour
{
    // ---- Fields ----
    public GameObject FirePoint; // 0x18
    public Camera Cam; // 0x20
    public float MaxLength; // 0x28
    public GameObject[] Prefabs; // 0x30
    private Ray RayMouse; // 0x38
    private Vector3 direction; // 0x50
    private Quaternion rotation; // 0x5C
    private float windowDpi; // 0x6C
    private int Prefab; // 0x70
    private GameObject Instance; // 0x78
    private float hSliderValue; // 0x80
    private float fireCountdown; // 0x84
    private float buttonSaver; // 0x88

    // ---- Methods ----

    // RVA: 0xBA922C Offset: 0xBA922C
    private void Start()
    {
        t1 = UnityEngine.Screen.get_dpi();
        if (t1 >= 0) {
            f8 = ?;
            x19 = this;
            goto L_BA9254;
        }
        this.windowDpi = 0x3f800000;
        f8 = ?;
        L_BA9254:
        t2 = UnityEngine.Screen.get_dpi();
        if (t2 < 0) goto L_BA9280;
        t3 = UnityEngine.Screen.get_dpi();
        f8 = (t3 / 0x43480000);
        L_BA9280:
        this.windowDpi = f8;
    }

    // RVA: 0xBA92DC Offset: 0xBA92DC
    private void Update()
    {
        if ((*(0x3B06652) & 1) != 0) {
            x19 = this;
            x20 = &slot("Fire1" /* string literal */);
            goto L_BA9360;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT("Horizontal" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("No camera" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Fire1" /* string literal */);
        *(0x3B06652) = 1;
        x20 = &slot("Fire1" /* string literal */);
        L_BA9360:
        t1 = UnityEngine.Input.GetButtonDown(MEM64(x20));
        if ((t1 & 1) == 0) {
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BA942C;
        }
        if (this.Prefabs == 0) {
            x0 = t1;
            goto L_BA9708;
        }
        if (this.Prefab >= MEM32(this.Prefabs + 0x18)) {
            x0 = t1;
            goto L_BA970C;
        }
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA9708;
        }
        t2 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t2 == 0) {
            x0 = t2;
            goto L_BA9708;
        }
        UnityEngine.Transform.get_position(t2);
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA9708;
        }
        t3 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t3 == 0) {
            x0 = t3;
            goto L_BA9708;
        }
        UnityEngine.Transform.get_rotation(t3);
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x20 = MEM64((this.Prefabs + this.Prefab) + 0x20);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BA9404;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f14 = f3;
        f8 = f0;
        f9 = f1;
        x20 = MEM64((this.Prefabs + this.Prefab) + 0x20);
        x21 = &slot(typeof(UnityEngine.Object));
        x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BA9404:
        UnityEngine.Object.Instantiate<object>(x20, MEM64(x22), x2);
        L_BA942C:
        t4 = UnityEngine.Input.GetMouseButton(1);
        if (this.fireCountdown > 0) {
            f8 = this.fireCountdown;
            goto L_BA9504;
        }
        if ((t4 & 1) == 0) {
            f8 = this.fireCountdown;
            goto L_BA9504;
        }
        if (this.Prefabs == 0) {
            x0 = t4;
            goto L_BA9708;
        }
        if (this.Prefab >= MEM32(this.Prefabs + 0x18)) {
            x0 = t4;
            goto L_BA970C;
        }
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA9708;
        }
        t5 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t5 == 0) {
            x0 = t5;
            goto L_BA9708;
        }
        UnityEngine.Transform.get_position(t5);
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA9708;
        }
        t6 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t6 == 0) {
            x0 = t6;
            goto L_BA9708;
        }
        UnityEngine.Transform.get_rotation(t6);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x20 = MEM64((this.Prefabs + this.Prefab) + 0x20);
            goto L_BA94CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f14 = f3;
        f8 = f0;
        f9 = f1;
        x20 = MEM64((this.Prefabs + this.Prefab) + 0x20);
        L_BA94CC:
        UnityEngine.Object.Instantiate<object>(x20, MEM64(x22), x2);
        this.fireCountdown = (this.hSliderValue + 0);
        f8 = (this.hSliderValue + 0);
        L_BA9504:
        t7 = UnityEngine.Time.get_deltaTime();
        this.fireCountdown = (f8 - t7);
        t8 = UnityEngine.Input.GetKey(0x61);
        if ((t8 & 1) != 0) {
            x20 = &slot("Horizontal" /* string literal */);
            x22 = 0x2add000;
            goto L_BA9544;
        }
        t9 = UnityEngine.Input.GetAxis("Horizontal" /* string literal */);
        if (t9 >= 0) {
            x20 = &slot("Horizontal" /* string literal */);
            x22 = 0x2add000;
            goto L_BA9564;
        }
        x20 = &slot("Horizontal" /* string literal */);
        x22 = 0x2add000;
        L_BA9544:
        if (this.buttonSaver < MEM32(x22 + 0xBE0)) goto L_BA9564;
        this.buttonSaver = 0;
        DemoShooting2D.Counter(this, -1);
        L_BA9564:
        t10 = UnityEngine.Input.GetKey(0x64);
        if ((t10 & 1) != 0) goto L_BA9588;
        t11 = UnityEngine.Input.GetAxis(MEM64(x20));
        if (t11 <= 0) goto L_BA95A8;
        L_BA9588:
        if (this.buttonSaver < MEM32(x22 + 0xBE0)) goto L_BA95A8;
        this.buttonSaver = 0;
        DemoShooting2D.Counter(this, 1);
        L_BA95A8:
        t12 = UnityEngine.Time.get_deltaTime();
        this.buttonSaver = (this.buttonSaver + t12);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.Cam;
            goto L_BA95D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.Cam;
        L_BA95D0:
        t13 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t13 & 1) == 0) goto L_BA96C0;
        t14 = UnityEngine.Camera.get_main();
        t15 = UnityEngine.Input.get_mousePosition();
        if (t14 == 0) {
            x0 = t15;
            goto L_BA9708;
        }
        UnityEngine.Camera.ScreenToWorldPoint(t14, 0);
        t16 = UnityEngine.Component.get_transform(this);
        if (*(0x3B0666E) != 0) {
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t16;
            goto L_BA9644;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
        *(0x3B0666E) = 1;
        f10 = f2;
        f8 = f0;
        f9 = f1;
        x20 = t16;
        L_BA9644:
        t17 = UnityEngine.Component.get_transform(this);
        if (t17 == 0) {
            x0 = t17;
            goto L_BA9708;
        }
        UnityEngine.Transform.get_position(t17);
        t18 = UnityEngine.Quaternion.LookRotation(0, x1);
        if (x20 == 0) {
            x0 = t18;
            goto L_BA9708;
        }
        UnityEngine.Transform.set_rotation(x20, 0); // tail call
        return;
        L_BA96C0:
        if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
            x19 = &slot("No camera" /* string literal */);
            goto L_BA96E0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
        x19 = &slot("No camera" /* string literal */);
        L_BA96E0:
        UnityEngine.Debug.Log(MEM64(x19)); // tail call
        return;
        L_BA9708:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_BA970C:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0xBA9710 Offset: 0xBA9710
    private void OnGUI()
    {
        if ((*(0x3B06653) & 1) != 0) {
            x0 = this;
            x19 = this;
            x23 = &slot(typeof(UnityEngine.GUI));
            goto L_BA9788;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
        IL2CPP_RUNTIME_CLASS_INIT("Fire rate:" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use the keyboard buttons A/<- and D/-> to change projectiles!" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use and hold the right mouse button for quick shooting!" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use left mouse button to single shoot!" /* string literal */);
        *(0x3B06653) = 1;
        x23 = &slot(typeof(UnityEngine.GUI));
        L_BA9788:
        local_40 = 0;
        local_48 = 0;
        UnityEngine.Rect.ctor((sp + 0x40), 0, x2, x3, x4);
        if (MEM32(MEM64(x23) + 0xE0) != 0) {
            f8 = ?;
            f9 = ?;
            x20 = &slot("Use the keyboard buttons A/<- and D/-> to change projectiles!" /* string literal */);
            x21 = &slot("Fire rate:" /* string literal */);
            x22 = &slot("Use and hold the right mouse button for quick shooting!" /* string literal */);
            x24 = &slot("Use left mouse button to single shoot!" /* string literal */);
            goto L_BA97F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        f8 = ?;
        f9 = ?;
        x20 = &slot("Use the keyboard buttons A/<- and D/-> to change projectiles!" /* string literal */);
        x21 = &slot("Fire rate:" /* string literal */);
        x22 = &slot("Use and hold the right mouse button for quick shooting!" /* string literal */);
        x24 = &slot("Use left mouse button to single shoot!" /* string literal */);
        L_BA97F0:
        UnityEngine.GUI.Label(MEM64(x24), 0);
        local_30 = 0;
        local_38 = 0;
        UnityEngine.Rect.ctor((sp + 0x30), 0, x2, x3, x4);
        UnityEngine.GUI.Label(MEM64(x22), 0);
        local_20 = 0;
        local_28 = 0;
        UnityEngine.Rect.ctor((sp + 0x20), 0, x2, x3, x4);
        UnityEngine.GUI.Label(MEM64(x21), 0);
        local_10 = 0;
        local_18 = 0;
        UnityEngine.Rect.ctor((sp + 0x10), 0, x2, x3, x4);
        t1 = UnityEngine.GUI.HorizontalSlider(0, x1, x2, x3);
        this.hSliderValue = t1;
        local_0 = 0;
        local_8 = 0;
        UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
        UnityEngine.GUI.Label(MEM64(x20), 0);
        return;
    }

    // RVA: 0xBA9298 Offset: 0xBA9298
    private void Counter(int count)
    {
        this.Prefab = (this.Prefab + count);
        if (this.Prefabs == 0) {
            x0 = this;
            x1 = count;
            goto L_BA92D8;
        }
        if ((this.Prefab + count) <= (MEM32(this.Prefabs + 0x18) - 1)) {
            x8 = (MEM32(this.Prefabs + 0x18) - 1);
            x9 = (this.Prefab + count);
            goto L_BA92C8;
        }
        x8 = 0;
        goto L_BA92CC;
        L_BA92C8:
        if (((x9 >> 31) & 1) == 0) goto L_BA92D0;
        L_BA92CC:
        this.Prefab = x8;
        L_BA92D0:
        return;
        L_BA92D8:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0xBA9944 Offset: 0xBA9944
    public void .ctor()
    {
        this.hSliderValue = 0x3dcc;
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
