// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1144
// ============================================================================
public struct UnitRecentAttacksLog.RecentAttackDetail
{
    // ---- Fields ----
    public float MostRecentAttack; // 0x0
    public float LastBroadcastTime; // 0x4
    public float AttackStartTime; // 0x8
    public Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit> AttacksByInflictor; // 0x10

    // ---- Methods ----

    // RVA: 0x1F30318 Offset: 0x1F30318
    public void .ctor(float attackStartTime)
    {
        if ((*(0x3B0AC50) & 1) != 0) {
            f8 = f0;
            x1 = attackStartTime;
            x19 = this;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>));
            goto L_1F30360;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>));
        *(0x3B0AC50) = 1;
        f8 = f0;
        x20 = &slot(typeof(System.Collections.Generic.Dictionary<Unit, UnitRecentAttacksLog.RecentAttackDetailByUnit>));
        L_1F30360:
        this.MostRecentAttack = f8;
        this.LastBroadcastTime = 0;
        this.AttackStartTime = f8;
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1F303AC;
        System.Collections.Generic.Dictionary<object, UnitRecentAttacksLog.RecentAttackDetailByUnit>.ctor(x0, 4);
        this.AttacksByInflictor = x0;
        IL2CPP_WRITE_BARRIER((this + 0x10), x0); // tail call
        return;
        L_1F303AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
