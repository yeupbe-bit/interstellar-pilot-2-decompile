// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.DitchShip
// TypeDefIndex: 2096
// ============================================================================
namespace Pixelfactor.IP.Engine.DitchShip
{
    public class DitchUnitCleanupModule
    {
        // ---- Fields ----
        private List<DitchUnitCleanupModule.DitchedUnitCleanupItem> cleanupItems; // 0x10
        private int currentCleanupIndex; // 0x18

        // ---- Methods ----

        // RVA: 0x2116588 Offset: 0x2116588
        public List<DitchUnitCleanupModule.DitchedUnitCleanupItem> get_CleanupItems()
        {
            return this.cleanupItems;
        }

        // RVA: 0x2116590 Offset: 0x2116590
        public void QueueForCleanup(Unit unit)
        {
            if ((*(0x3B0BD15) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21165EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Add()));
            *(0x3B0BD15) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21165EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.cleanupItems;
                goto L_2116600;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.cleanupItems;
            L_2116600:
            if (*(0x3B067FB) != 0) goto L_2116620;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2116620:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2116634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2116634:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2116750;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_211665C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_211665C:
            if (*(0x3B07B16) != 0) goto L_211667C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_211667C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2116690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2116690:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2116750;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2116750;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) == 0) goto L_2116750;
            local_0 = unit;
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, unit);
            local_8 = (f8 + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) + 0x28));
            if (x19 == 0) goto L_2116750;
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x1 = unit;
                goto L_2116750;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                f8 = (f8 + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) + 0x28));
                x9 = methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.Add());
                goto L_2116720;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = unit;
            MEM64(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) + 0x8) = (f8 + MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x30) + 0x28));
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), 0);
            goto L_2116738;
            L_2116720:
            System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.AddWithResize(x19, x1);
            L_2116738:
            return;
            L_2116750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211677C Offset: 0x211677C
        public void Update()
        {
            if ((*(0x3B0BD16) & 1) != 0) {
                x19 = this;
                goto L_21167E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD16) = 1;
            L_21167E0:
            if (this.cleanupItems == 0) {
                x0 = this.cleanupItems;
                goto L_21169C8;
            }
            if (MEM32(this.cleanupItems + 0x18) < 1) goto L_2116924;
            this.currentCleanupIndex = ((this.currentCleanupIndex + 1) >= MEM32(this.cleanupItems + 0x18) ? 0 : (this.currentCleanupIndex + 1));
            t1 = System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.get_Item(this.cleanupItems, ((this.currentCleanupIndex + 1) >= MEM32(this.cleanupItems + 0x18) ? 0 : (this.currentCleanupIndex + 1)));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = x1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2116838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = x1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2116838:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.RemoveAt()));
                goto L_21169A4;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_21169C8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0xA8);
                x23 = &slot(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.RemoveAt()));
                goto L_211686C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x20 + 0xA8);
            x23 = &slot(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.RemoveAt()));
            L_211686C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) != 0) goto L_21169A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2116898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2116898:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_21168B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_21168B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21168CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21168CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21169C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= x21) goto L_2116924;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x90);
                goto L_21168FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x90);
            L_21168FC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2116938;
            if (MEM64(x20 + 0x90) == 0) {
                x0 = MEM64(x20 + 0x90);
                goto L_21169C8;
            }
            Pixelfactor.IP.Engine.DestructableUnit.KillAnonymously(MEM64(x20 + 0x90));
            goto L_2116944;
            L_2116924:
            return;
            L_2116938:
            Pixelfactor.IP.Engine.Unit.SafeDestroy(x20);
            L_2116944:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2116954;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2116954:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2116970;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2116970:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2116984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2116984:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21169C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_21169C8;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x17C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x17C) + 1);
            L_21169A4:
            if (this.cleanupItems == 0) {
                x0 = this.cleanupItems;
                goto L_21169C8;
            }
            System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.RemoveAt(this.cleanupItems, this.currentCleanupIndex); // tail call
            return;
            L_21169C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21169CC Offset: 0x21169CC
        public void .ctor()
        {
            if ((*(0x3B0BD17) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>));
                goto L_2116A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>));
            *(0x3B0BD17) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>));
            L_2116A0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2116A54;
            System.Collections.Generic.List<DitchUnitCleanupModule.DitchedUnitCleanupItem>.ctor(x0, 0x20);
            this.cleanupItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2116A54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
