// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.TopPilots
// TypeDefIndex: 417
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.TopPilots
{
    public class TopPilotsScreen : EngineScreen
    {
        // ---- Fields ----
        public TopPilotsList TopPilotsList; // 0xB8
        public int MaxItemsDisplayed; // 0xC0
        public UnitContextButton UnitContextButton; // 0xC8

        // ---- Methods ----

        // RVA: 0x21915EC Offset: 0x21915EC
        protected override void awake()
        {
            if ((*(0x3B0C1F6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Person>));
                goto L_2191638;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Person>.add_SelectedItemChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Person>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.TopPilotsList_SelectedItemChanged()));
            *(0x3B0C1F6) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<Person>));
            L_2191638:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2191694;
            Pixelfactor.IP.UI.ScrollList.SelectedItemChangedHandler<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.TopPilotsList_SelectedItemChanged()));
            if (this.TopPilotsList == 0) goto L_2191694;
            Pixelfactor.IP.UI.ScrollList<object>.add_SelectedItemChanged(this.TopPilotsList, x0); // tail call
            return;
            L_2191694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191698 Offset: 0x2191698
        private void TopPilotsList_SelectedItemChanged(ScrollList<Person> sender, Person oldItem, Person newItem)
        {
        }

        // RVA: 0x219169C Offset: 0x219169C
        private void RefreshUnitContextButton()
        {
            t1 = Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.GetSelectedPersonUnit(this);
            if (this.UnitContextButton == 0) {
                x0 = t1;
                goto L_21916DC;
            }
            MEM64(this.UnitContextButton + 0x40) = t1;
            IL2CPP_WRITE_BARRIER((this.UnitContextButton + 0x40), t1);
            if (this.UnitContextButton == 0) {
                x0 = this.UnitContextButton;
                goto L_21916DC;
            }
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this.UnitContextButton); // tail call
            return;
            L_21916DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21916E0 Offset: 0x21916E0
        private Unit GetSelectedPersonUnit()
        {
            if ((*(0x3B0C1F7) & 1) != 0) {
                x19 = this;
                goto L_2191728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Person>.get_FirstSelectedItem()));
            *(0x3B0C1F7) = 1;
            L_2191728:
            if (this.TopPilotsList == 0) {
                x0 = this.TopPilotsList;
                goto L_2191890;
            }
            t1 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TopPilotsList);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Person>.get_FirstSelectedItem()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2191760;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Person>.get_FirstSelectedItem()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2191760:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_2191880;
            }
            if (this.TopPilotsList == 0) {
                x0 = this.TopPilotsList;
                goto L_2191890;
            }
            t3 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TopPilotsList);
            if (t3 == 0) {
                x0 = t3;
                goto L_2191890;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t3 + 0x68);
                goto L_21917A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t3 + 0x68);
            L_21917A8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_2191880;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21917DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21917DC:
            if (*(0x3B067FB) != 0) goto L_21917FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21917FC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2191810;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2191810:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2191890;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_2191890;
            }
            if (this.TopPilotsList == 0) {
                x0 = t5;
                goto L_2191890;
            }
            t6 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TopPilotsList);
            if (t6 == 0) {
                x0 = t6;
                goto L_2191890;
            }
            if (MEM64(t5 + 0xA0) == 0) {
                x0 = t6;
                goto L_2191890;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(t5 + 0xA0), MEM64(t6 + 0x68), 0);
            if ((t7 & 1) == 0) {
                x0 = 0;
                goto L_2191880;
            }
            if (this.TopPilotsList == 0) {
                x0 = this.TopPilotsList;
                goto L_2191890;
            }
            t8 = Pixelfactor.IP.UI.ScrollList<object>.get_FirstSelectedItem(this.TopPilotsList);
            if (t8 == 0) {
                x0 = t8;
                goto L_2191890;
            }
            x0 = MEM64(t8 + 0x68);
            L_2191880:
            return x0;
            L_2191890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191894 Offset: 0x2191894
        protected override void refresh()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.GetTopPilots(this.MaxItemsDisplayed);
            if (this.TopPilotsList == 0) {
                x0 = t1;
                goto L_21918DC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.TopPilotsList) + 0x1E8))(this.TopPilotsList, t1, MEM64(MEM64(this.TopPilotsList) + 0x1F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.RefreshUnitContextButton(this); // tail call
            return;
            L_21918DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21918E0 Offset: 0x21918E0
        private IEnumerable<Person> GetItems()
        {
        }

        // RVA: 0x21918E8 Offset: 0x21918E8
        public static IEnumerable<Person> GetTopPilots(int max)
        {
            if ((*(0x3B0C1F8) & 1) != 0) {
                x19 = max;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2191980;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Person, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Person, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Person, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c.<GetTopPilots>b__9_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c.<GetTopPilots>b__9_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
            *(0x3B0C1F8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2191980:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2191990;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2191990:
            if (*(0x3B067FB) != 0) goto L_21919B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21919B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21919C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21919C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2191B40;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_People(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c) + 0xE0) != 0) {
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
                x8 = typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c);
                goto L_21919FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c));
            x8 = typeof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c);
            L_21919FC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2191A68;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Person, bool>));
                goto L_2191A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Person, bool>));
            x8 = MEM64(x23);
            L_2191A24:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2191B40;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c.<GetTopPilots>b__9_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2191A68:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                x8 = MEM64(x23);
                goto L_2191A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            x8 = MEM64(x23);
            L_2191A9C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2191B08;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Person, int>));
                goto L_2191AC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Person, int>));
            x8 = MEM64(x23);
            L_2191AC4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2191B40;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.TopPilots.TopPilotsScreen.<>c.<GetTopPilots>b__9_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_2191B08:
            System.Linq.Enumerable.OrderByDescending<object, int>(x20, x21);
            return System.Linq.Enumerable.Take<object>(x0, max); // tail call
            L_2191B40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2191B44 Offset: 0x2191B44
        public void .ctor()
        {
            this.MaxItemsDisplayed = 10;
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
        }
    }
}
