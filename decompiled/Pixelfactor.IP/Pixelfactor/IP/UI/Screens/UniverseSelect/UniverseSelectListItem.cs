// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseSelect
// TypeDefIndex: 368
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseSelect
{
    public class UniverseSelectListItem : ScrollListItem<ScenarioInfo>
    {
        // ---- Fields ----
        public Text DescriptionLabel; // 0x38
        public Text NameLabel; // 0x40

        // ---- Methods ----

        // RVA: 0x2176F0C Offset: 0x2176F0C
        public override void Refresh()
        {
            if ((*(0x3B0C0F3) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
                goto L_2176F40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
            *(0x3B0C0F3) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>.Refresh()));
            L_2176F40:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_2176F9C;
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_2176F9C;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(MEM64(this + 0x18) + 0x88), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2176F9C;
            }
            if (this.DescriptionLabel == 0) {
                x0 = this.DescriptionLabel;
                goto L_2176F9C;
            }
            goto MEM64(MEM64(this.DescriptionLabel) + 0x5E8); // indirect jump / switch
            L_2176F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2176FA0 Offset: 0x2176FA0
        public void .ctor()
        {
            if ((*(0x3B0C0F4) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
                goto L_2176FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
            *(0x3B0C0F4) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<ScenarioInfo>..ctor()));
            L_2176FD4:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
