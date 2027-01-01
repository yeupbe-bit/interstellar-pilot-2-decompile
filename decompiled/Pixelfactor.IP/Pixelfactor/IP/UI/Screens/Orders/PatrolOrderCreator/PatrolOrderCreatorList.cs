// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
// TypeDefIndex: 575
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator
{
    public class PatrolOrderCreatorList : ScrollList<SectorTarget>
    {
        // ---- Fields ----
        public Sector CurrentSector; // 0xF8
        private PatrolOrderCreatorList.DeleteSectorTargetHandler DeletePatrolNodeEvent; // 0x100
        public Color InactiveSectorListItemColor; // 0x108

        // ---- Methods ----

        // RVA: 0x21D25C8 Offset: 0x21D25C8
        public void add_DeletePatrolNodeEvent(PatrolOrderCreatorList.DeleteSectorTargetHandler value)
        {
            if ((*(0x3B0C463) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D25FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            *(0x3B0C463) = 1;
            L_21D25FC:
            x20 = (this + 0x100);
            x21 = this.DeletePatrolNodeEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            L_21D260C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D2634;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D2660;
            }
            x8 = t1;
            L_21D2634:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D260C;
            }
            return;
            L_21D2660:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D2668 Offset: 0x21D2668
        public void remove_DeletePatrolNodeEvent(PatrolOrderCreatorList.DeleteSectorTargetHandler value)
        {
            if ((*(0x3B0C464) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_21D269C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            *(0x3B0C464) = 1;
            L_21D269C:
            x20 = (this + 0x100);
            x21 = this.DeletePatrolNodeEvent;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Orders.PatrolOrderCreator.PatrolOrderCreatorList.DeleteSectorTargetHandler));
            L_21D26AC:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_21D26D4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_21D2700;
            }
            x8 = t1;
            L_21D26D4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_21D26AC;
            }
            return;
            L_21D2700:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x21D2708 Offset: 0x21D2708
        internal void RequestDelete(PatrolOrderCreatorListItem patrolOrderCreatorListItem, SectorTarget item)
        {
            if (this.DeletePatrolNodeEvent == 0) goto L_21D2720;
            goto MEM64(this.DeletePatrolNodeEvent + 0x18); // indirect jump / switch
            L_21D2720:
            return;
        }

        // RVA: 0x21D2724 Offset: 0x21D2724
        public void .ctor()
        {
            if ((*(0x3B0C465) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorTarget>));
                goto L_21D2764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<SectorTarget>));
            *(0x3B0C465) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<SectorTarget>));
            L_21D2764:
            MEM64((this + 0x108)) = *(0x2B42000);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>..ctor()));
                goto L_21D278C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<SectorTarget>..ctor()));
            L_21D278C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
