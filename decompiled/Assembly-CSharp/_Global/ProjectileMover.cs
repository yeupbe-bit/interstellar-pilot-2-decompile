// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11342
// ============================================================================
public class ProjectileMover : MonoBehaviour
{
    // ---- Fields ----
    public float speed; // 0x18
    public float hitOffset; // 0x1C
    public bool UseFirePointRotation; // 0x20
    public Vector3 rotationOffset; // 0x24
    public GameObject hit; // 0x30
    public GameObject flash; // 0x38
    private Rigidbody rb; // 0x40
    public GameObject[] Detached; // 0x48

    // ---- Methods ----

    // RVA: 0xBAA04C Offset: 0xBAA04C
    private void Start()
    {
        if ((*(0x3B06658) & 1) != 0) {
            x19 = this;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_BAA0CC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B06658) = 1;
        x20 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody>()));
        x22 = &slot(typeof(UnityEngine.Object));
        L_BAA0CC:
        local_8 = 0;
        t1 = UnityEngine.Component.GetComponent<object>(this);
        this.rb = t1;
        IL2CPP_WRITE_BARRIER((this + 0x40), t1);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64((this + 0x40) - 0x8);
            goto L_BAA104;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64((this + 0x40) - 0x8);
        L_BAA104:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_BAA2A4;
        t3 = UnityEngine.Component.get_transform(this);
        if (t3 == 0) {
            x0 = t3;
            goto L_BAA2F8;
        }
        UnityEngine.Transform.get_position(t3);
        if (*(0x3B06670) != 0) {
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.flash;
            goto L_BAA160;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
        *(0x3B06670) = 1;
        f10 = f2;
        f8 = f0;
        f9 = f1;
        x20 = this.flash;
        L_BAA160:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BAA190;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
        f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
        f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
        f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
        x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BAA190:
        t4 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x21), x2);
        if (t4 == 0) {
            x0 = t4;
            goto L_BAA2F8;
        }
        t5 = UnityEngine.GameObject.get_transform(t4);
        t6 = UnityEngine.Component.get_gameObject(this);
        if (t6 == 0) {
            x0 = t6;
            goto L_BAA2F8;
        }
        t7 = UnityEngine.GameObject.get_transform(t6);
        if (t7 == 0) {
            x0 = t7;
            goto L_BAA2F8;
        }
        t8 = UnityEngine.Transform.get_forward(t7);
        if (t5 == 0) {
            x0 = t8;
            goto L_BAA2F8;
        }
        UnityEngine.Transform.set_forward(t5, 0);
        t9 = UnityEngine.GameObject.GetComponent<object>(t4);
        t10 = UnityEngine.Object.op_Inequality(t9, 0);
        if ((t10 & 1) == 0) {
            x20 = t4;
            goto L_BAA234;
        }
        if (t9 == 0) {
            x0 = t10;
            goto L_BAA2F8;
        }
        x0 = t9;
        x20 = t4;
        goto L_BAA268;
        L_BAA234:
        t11 = UnityEngine.GameObject.get_transform(x20);
        if (t11 == 0) {
            x0 = t11;
            goto L_BAA2F8;
        }
        t12 = UnityEngine.Transform.GetChild(t11, 0);
        if (t12 == 0) {
            x0 = t12;
            goto L_BAA2F8;
        }
        t13 = UnityEngine.Component.GetComponent<object>(t12);
        if (t13 == 0) {
            x0 = t13;
            goto L_BAA2F8;
        }
        x0 = t13;
        L_BAA268:
        t14 = UnityEngine.ParticleSystem.get_main(x0);
        local_8 = t14;
        t15 = UnityEngine.ParticleSystem.MainModule.get_duration((sp + 8));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f8 = t15;
            goto L_BAA294;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f8 = t15;
        L_BAA294:
        UnityEngine.Object.Destroy(x20, 0);
        L_BAA2A4:
        t16 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = t16;
            goto L_BAA2C8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = t16;
        L_BAA2C8:
        UnityEngine.Object.Destroy(x19, 0);
        return;
        L_BAA2F8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBAA2FC Offset: 0xBAA2FC
    private void FixedUpdate()
    {
        if (this.speed == 0) goto L_BAA354;
        t1 = UnityEngine.Component.get_transform(this);
        if (t1 == 0) {
            x0 = t1;
            goto L_BAA360;
        }
        t2 = UnityEngine.Transform.get_forward(t1);
        if (this.rb == 0) {
            x0 = t2;
            goto L_BAA360;
        }
        UnityEngine.Rigidbody.set_velocity(this.rb, 0); // tail call
        return;
        L_BAA354:
        return;
        L_BAA360:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBAA364 Offset: 0xBAA364
    private void OnCollisionEnter(Collision collision)
    {
        if ((*(0x3B06659) & 1) != 0) {
            x1 = collision;
            x19 = this;
            x20 = collision;
            goto L_BAA3D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B06659) = 1;
        L_BAA3D4:
        local_20 = f0;
        local_28 = f0;
        local_10 = f0;
        local_88 = 0;
        if (this.rb == 0) {
            x0 = this.rb;
            goto L_BAA8BC;
        }
        UnityEngine.Rigidbody.set_constraints(this.rb, 0x7e);
        this.speed = 0;
        if (collision == 0) goto L_BAA8BC;
        t1 = UnityEngine.Collision.get_contacts(collision);
        if (t1 == 0) {
            x0 = t1;
            goto L_BAA8BC;
        }
        if (MEM32(t1 + 0x18) == 0) {
            x0 = t1;
            goto L_BAA8C0;
        }
        local_10 = MEM64(t1 + 0x20);
        local_20 = MEM64(t1 + 0x28);
        local_28 = MEM64(t1 + 0x40);
        if (*(0x3B06671) != 0) {
            x0 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_BAA450;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
        *(0x3B06671) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_BAA450:
        UnityEngine.ContactPoint.get_normal((sp + 0x10));
        t2 = UnityEngine.Quaternion.FromToRotation(0, x1);
        local_8 = f1;
        local_10 = f0;
        local_4 = f2;
        t3 = UnityEngine.ContactPoint.get_point((sp + 0x10));
        UnityEngine.ContactPoint.get_normal((sp + 0x10));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f10 = this.hitOffset;
            f11 = f3;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = f1;
            f8 = f2;
            f9 = f0;
            x20 = this.hit;
            x21 = &slot(typeof(UnityEngine.Vector3));
            goto L_BAA4E8;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f10 = this.hitOffset;
        f11 = f3;
        f12 = f0;
        f13 = f1;
        f14 = f2;
        f15 = f1;
        f8 = f2;
        f9 = f0;
        x20 = this.hit;
        x21 = &slot(typeof(UnityEngine.Vector3));
        L_BAA4E8:
        t4 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_BAA7A0;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f12 = (f12 + (f9 * f10));
            f8 = (f14 + (f8 * f10));
            f9 = (f13 + (f15 * f10));
            x20 = this.hit;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BAA530;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f12 = (f12 + (f9 * f10));
        f8 = (f14 + (f8 * f10));
        f9 = (f13 + (f15 * f10));
        x20 = this.hit;
        x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BAA530:
        t5 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x23), x2);
        if (this.UseFirePointRotation == 0) {
            x0 = t5;
            x20 = t5;
            goto L_BAA638;
        }
        if (t5 == 0) {
            x0 = t5;
            goto L_BAA8BC;
        }
        t6 = UnityEngine.GameObject.get_transform(t5);
        t7 = UnityEngine.Component.get_gameObject(this);
        if (t7 == 0) {
            x0 = t7;
            goto L_BAA8BC;
        }
        t8 = UnityEngine.GameObject.get_transform(t7);
        if (t8 == 0) {
            x0 = t8;
            goto L_BAA8BC;
        }
        UnityEngine.Transform.get_rotation(t8);
        t9 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
        if (t6 == 0) {
            x0 = t9;
            goto L_BAA8BC;
        }
        x20 = t5;
        x21 = t6;
        goto L_BAA6D8;
        L_BAA638:
        if (*(0x3B0666F) != 0) {
            f8 = this.rotationOffset;
            f9 = MEM64(this + 0x28);
            goto L_BAA660;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
        *(0x3B0666F) = 1;
        f8 = this.rotationOffset;
        f9 = MEM64(this + 0x28);
        L_BAA660:
        if (x20 == 0) goto L_BAA8BC;
        t10 = UnityEngine.GameObject.get_transform(x20);
        if ((((f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(MEM64(x21) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x21) + 0xB8)))) + ((f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4))))) < 0) {
            x0 = t10;
            x21 = t10;
            goto L_BAA878;
        }
        t11 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
        if (t10 == 0) {
            x0 = t11;
            goto L_BAA8BC;
        }
        x21 = t10;
        L_BAA6D8:
        UnityEngine.Transform.set_rotation(x21, 0);
        L_BAA6E4:
        t12 = UnityEngine.GameObject.GetComponent<object>(x20);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = t12;
            goto L_BAA710;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = t12;
        L_BAA710:
        t13 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t13 & 1) == 0) goto L_BAA730;
        if (x21 == 0) {
            x0 = t13;
            goto L_BAA8BC;
        }
        x0 = x21;
        goto L_BAA764;
        L_BAA730:
        t14 = UnityEngine.GameObject.get_transform(x20);
        if (t14 == 0) {
            x0 = t14;
            goto L_BAA8BC;
        }
        t15 = UnityEngine.Transform.GetChild(t14, 0);
        if (t15 == 0) {
            x0 = t15;
            goto L_BAA8BC;
        }
        t16 = UnityEngine.Component.GetComponent<object>(t15);
        if (t16 == 0) {
            x0 = t16;
            goto L_BAA8BC;
        }
        x0 = t16;
        L_BAA764:
        t17 = UnityEngine.ParticleSystem.get_main(x0);
        local_88 = t17;
        t18 = UnityEngine.ParticleSystem.MainModule.get_duration((sp + 0x88));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f8 = t18;
            goto L_BAA790;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f8 = t18;
        L_BAA790:
        UnityEngine.Object.Destroy(x20, 0);
        L_BAA7A0:
        if (this.Detached == 0) goto L_BAA8BC;
        if (MEM64(this.Detached + 0x18) < 1) goto L_BAA820;
        x21 = this.Detached;
        x23 = 0;
        x24 = (this.Detached + 0x20);
        x8 = (MEM64(this.Detached + 0x18) & 0xffffffff);
        L_BAA7C0:
        if (x23 >= x8) goto L_BAA8C0;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64(x24[x23]);
            goto L_BAA7DC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64(x24[x23]);
        L_BAA7DC:
        t19 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t19 & 1) == 0) {
            x0 = t19;
            goto L_BAA810;
        }
        if (x20 == 0) {
            x0 = t19;
            goto L_BAA8BC;
        }
        t20 = UnityEngine.GameObject.get_transform(x20);
        if (t20 == 0) {
            x0 = t20;
            goto L_BAA8BC;
        }
        UnityEngine.Transform.set_parent(t20, 0);
        L_BAA810:
        if ((x23 + 1) < MEM32(x21 + 0x18)) {
            x23 = (x23 + 1);
            x8 = MEM32(x21 + 0x18);
            goto L_BAA7C0;
        }
        L_BAA820:
        t21 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = t21;
            goto L_BAA844;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = t21;
        L_BAA844:
        UnityEngine.Object.Destroy(x19);
        return;
        L_BAA878:
        t22 = UnityEngine.ContactPoint.get_point((sp + 0x10));
        t23 = UnityEngine.ContactPoint.get_normal((sp + 0x10));
        if (x21 == 0) {
            x0 = t23;
            goto L_BAA8BC;
        }
        UnityEngine.Transform.LookAt(x21, 0);
        goto L_BAA6E4;
        L_BAA8BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_BAA8C0:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0xBAA8C4 Offset: 0xBAA8C4
    public void .ctor()
    {
        this.rotationOffset = 0;
        MEM64(this + 0x28) = 0;
        this.speed = 0x41700000;
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
