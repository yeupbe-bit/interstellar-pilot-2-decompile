// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11343
// ============================================================================
public class ProjectileMover2D : MonoBehaviour
{
    // ---- Fields ----
    public float speed; // 0x18
    public float hitOffset; // 0x1C
    public bool UseFirePointRotation; // 0x20
    public Vector3 rotationOffset; // 0x24
    public GameObject hit; // 0x30
    public GameObject flash; // 0x38
    private Rigidbody2D rb; // 0x40
    public GameObject[] Detached; // 0x48

    // ---- Methods ----

    // RVA: 0xBAA8DC Offset: 0xBAA8DC
    private void Start()
    {
        if ((*(0x3B0665A) & 1) != 0) {
            x19 = this;
            x20 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody2D>()));
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_BAA95C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Rigidbody2D>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0665A) = 1;
        x20 = &slot(methodof(UnityEngine.Component.GetComponent<Rigidbody2D>()));
        x22 = &slot(typeof(UnityEngine.Object));
        L_BAA95C:
        local_8 = 0;
        t1 = UnityEngine.Component.GetComponent<object>(this);
        this.rb = t1;
        IL2CPP_WRITE_BARRIER((this + 0x40), t1);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64((this + 0x40) - 0x8);
            goto L_BAA994;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64((this + 0x40) - 0x8);
        L_BAA994:
        t2 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t2 & 1) == 0) goto L_BAAB34;
        t3 = UnityEngine.Component.get_transform(this);
        if (t3 == 0) {
            x0 = t3;
            goto L_BAAB88;
        }
        UnityEngine.Transform.get_position(t3);
        if (*(0x3B06670) != 0) {
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.flash;
            goto L_BAA9F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
        *(0x3B06670) = 1;
        f10 = f2;
        f8 = f0;
        f9 = f1;
        x20 = this.flash;
        L_BAA9F0:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
            f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
            f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
            f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BAAA20;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f11 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0xC);
        f12 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x8);
        f13 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8) + 0x4);
        f14 = MEM32(MEM64(typeof(UnityEngine.Quaternion) + 0xB8));
        x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BAAA20:
        t4 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x21), x2);
        if (t4 == 0) {
            x0 = t4;
            goto L_BAAB88;
        }
        t5 = UnityEngine.GameObject.get_transform(t4);
        t6 = UnityEngine.Component.get_gameObject(this);
        if (t6 == 0) {
            x0 = t6;
            goto L_BAAB88;
        }
        t7 = UnityEngine.GameObject.get_transform(t6);
        if (t7 == 0) {
            x0 = t7;
            goto L_BAAB88;
        }
        t8 = UnityEngine.Transform.get_forward(t7);
        if (t5 == 0) {
            x0 = t8;
            goto L_BAAB88;
        }
        UnityEngine.Transform.set_forward(t5, 0);
        t9 = UnityEngine.GameObject.GetComponent<object>(t4);
        t10 = UnityEngine.Object.op_Inequality(t9, 0);
        if ((t10 & 1) == 0) {
            x20 = t4;
            goto L_BAAAC4;
        }
        if (t9 == 0) {
            x0 = t10;
            goto L_BAAB88;
        }
        x0 = t9;
        x20 = t4;
        goto L_BAAAF8;
        L_BAAAC4:
        t11 = UnityEngine.GameObject.get_transform(x20);
        if (t11 == 0) {
            x0 = t11;
            goto L_BAAB88;
        }
        t12 = UnityEngine.Transform.GetChild(t11, 0);
        if (t12 == 0) {
            x0 = t12;
            goto L_BAAB88;
        }
        t13 = UnityEngine.Component.GetComponent<object>(t12);
        if (t13 == 0) {
            x0 = t13;
            goto L_BAAB88;
        }
        x0 = t13;
        L_BAAAF8:
        t14 = UnityEngine.ParticleSystem.get_main(x0);
        local_8 = t14;
        t15 = UnityEngine.ParticleSystem.MainModule.get_duration((sp + 8));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f8 = t15;
            goto L_BAAB24;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f8 = t15;
        L_BAAB24:
        UnityEngine.Object.Destroy(x20, 0);
        L_BAAB34:
        t16 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = t16;
            goto L_BAAB58;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = t16;
        L_BAAB58:
        UnityEngine.Object.Destroy(x19, 0);
        return;
        L_BAAB88:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBAAB8C Offset: 0xBAAB8C
    private void FixedUpdate()
    {
        if (this.speed == 0) goto L_BAABE0;
        t1 = UnityEngine.Component.get_transform(this);
        if (t1 == 0) {
            x0 = t1;
            goto L_BAABEC;
        }
        t2 = UnityEngine.Transform.get_forward(t1);
        if (this.rb == 0) {
            x0 = t2;
            goto L_BAABEC;
        }
        UnityEngine.Rigidbody2D.set_velocity(this.rb, 0); // tail call
        return;
        L_BAABE0:
        return;
        L_BAABEC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0xBAABF0 Offset: 0xBAABF0
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((*(0x3B0665B) & 1) != 0) {
            x1 = collision;
            x19 = this;
            x20 = collision;
            goto L_BAAC60;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<ParticleSystem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0665B) = 1;
        L_BAAC60:
        local_40 = 0;
        local_20 = f0;
        local_28 = f0;
        local_10 = f0;
        local_98 = 0;
        if (this.rb == 0) {
            x0 = this.rb;
            goto L_BAB148;
        }
        UnityEngine.Rigidbody2D.set_constraints(this.rb, 7);
        this.speed = 0;
        if (collision == 0) goto L_BAB148;
        t1 = UnityEngine.Collision2D.get_contacts(collision);
        if (t1 == 0) {
            x0 = t1;
            goto L_BAB148;
        }
        if (MEM32(t1 + 0x18) == 0) {
            x0 = t1;
            goto L_BAB14C;
        }
        local_10 = MEM64(t1 + 0x20);
        local_40 = MEM64(t1 + 0x50);
        local_20 = MEM64(t1 + 0x28);
        local_28 = MEM64(t1 + 0x40);
        if (*(0x3B06671) != 0) {
            x0 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_BAACE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
        *(0x3B06671) = 1;
        x22 = &slot(typeof(UnityEngine.Object));
        L_BAACE8:
        UnityEngine.ContactPoint2D.get_normal((sp + 0x10));
        t2 = UnityEngine.Quaternion.FromToRotation(0, x1);
        local_c = f0;
        t3 = UnityEngine.ContactPoint2D.get_point((sp + 0x10));
        UnityEngine.ContactPoint2D.get_normal((sp + 0x10));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f10 = f2;
            f11 = f3;
            f12 = f0;
            f13 = f1;
            f14 = f0;
            f15 = f1;
            f8 = this.hitOffset;
            f9 = f1;
            x20 = this.hit;
            x21 = &slot(typeof(UnityEngine.Vector3));
            goto L_BAAD7C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f10 = f2;
        f11 = f3;
        f12 = f0;
        f13 = f1;
        f14 = f0;
        f15 = f1;
        f8 = this.hitOffset;
        f9 = f1;
        x20 = this.hit;
        x21 = &slot(typeof(UnityEngine.Vector3));
        L_BAAD7C:
        t4 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t4 & 1) == 0) {
            x0 = t4;
            goto L_BAB030;
        }
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f12 = (f12 + (f14 * f8));
            f13 = (f13 + (f15 * f8));
            x20 = this.hit;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            goto L_BAADBC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f12 = (f12 + (f14 * f8));
        f13 = (f13 + (f15 * f8));
        x20 = this.hit;
        x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BAADBC:
        t5 = UnityEngine.Object.Instantiate<object>(x20, MEM64(x23), x2);
        if (this.UseFirePointRotation == 0) {
            x0 = t5;
            x20 = t5;
            goto L_BAAEC8;
        }
        if (t5 == 0) {
            x0 = t5;
            goto L_BAB148;
        }
        t6 = UnityEngine.GameObject.get_transform(t5);
        t7 = UnityEngine.Component.get_gameObject(this);
        if (t7 == 0) {
            x0 = t7;
            goto L_BAB148;
        }
        t8 = UnityEngine.GameObject.get_transform(t7);
        if (t8 == 0) {
            x0 = t8;
            goto L_BAB148;
        }
        UnityEngine.Transform.get_rotation(t8);
        t9 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
        if (t6 == 0) {
            x0 = t9;
            goto L_BAB148;
        }
        x20 = t5;
        x21 = t6;
        goto L_BAAF68;
        L_BAAEC8:
        if (*(0x3B0666F) != 0) {
            f8 = this.rotationOffset;
            f9 = MEM64(this + 0x28);
            goto L_BAAEF0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
        *(0x3B0666F) = 1;
        f8 = this.rotationOffset;
        f9 = MEM64(this + 0x28);
        L_BAAEF0:
        if (x20 == 0) goto L_BAB148;
        t10 = UnityEngine.GameObject.get_transform(x20);
        if ((((f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(MEM64(x21) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x21) + 0xB8)))) + ((f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x21) + 0xB8) + 0x4))))) < 0) {
            x0 = t10;
            x21 = t10;
            goto L_BAB108;
        }
        t11 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
        if (t10 == 0) {
            x0 = t11;
            goto L_BAB148;
        }
        x21 = t10;
        L_BAAF68:
        UnityEngine.Transform.set_rotation(x21, 0);
        L_BAAF74:
        t12 = UnityEngine.GameObject.GetComponent<object>(x20);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x21 = t12;
            goto L_BAAFA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x21 = t12;
        L_BAAFA0:
        t13 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t13 & 1) == 0) goto L_BAAFC0;
        if (x21 == 0) {
            x0 = t13;
            goto L_BAB148;
        }
        x0 = x21;
        goto L_BAAFF4;
        L_BAAFC0:
        t14 = UnityEngine.GameObject.get_transform(x20);
        if (t14 == 0) {
            x0 = t14;
            goto L_BAB148;
        }
        t15 = UnityEngine.Transform.GetChild(t14, 0);
        if (t15 == 0) {
            x0 = t15;
            goto L_BAB148;
        }
        t16 = UnityEngine.Component.GetComponent<object>(t15);
        if (t16 == 0) {
            x0 = t16;
            goto L_BAB148;
        }
        x0 = t16;
        L_BAAFF4:
        t17 = UnityEngine.ParticleSystem.get_main(x0);
        local_98 = t17;
        t18 = UnityEngine.ParticleSystem.MainModule.get_duration((sp + 0x98));
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            f8 = t18;
            goto L_BAB020;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        f8 = t18;
        L_BAB020:
        UnityEngine.Object.Destroy(x20, 0);
        L_BAB030:
        if (this.Detached == 0) goto L_BAB148;
        if (MEM64(this.Detached + 0x18) < 1) goto L_BAB0B0;
        x21 = this.Detached;
        x23 = 0;
        x24 = (this.Detached + 0x20);
        x8 = (MEM64(this.Detached + 0x18) & 0xffffffff);
        L_BAB050:
        if (x23 >= x8) goto L_BAB14C;
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x20 = MEM64(x24[x23]);
            goto L_BAB06C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x20 = MEM64(x24[x23]);
        L_BAB06C:
        t19 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t19 & 1) == 0) {
            x0 = t19;
            goto L_BAB0A0;
        }
        if (x20 == 0) {
            x0 = t19;
            goto L_BAB148;
        }
        t20 = UnityEngine.GameObject.get_transform(x20);
        if (t20 == 0) {
            x0 = t20;
            goto L_BAB148;
        }
        UnityEngine.Transform.set_parent(t20, 0);
        L_BAB0A0:
        if ((x23 + 1) < MEM32(x21 + 0x18)) {
            x23 = (x23 + 1);
            x8 = MEM32(x21 + 0x18);
            goto L_BAB050;
        }
        L_BAB0B0:
        t21 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x19 = t21;
            goto L_BAB0D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x19 = t21;
        L_BAB0D4:
        UnityEngine.Object.Destroy(x19);
        return;
        L_BAB108:
        t22 = UnityEngine.ContactPoint2D.get_point((sp + 0x10));
        t23 = UnityEngine.ContactPoint2D.get_normal((sp + 0x10));
        if (x21 == 0) {
            x0 = t23;
            goto L_BAB148;
        }
        UnityEngine.Transform.LookAt(x21, 0);
        goto L_BAAF74;
        L_BAB148:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_BAB14C:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0xBAB150 Offset: 0xBAB150
    public void .ctor()
    {
        this.rotationOffset = 0;
        MEM64(this + 0x28) = 0;
        this.speed = 0x41700000;
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
    }
}
