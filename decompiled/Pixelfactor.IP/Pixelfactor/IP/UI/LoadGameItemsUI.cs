// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 161
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class LoadGameItemsUI : ScrollList<EngineSaveGameHeader>
    {
        // ---- Fields ----
        public LoadGameScreen LoadGameUI; // 0xF8

        // ---- Methods ----

        // RVA: 0x1F86854 Offset: 0x1F86854
        protected override void OnRefreshing()
        {
            if ((*(0x3B0AFD6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
                goto L_1F868BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<EngineSaveGameHeader, DateTime>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<EngineSaveGameHeader, DateTime>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c.<OnRefreshing>b__1_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
            *(0x3B0AFD6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities));
            L_1F868BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
                goto L_1F868D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = &slot(typeof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c));
            L_1F868D4:
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameUtilities.FindSavedGameHeaders(1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_1F868FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_1F868FC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_1F86968;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<EngineSaveGameHeader, DateTime>));
                goto L_1F86924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<EngineSaveGameHeader, DateTime>));
            x8 = MEM64(x23);
            L_1F86924:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F869A4;
            System.Func<object, DateTime>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.LoadGameItemsUI.<>c.<OnRefreshing>b__1_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1F86968:
            t2 = System.Linq.Enumerable.OrderByDescending<object, DateTime>(x20, x21);
            if (this == 0) {
                x0 = t2;
                goto L_1F869A4;
            }
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_1F869A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F869A8 Offset: 0x1F869A8
        public void .ctor()
        {
            if ((*(0x3B0AFD7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>));
                goto L_1F869E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>));
            *(0x3B0AFD7) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>));
            L_1F869E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>..ctor()));
                goto L_1F86A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<EngineSaveGameHeader>..ctor()));
            L_1F86A00:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
