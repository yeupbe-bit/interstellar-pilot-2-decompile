// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 793
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantScreen : ScreenBase
    {
        // ---- Fields ----
        private CustomVariantType <VariantType>k__BackingField; // 0xA8
        public bool TransientVariant; // 0xAC
        private bool <IsItemDirty>k__BackingField; // 0xAD
        private CustomUnitVariant <CustomUnitVariant>k__BackingField; // 0xB0
        private CustomUnitVariant <OriginalUnitVariant>k__BackingField; // 0xB8
        private string <OriginalUnitVariantFileName>k__BackingField; // 0xC0
        public TextMeshProUGUI CostLabel; // 0xC8
        public TextMeshProUGUI CustomNameLabel; // 0xD0
        public TextMeshProUGUI CustomDescriptionLabel; // 0xD8
        public Button EditBaysButton; // 0xE0
        public Button EditCargoButton; // 0xE8
        public Button EditNameButton; // 0xF0
        public Image IconImage; // 0xF8
        public TextMeshProUGUI BaysLabel; // 0x100
        public TextMeshProUGUI CargoLabel; // 0x108
        public TextMeshProUGUI TitleLabel; // 0x110
        public TextMeshProUGUI BaseTypeLabel; // 0x118
        public Button SaveButton; // 0x120
        public Button EditDescriptionButton; // 0x128
        public Button ConfirmButton; // 0x130
        private CreateUnitVariantScreen.ConfirmedVariantHandler ConfirmedVariant; // 0x138
        public Transform DescriptionRoot; // 0x140
        public Transform CustomNameRoot; // 0x148

        // ---- Methods ----

        // RVA: 0x1E90100 Offset: 0x1E90100
        public CustomVariantType get_VariantType()
        {
            return this.<VariantType>k__BackingField;
        }

        // RVA: 0x1E90108 Offset: 0x1E90108
        public void set_VariantType(CustomVariantType value)
        {
            this.<VariantType>k__BackingField = value;
            return;
        }

        // RVA: 0x1E90110 Offset: 0x1E90110
        public bool get_IsItemDirty()
        {
            return this.<IsItemDirty>k__BackingField;
        }

        // RVA: 0x1E90118 Offset: 0x1E90118
        public void set_IsItemDirty(bool value)
        {
            this.<IsItemDirty>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1E90124 Offset: 0x1E90124
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.<CustomUnitVariant>k__BackingField;
        }

        // RVA: 0x1E9012C Offset: 0x1E9012C
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.<CustomUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x1E90134 Offset: 0x1E90134
        public CustomUnitVariant get_OriginalUnitVariant()
        {
            return this.<OriginalUnitVariant>k__BackingField;
        }

        // RVA: 0x1E9013C Offset: 0x1E9013C
        public void set_OriginalUnitVariant(CustomUnitVariant value)
        {
            this.<OriginalUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x1E90144 Offset: 0x1E90144
        public string get_OriginalUnitVariantFileName()
        {
            return this.<OriginalUnitVariantFileName>k__BackingField;
        }

        // RVA: 0x1E9014C Offset: 0x1E9014C
        public void set_OriginalUnitVariantFileName(string value)
        {
            this.<OriginalUnitVariantFileName>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0xC0), value); // tail call
            return;
        }

        // RVA: 0x1E90154 Offset: 0x1E90154
        public void add_ConfirmedVariant(CreateUnitVariantScreen.ConfirmedVariantHandler value)
        {
            if ((*(0x3B0A5F2) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E90188;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.ConfirmedVariantHandler));
            *(0x3B0A5F2) = 1;
            L_1E90188:
            x20 = (this + 0x138);
            x21 = this.ConfirmedVariant;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.ConfirmedVariantHandler));
            L_1E90198:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E901C0;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E901EC;
            }
            x8 = t1;
            L_1E901C0:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E90198;
            }
            return;
            L_1E901EC:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E901F4 Offset: 0x1E901F4
        public void remove_ConfirmedVariant(CreateUnitVariantScreen.ConfirmedVariantHandler value)
        {
            if ((*(0x3B0A5F3) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1E90228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.ConfirmedVariantHandler));
            *(0x3B0A5F3) = 1;
            L_1E90228:
            x20 = (this + 0x138);
            x21 = this.ConfirmedVariant;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.ConfirmedVariantHandler));
            L_1E90238:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1E90260;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1E9028C;
            }
            x8 = t1;
            L_1E90260:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1E90238;
            }
            return;
            L_1E9028C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1E90294 Offset: 0x1E90294
        protected override void awake()
        {
            if ((*(0x3B0A5F4) & 1) != 0) {
                x19 = this;
                goto L_1E90300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditBaysButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditCargoButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditDescriptionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditNameButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.SaveButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0A5F4) = 1;
            L_1E90300:
            Pixelfactor.IP.UI.Screens.ScreenBase.awake(this);
            if (this.EditNameButton == 0) goto L_1E90488;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E90488;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditNameButtonClick()));
            if (MEM64(this.EditNameButton + 0xF8) == 0) goto L_1E90488;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditNameButton + 0xF8), x0);
            if (this.EditCargoButton == 0) goto L_1E90488;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E90488;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditCargoButtonClick()));
            if (MEM64(this.EditCargoButton + 0xF8) == 0) goto L_1E90488;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditCargoButton + 0xF8), x0);
            if (this.EditBaysButton == 0) goto L_1E90488;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E90488;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditBaysButtonClick()));
            if (MEM64(this.EditBaysButton + 0xF8) == 0) goto L_1E90488;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditBaysButton + 0xF8), x0);
            if (this.SaveButton == 0) goto L_1E90488;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E90488;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.SaveButtonClick()));
            if (MEM64(this.SaveButton + 0xF8) == 0) goto L_1E90488;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SaveButton + 0xF8), x0);
            if (this.EditDescriptionButton == 0) goto L_1E90488;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_1E90488;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.EditDescriptionButtonClick()));
            if (MEM64(this.EditDescriptionButton + 0xF8) == 0) goto L_1E90488;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.EditDescriptionButton + 0xF8), x0); // tail call
            return;
            L_1E90488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9048C Offset: 0x1E9048C
        private void SaveButtonClick()
        {
            if ((*(0x3B0A5F5) & 1) != 0) {
                x19 = this;
                goto L_1E90508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<SaveButtonClick>b__42_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomVariantType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Save custom variant" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" variant with the same name already exists. Overwrite the existing one?" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("A " /* string literal */);
            *(0x3B0A5F5) = 1;
            L_1E90508:
            if (this.<OriginalUnitVariant>k__BackingField != 0) goto L_1E90650;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x20 = this.<CustomUnitVariant>k__BackingField;
                x21 = this.<VariantType>k__BackingField;
                goto L_1E90530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = this.<CustomUnitVariant>k__BackingField;
            x21 = this.<VariantType>k__BackingField;
            L_1E90530:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.CustomUnitVariantSaveFileExists(x20, x21);
            if ((t1 & 1) == 0) goto L_1E90650;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomVariantType));
                goto L_1E9056C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomVariantType));
            L_1E9056C:
            local_8 = MEM64(x20);
            local_10 = -1;
            local_18 = this.<VariantType>k__BackingField;
            t2 = System.Enum.ToString((sp + 8));
            if (t2 == 0) {
                x0 = t2;
                goto L_1E90668;
            }
            t3 = System.String.ToLower(t2);
            t4 = System.String.Concat("A " /* string literal */, t3, " variant with the same name already exists. Overwrite the existing one?" /* string literal */);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            if (x0 == 0) goto L_1E90668;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<SaveButtonClick>b__42_0()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E90668;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t4, 2, x0, 1, "Save custom variant" /* string literal */, 0x202);
            return;
            L_1E90650:
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.TrySave(this); // tail call
            return;
            L_1E90668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9066C Offset: 0x1E9066C
        private void TrySave()
        {
            if ((*(0x3B0A5F6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E9072C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<TrySave>b__43_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("Name \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Custom variant saved OK" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\" is already in use" /* string literal */);
            *(0x3B0A5F6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E9072C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E9073C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E9073C:
            if (*(0x3B067FB) != 0) goto L_1E9075C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E9075C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E90770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E90770:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E90C6C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_1E90C6C;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<TrySave>b__43_0()));
            t1 = System.Linq.Enumerable.Any<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x618), x0);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x23 = 0x3b06000;
                goto L_1E90850;
            }
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(string[]));
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1E907FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(string[]));
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1E907FC:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (x0 == 0) goto L_1E90C6C;
            if ("Name \"" /* string literal */ == 0) {
                x1 = "Name \"" /* string literal */;
                x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
                x21 = x0;
                goto L_1E909F0;
            }
            il2cpp_helper_0xB0EA84("Name \"" /* string literal */);
            if (x0 == 0) goto L_1E90B80;
            x1 = "Name \"" /* string literal */;
            x20 = MEM64(MEM64(MEM64(x22) + 0xB8));
            x21 = x0;
            x8 = "Name \"" /* string literal */;
            goto L_1E909F4;
            L_1E90850:
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x20 = this.<CustomUnitVariant>k__BackingField;
                x21 = this.<VariantType>k__BackingField;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_1E90870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = this.<CustomUnitVariant>k__BackingField;
            x21 = this.<VariantType>k__BackingField;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_1E90870:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.SaveCustomVariant(x20, x21);
            if (this.<OriginalUnitVariant>k__BackingField == 0) goto L_1E908DC;
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E90B90;
            t2 = System.String.op_Inequality(MEM64(this.<OriginalUnitVariant>k__BackingField + 0x10), MEM64(this.<CustomUnitVariant>k__BackingField + 0x10));
            if ((t2 & 1) == 0) goto L_1E908DC;
            t3 = System.String.IsNullOrWhiteSpace(this.<OriginalUnitVariantFileName>k__BackingField);
            if ((t3 & 1) != 0) goto L_1E908DC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.<OriginalUnitVariantFileName>k__BackingField;
                x21 = this.<VariantType>k__BackingField;
                goto L_1E908CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.<OriginalUnitVariantFileName>k__BackingField;
            x21 = this.<VariantType>k__BackingField;
            L_1E908CC:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.DeleteCustomVariant(x20, x21);
            L_1E908DC:
            t4 = System.String.IsNullOrWhiteSpace(this.<OriginalUnitVariantFileName>k__BackingField);
            if ((t4 & 1) != 0) goto L_1E90984;
            if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
                x20 = this.<OriginalUnitVariantFileName>k__BackingField;
                goto L_1E90908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
            x20 = this.<OriginalUnitVariantFileName>k__BackingField;
            L_1E90908:
            t5 = System.IO.Path.GetExtension(x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = t5;
                goto L_1E9092C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = t5;
            L_1E9092C:
            t6 = System.String.Concat("." /* string literal */, MEM64(MEM64(x0 + 0xB8)));
            t7 = System.String.op_Equality(x20, t6);
            if ((t7 & 1) == 0) goto L_1E90984;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.<OriginalUnitVariantFileName>k__BackingField;
                x21 = this.<VariantType>k__BackingField;
                goto L_1E90974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.<OriginalUnitVariantFileName>k__BackingField;
            x21 = this.<VariantType>k__BackingField;
            L_1E90974:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.DeleteCustomVariant(x20, x21);
            L_1E90984:
            if (MEM8(x23 + 0x7FC) != 0) goto L_1E909A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x23 + 0x7FC) = 1;
            L_1E909A0:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1E90B8C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x22) + 0xB8)), "Custom variant saved OK" /* string literal */, 1, 0, 3, 0, 0x202);
            this.<IsItemDirty>k__BackingField = 0;
            return;
            L_1E909F0:
            x8 = 0;
            L_1E909F4:
            if (MEM32(x21 + 0x18) == 0) goto L_1E90B7C;
            MEM64(x21 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x20), x1);
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E90C6C;
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) == 0) goto L_1E90C6C;
            if (MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8) == 0) goto L_1E90C6C;
            if (MEM64(MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8) + 0x28) == 0) {
                x22 = MEM64(MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8) + 0x28);
                goto L_1E90A3C;
            }
            il2cpp_helper_0xB0EA84(MEM64(MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8) + 0x28));
            if (x0 == 0) goto L_1E90B80;
            x22 = MEM64(MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8) + 0x28);
            L_1E90A3C:
            if (MEM32(x21 + 0x18) <= 1) goto L_1E90B7C;
            MEM64(x21 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER((x21 + 0x28), x22);
            if ("-" /* string literal */ == 0) {
                x1 = "-" /* string literal */;
                goto L_1E90A8C;
            }
            il2cpp_helper_0xB0EA84("-" /* string literal */);
            if (x0 == 0) goto L_1E90B80;
            x1 = "-" /* string literal */;
            x8 = "-" /* string literal */;
            goto L_1E90A90;
            L_1E90A8C:
            x8 = 0;
            L_1E90A90:
            if (MEM32(x21 + 0x18) <= 2) goto L_1E90B7C;
            MEM64(x21 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x30), x1);
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E90C6C;
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x10) == 0) {
                x19 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x10);
                goto L_1E90ACC;
            }
            il2cpp_helper_0xB0EA84(MEM64(this.<CustomUnitVariant>k__BackingField + 0x10));
            if (x0 == 0) goto L_1E90B80;
            x19 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x10);
            L_1E90ACC:
            if (MEM32(x21 + 0x18) <= 3) goto L_1E90B7C;
            MEM64(x21 + 0x38) = x19;
            IL2CPP_WRITE_BARRIER((x21 + 0x38), x19);
            if ("\" is already in use" /* string literal */ == 0) {
                x1 = "\" is already in use" /* string literal */;
                goto L_1E90B1C;
            }
            il2cpp_helper_0xB0EA84("\" is already in use" /* string literal */);
            if (x0 == 0) goto L_1E90B80;
            x1 = "\" is already in use" /* string literal */;
            x8 = "\" is already in use" /* string literal */;
            goto L_1E90B20;
            L_1E90B1C:
            x8 = 0;
            L_1E90B20:
            if (MEM32(x21 + 0x18) <= 4) goto L_1E90B7C;
            MEM64(x21 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), x1);
            t8 = System.String.Concat(x21);
            if (x20 == 0) {
                x0 = t8;
                goto L_1E90C6C;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(x20, t8, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1E90B7C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E90B80:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1E90B8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E90B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1E90BC8;
            L_1E90BC8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1E90C98;
            }
            t9 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t9;
                goto L_1E90C70;
            }
            t10 = __cxa_end_catch(x0);
            if (MEM64(t9) == 0) {
                x0 = t10;
                x19 = MEM64(t9);
                goto L_1E90C6C;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(MEM64(t9)) + 0x188))(MEM64(t9), MEM64(MEM64(MEM64(t9)) + 0x190), x2, x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0E95C("Failed to save custom unit variant: " /* string literal */);
            t12 = System.String.Concat(x0, t11);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = t12;
                goto L_1E90C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = t12;
            L_1E90C50:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_1E90C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E90C70:
            t13 = __cxa_allocate_exception(8);
            MEM64(t13) = MEM64(x19);
            t14 = __cxa_throw(t13);
            __cxa_end_catch(t14);
            x19 = t14;
            L_1E90C98:
            t15 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t15);
        }

        // RVA: 0x1E90CA4 Offset: 0x1E90CA4
        private void EditCargoButtonClick()
        {
            this.<IsItemDirty>k__BackingField = 1;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E90CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E90CD4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E90D04;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateUnitVariantCargoScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<CustomUnitVariant>k__BackingField); // tail call
            return;
            L_1E90D04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E90D08 Offset: 0x1E90D08
        private void EditBaysButtonClick()
        {
            this.<IsItemDirty>k__BackingField = 1;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E90D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E90D38:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E90D68;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateUnitVariantComponentsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.<CustomUnitVariant>k__BackingField); // tail call
            return;
            L_1E90D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E90D6C Offset: 0x1E90D6C
        private void EditNameButtonClick()
        {
            if ((*(0x3B0A5F7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E90DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditNameButtonClick>b__46_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("^[a-zA-Z0-9_-]*$" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The input text is invalid. Acceptable characters: a-z, A-Z, 0-9, '-' and '_'" /* string literal */);
            *(0x3B0A5F7) = 1;
            L_1E90DC4:
            if (*(0x3B067FC) != 0) goto L_1E90DE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E90DE4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E90E80;
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E90E80;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E90E80;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditNameButtonClick>b__46_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.<CustomUnitVariant>k__BackingField + 0x10), 1, 12, x0, "^[a-zA-Z0-9_-]*$" /* string literal */, "The input text is invalid. Acceptable characters: a-z, A-Z, 0-9, '-' and '_'" /* string literal */); // tail call
            return;
            L_1E90E80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E90E84 Offset: 0x1E90E84
        private void EditDescriptionButtonClick()
        {
            if ((*(0x3B0A5F8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E90EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<RenameUnitScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditDescriptionButtonClick>b__47_0()));
            *(0x3B0A5F8) = 1;
            L_1E90EBC:
            if (*(0x3B067FC) != 0) goto L_1E90EDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E90EDC:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E90F40;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<RenameUnitScreen>));
            if (x0 == 0) goto L_1E90F40;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditDescriptionButtonClick>b__47_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_1E90F40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E90F44 Offset: 0x1E90F44
        protected override bool onNavigatingBack()
        {
            if ((*(0x3B0A5F9) & 1) != 0) {
                x19 = this;
                goto L_1E90F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<onNavigatingBack>b__48_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Quit without saving?" /* string literal */);
            *(0x3B0A5F9) = 1;
            L_1E90F88:
            if (this.<IsItemDirty>k__BackingField == 0) goto L_1E90F98;
            if (this.TransientVariant == 0) goto L_1E90FAC;
            L_1E90F98:
            return Pixelfactor.IP.UI.Screens.ScreenBase.onNavigatingBack(this); // tail call
            L_1E90FAC:
            if (*(0x3B067FC) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
                goto L_1E90FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler));
            L_1E90FD4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E91050;
            Pixelfactor.IP.UI.Screens.MessageBoxScreen.MessageBoxDismissedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<onNavigatingBack>b__48_0()));
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E91050;
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Quit without saving?" /* string literal */, 2, x0, 5, 0, 0x202);
            return 0;
            L_1E91050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91054 Offset: 0x1E91054
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            if ((navigatedForward & 1) == 0) {
                x19 = this;
                goto L_1E91080;
            }
            return;
            L_1E91080:
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this); // tail call
            return;
        }

        // RVA: 0x1E91094 Offset: 0x1E91094
        protected override void refresh()
        {
            if ((*(0x3B0A5FA) & 1) != 0) {
                x19 = this;
                goto L_1E910D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Create custom " /* string literal */);
            *(0x3B0A5FA) = 1;
            L_1E910D0:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshSaveButton(this);
            if (this.DescriptionRoot == 0) {
                x0 = this.DescriptionRoot;
                goto L_1E912FC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.DescriptionRoot);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E912FC;
            }
            UnityEngine.GameObject.SetActive(t1, (this.TransientVariant == 0 ? 1 : 0));
            if (this.CustomNameRoot == 0) {
                x0 = this.CustomNameRoot;
                goto L_1E912FC;
            }
            t2 = UnityEngine.Component.get_gameObject(this.CustomNameRoot);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E912FC;
            }
            UnityEngine.GameObject.SetActive(t2, (this.TransientVariant == 0 ? 1 : 0));
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E912EC;
            t3 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.GetCostText(this);
            if (this.CostLabel == 0) {
                x0 = t3;
                goto L_1E912FC;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.CostLabel) + 0x558))(this.CostLabel, t3, MEM64(MEM64(this.CostLabel) + 0x560), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshCustomNameLabel(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshDescriptionLabel(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E91190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E91190:
            if (*(0x3B067FB) != 0) goto L_1E911B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E911B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E911C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E911C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E912FC;
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E912FC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E912FC;
            }
            t5 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this.<CustomUnitVariant>k__BackingField + 0x20));
            if (x20 == 0) {
                x0 = t5;
                goto L_1E912FC;
            }
            UnityEngine.UI.Image.set_sprite(x20, t5);
            t6 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.GetBaysText(this);
            if (this.BaysLabel == 0) {
                x0 = t6;
                goto L_1E912FC;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.BaysLabel) + 0x558))(this.BaysLabel, t6, MEM64(MEM64(this.BaysLabel) + 0x560), x3, x4, x5, x6, x7);
            t8 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.GetCargoText(this);
            if (this.CargoLabel == 0) {
                x0 = t8;
                goto L_1E912FC;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(this.CargoLabel) + 0x558))(this.CargoLabel, t8, MEM64(MEM64(this.CargoLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = t9;
                goto L_1E912FC;
            }
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) == 0) {
                x0 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x20);
                goto L_1E912FC;
            }
            t10 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20), 0);
            if (this.BaseTypeLabel == 0) {
                x0 = t10;
                goto L_1E912FC;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(this.BaseTypeLabel) + 0x558))(this.BaseTypeLabel, t10, MEM64(MEM64(this.BaseTypeLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = t11;
                goto L_1E912FC;
            }
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) == 0) {
                x0 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x20);
                goto L_1E912FC;
            }
            t12 = Pixelfactor.IP.Engine.UnitClass.GetSeriesName(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20));
            t13 = System.String.Concat("Create custom " /* string literal */, t12);
            if (this.TitleLabel == 0) {
                x0 = t13;
                goto L_1E912FC;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x558); // indirect jump / switch
            L_1E912EC:
            return;
            L_1E912FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E919CC Offset: 0x1E919CC
        public void CacheOriginalVariant()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this.<CustomUnitVariant>k__BackingField;
                goto L_1E919F8;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.Clone(this.<CustomUnitVariant>k__BackingField);
            this.<OriginalUnitVariant>k__BackingField = t1;
            IL2CPP_WRITE_BARRIER((this + 0xB8), t1); // tail call
            return;
            L_1E919F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E919FC Offset: 0x1E919FC
        protected override void update()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshSaveButton(this); // tail call
            return;
        }

        // RVA: 0x1E91300 Offset: 0x1E91300
        private void RefreshSaveButton()
        {
            if (this.SaveButton == 0) {
                x0 = this.SaveButton;
                goto L_1E9134C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SaveButton);
            if (this.TransientVariant == 0) {
                x0 = t1;
                x19 = this;
                goto L_1E91334;
            }
            x0 = t1;
            L_1E91320:
            if (x0 == 0) {
                x1 = 0;
                goto L_1E9134C;
            }
            L_1E91328:
            UnityEngine.GameObject.SetActive(x0, 0); // tail call
            return;
            L_1E91334:
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E91320;
            if (x0 != 0) goto L_1E91328;
            x1 = (this.<IsItemDirty>k__BackingField != 0 ? 1 : 0);
            L_1E9134C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E913BC Offset: 0x1E913BC
        private void RefreshCustomNameLabel()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this;
                goto L_1E913E8;
            }
            if (this.CustomNameLabel == 0) {
                x0 = this.CustomNameLabel;
                goto L_1E913E8;
            }
            goto MEM64(MEM64(this.CustomNameLabel) + 0x558); // indirect jump / switch
            L_1E913E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E913EC Offset: 0x1E913EC
        private void RefreshDescriptionLabel()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this;
                goto L_1E91418;
            }
            if (this.CustomDescriptionLabel == 0) {
                x0 = this.CustomDescriptionLabel;
                goto L_1E91418;
            }
            goto MEM64(MEM64(this.CustomDescriptionLabel) + 0x558); // indirect jump / switch
            L_1E91418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E916D0 Offset: 0x1E916D0
        private string GetCargoText()
        {
            if ((*(0x3B0A5FB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1E91790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<CargoBayItem, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<CargoBayItem, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("<br>" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[None]" /* string literal */);
            *(0x3B0A5FB) = 1;
            L_1E91790:
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E919C8;
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x30) == 0) goto L_1E919C8;
            if (MEM32(MEM64(this.<CustomUnitVariant>k__BackingField + 0x30) + 0x18) == 0) goto L_1E919AC;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c);
                x19 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x30);
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
                goto L_1E917C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c);
            x19 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x30);
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            L_1E917C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E9182C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoBayItem, bool>));
                goto L_1E917E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x20 = &slot(typeof(System.Func<CargoBayItem, bool>));
            L_1E917E8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E919C8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1E9182C:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x23);
                goto L_1E91860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t1;
            x8 = MEM64(x23);
            L_1E91860:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E918CC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoBayItem, int>));
                goto L_1E91888;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<CargoBayItem, int>));
            x8 = MEM64(x23);
            L_1E91888:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1E919C8;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1E918CC:
            t2 = System.Linq.Enumerable.OrderByDescending<object, int>(x19, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t2;
                x22 = &slot("<br>" /* string literal */);
                x8 = MEM64(x23);
                goto L_1E91908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t2;
            x22 = &slot("<br>" /* string literal */);
            x8 = MEM64(x23);
            L_1E91908:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(x22);
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_1E91978;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(x22);
                x21 = &slot(typeof(System.Func<CargoBayItem, string>));
                goto L_1E91934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(x22);
            x21 = &slot(typeof(System.Func<CargoBayItem, string>));
            x8 = MEM64(x23);
            L_1E91934:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E919C8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetCargoText>b__56_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_1E91978:
            t3 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            return System.String.Join(x20, t3); // tail call
            L_1E919AC:
            return "[None]" /* string literal */;
            L_1E919C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E9141C Offset: 0x1E9141C
        private string GetBaysText()
        {
            if ((*(0x3B0A5FC) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
                goto L_1E914C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ComponentClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ComponentClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenByDescending<ComponentClass, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentClass, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_2()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("<br>" /* string literal */);
            *(0x3B0A5FC) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c));
            L_1E914C0:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetAllComponentClasses(this.<CustomUnitVariant>k__BackingField);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x23);
                goto L_1E914E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t1;
            x8 = MEM64(x23);
            L_1E914E8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x20);
                x22 = &slot(typeof(System.Func<ComponentClass, int>));
                goto L_1E91554;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<ComponentClass, int>));
                goto L_1E91510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<ComponentClass, int>));
            x8 = MEM64(x23);
            L_1E91510:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E916CC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_1E91554:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(x19, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t2;
                x8 = MEM64(x23);
                goto L_1E91588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t2;
            x8 = MEM64(x23);
            L_1E91588:
            if (MEM64(MEM64(x8 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x28);
                goto L_1E915EC;
            }
            if (MEM32(x8 + 0xE0) != 0) goto L_1E915A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x8 = MEM64(x23);
            L_1E915A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E916CC;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x28), x0);
            x20 = x0;
            L_1E915EC:
            t3 = System.Linq.Enumerable.ThenByDescending<object, int>(x19, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t3;
                x22 = &slot("<br>" /* string literal */);
                x8 = MEM64(x23);
                goto L_1E91628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t3;
            x22 = &slot("<br>" /* string literal */);
            x8 = MEM64(x23);
            L_1E91628:
            if (MEM64(MEM64(x8 + 0xB8) + 0x30) != 0) {
                x20 = MEM64(x22);
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x30);
                goto L_1E91698;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = MEM64(x22);
                x21 = &slot(typeof(System.Func<ComponentClass, string>));
                goto L_1E91654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = MEM64(x22);
            x21 = &slot(typeof(System.Func<ComponentClass, string>));
            x8 = MEM64(x23);
            L_1E91654:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E916CC;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<>c.<GetBaysText>b__57_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x30), x0);
            x21 = x0;
            L_1E91698:
            t4 = System.Linq.Enumerable.Select<object, object>(x19, x21);
            return System.String.Join(x20, t4); // tail call
            L_1E916CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91350 Offset: 0x1E91350
        private string GetCostText()
        {
            if ((*(0x3B0A5FD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1E91384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A5FD) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1E91384:
            t1 = Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.CalculateCost(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1E913A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1E913A4:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x19, 1); // tail call
        }

        // RVA: 0x1E91A18 Offset: 0x1E91A18
        private int CalculateCost()
        {
            if ((*(0x3B0A5FE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E91A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A5FE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E91A4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E91A5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E91A5C:
            if (*(0x3B067FB) != 0) goto L_1E91A7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E91A7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E91A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E91A90:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(this.<CustomUnitVariant>k__BackingField);
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t1, 0, 0); // tail call
        }

        // RVA: 0x1E91AC4 Offset: 0x1E91AC4
        public void .ctor()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x1E91ACC Offset: 0x1E91ACC
        private void <SaveButtonClick>b__42_0(MessageBoxScreen screen, MessageBoxResult result)
        {
            if (result != 1) goto L_1E91AD8;
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.TrySave(this); // tail call
            return;
            L_1E91AD8:
            return;
        }

        // RVA: 0x1E91ADC Offset: 0x1E91ADC
        private bool <TrySave>b__43_0(UnitClass e)
        {
            if ((*(0x3B0A5FF) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_1E91B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A5FF) = 1;
            L_1E91B10:
            if (e == 0) goto L_1E91B90;
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E91B90;
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) == 0) goto L_1E91B90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(e + 0xD8);
                x22 = MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8);
                goto L_1E91B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(e + 0xD8);
            x22 = MEM64(MEM64(this.<CustomUnitVariant>k__BackingField + 0x20) + 0xD8);
            L_1E91B44:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) == 0) goto L_1E91B7C;
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = t1;
                goto L_1E91B90;
            }
            return System.String.op_Equality(MEM64(e + 0x70), MEM64(this.<CustomUnitVariant>k__BackingField + 0x10)); // tail call
            L_1E91B7C:
            return 0;
            L_1E91B90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91B94 Offset: 0x1E91B94
        private void <EditNameButtonClick>b__46_0(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E91BDC;
            if (newName == 0) {
                x0 = this;
                x1 = handler;
                x2 = rename;
                x3 = newName;
                goto L_1E91BE8;
            }
            t1 = System.String.Trim(newName);
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = t1;
                goto L_1E91BE8;
            }
            MEM64(this.<CustomUnitVariant>k__BackingField + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((this.<CustomUnitVariant>k__BackingField + 0x10), t1);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshCustomNameLabel(this);
            this.<IsItemDirty>k__BackingField = 1;
            L_1E91BDC:
            return;
            L_1E91BE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91BEC Offset: 0x1E91BEC
        private void <EditDescriptionButtonClick>b__47_0(RenameUnitScreen screen)
        {
            if ((*(0x3B0A600) & 1) != 0) {
                x0 = this;
                x1 = screen;
                x19 = screen;
                x20 = this;
                goto L_1E91C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditDescriptionButtonClick>b__47_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT("Enter description..." /* string literal */);
            *(0x3B0A600) = 1;
            L_1E91C34:
            if (screen == 0) goto L_1E91CD4;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_TitleText(screen, "Enter description..." /* string literal */);
            MEM32(screen + 0xF8) = 0;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.set_MaxCharacters(screen, 0xc8);
            if (this.<CustomUnitVariant>k__BackingField == 0) goto L_1E91CD4;
            if (MEM64(this.<CustomUnitVariant>k__BackingField + 0x18) == 0) {
                x0 = MEM64(this.<CustomUnitVariant>k__BackingField + 0x18);
                goto L_1E91CD4;
            }
            t1 = System.String.Trim(MEM64(this.<CustomUnitVariant>k__BackingField + 0x18));
            MEM64(screen + 0xE8) = t1;
            IL2CPP_WRITE_BARRIER((screen + 0xE8), t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_1E91CD4;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.<EditDescriptionButtonClick>b__47_1()));
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.add_RenameConfirmed(screen, x0); // tail call
            return;
            L_1E91CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91CD8 Offset: 0x1E91CD8
        private void <EditDescriptionButtonClick>b__47_1(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((rename & 1) == 0) goto L_1E91D08;
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this.<CustomUnitVariant>k__BackingField;
                x1 = handler;
                x2 = rename;
                x3 = newName;
                goto L_1E91D10;
            }
            MEM64(this.<CustomUnitVariant>k__BackingField + 0x18) = newName;
            IL2CPP_WRITE_BARRIER((this.<CustomUnitVariant>k__BackingField + 0x18), newName);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.RefreshDescriptionLabel(this);
            this.<IsItemDirty>k__BackingField = 1;
            L_1E91D08:
            return;
            L_1E91D10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E91D14 Offset: 0x1E91D14
        private void <onNavigatingBack>b__48_0(MessageBoxScreen sender, MessageBoxResult result)
        {
            if (result != 1) goto L_1E91D90;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x1 = sender;
                x19 = this;
                x2 = result;
                goto L_1E91D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1E91D48:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1E91D9C;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x178))(this, MEM64(MEM64(this) + 0x180), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = t1;
                goto L_1E91D9C;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.NavigateBackTo(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), t1); // tail call
            return;
            L_1E91D90:
            return;
            L_1E91D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.CreateUnitVariantScreen.ConfirmedVariantHandler.ctor(x0, x1, x2); // tail call
            return;
        }
    }
}
