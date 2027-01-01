// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
// TypeDefIndex: 512
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup
{
    public class SkirmishTeamSetupShipItem : ScrollListItem<SkirmishShipItem>
    {
        // ---- Fields ----
        public Text ClassLabel; // 0x38
        public Text NameLabel; // 0x40
        public Image ShipImage; // 0x48

        // ---- Methods ----

        // RVA: 0x21B87B0 Offset: 0x21B87B0
        public override void Refresh()
        {
            if ((*(0x3B0C362) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
                goto L_21B8878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishShipItem>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.get_ParentList()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SkirmishShipItem>.get_ActiveItems()));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ShipHullType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(" (You)" /* string literal */);
            *(0x3B0C362) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>.Refresh()));
            L_21B8878:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_21B8B14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x10);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21B88A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x10);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21B88A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21B8ADC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_21B8B14;
            }
            t2 = Pixelfactor.IP.UI.Screens.Skirmish.SkirmishShipItem.GetClassAndSeriesName(MEM64(this + 0x18));
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_21B8B14;
            }
            if (MEM8(MEM64(MEM64(this + 0x20)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList);
                x8 = MEM64(this + 0x20);
                goto L_21B8B18;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x20)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList)) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList);
                x8 = MEM64(this + 0x20);
                goto L_21B8B18;
            }
            if (MEM32(MEM64(this + 0x20) + 0xF8) != 0) {
                x1 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList);
                x20 = t2;
                goto L_21B894C;
            }
            if (MEM64(MEM64(this + 0x20) + 0x40) == 0) {
                x0 = MEM64(MEM64(this + 0x20) + 0x40);
                x1 = typeof(Pixelfactor.IP.UI.Screens.Skirmish.SkirmishTeamSetup.SkirmishTeamSetupShipList);
                goto L_21B8B14;
            }
            t3 = System.Collections.Generic.List<object>.IndexOf(MEM64(MEM64(this + 0x20) + 0x40), MEM64(this + 0x18));
            if (t3 != 0) {
                x20 = t2;
                goto L_21B894C;
            }
            t4 = System.String.Concat(t2, " (You)" /* string literal */);
            x20 = t4;
            L_21B894C:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_21B8B14;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, x20, MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ClassLabel;
                goto L_21B897C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ClassLabel;
            L_21B897C:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_21B8A40;
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = this.ClassLabel;
                x21 = typevar(Pixelfactor.IP.ShipHullType);
                goto L_21B89B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = this.ClassLabel;
            x21 = typevar(Pixelfactor.IP.ShipHullType);
            L_21B89B8:
            t7 = System.Type.GetTypeFromHandle(x21);
            if (MEM64(this + 0x18) == 0) {
                x0 = t7;
                goto L_21B8B14;
            }
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t7;
                goto L_21B8B14;
            }
            local_c = MEM32(MEM64(MEM64(this + 0x18) + 0x10) + 0x9C);
            il2cpp_helper_0xB0EA88(typeof(Pixelfactor.IP.ShipHullType));
            if (MEM32(typeof(System.Enum) + 0xE0) != 0) {
                x21 = t7;
                x22 = x0;
                goto L_21B8A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Enum));
            x21 = t7;
            x22 = x0;
            L_21B8A14:
            t8 = System.Enum.GetName(x21, x22);
            if (x20 == 0) {
                x0 = t8;
                goto L_21B8B14;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t8, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            L_21B8A40:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.ShipImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21B8A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.ShipImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21B8A5C:
            if (*(0x3B067FB) != 0) goto L_21B8A7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B8A7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21B8A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21B8A90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21B8B14;
            if (MEM64(this + 0x18) == 0) goto L_21B8B14;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_21B8B14;
            }
            t10 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(this + 0x18) + 0x10));
            if (x20 == 0) {
                x0 = t10;
                goto L_21B8B14;
            }
            UnityEngine.UI.Image.set_sprite(x20, t10);
            return;
            L_21B8ADC:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_21B8B14;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x5E8); // indirect jump / switch
            L_21B8B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21B8B18:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21B8B20 Offset: 0x21B8B20
        public void .ctor()
        {
            if ((*(0x3B0C363) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
                goto L_21B8B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
            *(0x3B0C363) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<SkirmishShipItem>..ctor()));
            L_21B8B54:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
