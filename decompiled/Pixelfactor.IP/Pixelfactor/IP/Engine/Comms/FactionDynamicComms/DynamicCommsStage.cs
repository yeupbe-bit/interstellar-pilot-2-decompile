// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2231
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public class DynamicCommsStage : ICommsStage
    {
        // ---- Fields ----
        protected static List<ICommsStageOption> stageOptionCache; // 0x0
        private DynamicCommsHandler commsHandler; // 0x10
        private ICommsMessage <Message>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x2137CD8 Offset: 0x2137CD8
        public DynamicCommsHandler get_DynamicCommsHandler()
        {
            return this.commsHandler;
        }

        // RVA: 0x2137CE0 Offset: 0x2137CE0
        public void set_DynamicCommsHandler(DynamicCommsHandler value)
        {
            this.commsHandler = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2137CE8 Offset: 0x2137CE8
        public ICommsHandler get_Handler()
        {
            return this.commsHandler;
        }

        // RVA: 0x2137CF0 Offset: 0x2137CF0
        public ICommsMessage get_Message()
        {
            return this.<Message>k__BackingField;
        }

        // RVA: 0x2137CF8 Offset: 0x2137CF8
        public void set_Message(ICommsMessage value)
        {
            this.<Message>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2137D00 Offset: 0x2137D00
        protected void AddNevermindOption()
        {
            if ((*(0x3B0BE75) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
                goto L_2137D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.NevermindOption_Selected()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            *(0x3B0BE75) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption));
            L_2137D74:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2137E94;
            System.Object.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.CommsHelper);
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
                goto L_2137DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.CommsHelper));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.CommsHelper);
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler));
            L_2137DB0:
            MEM64(x19 + 0x28) = MEM64(MEM64(x0 + 0xB8));
            IL2CPP_WRITE_BARRIER((x19 + 0x28), MEM64(MEM64(x0 + 0xB8)));
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2137E94;
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.SelectedHandler.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage.NevermindOption_Selected()));
            Pixelfactor.IP.Engine.Comms.CommsStageEventOption.add_Selected(x19, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
                goto L_2137E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            x0 = typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage);
            L_2137E10:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2137E94;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2137E94;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<ICommsStageOption>.Add());
                goto L_2137E74;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_2137E74:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x19); // tail call
            return;
            L_2137E94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2137E98 Offset: 0x2137E98
        private void NevermindOption_Selected(CommsStageEventOption option, ICommsController commsController)
        {
            if ((*(0x3B0BE76) & 1) != 0) {
                x0 = this;
                x1 = option;
                x19 = commsController;
                x2 = commsController;
                goto L_2137ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler));
            *(0x3B0BE76) = 1;
            L_2137ED0:
            if (commsController == 0) goto L_2138008;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
                goto L_2137F0C;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2137EF4:
            if (MEM64(x10 - 0x8) == x1) goto L_2137F1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137EF4;
            }
            L_2137F0C:
            il2cpp_helper_0xB00148(commsController);
            goto L_2137F2C;
            L_2137F1C:
            x0 = ((x8 + (MEM32(x10) + 5)) + 0x138);
            L_2137F2C:
            t1 = INDIRECT_CALL(MEM64(x0))(commsController, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_2138008;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
                x20 = t1;
                goto L_2137F78;
            }
            x0 = t1;
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsHandler);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2137F60:
            if (MEM64(x10 - 0x8) == x1) goto L_2137F88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137F60;
            }
            L_2137F78:
            il2cpp_helper_0xB00148(x20);
            goto L_2137F94;
            L_2137F88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137F94:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = MEM64(x21);
                x20 = t2;
                goto L_2137FD4;
            }
            x0 = t2;
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_2137FBC:
            if (MEM64(x10 - 0x8) == x1) goto L_2137FE4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137FBC;
            }
            L_2137FD4:
            il2cpp_helper_0xB00148(commsController);
            goto L_2137FF0;
            L_2137FE4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137FF0:
            goto MEM64(x0); // indirect jump / switch
            L_2138008:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213800C Offset: 0x213800C
        public void Finish(ICommsController commsController)
        {
            if ((*(0x3B0BE77) & 1) != 0) {
                x0 = this;
                x1 = commsController;
                x19 = commsController;
                goto L_2138038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.ICommsController));
            *(0x3B0BE77) = 1;
            L_2138038:
            if (commsController == 0) goto L_21380A8;
            if (MEM16(MEM64(commsController) + 0x12A) == 0) {
                x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
                goto L_2138074;
            }
            x1 = typeof(Pixelfactor.IP.Engine.Comms.ICommsController);
            x10 = (MEM64(MEM64(commsController) + 0xB0) + 8);
            x8 = MEM64(commsController);
            x9 = MEM16(MEM64(commsController) + 0x12A);
            L_213805C:
            if (MEM64(x10 - 0x8) == x1) goto L_2138084;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_213805C;
            }
            L_2138074:
            il2cpp_helper_0xB00148(commsController);
            goto L_2138094;
            L_2138084:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_2138094:
            goto MEM64(x0); // indirect jump / switch
            L_21380A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21380AC Offset: 0x21380AC
        public virtual IEnumerable<ICommsStageOption> GetOptions()
        {
            if ((*(0x3B0BE78) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
                goto L_21380E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>.ToArray()));
            *(0x3B0BE78) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            L_21380E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21380FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21380FC:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2138120;
            }
            return System.Collections.Generic.List<object>.ToArray(MEM64(MEM64(x0 + 0xB8))); // tail call
            L_2138120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2138124 Offset: 0x2138124
        public void SetVisible(bool visible)
        {
            return;
        }

        // RVA: 0x2138128 Offset: 0x2138128
        public virtual void Show(ICommsController commsController)
        {
            return;
        }

        // RVA: 0x213812C Offset: 0x213812C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x2138134 Offset: 0x2138134
        private static void .cctor()
        {
            if ((*(0x3B0BE79) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ICommsStageOption>));
                goto L_213817C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ICommsStageOption>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ICommsStageOption>));
            *(0x3B0BE79) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ICommsStageOption>));
            L_213817C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21381C8;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsStage) + 0xB8), x0); // tail call
            return;
            L_21381C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
