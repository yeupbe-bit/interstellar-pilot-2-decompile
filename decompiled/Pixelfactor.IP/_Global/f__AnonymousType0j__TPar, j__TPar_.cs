// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1
// ============================================================================
internal sealed class <>f__AnonymousType0<<TrackName>j__TPar, <Count>j__TPar>
{
    // ---- Fields ----
    private readonly <TrackName>j__TPar <TrackName>i__Field; // 0x0
    private readonly <Count>j__TPar <Count>i__Field; // 0x0

    // ---- Methods ----

    public <TrackName>j__TPar get_TrackName() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>.get_TrackName
    // RVA: 0xEEB1D0 Offset: 0xEEB1D0
    public <TrackName>j__TPar get_TrackName()
    {
        return MEM64(this + 0x10);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_TrackName
    // RVA: 0xEEBAB0 Offset: 0xEEBAB0
    public <TrackName>j__TPar get_TrackName()
    {
        local_b38 = MEM64(x24 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x22 = x2;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8);
            goto L_EEBB00;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8));
        x19 = x1;
        x22 = x2;
        x8 = x0;
        L_EEBB00:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEBB10;
        x21 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EEBB1C;
        L_EEBB10:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EEBB1C:
        if ((MEM8(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EEBB48;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)));
        x23 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EEBB48:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x23, x0, x21);
        memcpy(x19, x23, x21);
        if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_EEBB9C;
        return x0;
        L_EEBB9C:
        __stack_chk_fail(x0);
    }

    public <Count>j__TPar get_Count() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>.get_Count
    // RVA: 0xEEB1D8 Offset: 0xEEB1D8
    public <Count>j__TPar get_Count()
    {
        return MEM32(this + 0x18);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
    // RVA: 0xEEBBA0 Offset: 0xEEBBA0
    public <Count>j__TPar get_Count()
    {
        local_b38 = MEM64(x24 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x22 = x2;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10);
            goto L_EEBBF0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x10));
        x19 = x1;
        x22 = x2;
        x8 = x0;
        L_EEBBF0:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEBC00;
        x21 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EEBC0C;
        L_EEBC00:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EEBC0C:
        if ((MEM8(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0));
            x23 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EEBC38;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x22 + 0x20) + 0xC0)));
        x23 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EEBC38:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x23, x0, x21);
        memcpy(x19, x23, x21);
        if (MEM64(x24 + 0x28) != MEM64(x24 + 0x28)) goto L_EEBC90;
        return x0;
        L_EEBC90:
        __stack_chk_fail(x0);
    }

    public void .ctor(<TrackName>j__TPar TrackName, <Count>j__TPar Count) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>..ctor
    // RVA: 0xEEB1E0 Offset: 0xEEB1E0
    public void .ctor(<TrackName>j__TPar TrackName, <Count>j__TPar Count)
    {
        System.Object.ctor(this);
        MEM64(this + 0x10) = TrackName;
        IL2CPP_WRITE_BARRIER((this + 0x10), TrackName);
        MEM32((this + 0x10) + 0x8) = Count;
        return;
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
    // RVA: 0xEEBC94 Offset: 0xEEBC94
    public void .ctor(<TrackName>j__TPar TrackName, <Count>j__TPar Count)
    {
        local_b70 = x8;
        local_b58 = MEM64(x8 + 0x28);
        local_b68 = Count;
        local_b60 = TrackName;
        if ((MEM8(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x1 = TrackName;
            x19 = this;
            x2 = Count;
            x20 = Count;
            x21 = x3;
            x23 = TrackName;
            x8 = MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8);
            goto L_EEBCF8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x3 + 0x20) + 0xC0) + 0x8));
        x21 = x3;
        x8 = x0;
        L_EEBCF8:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEBD08;
        x25 = 8;
        goto L_EEBD14;
        L_EEBD08:
        il2cpp_helper_0xB0EEE8(x8);
        x25 = (x0 - 0x10);
        L_EEBD14:
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10);
            goto L_EEBD2C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10));
        L_EEBD2C:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEBD3C;
        x8 = 8;
        goto L_EEBD44;
        L_EEBD3C:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = (x0 - 0x10);
        L_EEBD44:
        System.Object.ctor(this);
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8);
            x22 = x8;
            x24 = (sp - ((x8 + 15) & 0x1fffffff0));
            x26 = (sp - ((x25 + 15) & 0x1fffffff0));
            x27 = x25;
            x28 = MEM64(x21 + 0x20);
            goto L_EEBD9C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x8));
        x22 = x8;
        x24 = (sp - ((x8 + 15) & 0x1fffffff0));
        x26 = (sp - ((x25 + 15) & 0x1fffffff0));
        x27 = x25;
        x28 = MEM64(x21 + 0x20);
        L_EEBD9C:
        memcpy(x26, (MEM32(x0 + 0x28) < 0 ? TrackName : (x29 - 0x60)), x27);
        if ((MEM8(MEM64(MEM64(x28 + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(x28 + 0xC0));
            goto L_EEBDCC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(x28 + 0xC0)));
        L_EEBDCC:
        il2cpp_helper_0xB0E970(this);
        if ((MEM8(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10);
            x23 = MEM64(x21 + 0x20);
            goto L_EEBDFC;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x21 + 0x20) + 0xC0) + 0x10));
        x23 = MEM64(x21 + 0x20);
        L_EEBDFC:
        memcpy(x24, (MEM32(x0 + 0x28) < 0 ? Count : (x29 - 0x68)), x22);
        if ((MEM8(MEM64(MEM64(x23 + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(x23 + 0xC0));
            goto L_EEBE2C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(x23 + 0xC0)));
        L_EEBE2C:
        il2cpp_helper_0xB0E970(this);
        if (MEM64(x8 + 0x28) != MEM64(x8 + 0x28)) goto L_EEBE78;
        return;
        L_EEBE78:
        __stack_chk_fail(x0);
    }

    public override bool Equals(object value) { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>.Equals
    // RVA: 0xEEB21C Offset: 0xEEB21C
    public override bool Equals(object value)
    {
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x1 = value;
            x19 = this;
            x20 = x2;
            x21 = value;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0));
            goto L_EEB250;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0)));
        x20 = x2;
        x8 = x0;
        L_EEB250:
        if (value == 0) goto L_EEB2C4;
        if (MEM64(value) != x8) goto L_EEB2C4;
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x18));
        if ((MEM64(value) == x8 ? value : 0) == 0) goto L_EEB2D4;
        if (x0 == 0) goto L_EEB2D4;
        t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1B8))(x0, MEM64(this + 0x10), MEM64((MEM64(value) == x8 ? value : 0) + 0x10), MEM64(MEM64(x0) + 0x1C0), x4, x5, x6, x7);
        if ((t1 & 1) == 0) goto L_EEB2C4;
        il2cpp_helper_0x8B3C84(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x38));
        if (x0 == 0) goto L_EEB2D4;
        goto MEM64(MEM64(x0) + 0x1B8); // indirect jump / switch
        L_EEB2C4:
        return 0;
        L_EEB2D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
    // RVA: 0xEEBE7C Offset: 0xEEBE7C
    public override bool Equals(object value)
    {
        local_b58 = MEM64(x23 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x1 = value;
            x19 = x2;
            x20 = value;
            x27 = this;
            x8 = MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8);
            goto L_EEBED4;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x2 + 0x20) + 0xC0) + 0x8));
        x19 = x2;
        x8 = x0;
        L_EEBED4:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEBEE4;
        x21 = 8;
        goto L_EEBEF0;
        L_EEBEE4:
        il2cpp_helper_0xB0EEE8(x8);
        x21 = (x0 - 0x10);
        L_EEBEF0:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEBF08;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEBF08:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEBF18;
        x8 = 8;
        goto L_EEBF20;
        L_EEBF18:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = (x0 - 0x10);
        L_EEBF20:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x21 = (sp - ((x8 + 15) & 0x1fffffff0));
            x22 = (sp - ((x8 + 15) & 0x1fffffff0));
            x24 = x8;
            x25 = (sp - ((x21 + 15) & 0x1fffffff0));
            x26 = (sp - ((x21 + 15) & 0x1fffffff0));
            x28 = x21;
            goto L_EEBF80;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x21 = (sp - ((x8 + 15) & 0x1fffffff0));
        x22 = (sp - ((x8 + 15) & 0x1fffffff0));
        x24 = x8;
        x25 = (sp - ((x21 + 15) & 0x1fffffff0));
        x26 = (sp - ((x21 + 15) & 0x1fffffff0));
        x28 = x21;
        L_EEBF80:
        if (value == 0) goto L_EEBF90;
        if (MEM64(value) == x0) goto L_EEBFC4;
        L_EEBF90:
        x0 = 0;
        L_EEBF94:
        if (MEM64(x23 + 0x28) != MEM64(x23 + 0x28)) goto L_EEC1E4;
        return x0;
        L_EEBFC4:
        local_b78 = this;
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18), 0, 0, (x29 - 0x70), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x27 = local_b70;
            goto L_EEC008;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x27 = local_b70;
        L_EEC008:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x25, x0, x28);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EEC03C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EEC03C:
        il2cpp_helper_0xB0E96C(value);
        memcpy(x26, x0, x28);
        if (x27 == 0) goto L_EEC1E8;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EEC074;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EEC074:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC080;
        x25 = MEM64(x25);
        L_EEC080:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EEC098;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EEC098:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC0A4;
        x26 = MEM64(x26);
        L_EEC0A4:
        local_b70 = x25;
        local_b68 = x26;
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x27) + 0x1C0) + 0x10))(MEM64(MEM64(MEM64(x27) + 0x1C0) + 0x8), MEM64(MEM64(x27) + 0x1C0), x27, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
        if (local_b5c == 0) goto L_EEBF90;
        t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38), 0, 0, (x29 - 0x70), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EEC10C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EEC10C:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x21, x0, x24);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EEC148;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EEC148:
        il2cpp_helper_0xB0E96C(value);
        memcpy(x22, x0, x24);
        if (x25 == 0) goto L_EEC1E8;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEC184;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEC184:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC190;
        x21 = MEM64(x21);
        L_EEC190:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEC1A8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEC1A8:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC1B4;
        x22 = MEM64(x22);
        L_EEC1B4:
        local_b70 = x21;
        local_b68 = x22;
        t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x25) + 0x1C0) + 0x10))(MEM64(MEM64(MEM64(x25) + 0x1C0) + 0x8), MEM64(MEM64(x25) + 0x1C0), x25, (x29 - 0x70), (x29 - 0x5c), x5, x6, x7);
        x0 = (local_b5c != 0 ? 1 : 0);
        goto L_EEBF94;
        L_EEC1E4:
        t5 = __stack_chk_fail(x0);
        x0 = t5;
        L_EEC1E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    public override int GetHashCode() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>.GetHashCode
    // RVA: 0xEEB2D8 Offset: 0xEEB2D8
    public override int GetHashCode()
    {
        il2cpp_helper_0x8B3EF4(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x18));
        if (x0 == 0) goto L_EEB360;
        t1 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1C8))(x0, MEM64(this + 0x10), MEM64(MEM64(x0) + 0x1D0), x3, x4, x5, x6, x7);
        il2cpp_helper_0x8B3C84(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x38));
        if (x0 == 0) goto L_EEB360;
        t2 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x1C8))(x0, MEM32(this + 0x18), MEM64(MEM64(x0) + 0x1D0), x3, x4, x5, x6, x7);
        return ((t2 + (t1 * 0xa555)) + 0xc4b);
        L_EEB360:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
    // RVA: 0xEEC1EC Offset: 0xEEC1EC
    public override int GetHashCode()
    {
        local_b48 = MEM64(x26 + 0x28);
        if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x19 = x1;
            x20 = this;
            x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8);
            goto L_EEC23C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8));
        x19 = x1;
        x8 = x0;
        L_EEC23C:
        if (((MEM32(x8 + 0x28) >> 31) & 1) != 0) goto L_EEC24C;
        x23 = 8;
        x9 = MEM32(x8 + 0x28);
        goto L_EEC258;
        L_EEC24C:
        il2cpp_helper_0xB0EEE8(x8);
        x23 = (x0 - 0x10);
        L_EEC258:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEC270;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEC270:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC280;
        x22 = 8;
        goto L_EEC288;
        L_EEC280:
        il2cpp_helper_0xB0EEE8(x0);
        x22 = (x0 - 0x10);
        L_EEC288:
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x18), 0, 0, (x29 - 0x58), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x21 = (sp - ((x22 + 15) & 0x1fffffff0));
            x24 = (sp - ((x23 + 15) & 0x1fffffff0));
            x25 = local_b58;
            goto L_EEC2F0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x21 = (sp - ((x22 + 15) & 0x1fffffff0));
        x24 = (sp - ((x23 + 15) & 0x1fffffff0));
        x25 = local_b58;
        L_EEC2F0:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x24, x0, x23);
        if (x25 == 0) goto L_EEC448;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EEC328;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EEC328:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC334;
        x24 = MEM64(x24);
        L_EEC334:
        local_b58 = x24;
        t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x25) + 0x1D0) + 0x10))(MEM64(MEM64(MEM64(x25) + 0x1D0) + 0x8), MEM64(MEM64(x25) + 0x1D0), x25, (x29 - 0x58), (x29 - 0x4c), x5, x6, x7);
        t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38) + 0x10))(MEM64(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38)), MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x38), 0, 0, (x29 - 0x58), x5, x6, x7);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            x23 = x24;
            x24 = local_b4c;
            goto L_EEC398;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x23 = x24;
        x24 = local_b4c;
        L_EEC398:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x21, x0, x22);
        if (x23 == 0) goto L_EEC448;
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEC3D4;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEC3D4:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC3E0;
        x21 = MEM64(x21);
        L_EEC3E0:
        local_b58 = x21;
        t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(x23) + 0x1D0) + 0x10))(MEM64(MEM64(MEM64(x23) + 0x1D0) + 0x8), MEM64(MEM64(x23) + 0x1D0), x23, (x29 - 0x58), (x29 - 0x4c), x5, x6, x7);
        if (MEM64(x26 + 0x28) != MEM64(x26 + 0x28)) {
            x0 = t4;
            goto L_EEC44C;
        }
        return ((local_b4c + (x24 * 0xa555)) + 0xc4b);
        L_EEC448:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EEC44C:
        __stack_chk_fail(x0);
    }

    public override string ToString() { /* no native body (RVA: -1) */ }

    // GenericInstMethod: <>f__AnonymousType0<object, int>.ToString
    // RVA: 0xEEB364 Offset: 0xEEB364
    public override string ToString()
    {
        if ((*(0x3B0683D) & 1) != 0) {
            x19 = &slot(typeof(object[]));
            x20 = &slot("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
            x21 = x1;
            x22 = this;
            goto L_EEB3B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
        *(0x3B0683D) = 1;
        x19 = &slot(typeof(object[]));
        x20 = &slot("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
        x21 = x1;
        L_EEB3B8:
        local_4 = 0;
        il2cpp_helper_0xB0E9F0(MEM64(x19));
        local_8 = MEM64(this + 0x10);
        if (MEM64(this + 0x10) == 0) {
            x19 = x0;
            x20 = MEM64(x20);
            goto L_EEB4A4;
        }
        if (MEM64(this + 0x10) == 0) {
            x0 = MEM64(this + 0x10);
            goto L_EEB4AC;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x10)) + 0x168))(MEM64(this + 0x10), MEM64(MEM64(MEM64(this + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
        if (x0 == 0) {
            x0 = t1;
            goto L_EEB4AC;
        }
        x0 = t1;
        x19 = x0;
        x20 = MEM64(x20);
        x23 = t1;
        L_EEB3F8:
        if (x23 == 0) goto L_EEB410;
        il2cpp_helper_0xB0EA84(x23);
        if (x0 == 0) goto L_EEB4B4;
        L_EEB410:
        if (MEM32(x19 + 0x18) == 0) goto L_EEB4B0;
        MEM64(x19 + 0x20) = x23;
        IL2CPP_WRITE_BARRIER((x19 + 0x20), x23);
        local_4 = MEM32(this + 0x18);
        t2 = System.Int32.ToString((sp + 4));
        if (t2 == 0) {
            x0 = t2;
            x21 = t2;
            goto L_EEB460;
        }
        il2cpp_helper_0xB0EA84(t2);
        if (x0 == 0) goto L_EEB4B4;
        x21 = t2;
        L_EEB460:
        if (MEM32(x19 + 0x18) <= 1) goto L_EEB4B0;
        MEM64(x19 + 0x28) = x21;
        IL2CPP_WRITE_BARRIER((x19 + 0x28), x21);
        t3 = System.String.Format(0, x20, x19);
        return t3;
        L_EEB4A4:
        if (x19 != 0) {
            x23 = 0;
            goto L_EEB3F8;
        }
        L_EEB4AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EEB4B0:
        il2cpp_helper_0xB0EBC8(x0);
        L_EEB4B4:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
    }

    // GenericInstMethod: <>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
    // RVA: 0xEEC450 Offset: 0xEEC450
    public override string ToString()
    {
        local_b58 = MEM64(x22 + 0x28);
        local_b68 = this;
        if ((*(0x3B06840) & 1) != 0) {
            x19 = x1;
            x20 = 0x3b06000;
            goto L_EEC4B0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
        IL2CPP_RUNTIME_CLASS_INIT("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
        *(0x3B06840) = 1;
        x19 = x1;
        x20 = 0x3b06000;
        L_EEC4B0:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EEC4C8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EEC4C8:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC4D8;
        x25 = 8;
        goto L_EEC4E0;
        L_EEC4D8:
        il2cpp_helper_0xB0EEE8(x0);
        x25 = (x0 - 0x10);
        L_EEC4E0:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            goto L_EEC4F8;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        L_EEC4F8:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC508;
        x21 = 8;
        goto L_EEC510;
        L_EEC508:
        il2cpp_helper_0xB0EEE8(x0);
        x21 = (x0 - 0x10);
        L_EEC510:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            goto L_EEC528;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        L_EEC528:
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) goto L_EEC538;
        x0 = 0x18;
        goto L_EEC53C;
        L_EEC538:
        il2cpp_helper_0xB0EEE8(x0);
        L_EEC53C:
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x20 = (sp - ((x0 + 15) & 0x1fffffff0));
            goto L_EEC56C;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x20 = (sp - ((x0 + 15) & 0x1fffffff0));
        L_EEC56C:
        local_b70 = x22;
        local_b98 = x20;
        if (((MEM32(x0 + 0x28) >> 31) & 1) != 0) {
            x28 = &slot(typeof(object[]));
            goto L_EEC58C;
        }
        x28 = &slot(typeof(object[]));
        x8 = 0x18;
        goto L_EEC594;
        L_EEC58C:
        il2cpp_helper_0xB0EEE8(x0);
        x8 = x0;
        L_EEC594:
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
            goto L_EEC694;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        x20 = (sp - ((x25 + 15) & 0x1fffffff0));
        x22 = (sp - ((x25 + 15) & 0x1fffffff0));
        x23 = x0;
        x24 = (sp - ((x25 + 15) & 0x1fffffff0));
        x26 = (sp - ((x25 + 15) & 0x1fffffff0));
        x27 = (sp - ((x21 + 15) & 0x1fffffff0));
        x8 = x0;
        L_EEC694:
        il2cpp_helper_0xB0E96C(this);
        memcpy(x26, x0, x25);
        memcpy(x24, x26, x25);
        memcpy(x22, x24, x25);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x28 = &slot("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
            goto L_EEC6F0;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        x28 = &slot("{{ TrackName = {0}, Count = {1} }}" /* string literal */);
        L_EEC6F0:
        il2cpp_helper_0xB0EB58(x0);
        if ((x0 & 1) == 0) {
            x22 = MEM64(x28);
            goto L_EEC754;
        }
        memcpy(x20, x24, x25);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8);
            x22 = MEM64(x28);
            x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            goto L_EEC730;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x8));
        x22 = MEM64(x28);
        x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
        L_EEC730:
        il2cpp_helper_0xB0F3D4(x0);
        if (x23 != 0) {
            x20 = local_b60;
            goto L_EEC75C;
        }
        goto L_EEC8EC;
        L_EEC754:
        if (x23 == 0) goto L_EEC8EC;
        x20 = 0;
        L_EEC75C:
        if (x20 == 0) goto L_EEC774;
        il2cpp_helper_0xB0EA84(x20);
        if (x0 == 0) goto L_EEC874;
        L_EEC774:
        if (MEM32(x23 + 0x18) == 0) goto L_EEC8E8;
        MEM64(x23 + 0x20) = x20;
        IL2CPP_WRITE_BARRIER((x23 + 0x20), x20);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0));
            goto L_EEC7A4;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0)));
        L_EEC7A4:
        il2cpp_helper_0xB0E96C(this);
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x0, x21);
        memcpy(x27, (sp - ((x21 + 15) & 0x1fffffff0)), x21);
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x27, x21);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x20 = (sp - ((x21 + 15) & 0x1fffffff0));
            goto L_EEC804;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x20 = (sp - ((x21 + 15) & 0x1fffffff0));
        L_EEC804:
        il2cpp_helper_0xB0EB58(x0);
        if ((x0 & 1) == 0) goto L_EEC880;
        memcpy((sp - ((x21 + 15) & 0x1fffffff0)), x27, x21);
        if ((MEM8(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10) + 0x132) & 1) != 0) {
            x0 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10);
            x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
            goto L_EEC840;
        }
        il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x10));
        x8 = MEM64(MEM64(x19 + 0x20) + 0xC0);
        L_EEC840:
        il2cpp_helper_0xB0F3D4(x0);
        if (local_b60 == 0) {
            x19 = local_b60;
            goto L_EEC884;
        }
        il2cpp_helper_0xB0EA84(local_b60);
        if (x0 != 0) {
            x19 = local_b60;
            goto L_EEC884;
        }
        L_EEC874:
        il2cpp_helper_0xB0EBE4(x0);
        il2cpp_helper_0xB0EA70(x0);
        L_EEC880:
        x19 = 0;
        L_EEC884:
        if (MEM32(x23 + 0x18) <= 1) goto L_EEC8E8;
        MEM64(x23 + 0x28) = x19;
        IL2CPP_WRITE_BARRIER((x23 + 0x28), x19);
        t1 = System.String.Format(0, x22, x23);
        if (MEM64(x22 + 0x28) != MEM64(x22 + 0x28)) {
            x0 = t1;
            goto L_EEC8F0;
        }
        return t1;
        L_EEC8E8:
        il2cpp_helper_0xB0EBC8(x0);
        L_EEC8EC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
        L_EEC8F0:
        __stack_chk_fail(x0);
    }
}
