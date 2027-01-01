// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 228
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass89_0
{
    // ---- Fields ----
    public Nullable<float> minValue; // 0x10
    public Nullable<float> maxValue; // 0x18

    // ---- Methods ----

    // RVA: 0x20A33A4 Offset: 0x20A33A4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A33AC Offset: 0x20A33AC
    internal string <ShowEnterValueScreen>b__0(string text)
    {
        if ((*(0x3B0B90B) & 1) != 0) {
            x1 = text;
            x19 = this;
            x20 = text;
            goto L_20A3428;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
        IL2CPP_RUNTIME_CLASS_INIT("Value must be less or equal to {0}" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("Value must be greater or equal to {0}" /* string literal */);
        IL2CPP_RUNTIME_CLASS_INIT("The input value is not valid" /* string literal */);
        *(0x3B0B90B) = 1;
        L_20A3428:
        local_c = 0;
        t1 = System.Single.TryParse(text, (sp + 12));
        if ((t1 & 1) == 0) goto L_20A3498;
        if (this.minValue == 0) {
            x20 = &slot(typeof(float));
            x9 = &slot(methodof(System.Nullable<float>.get_Value()));
            goto L_20A34A8;
        }
        if (0 >= 0) {
            x20 = &slot(typeof(float));
            x9 = &slot(methodof(System.Nullable<float>.get_Value()));
            goto L_20A34A8;
        }
        if ((this.minValue & 0xff) == 0) {
            x20 = &slot(typeof(float));
            x9 = &slot(methodof(System.Nullable<float>.get_Value()));
            goto L_20A34A8;
        }
        t2 = System.Nullable<float>.get_Value((this + 0x10));
        local_8 = t2;
        x0 = typeof(float);
        x1 = (sp + 8);
        x19 = &slot("Value must be greater or equal to {0}" /* string literal */);
        goto L_20A34F4;
        L_20A3498:
        x0 = "The input value is not valid" /* string literal */;
        goto L_20A3514;
        L_20A34A8:
        if (MEM8(x19 + 0x18) == 0) goto L_20A3510;
        if (0 <= MEM32(x19 + 0x1C)) {
            x0 = 0;
            goto L_20A3514;
        }
        if ((MEM32(x19 + 0x18) & 0xff) == 0) {
            x0 = 0;
            goto L_20A3514;
        }
        t3 = System.Nullable<float>.get_Value((x19 + 0x18));
        local_4 = t3;
        x0 = MEM64(x20);
        x1 = (sp + 4);
        x19 = &slot("Value must be less or equal to {0}" /* string literal */);
        L_20A34F4:
        il2cpp_helper_0xB0EA88(x0);
        t4 = System.String.Format(MEM64(x19), x0);
        x0 = t4;
        goto L_20A3514;
        L_20A3510:
        x0 = 0;
        L_20A3514:
        return x0;
    }
}
