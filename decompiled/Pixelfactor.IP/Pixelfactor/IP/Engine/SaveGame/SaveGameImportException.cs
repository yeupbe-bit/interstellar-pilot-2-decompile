// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1699
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public class SaveGameImportException : Exception
    {
        // ---- Fields ----
        private SaveGameErrorCode <SaveGameErrorCode>k__BackingField; // 0x8C

        // ---- Methods ----

        // RVA: 0x202CE50 Offset: 0x202CE50
        public void .ctor(string message, SaveGameErrorCode errorCode)
        {
            if ((*(0x3B0B552) & 1) != 0) {
                x1 = message;
                x19 = errorCode;
                x2 = errorCode;
                x20 = this;
                x21 = message;
                x22 = &slot(typeof(System.Exception));
                goto L_202CE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B552) = 1;
            x22 = &slot(typeof(System.Exception));
            L_202CE90:
            this.<SaveGameErrorCode>k__BackingField = -1;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_202CEA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_202CEA8:
            System.Exception.ctor(this, message);
            this.<SaveGameErrorCode>k__BackingField = errorCode;
            return;
        }

        // RVA: 0x202CECC Offset: 0x202CECC
        public void .ctor(string message, SaveGameErrorCode errorCode, Exception innerException)
        {
            if ((*(0x3B0B553) & 1) != 0) {
                x1 = message;
                x19 = errorCode;
                x2 = errorCode;
                x20 = this;
                x21 = innerException;
                x22 = message;
                x23 = &slot(typeof(System.Exception));
                x3 = innerException;
                goto L_202CF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B553) = 1;
            x23 = &slot(typeof(System.Exception));
            L_202CF14:
            this.<SaveGameErrorCode>k__BackingField = -1;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_202CF2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_202CF2C:
            System.Exception.ctor(this, message, innerException);
            this.<SaveGameErrorCode>k__BackingField = errorCode;
            return;
        }

        // RVA: 0x202CF58 Offset: 0x202CF58
        public void .ctor(SaveGameErrorCode errorCode)
        {
            if ((*(0x3B0B554) & 1) != 0) {
                x1 = errorCode;
                x19 = errorCode;
                x20 = this;
                x21 = &slot(typeof(System.Exception));
                goto L_202CF94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B554) = 1;
            x21 = &slot(typeof(System.Exception));
            L_202CF94:
            this.<SaveGameErrorCode>k__BackingField = -1;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202CFAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202CFAC:
            System.Exception.ctor(this);
            this.<SaveGameErrorCode>k__BackingField = errorCode;
            return;
        }

        // RVA: 0x202CFCC Offset: 0x202CFCC
        public SaveGameErrorCode get_SaveGameErrorCode()
        {
            return this.<SaveGameErrorCode>k__BackingField;
        }

        // RVA: 0x202CFD4 Offset: 0x202CFD4
        public void set_SaveGameErrorCode(SaveGameErrorCode value)
        {
            this.<SaveGameErrorCode>k__BackingField = value;
            return;
        }
    }
}
