// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2100
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public class AdvDialogController : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<AdvDialogType, List<AdvDialogMessage>> messageByType; // 0x18

        // ---- Methods ----

        // RVA: 0x2117804 Offset: 0x2117804
        public void Init()
        {
            if ((*(0x3B0BD1F) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AdvDialogMessage>()));
                goto L_2117884;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<AdvDialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvDialogMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AdvDialogMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AdvDialogMessage>));
            *(0x3B0BD1F) = 1;
            x20 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<AdvDialogMessage>()));
            L_2117884:
            local_8 = 0;
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_21179D0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_21179B4;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>.TryGetValue()));
            x25 = &slot(methodof(System.Collections.Generic.List<AdvDialogMessage>.Add()));
            x26 = &slot(typeof(System.Collections.Generic.List<AdvDialogMessage>));
            x27 = &slot(methodof(System.Collections.Generic.List<AdvDialogMessage>..ctor()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>.set_Item()));
            x8 = MEM32(t1 + 0x18);
            L_21178D4:
            if (x23 >= x8) goto L_21179D4;
            if (MEM64((x20 + x23) + 0x20) == 0) goto L_21179D0;
            if (this.messageByType == 0) {
                x0 = this.messageByType;
                goto L_21179D0;
            }
            t2 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.messageByType, MEM32(MEM64((x20 + x23) + 0x20) + 0x18), (sp + 8));
            if ((t2 & 1) != 0) {
                x21 = MEM64((x20 + x23) + 0x20);
                goto L_2117938;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21179D0;
            System.Collections.Generic.List<object>.ctor(x0);
            local_8 = x0;
            if (this.messageByType == 0) {
                x0 = this.messageByType;
                goto L_21179D0;
            }
            System.Collections.Generic.Dictionary<Int32Enum, object>.set_Item(this.messageByType, MEM32(MEM64((x20 + x23) + 0x20) + 0x18), x0);
            x21 = MEM64((x20 + x23) + 0x20);
            L_2117938:
            if (x0 == 0) goto L_21179D0;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_21179D0;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_2117988;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), x21);
            goto L_211799C;
            L_2117988:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_211799C:
            Pixelfactor.IP.Engine.Dialog.AdvDialogMessage.Compile(x21);
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21178D4;
            }
            L_21179B4:
            return;
            L_21179D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21179D4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2117B9C Offset: 0x2117B9C
        public string GetMessaage(AdvDialogType advDialogType, Faction sourceFaction, Person sourcePerson, Nullable<float> opinionToSource)
        {
            if ((*(0x3B0BD20) & 1) != 0) {
                x1 = advDialogType;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Dialog.AdvDialogController.<>c__DisplayClass2_0));
                x2 = sourceFaction;
                x21 = advDialogType;
                x22 = opinionToSource;
                x23 = this;
                x24 = sourcePerson;
                x25 = sourceFaction;
                x3 = sourcePerson;
                x4 = opinionToSource;
                goto L_2117C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AdvDialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<AdvDialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<AdvDialogMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<AdvDialogMessage, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Dialog.AdvDialogController.<>c__DisplayClass2_0.<GetMessaage>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Dialog.AdvDialogController.<>c__DisplayClass2_0));
            *(0x3B0BD20) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Dialog.AdvDialogController.<>c__DisplayClass2_0));
            L_2117C4C:
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2117E28;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            MEM64(x0 + 0x18) = sourceFaction;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), sourceFaction);
            MEM64(x0 + 0x20) = sourcePerson;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), sourcePerson);
            MEM64((x0 + 0x20) + 0x8) = opinionToSource;
            if (this.messageByType == 0) {
                x0 = this.messageByType;
                goto L_2117E28;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.messageByType, advDialogType, (sp + 8));
            if ((t1 & 1) == 0) goto L_2117D18;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (x0 + 0x18);
                x20 = x0;
                x21 = MEM64((x0 + 0x18));
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2117CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (x0 + 0x18);
            x20 = x0;
            x21 = MEM64((x0 + 0x18));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2117CE4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2117D20;
            if (MEM64(x19) == 0) {
                x0 = t2;
                goto L_2117E28;
            }
            if (MEM64(MEM64(x19) + 0x208) == 0) {
                x0 = t2;
                goto L_2117E28;
            }
            x8 = (MEM32(MEM64(MEM64(x19) + 0x208) + 0x20) == 1 ? 1 : 0);
            goto L_2117D24;
            L_2117D18:
            x0 = 0;
            goto L_2117E08;
            L_2117D20:
            x8 = 0;
            L_2117D24:
            MEM8(x20 + 0x30) = x8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<AdvDialogMessage, bool>));
            if (x0 == 0) goto L_2117E28;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.Dialog.AdvDialogController.<>c__DisplayClass2_0.<GetMessaage>b__0()));
            t3 = System.Linq.Enumerable.Where<object>(x21, x0);
            t4 = System.Linq.Enumerable.Any<object>(t3);
            if ((t4 & 1) == 0) {
                x0 = 0;
                goto L_2117E08;
            }
            t5 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t3);
            if (t5 == 0) {
                x0 = t5;
                goto L_2117E28;
            }
            if (MEM8(t5 + 0x38) == 0) {
                x20 = t5;
                goto L_2117E04;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                x21 = MEM64(x19);
                goto L_2117DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            x21 = MEM64(x19);
            L_2117DCC:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_2117E04;
            if (MEM64(x19) == 0) {
                x0 = t6;
                goto L_2117E28;
            }
            if (MEM64(MEM64(x19) + 0x208) == 0) {
                x0 = t6;
                goto L_2117E28;
            }
            if (MEM32(MEM64(MEM64(x19) + 0x208) + 0x20) >= 2) goto L_2117E20;
            x0 = MEM64(x20 + 0x28);
            goto L_2117E08;
            L_2117E04:
            x0 = MEM64(x20 + 0x20);
            L_2117E08:
            return x0;
            L_2117E20:
            x0 = MEM64(x20 + 0x30);
            goto L_2117E08;
            L_2117E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117E34 Offset: 0x2117E34
        public bool MessageMatches(AdvDialogMessage message, Faction sourceFaction, Person sourcePerson, Nullable<float> opinionToSource, bool sourceIsFreelancer)
        {
            if ((*(0x3B0BD21) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = sourcePerson;
                x2 = sourceFaction;
                x20 = message;
                x21 = opinionToSource;
                x22 = sourceFaction;
                x23 = sourceIsFreelancer;
                x3 = sourcePerson;
                x4 = opinionToSource;
                x5 = sourceIsFreelancer;
                goto L_2117E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD21) = 1;
            L_2117E90:
            if ((sourceIsFreelancer & 1) == 0) goto L_2117EA0;
            if (message == 0) goto L_2117FC4;
            if (MEM8(message + 0x64) != 0) goto L_2117F94;
            L_2117EA0:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2117EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Object));
            L_2117EB8:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_2117F58;
            if (sourceFaction == 0) {
                x0 = t1;
                goto L_2117FC4;
            }
            if (message == 0) {
                x0 = t1;
                goto L_2117FC4;
            }
            if (MEM32(sourceFaction + 0x14C) < 0) goto L_2117F94;
            if (MEM32(sourceFaction + 0x14C) > MEM32(message + 0x40)) goto L_2117F94;
            if (MEM32(sourceFaction + 0x150) < 0) goto L_2117F94;
            if (MEM32(sourceFaction + 0x150) > MEM32(message + 0x50)) goto L_2117F94;
            if (MEM32(sourceFaction + 0x154) < 0) goto L_2117F94;
            if (MEM32(sourceFaction + 0x154) > MEM32(message + 0x48)) goto L_2117F94;
            if ((opinionToSource & 0xff) == 0) goto L_2117F58;
            if (MEM32(message + 0x54) > (opinionToSource >> 32)) goto L_2117F94;
            if ((opinionToSource & 0xff) == 0) goto L_2117F58;
            if (MEM32(message + 0x58) < 0) goto L_2117F94;
            L_2117F58:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2117F68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2117F68:
            t2 = UnityEngine.Object.op_Inequality(sourcePerson, 0);
            if ((t2 & 1) == 0) goto L_2117FAC;
            if (sourcePerson == 0) {
                x0 = t2;
                goto L_2117FC4;
            }
            if (message == 0) {
                x0 = t2;
                goto L_2117FC4;
            }
            if (MEM32(sourcePerson + 0x94) >= MEM32(message + 0x5C)) {
                f0 = MEM32(sourcePerson + 0x94);
                goto L_2117FB4;
            }
            L_2117F94:
            x0 = 0;
            L_2117F98:
            return x0;
            L_2117FAC:
            x0 = 1;
            goto L_2117F98;
            L_2117FB4:
            x0 = (f0 <= MEM32(message + 0x60) ? 1 : 0);
            goto L_2117F98;
            L_2117FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2117FC8 Offset: 0x2117FC8
        public void .ctor()
        {
            if ((*(0x3B0BD22) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>));
                goto L_2118008;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>));
            *(0x3B0BD22) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<AdvDialogType, List<AdvDialogMessage>>));
            L_2118008:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211804C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.messageByType = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_211804C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
