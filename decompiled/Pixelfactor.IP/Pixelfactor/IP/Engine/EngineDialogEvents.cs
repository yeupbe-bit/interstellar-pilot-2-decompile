// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1267
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineDialogEvents : MonoBehaviour
    {
        // ---- Fields ----
        public DialogEvent PlayerEnteredOwnedPilottedShip; // 0x18
        public DialogEvent AttackTargetIsDockedEvent; // 0x20
        public DialogEvent AttackedByUnfriendly; // 0x28
        public DialogEvent AttackedByNeutral; // 0x30
        public DialogEvent AttackedByFriendly; // 0x38
        public DialogEvent CargoBayFull; // 0x40
        public DialogEvent CountermeasureDeploy; // 0x48
        public DialogEvent Destroyed; // 0x50
        public DialogEvent DestroyedTarget; // 0x58
        public DialogEvent GotTarget; // 0x60
        public DialogEvent HullDamage; // 0x68
        public DialogEvent InterceptingShip; // 0x70
        public DialogEvent InterceptingStation; // 0x78
        public DialogEvent LostTarget; // 0x80
        public DialogEvent LostTargetCloaked; // 0x88
        public DialogEvent MiningFinished; // 0x90
        public DialogEvent MissileLock; // 0x98
        public DialogEvent PlayerStartDestroyMission; // 0xA0
        public DialogEvent ShieldsDown; // 0xA8
        public DialogEvent TakeDamage; // 0xB0
        public DialogEvent CargoStolenByOther; // 0xB8
        public DialogEvent CrashedIntoNpcShip; // 0xC0
        public DialogEvent NpcCrashedIntoSuperior; // 0xC8
        public DialogEvent OutlawRandomAttack; // 0xD0
        public DialogEvent FleetMovingToNewSector; // 0xD8
        public DialogEvent FleetReceivedNewOrder; // 0xE0
        public DialogEvent FleetRepairOrderComplete; // 0xE8
        public DialogEvent MercenarySalesPitch; // 0xF0
        public DialogEvent MercenaryHired; // 0xF8

        // ---- Methods ----

        // RVA: 0x1F7088C Offset: 0x1F7088C
        public DialogEvent[] LoadDialogEvents()
        {
            if ((*(0x3B0AEF3) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F708C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.LoadAll<DialogEvent>()));
            *(0x3B0AEF3) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F708C8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F708D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F708D8:
            if (*(0x3B07B16) != 0) goto L_1F708F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F708F8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F7090C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F7090C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F70934;
            return UnityEngine.Resources.LoadAll<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x80)); // tail call
            L_1F70934:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F70938 Offset: 0x1F70938
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
