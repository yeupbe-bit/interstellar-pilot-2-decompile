// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components.SectorFilter
// TypeDefIndex: 944
// ============================================================================
namespace Pixelfactor.IP.UI.Components.SectorFilter
{
    public class SectorFilterListItem : ScrollListItem<SectorFilterItem>
    {
        // ---- Fields ----
        public TextMeshProUGUI NameLabel; // 0x38

        // ---- Methods ----

        // RVA: 0x1EBF260 Offset: 0x1EBF260
        public override void Refresh()
        {
            if ((*(0x3B0A80F) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>.Refresh()));
                goto L_1EBF2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT("[All]" /* string literal */);
            *(0x3B0A80F) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>.Refresh()));
            L_1EBF2AC:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_1EBF348;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x10);
                goto L_1EBF2DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x10);
            L_1EBF2DC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.NameLabel;
                goto L_1EBF31C;
            }
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_1EBF348;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t1;
                goto L_1EBF348;
            }
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_1EBF348;
            }
            x8 = this.NameLabel;
            goto L_1EBF338;
            L_1EBF31C:
            if (x8 == 0) goto L_1EBF348;
            L_1EBF338:
            goto MEM64(MEM64(x8) + 0x558); // indirect jump / switch
            L_1EBF348:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBF34C Offset: 0x1EBF34C
        public void .ctor()
        {
            if ((*(0x3B0A810) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>..ctor()));
                goto L_1EBF380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>..ctor()));
            *(0x3B0A810) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SectorFilterItem>..ctor()));
            L_1EBF380:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
