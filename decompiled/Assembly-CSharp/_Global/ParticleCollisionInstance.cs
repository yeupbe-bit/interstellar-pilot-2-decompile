// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: (global)
// TypeDefIndex: 11341
// ============================================================================
public class ParticleCollisionInstance : MonoBehaviour
{
    // ---- Fields ----
    public GameObject[] EffectsOnCollision; // 0x18
    public float DestroyTimeDelay; // 0x20
    public bool UseWorldSpacePosition; // 0x24
    public float Offset; // 0x28
    public Vector3 rotationOffset; // 0x2C
    public bool useOnlyRotationOffset; // 0x38
    public bool UseFirePointRotation; // 0x39
    public bool DestoyMainEffect; // 0x3A
    private ParticleSystem part; // 0x40
    private List<ParticleCollisionEvent> collisionEvents; // 0x48
    private ParticleSystem ps; // 0x50

    // ---- Methods ----

    // RVA: 0xBA9A3C Offset: 0xBA9A3C
    private void Start()
    {
        if ((*(0x3B06655) & 1) != 0) {
            x19 = this;
            x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
            goto L_BA9A70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        *(0x3B06655) = 1;
        x21 = &slot(methodof(UnityEngine.Component.GetComponent<ParticleSystem>()));
        L_BA9A70:
        t1 = UnityEngine.Component.GetComponent<object>(this);
        this.part = t1;
        IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
        return;
    }

    // RVA: 0xBA9A94 Offset: 0xBA9A94
    private void OnParticleCollision(GameObject other)
    {
        if ((*(0x3B06656) & 1) != 0) {
            x19 = this;
            x20 = other;
            goto L_BA9AFC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleCollisionEvent>.get_Item()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B06656) = 1;
        L_BA9AFC:
        local_50 = 0;
        local_30 = f0;
        local_38 = f0;
        t1 = UnityEngine.ParticlePhysicsExtensions.GetCollisionEvents(this.part, other, this.collisionEvents);
        local_4 = t1;
        if (t1 < 1) {
            x25 = &slot(typeof(UnityEngine.Object));
            goto L_BA9F30;
        }
        f12 = *(0x2ADDBE4);
        f13 = *(0x2ADDBE8);
        x0 = t1;
        x21 = 0;
        x22 = &slot(typeof(UnityEngine.Vector3));
        x25 = &slot(typeof(UnityEngine.Object));
        x26 = &slot(methodof(System.Collections.Generic.List<ParticleCollisionEvent>.get_Item()));
        x27 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
        L_BA9B58:
        if (this.EffectsOnCollision == 0) goto L_BA9FA0;
        if (MEM64(this.EffectsOnCollision + 0x18) < 1) goto L_BA9F20;
        x20 = this.EffectsOnCollision;
        x28 = (this.EffectsOnCollision + 0x20);
        x8 = (MEM64(this.EffectsOnCollision + 0x18) & 0xffffffff);
        L_BA9B78:
        if (x29 >= x8) goto L_BA9FA4;
        if (this.collisionEvents == 0) {
            x0 = this.collisionEvents;
            goto L_BA9FA0;
        }
        t2 = System.Collections.Generic.List<ParticleCollisionEvent>.get_Item(this.collisionEvents, x21);
        local_30 = local_8;
        local_38 = local_18;
        local_50 = local_28;
        UnityEngine.ParticleCollisionEvent.get_intersection((sp + 0x30));
        if (this.collisionEvents == 0) {
            x0 = this.collisionEvents;
            goto L_BA9FA0;
        }
        t3 = System.Collections.Generic.List<ParticleCollisionEvent>.get_Item(this.collisionEvents, x21);
        local_30 = local_8;
        local_38 = local_18;
        local_50 = local_28;
        UnityEngine.ParticleCollisionEvent.get_normal((sp + 0x30));
        if (MEM32(MEM64(x25) + 0xE0) != 0) {
            f10 = (f2 + (f2 * this.Offset));
            f8 = (f0 + (f0 * this.Offset));
            f9 = (f1 + (f1 * this.Offset));
            x23 = MEM64(x28[x29]);
            goto L_BA9C2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
        f10 = (f2 + (f2 * this.Offset));
        f8 = (f0 + (f0 * this.Offset));
        f9 = (f1 + (f1 * this.Offset));
        x23 = MEM64(x28[x29]);
        L_BA9C2C:
        t4 = UnityEngine.Object.Instantiate<object>(x23, MEM64(x27), x2);
        if (this.UseWorldSpacePosition != 0) {
            x0 = t4;
            x23 = t4;
            goto L_BA9C94;
        }
        if (t4 == 0) {
            x0 = t4;
            goto L_BA9FA0;
        }
        t5 = UnityEngine.GameObject.get_transform(t4);
        t6 = UnityEngine.Component.get_transform(this);
        if (t5 == 0) {
            x0 = t6;
            goto L_BA9FA0;
        }
        UnityEngine.Transform.set_parent(t5, t6);
        x23 = t4;
        L_BA9C94:
        if (this.UseFirePointRotation == 0) goto L_BA9CDC;
        if (x23 == 0) goto L_BA9FA0;
        t7 = UnityEngine.GameObject.get_transform(x23);
        t8 = UnityEngine.Component.get_transform(this);
        if (t8 == 0) {
            x0 = t8;
            goto L_BA9FA0;
        }
        t9 = UnityEngine.Transform.get_position(t8);
        if (t7 == 0) {
            x0 = t9;
            goto L_BA9FA0;
        }
        UnityEngine.Transform.LookAt(t7, 0);
        goto L_BA9EEC;
        L_BA9CDC:
        if (*(0x3B0666F) != 0) {
            f8 = this.rotationOffset;
            f9 = MEM64(this + 0x30);
            goto L_BA9D04;
        }
        IL2CPP_RUNTIME_CLASS_INIT(x22);
        *(0x3B0666F) = 1;
        f8 = this.rotationOffset;
        f9 = MEM64(this + 0x30);
        L_BA9D04:
        if ((((f9 - MEM64(MEM64(MEM64(x22) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x22) + 0xB8) + 0x4))) + (((f8 - MEM32(MEM64(MEM64(x22) + 0xB8))) * (f8 - MEM32(MEM64(MEM64(x22) + 0xB8)))) + ((f9 - MEM64(MEM64(MEM64(x22) + 0xB8) + 0x4)) * (f9 - MEM64(MEM64(MEM64(x22) + 0xB8) + 0x4))))) < 0) goto L_BA9D78;
        if (this.useOnlyRotationOffset == 0) goto L_BA9D78;
        if (x23 == 0) goto L_BA9FA0;
        t10 = UnityEngine.GameObject.get_transform(x23);
        t11 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
        if (t10 != 0) {
            x24 = t10;
            goto L_BA9EE0;
        }
        x0 = t11;
        goto L_BA9FA0;
        L_BA9D78:
        if (x23 == 0) goto L_BA9FA0;
        t12 = UnityEngine.GameObject.get_transform(x23);
        if (this.collisionEvents == 0) {
            x0 = t12;
            goto L_BA9FA0;
        }
        t13 = System.Collections.Generic.List<ParticleCollisionEvent>.get_Item(this.collisionEvents, x21);
        local_30 = local_8;
        local_38 = local_18;
        local_50 = local_28;
        UnityEngine.ParticleCollisionEvent.get_intersection((sp + 0x30));
        if (this.collisionEvents == 0) {
            x0 = this.collisionEvents;
            goto L_BA9FA0;
        }
        t14 = System.Collections.Generic.List<ParticleCollisionEvent>.get_Item(this.collisionEvents, x21);
        local_30 = local_8;
        local_38 = local_18;
        local_50 = local_28;
        t15 = UnityEngine.ParticleCollisionEvent.get_normal((sp + 0x30));
        if (t12 == 0) {
            x0 = t15;
            goto L_BA9FA0;
        }
        UnityEngine.Transform.LookAt(t12, 0);
        t16 = UnityEngine.GameObject.get_transform(x23);
        if (t16 == 0) {
            x0 = t16;
            goto L_BA9FA0;
        }
        UnityEngine.Transform.get_rotation(t16);
        UnityEngine.Quaternion.Internal_FromEulerRad(0);
        x24 = t16;
        L_BA9EE0:
        UnityEngine.Transform.set_rotation(x24, 0);
        L_BA9EEC:
        if (MEM32(MEM64(x25) + 0xE0) != 0) {
            f8 = this.DestroyTimeDelay;
            goto L_BA9F00;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
        f8 = this.DestroyTimeDelay;
        L_BA9F00:
        UnityEngine.Object.Destroy(x23, 0);
        if (x29 < MEM32(x20 + 0x18)) {
            x8 = MEM32(x20 + 0x18);
            goto L_BA9B78;
        }
        L_BA9F20:
        if ((x21 + 1) != t1) {
            x21 = (x21 + 1);
            goto L_BA9B58;
        }
        L_BA9F30:
        if (this.DestoyMainEffect == 0) goto L_BA9F74;
        t17 = UnityEngine.Component.get_gameObject(this);
        if (MEM32(MEM64(x25) + 0xE0) != 0) {
            f8 = this.DestroyTimeDelay;
            x19 = t17;
            goto L_BA9F60;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
        f8 = this.DestroyTimeDelay;
        x19 = t17;
        L_BA9F60:
        UnityEngine.Object.Destroy(x19, 0);
        L_BA9F74:
        return;
        L_BA9FA0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_BA9FA4:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // RVA: 0xBA9FA8 Offset: 0xBA9FA8
    public void .ctor()
    {
        if ((*(0x3B06657) & 1) != 0) {
            x19 = this;
            x20 = &slot(typeof(System.Collections.Generic.List<ParticleCollisionEvent>));
            goto L_BA9FE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleCollisionEvent>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleCollisionEvent>));
        *(0x3B06657) = 1;
        x20 = &slot(typeof(System.Collections.Generic.List<ParticleCollisionEvent>));
        L_BA9FE8:
        this.rotationOffset = 0;
        MEM64(this + 0x30) = 0;
        this.DestroyTimeDelay = 0x40a00000;
        this.useOnlyRotationOffset = 1;
        this.DestoyMainEffect = 1;
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_BAA048;
        System.Collections.Generic.List<ParticleCollisionEvent>.ctor(x0);
        this.collisionEvents = x0;
        IL2CPP_WRITE_BARRIER((this + 0x48), x0);
        UnityEngine.MonoBehaviour.ctor(this); // tail call
        return;
        L_BAA048:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
