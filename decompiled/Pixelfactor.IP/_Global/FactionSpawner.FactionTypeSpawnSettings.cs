// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 983
// ============================================================================
private class FactionSpawner.FactionTypeSpawnSettings
{
    // ---- Fields ----
    private HashSet<FactionType> <EnabledFreelancerSpawns>k__BackingField; // 0x10
    private HashSet<FactionType> <EnabledGangSpawns>k__BackingField; // 0x18
    private HashSet<FactionType> <EnabledFactionSpawns>k__BackingField; // 0x20

    // ---- Methods ----

    // RVA: 0x1ED5E8C Offset: 0x1ED5E8C
    public HashSet<FactionType> get_EnabledFreelancerSpawns()
    {
        return this.<EnabledFreelancerSpawns>k__BackingField;
    }

    // RVA: 0x1ED5E94 Offset: 0x1ED5E94
    public void set_EnabledFreelancerSpawns(HashSet<FactionType> value)
    {
        this.<EnabledFreelancerSpawns>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
        return;
    }

    // RVA: 0x1ED5E9C Offset: 0x1ED5E9C
    public HashSet<FactionType> get_EnabledGangSpawns()
    {
        return this.<EnabledGangSpawns>k__BackingField;
    }

    // RVA: 0x1ED5EA4 Offset: 0x1ED5EA4
    public void set_EnabledGangSpawns(HashSet<FactionType> value)
    {
        this.<EnabledGangSpawns>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x1ED5EAC Offset: 0x1ED5EAC
    public HashSet<FactionType> get_EnabledFactionSpawns()
    {
        return this.<EnabledFactionSpawns>k__BackingField;
    }

    // RVA: 0x1ED5EB4 Offset: 0x1ED5EB4
    public void set_EnabledFactionSpawns(HashSet<FactionType> value)
    {
        this.<EnabledFactionSpawns>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
        return;
    }

    // RVA: 0x1ED3380 Offset: 0x1ED3380
    public void .ctor()
    {
        if ((*(0x3B0A8BF) & 1) != 0) {
            x19 = this;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<FactionType>));
            goto L_1ED33C4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<FactionType>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<FactionType>));
        *(0x3B0A8BF) = 1;
        x21 = &slot(typeof(System.Collections.Generic.HashSet<FactionType>));
        L_1ED33C4:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1ED3468;
        System.Collections.Generic.HashSet<Int32Enum>.ctor(x0, 0x10);
        this.<EnabledFreelancerSpawns>k__BackingField = x0;
        IL2CPP_WRITE_BARRIER((this + 0x10), x0);
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1ED3468;
        System.Collections.Generic.HashSet<Int32Enum>.ctor(x0, 0x10);
        this.<EnabledGangSpawns>k__BackingField = x0;
        IL2CPP_WRITE_BARRIER((this + 0x18), x0);
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1ED3468;
        System.Collections.Generic.HashSet<Int32Enum>.ctor(x0, 0x10);
        this.<EnabledFactionSpawns>k__BackingField = x0;
        IL2CPP_WRITE_BARRIER((this + 0x20), x0);
        System.Object.ctor(this); // tail call
        return;
        L_1ED3468:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
