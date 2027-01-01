// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 97
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class CompatibleProjectileItemList : ScrollList<ProjectileClass>
    {
        // ---- Methods ----

        // RVA: 0x1E6305C Offset: 0x1E6305C
        public void .ctor()
        {
            if ((*(0x3B0A3EC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>));
                goto L_1E6309C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>));
            *(0x3B0A3EC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>));
            L_1E6309C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>..ctor()));
                goto L_1E630B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ProjectileClass>..ctor()));
            L_1E630B4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
