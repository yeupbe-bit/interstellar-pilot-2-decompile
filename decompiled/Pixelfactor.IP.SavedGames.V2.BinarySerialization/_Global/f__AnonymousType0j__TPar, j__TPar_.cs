// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7746
// ============================================================================
internal sealed class <>f__AnonymousType0<<Faction>j__TPar, <Items>j__TPar>
{
    // ---- Fields ----
    private readonly <Faction>j__TPar <Faction>i__Field; // 0x0
    private readonly <Items>j__TPar <Items>i__Field; // 0x0

    // ---- Methods ----

    public <Faction>j__TPar get_Faction() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>.get_Faction
    // RVA: 0xEEB4C0 Offset: 0xEEB4C0
    public <Faction>j__TPar get_Faction()
    {
        return MEM64(this + 0x10);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Faction
    // RVA: 0xEEC8F4 Offset: 0xEEC8F4
    public <Faction>j__TPar get_Faction()
    {
        local_b38 = MEM64(x24 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x22 = x2;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8);
            goto L_EEC944;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8));
        x19 = x1;
        x22 = x2;
        x8 = x0;
        L_EEC944:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEC954;
        x21 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EEC960;
        L_EEC954:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EEC960:
        if ((MEM8(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EEC98C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)));
        x23 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EEC98C:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x23, x0, x21);
        memcpy(x19, x23, x21);
        if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_EEC9E0;
        return x0;
        L_EEC9E0:
        __stack_chk_fail(x0);
    }

    public <Items>j__TPar get_Items() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>.get_Items
    // RVA: 0xEEB4C8 Offset: 0xEEB4C8
    public <Items>j__TPar get_Items()
    {
        return MEM64(this + 0x18);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Items
    // RVA: 0xEEC9E4 Offset: 0xEEC9E4
    public <Items>j__TPar get_Items()
    {
        local_b38 = MEM64(x24 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x22 = x2;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10);
            goto L_EECA34;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10));
        x19 = x1;
        x22 = x2;
        x8 = x0;
        L_EECA34:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EECA44;
        x21 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EECA50;
        L_EECA44:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EECA50:
        if ((MEM8(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EECA7C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)));
        x23 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EECA7C:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x23, x0, x21);
        memcpy(x19, x23, x21);
        if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_EECAD4;
        return x0;
        L_EECAD4:
        __stack_chk_fail(x0);
    }

    public void .ctor(<Faction>j__TPar Faction, <Items>j__TPar Items) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>..ctor
    // RVA: 0xEEB4D0 Offset: 0xEEB4D0
    public void .ctor(<Faction>j__TPar Faction, <Items>j__TPar Items)
    {
        System.Object.ctor(this);
        MEM64(this + 0x10) = Faction;
        IL2CPP_WRITE_BARRIER((this + 0x10), Faction);
        MEM64(this + 0x18) = Items;
        IL2CPP_WRITE_BARRIER((this + 0x18), Items); // tail call
        return;
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
    // RVA: 0xEECAD8 Offset: 0xEECAD8
    public void .ctor(<Faction>j__TPar Faction, <Items>j__TPar Items)
    {
        local_b70 = x8;
        local_b58 = MEM64(x8 + 0x28);
        local_b68 = Items;
        local_b60 = Faction;
        if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x1 = Faction;
            x19 = this;
            x2 = Items;
            x20 = Items;
            x21 = x3;
            x23 = Faction;
            x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8);
            goto L_EECB3C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8));
        x21 = x3;
        x8 = x0;
        L_EECB3C:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EECB4C;
        x25 = 8;
        goto L_EECB58;
        L_EECB4C:
        il2cpp_helper_0xB0EEE8(x8);
        x25 = (x0 - 0x10);
        L_EECB58:
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10);
            goto L_EECB70;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10));
        L_EECB70:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECB80;
        x8 = 8;
        goto L_EECB88;
        L_EECB80:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = (x0 - 0x10);
        L_EECB88:
        System.Object.ctor(this);
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8);
            x22 = x8;
            x24 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = (sp - ((x25 + 15) & 0x1fffffff0));
            x27 = x25;
            x28 = MEM64(x21 + 0x20);
            goto L_EECBE0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8));
        x22 = x8;
        x24 = (sp - ((x8 + 15) & 0x1fffffff0));
        x26 = (sp - ((x25 + 15) & 0x1fffffff0));
        x27 = x25;
        x28 = MEM64(x21 + 0x20);
        L_EECBE0:
        memcpy(x26, (MEM32(x0 + 0x28) < 0 ? Faction : (x29 - 0x60)), x27);
        if ((MEM8(MEM64(MEM64(x28 + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(x28 + 0xC0));
            goto L_EECC10;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(x28 + 0xC0)));
        L_EECC10:
        il2cpp_helper_0xB0E970(this);
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10);
            x23 = MEM64(x21 + 0x20);
            goto L_EECC40;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10));
        x23 = MEM64(x21 + 0x20);
        L_EECC40:
        memcpy(x24, (MEM32(x0 + 0x28) < 0 ? Items : (x29 - 0x68)), x22);
        if ((MEM8(MEM64(MEM64(x23 + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(x23 + 0xC0));
            goto L_EECC70;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0xC0)));
        L_EECC70:
        il2cpp_helper_0xB0E970(this);
        if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_EECCBC;
        return;
        L_EECCBC:
        __stack_chk_fail(x0);
    }

    public override bool Equals(object value) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>.Equals
    // RVA: 0xEEB514 Offset: 0xEEB514
    public override bool Equals(object value)
    {
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x1 = value;
            x19 = this;
            x20 = x2;
            x21 = value;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0));
            goto L_EEB548;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)));
        x20 = x2;
        x8 = x0;
        L_EEB548:
        if (value == 0) goto L_EEB5BC;
        if (MEM64(value) != x8) goto L_EEB5BC;
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x18));
        if ((MEM64(value) == x8 ? value : 0) == 0) goto L_EEB5CC;
        if (x0 == 0) goto L_EEB5CC;
        t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1B8))(x0, MEM64(this + 0x10), MEM64((MEM64(value) == x8 ? value : 0) + 0x10), MEM64(MEM64(x0) + 0x1C0), x4, x5, x6, x7);
        if ((t1 & 1) == 0) goto L_EEB5BC;
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38));
        if (x0 == 0) goto L_EEB5CC;
        goto MEM64(MEM64(x0) + 0x1B8); // indirect jump / switch
        L_EEB5BC:
        return 0;
        L_EEB5CC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
    // RVA: 0xEECCC0 Offset: 0xEECCC0
    public override bool Equals(object value)
    {
        local_b58 = MEM64(x23 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x1 = value;
            x19 = x2;
            x20 = value;
            x27 = this;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8);
            goto L_EECD18;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8));
        x19 = x2;
        x8 = x0;
        L_EECD18:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EECD28;
        x21 = 8;
        goto L_EECD34;
        L_EECD28:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EECD34:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EECD4C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EECD4C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECD5C;
        x8 = 8;
        goto L_EECD64;
        L_EECD5C:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = (x0 - 0x10);
        L_EECD64:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x21 = (sp - ((x8 + 15) & 0x1fffffff0));
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x24 = x8;
            x25 = (sp - ((x21 + 15) & 0x1fffffff0));
            x26 = (sp - ((x21 + 15) & 0x1fffffff0));
            x28 = x21;
            goto L_EECDC4;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x21 = (sp - ((x8 + 15) & 0x1fffffff0));
        x22 = (sp - ((x8 + 15) & 0x1fffffff0));
        x24 = x8;
        x25 = (sp - ((x21 + 15) & 0x1fffffff0));
        x26 = (sp - ((x21 + 15) & 0x1fffffff0));
        x28 = x21;
        L_EECDC4:
        if (value == 0) goto L_EECDD4;
        if (MEM64(value) == x0) goto L_EECE08;
        L_EECDD4:
        x0 = 0;
        L_EECDD8:
        if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_EED028;
        return x0;
        L_EECE08:
        local_b78 = this;
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18), 0, 0, (x29 - 0x70), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x27 = local_b70;
            goto L_EECE4C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x27 = local_b70;
        L_EECE4C:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x25, x0, x28);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EECE80;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EECE80:
        il2cpp_helper_0xB0E96C(value);
        memcpy(x26, x0, x28);
        if (x27 == 0) goto L_EED02C;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EECEB8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EECEB8:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECEC4;
        x25 = MEM64(x25);
        L_EECEC4:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EECEDC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EECEDC:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECEE8;
        x26 = MEM64(x26);
        L_EECEE8:
        local_b70 = x25;
        local_b68 = x26;
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x27) + 0x1C0) + 0x10))(MEM64(MEM64(MEM64(x27) + 0x1C0) + 0x8), MEM64(MEM64(x27) + 0x1C0), x27, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
        if (local_b5c == 0) goto L_EECDD4;
        t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38), 0, 0, (x29 - 0x70), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EECF50;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EECF50:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x21, x0, x24);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EECF8C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EECF8C:
        il2cpp_helper_0xB0E96C(value);
        memcpy(x22, x0, x24);
        if (x25 == 0) goto L_EED02C;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EECFC8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EECFC8:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECFD4;
        x21 = MEM64(x21);
        L_EECFD4:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EECFEC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EECFEC:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EECFF8;
        x22 = MEM64(x22);
        L_EECFF8:
        local_b70 = x21;
        local_b68 = x22;
        t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x25) + 0x1C0) + 0x10))(MEM64(MEM64(MEM64(x25) + 0x1C0) + 0x8), MEM64(MEM64(x25) + 0x1C0), x25, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
        x0 = (local_b5c != 0 ? 1 : 0);
        goto L_EECDD8;
        L_EED028:
        t5 = __stack_chk_fail(x0);
        x0 = t5;
        L_EED02C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    public override int GetHashCode() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>.GetHashCode
    // RVA: 0xEEB5D0 Offset: 0xEEB5D0
    public override int GetHashCode()
    {
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        if (x0 == 0) goto L_EEB658;
        t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1C8))(x0, MEM64(this + 0x10), MEM64(MEM64(x0) + 0x1D0), x3, x4, x5, x6, x7);
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x38));
        if (x0 == 0) goto L_EEB658;
        t2 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1C8))(x0, MEM64(this + 0x18), MEM64(MEM64(x0) + 0x1D0), x3, x4, x5, x6, x7);
        return ((t2 + (t1 * 0xa555)) + 0x8506);
        L_EEB658:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
    // RVA: 0xEED030 Offset: 0xEED030
    public override int GetHashCode()
    {
        local_b48 = MEM64(x26 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8);
            goto L_EED080;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8));
        x19 = x1;
        x8 = x0;
        L_EED080:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EED090;
        x23 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EED09C;
        L_EED090:
        il2cpp_helper_0xB0EEE8(x8);
        x23 = (x0 - 0x10);
        L_EED09C:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EED0B4;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EED0B4:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED0C4;
        x22 = 8;
        goto L_EED0CC;
        L_EED0C4:
        il2cpp_helper_0xB0EEE8(x0);
        x22 = (x0 - 0x10);
        L_EED0CC:
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18), 0, 0, (x29 - 0x58), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x21 = (sp - ((x22 + 15) & 0x1fffffff0));
            x24 = (sp - ((x23 + 15) & 0x1fffffff0));
            x25 = local_b58;
            goto L_EED134;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x21 = (sp - ((x22 + 15) & 0x1fffffff0));
        x24 = (sp - ((x23 + 15) & 0x1fffffff0));
        x25 = local_b58;
        L_EED134:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x24, x0, x23);
        if (x25 == 0) goto L_EED28C;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EED16C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EED16C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED178;
        x24 = MEM64(x24);
        L_EED178:
        local_b58 = x24;
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x25) + 0x1D0) + 0x10))(MEM64(MEM64(MEM64(x25) + 0x1D0) + 0x8), MEM64(MEM64(x25) + 0x1D0), x25, (x29 - 0x58), (x29 - 0x4c), x5, x6, x7);
        t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38), 0, 0, (x29 - 0x58), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x23 = x24;
            x24 = local_b4c;
            goto L_EED1DC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x23 = x24;
        x24 = local_b4c;
        L_EED1DC:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x21, x0, x22);
        if (x23 == 0) goto L_EED28C;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EED218;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EED218:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED224;
        x21 = MEM64(x21);
        L_EED224:
        local_b58 = x21;
        t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23) + 0x1D0) + 0x10))(MEM64(MEM64(MEM64(x23) + 0x1D0) + 0x8), MEM64(MEM64(x23) + 0x1D0), x23, (x29 - 0x58), (x29 - 0x4c), x5, x6, x7);
        if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) {
            x0 = t4;
            goto L_EED290;
        }
        return ((local_b4c + (x24 * 0xa555)) + 0x8506);
        L_EED28C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EED290:
        __stack_chk_fail(x0);
    }

    public override string ToString() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, object>.ToString
    // RVA: 0xEEB65C Offset: 0xEEB65C
    public override string ToString()
    {
        if ((*(0x3B0683E) & 1) != 0) {
            x19 = &slot(typeof(object[]));
            x20 = &slot("{{ Faction = {0}, Items = {1} }}" /* string literal */);
            x21 = this;
            goto L_EEB6AC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT("{{ Faction = {0}, Items = {1} }}" /* string literal */);
        *(0x3B0683E) = 1;
        x19 = &slot(typeof(object[]));
        x20 = &slot("{{ Faction = {0}, Items = {1} }}" /* string literal */);
        L_EEB6AC:
        local_8 = 0;
        il2cpp_helper_0xB0E9F0(MEM64(x19));
        local_18 = MEM64(this + 0x10);
        if (MEM64(this + 0x10) == 0) {
            x19 = x0;
            x20 = MEM64(x20);
            goto L_EEB764;
        }
        if (MEM64(this + 0x10) == 0) {
            x0 = MEM64(this + 0x10);
            x19 = x0;
            x20 = MEM64(x20);
            goto L_EEB76C;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x10)) + 0x168))(MEM64(this + 0x10), MEM64(MEM64(MEM64(this + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
        if (x0 == 0) {
            x0 = t1;
            x19 = x0;
            x20 = MEM64(x20);
            goto L_EEB76C;
        }
        x0 = t1;
        x19 = x0;
        x20 = MEM64(x20);
        x22 = t1;
        L_EEB6EC:
        if (x22 == 0) goto L_EEB704;
        il2cpp_helper_0xB0EA84(x22);
        if (x0 == 0) goto L_EEB758;
        L_EEB704:
        if (MEM32(x19 + 0x18) == 0) goto L_EEB7B4;
        MEM64(x19 + 0x20) = x22;
        IL2CPP_WRITE_BARRIER((x19 + 0x20), x22);
        local_8 = MEM64(this + 0x18);
        if (MEM64(this + 0x18) == 0) goto L_EEB770;
        if (MEM64(this + 0x18) == 0) {
            x0 = MEM64(this + 0x18);
            goto L_EEB76C;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x18)) + 0x168))(MEM64(this + 0x18), MEM64(MEM64(MEM64(this + 0x18)) + 0x170), x2, x3, x4, x5, x6, x7);
        if (t2 == 0) {
            x0 = t2;
            x21 = t2;
            goto L_EEB774;
        }
        il2cpp_helper_0xB0EA84(t2);
        if (x0 != 0) {
            x21 = t2;
            goto L_EEB774;
        }
        x21 = t2;
        L_EEB758:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
        L_EEB764:
        if (x19 != 0) {
            x22 = 0;
            goto L_EEB6EC;
        }
        L_EEB76C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EEB770:
        x21 = 0;
        L_EEB774:
        if (MEM32(x19 + 0x18) <= 1) goto L_EEB7B4;
        MEM64(x19 + 0x28) = x21;
        IL2CPP_WRITE_BARRIER((x19 + 0x28), x21);
        return System.String.Format(0, x20, x19); // tail call
        L_EEB7B4:
        il2cpp_helper_0xB0EBC8(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
    // RVA: 0xEED294 Offset: 0xEED294
    public override string ToString()
    {
        local_b58 = MEM64(x22 + 0x28);
        local_b68 = this;
        if ((*(0x3B06841) & 1) != 0) {
            x19 = x1;
            x20 = 0x3b06000;
            goto L_EED2F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT("{{ Faction = {0}, Items = {1} }}" /* string literal */);
        *(0x3B06841) = 1;
        x19 = x1;
        x20 = 0x3b06000;
        L_EED2F4:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EED30C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EED30C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED31C;
        x25 = 8;
        goto L_EED324;
        L_EED31C:
        il2cpp_helper_0xB0EEE8(x0);
        x25 = (x0 - 0x10);
        L_EED324:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EED33C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EED33C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED34C;
        x21 = 8;
        goto L_EED354;
        L_EED34C:
        il2cpp_helper_0xB0EEE8(x0);
        x21 = (x0 - 0x10);
        L_EED354:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EED36C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EED36C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EED37C;
        x0 = 0x18;
        goto L_EED380;
        L_EED37C:
        il2cpp_helper_0xB0EEE8(x0);
        L_EED380:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x20 = (sp - ((x0 + 15) & 0x1fffffff0));
            goto L_EED3B0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x20 = (sp - ((x0 + 15) & 0x1fffffff0));
        L_EED3B0:
        local_b70 = x22;
        local_b98 = x20;
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
            x28 = &slot(typeof(object[]));
            goto L_EED3D0;
        }
        x28 = &slot(typeof(object[]));
        x8 = 0x18;
        goto L_EED3D8;
        L_EED3D0:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = x0;
        L_EED3D8:
        local_b90 = (sp - ((x8 + 15) & 0x1fffffff0));
        local_b88 = (sp - ((x21 + 15) & 0x1fffffff0));
        local_b80 = (sp - ((x21 + 15) & 0x1fffffff0));
        memset((sp - ((x25 + 15) & 0x1fffffff0)), 0, x25);
        memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
        memset((sp - ((x25 + 15) & 0x1fffffff0)), 0, x25);
        local_b78 = (sp - ((x21 + 15) & 0x1fffffff0));
        memset((sp - ((x21 + 15) & 0x1fffffff0)), 0, x21);
        il2cpp_helper_0xB0E9F0(MEM64(x28));
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x20 = (sp - ((x25 + 15) & 0x1fffffff0));
            x22 = (sp - ((x25 + 15) & 0x1fffffff0));
            x23 = x0;
            x24 = (sp - ((x25 + 15) & 0x1fffffff0));
            x26 = (sp - ((x25 + 15) & 0x1fffffff0));
            x27 = (sp - ((x21 + 15) & 0x1fffffff0));
            x8 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EED4D8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x20 = (sp - ((x25 + 15) & 0x1fffffff0));
        x22 = (sp - ((x25 + 15) & 0x1fffffff0));
        x23 = x0;
        x24 = (sp - ((x25 + 15) & 0x1fffffff0));
        x26 = (sp - ((x25 + 15) & 0x1fffffff0));
        x27 = (sp - ((x21 + 15) & 0x1fffffff0));
        x8 = x0;
        L_EED4D8:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x26, x0, x25);
        memcpy(x24, x26, x25);
        memcpy(x22, x24, x25);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x28 = &slot("{{ Faction = {0}, Items = {1} }}" /* string literal */);
            goto L_EED534;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        x28 = &slot("{{ Faction = {0}, Items = {1} }}" /* string literal */);
        L_EED534:
        il2cpp_helper_0xB0EB58(x0);
        if ((x0 & 1) == 0) {
            x22 = MEM64(x28);
            goto L_EED598;
        }
        memcpy(x20, x24, x25);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x22 = MEM64(x28);
            x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            goto L_EED574;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        x22 = MEM64(x28);
        x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
        L_EED574:
        il2cpp_helper_0xB0F3D4(x0);
        if (x23 != 0) {
            x20 = local_b60;
            goto L_EED5A0;
        }
        goto L_EED730;
        L_EED598:
        if (x23 == 0) goto L_EED730;
        x20 = 0;
        L_EED5A0:
        if (x20 == 0) goto L_EED5B8;
        il2cpp_helper_0xB0EA84(x20);
        if (x0 == 0) goto L_EED6B8;
        L_EED5B8:
        if (MEM32(x23 + 0x18) == 0) goto L_EED72C;
        MEM64(x23 + 0x20) = x20;
        IL2CPP_WRITE_BARRIER((x23 + 0x20), x20);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EED5E8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EED5E8:
        il2cpp_helper_0xB0E96C(this);
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x0, x21);
        memcpy(x27, (sp - ((x21 + 15) & 0x1fffffff0)), x21);
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x27, x21);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x20 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EED648;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x20 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EED648:
        il2cpp_helper_0xB0EB58(x0);
        if ((x0 & 1) == 0) goto L_EED6C4;
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x27, x21);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            goto L_EED684;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
        L_EED684:
        il2cpp_helper_0xB0F3D4(x0);
        if (local_b60 == 0) {
            x19 = local_b60;
            goto L_EED6C8;
        }
        il2cpp_helper_0xB0EA84(local_b60);
        if (x0 != 0) {
            x19 = local_b60;
            goto L_EED6C8;
        }
        L_EED6B8:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
        L_EED6C4:
        x19 = 0;
        L_EED6C8:
        if (MEM32(x23 + 0x18) <= 1) goto L_EED72C;
        MEM64(x23 + 0x28) = x19;
        IL2CPP_WRITE_BARRIER((x23 + 0x28), x19);
        t1 = System.String.Format(0, x22, x23);
        if (MEM64(x22 + 0x28) != MEM64(x22 + 0x28)) {
            x0 = t1;
            goto L_EED734;
        }
        return t1;
        L_EED72C:
        il2cpp_helper_0xB0EBC8(x0);
        L_EED730:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EED734:
        __stack_chk_fail(x0);
    }
}
