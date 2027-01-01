// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11338
// ============================================================================
public class DemoShooting : MonoBehaviour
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
    public Animation camAnim; // 0x90

    // ---- Methods ----

    // RVA: 0xBA8A10 Offset: 0xBA8A10
    private void Start()
    {
        t1 = UnityEngine.Screen.get_dpi();
        if (t1 >= 0) {
            f8 = ?;
            x19 = this;
            goto L_BA8A38;
        }
        this.windowDpi = 0x3f800000;
        f8 = ?;
        L_BA8A38:
        t2 = UnityEngine.Screen.get_dpi();
        if (t2 < 0) goto L_BA8A64;
        t3 = UnityEngine.Screen.get_dpi();
        f8 = (t3 / 0x43480000);
        L_BA8A64:
        this.windowDpi = f8;
    }

    // RVA: 0xBA8AC0 Offset: 0xBA8AC0
    private void Update()
    {
        if ((*(0x3B06650) & 1) != 0) {
            x19 = this;
            x20 = &slot("Fire1" /* string literal */);
            goto L_BA8B48;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        IL2CPP_RUNTIME_CLASS_INIT("Horizontal" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("No camera" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Fire1" /* string literal */);
        *(0x3B06650) = 1;
        x20 = &slot("Fire1" /* string literal */);
        L_BA8B48:
        local_5c = f0;
        local_40 = f0;
        local_48 = f0;
        t1 = UnityEngine.Input.GetButtonDown(MEM64(x20));
        if ((t1 & 1) == 0) {
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BA8C50;
        }
        if (this.camAnim == 0) {
            x0 = t1;
            goto L_BA8F0C;
        }
        t2 = UnityEngine.Animation.get_clip(this.camAnim);
        if (t2 == 0) {
            x0 = t2;
            goto L_BA8F0C;
        }
        t3 = UnityEngine.Object.get_name(t2);
        t4 = UnityEngine.Animation.Play(this.camAnim, t3);
        if (this.Prefabs == 0) {
            x0 = t4;
            goto L_BA8F0C;
        }
        if (this.Prefab >= MEM32(this.Prefabs + 0x18)) {
            x0 = t4;
            goto L_BA8F10;
        }
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA8F0C;
        }
        t5 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t5 == 0) {
            x0 = t5;
            goto L_BA8F0C;
        }
        UnityEngine.Transform.get_position(t5);
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA8F0C;
        }
        t6 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t6 == 0) {
            x0 = t6;
            goto L_BA8F0C;
        }
        UnityEngine.Transform.get_rotation(t6);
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
            goto L_BA8C28;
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
        L_BA8C28:
        UnityEngine.Object.Instantiate<object>(x20, MEM64(x22), x2);
        L_BA8C50:
        t7 = UnityEngine.Input.GetMouseButton(1);
        if (this.fireCountdown > 0) {
            f8 = this.fireCountdown;
            goto L_BA8D28;
        }
        if ((t7 & 1) == 0) {
            f8 = this.fireCountdown;
            goto L_BA8D28;
        }
        if (this.Prefabs == 0) {
            x0 = t7;
            goto L_BA8F0C;
        }
        if (this.Prefab >= MEM32(this.Prefabs + 0x18)) {
            x0 = t7;
            goto L_BA8F10;
        }
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA8F0C;
        }
        t8 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t8 == 0) {
            x0 = t8;
            goto L_BA8F0C;
        }
        UnityEngine.Transform.get_position(t8);
        if (this.FirePoint == 0) {
            x0 = this.FirePoint;
            goto L_BA8F0C;
        }
        t9 = UnityEngine.GameObject.get_transform(this.FirePoint);
        if (t9 == 0) {
            x0 = t9;
            goto L_BA8F0C;
        }
        UnityEngine.Transform.get_rotation(t9);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x20 = MEM64((this.Prefabs + this.Prefab) + 0x20);
            goto L_BA8CF0;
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
        L_BA8CF0:
        UnityEngine.Object.Instantiate<object>(x20, MEM64(x22), x2);
        this.fireCountdown = (this.hSliderValue + 0);
        f8 = (this.hSliderValue + 0);
        L_BA8D28:
        t10 = UnityEngine.Time.get_deltaTime();
        this.fireCountdown = (f8 - t10);
        t11 = UnityEngine.Input.GetKey(0x61);
        if ((t11 & 1) != 0) {
            x20 = &slot("Horizontal" /* string literal */);
            x22 = 0x2add000;
            goto L_BA8D68;
        }
        t12 = UnityEngine.Input.GetAxis("Horizontal" /* string literal */);
        if (t12 >= 0) {
            x20 = &slot("Horizontal" /* string literal */);
            x22 = 0x2add000;
            goto L_BA8D88;
        }
        x20 = &slot("Horizontal" /* string literal */);
        x22 = 0x2add000;
        L_BA8D68:
        if (this.buttonSaver < MEM32(x22 + 0xBE0)) goto L_BA8D88;
        this.buttonSaver = 0;
        DemoShooting.Counter(this, -1);
        L_BA8D88:
        t13 = UnityEngine.Input.GetKey(0x64);
        if ((t13 & 1) != 0) goto L_BA8DAC;
        t14 = UnityEngine.Input.GetAxis(MEM64(x20));
        if (t14 <= 0) goto L_BA8DCC;
        L_BA8DAC:
        if (this.buttonSaver < MEM32(x22 + 0xBE0)) goto L_BA8DCC;
        this.buttonSaver = 0;
        DemoShooting.Counter(this, 1);
        L_BA8DCC:
        t15 = UnityEngine.Time.get_deltaTime();
        this.buttonSaver = (this.buttonSaver + t15);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.Cam;
            goto L_BA8DF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.Cam;
        L_BA8DF4:
        t16 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t16 & 1) == 0) goto L_BA8EBC;
        UnityEngine.Input.get_mousePosition();
        if (this.Cam == 0) {
            x0 = this.Cam;
            goto L_BA8F0C;
        }
        UnityEngine.Camera.ScreenPointToRay(this.Cam, 0);
        local_30 = local_18;
        local_20 = local_8;
        MEM64(this + 0x48) = local_18;
        this.RayMouse = local_8;
        UnityEngine.Ray.get_origin((this + 0x38));
        t17 = UnityEngine.Ray.get_direction((this + 0x38));
        t18 = UnityEngine.Physics.Raycast((sp + 0x40), 0, x2, x3);
        if ((t18 & 1) == 0) goto L_BA8EE8;
        t19 = UnityEngine.Component.get_gameObject(this);
        UnityEngine.RaycastHit.get_point((sp + 0x40));
        DemoShooting.RotateToMouseDirection(this, t19, x2);
        goto L_BA8EE8;
        L_BA8EBC:
        if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
            x19 = &slot("No camera" /* string literal */);
            goto L_BA8EDC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
        x19 = &slot("No camera" /* string literal */);
        L_BA8EDC:
        UnityEngine.Debug.Log(MEM64(x19));
        L_BA8EE8:
        return;
        L_BA8F0C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_BA8F10:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0xBA8FE4 Offset: 0xBA8FE4
    private void OnGUI()
    {
        if ((*(0x3B06651) & 1) != 0) {
            x0 = this;
            x19 = this;
            x23 = &slot(typeof(UnityEngine.GUI));
            goto L_BA905C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
        IL2CPP_RUNTIME_CLASS_INIT("Fire rate:" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use the keyboard buttons A/<- and D/-> to change projectiles!" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use and hold the right mouse button for quick shooting!" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Use left mouse button to single shoot!" /* string literal */);
        *(0x3B06651) = 1;
        x23 = &slot(typeof(UnityEngine.GUI));
        L_BA905C:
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
            goto L_BA90C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
        f8 = ?;
        f9 = ?;
        x20 = &slot("Use the keyboard buttons A/<- and D/-> to change projectiles!" /* string literal */);
        x21 = &slot("Fire rate:" /* string literal */);
        x22 = &slot("Use and hold the right mouse button for quick shooting!" /* string literal */);
        x24 = &slot("Use left mouse button to single shoot!" /* string literal */);
        L_BA90C4:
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

    // RVA: 0xBA8A7C Offset: 0xBA8A7C
    private void Counter(int count)
    {
        this.Prefab = (this.Prefab + count);
        if (this.Prefabs == 0) {
            x0 = this;
            x1 = count;
            goto L_BA8ABC;
        }
        if ((this.Prefab + count) <= (MEM32(this.Prefabs + 0x18) - 1)) {
            x8 = (MEM32(this.Prefabs + 0x18) - 1);
            x9 = (this.Prefab + count);
            goto L_BA8AAC;
        }
        x8 = 0;
        goto L_BA8AB0;
        L_BA8AAC:
        if (((x9 >> 31) & 1) == 0) goto L_BA8AB4;
        L_BA8AB0:
        this.Prefab = x8;
        L_BA8AB4:
        return;
        L_BA8ABC:
        IL2CPP_THROW_NULL_REFERENCE(this);
    }

    // RVA: 0xBA8F14 Offset: 0xBA8F14
    private void RotateToMouseDirection(GameObject obj, Vector3 destination)
    {
        if (obj == 0) {
            x0 = this;
            x1 = obj;
            x2 = destination;
            goto L_BA8FE0;
        }
        t1 = UnityEngine.GameObject.get_transform(obj);
        if (t1 == 0) {
            x0 = t1;
            goto L_BA8FE0;
        }
        UnityEngine.Transform.get_position(t1);
        this.direction = (f0 - f0);
        MEM64(this + 0x58) = (f1 - f1);
        MEM32(this + 0x58) = (f2 - f2);
        UnityEngine.Quaternion.LookRotation(0);
        this.rotation = f0;
        MEM64(this + 0x64) = f1;
        MEM64(this + 0x64) = f2;
        this.windowDpi = f3;
        t2 = UnityEngine.GameObject.get_transform(obj);
        t3 = UnityEngine.GameObject.get_transform(obj);
        if (t3 == 0) {
            x0 = t3;
            goto L_BA8FE0;
        }
        UnityEngine.Transform.get_rotation(t3);
        local_0 = 0x3f800000;
        t4 = UnityEngine.Quaternion.Lerp(0, x1, x2);
        if (t2 == 0) {
            x0 = t4;
            goto L_BA8FE0;
        }
        UnityEngine.Transform.set_localRotation(t2, 0); // tail call
        return;
        L_BA8FE0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBA9218 Offset: 0xBA9218
    public void .ctor()
    {
        this.hSliderValue = 0x3dcc;
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
