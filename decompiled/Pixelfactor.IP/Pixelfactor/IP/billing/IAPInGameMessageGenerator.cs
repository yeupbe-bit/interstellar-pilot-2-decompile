// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2305
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public class IAPInGameMessageGenerator : MonoBehaviour
    {
        // ---- Fields ----
        public WorldBase World; // 0x18

        // ---- Methods ----

        // RVA: 0x21503CC Offset: 0x21503CC
        private void Awake()
        {
            if ((*(0x3B0BF6E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2150430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.world_NewGame()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expected world " /* string literal */);
            *(0x3B0BF6E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2150430:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.World;
                goto L_2150444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.World;
            L_2150444:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21504A8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            if (x0 == 0) goto L_21504DC;
            Pixelfactor.IP.Engine.WorldBase.NewGameHandler.ctor(x0, this, methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.world_NewGame()));
            if (this.World == 0) goto L_21504DC;
            Pixelfactor.IP.Engine.WorldBase.add_NewGame(this.World, x0); // tail call
            return;
            L_21504A8:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Expected world " /* string literal */);
                goto L_21504C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Expected world " /* string literal */);
            L_21504C8:
            UnityEngine.Debug.LogError(MEM64(x19)); // tail call
            return;
            L_21504DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21504E0 Offset: 0x21504E0
        private void world_NewGame(WorldBase sender)
        {
            if ((*(0x3B0BF6F) & 1) != 0) {
                x0 = this;
                x1 = sender;
                x19 = sender;
                x20 = this;
                goto L_215053C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.world_NewGame()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF6F) = 1;
            L_215053C:
            if (sender == 0) goto L_21506D4;
            if (MEM64(sender + 0xE0) == 0) goto L_21506D4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(sender + 0xE0) + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2150564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(sender + 0xE0) + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2150564:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2150680;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2150590;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2150590:
            if (*(0x3B07B16) != 0) goto L_21505B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21505B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21505C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21505C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21506D4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) == 0) goto L_21506D4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x20) == 0) goto L_21506D4;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x20) + 0x18) < 1) goto L_2150680;
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x20);
            x24 = 0;
            x25 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x20) + 0x20);
            x8 = (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x188) + 0x20) + 0x18) & 0xffffffff);
            L_21505F8:
            if (x24 >= x8) goto L_21506D0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x25[x24]);
                goto L_2150614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x25[x24]);
            L_2150614:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2150648;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_21506D4;
            }
            t3 = Pixelfactor.IP.billing.Products.HasProduct(MEM64(x21 + 0x18));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2150648;
            }
            t4 = Pixelfactor.IP.billing.IAPInGameMessageGenerator.GenerateMessageForProduct(this, x21);
            if (t4 != 0) {
                x0 = t4;
                goto L_215065C;
            }
            x0 = t4;
            L_2150648:
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_21505F8;
            }
            goto L_2150680;
            L_215065C:
            if (MEM64(sender + 0xE0) == 0) goto L_21506D4;
            if (MEM64(MEM64(sender + 0xE0) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(sender + 0xE0) + 0x4B0);
                x1 = x0;
                goto L_21506D4;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(sender + 0xE0) + 0x4B0), x0, 1, 1);
            L_2150680:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldBase.NewGameHandler));
            if (x0 == 0) goto L_21506D4;
            Pixelfactor.IP.Engine.WorldBase.NewGameHandler.ctor(x0, this, methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.world_NewGame()));
            Pixelfactor.IP.Engine.WorldBase.remove_NewGame(sender, x0); // tail call
            return;
            L_21506D0:
            il2cpp_helper_0xB0EBC8(x0);
            L_21506D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21506F0 Offset: 0x21506F0
        private PlayerActiveMessage GenerateMessageForProduct(IPProduct product)
        {
            if ((*(0x3B0BF70) & 1) != 0) {
                x1 = product;
                x19 = product;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_2150754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("Restricted Ship Access" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Thank you purchasing access to restricted ship classes. These are now accessible from your nearest shipyard" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0BF70) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_2150754:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21507DC;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x30) = "Thank you purchasing access to restricted ship classes. These are now accessible from your nearest shipyard" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), "Thank you purchasing access to restricted ship classes. These are now accessible from your nearest shipyard" /* string literal */);
            MEM64(x0 + 0x60) = "Restricted Ship Access" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), "Restricted Ship Access" /* string literal */);
            MEM64(x0 + 0x20) = "" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), "" /* string literal */);
            Pixelfactor.IP.billing.IAPInGameMessageGenerator.AttemptToSetSubjectOnMessage(this, x0, product);
            return x0;
            L_21507DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21507E0 Offset: 0x21507E0
        private void AttemptToSetSubjectOnMessage(PlayerActiveMessage message, IPProduct product)
        {
            if ((*(0x3B0BF71) & 1) != 0) {
                x0 = this;
                x1 = message;
                x19 = message;
                x2 = product;
                x20 = product;
                x21 = this;
                goto L_2150818;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF71) = 1;
            L_2150818:
            if (this.World == 0) goto L_21508C4;
            if (MEM64(this.World + 0xE0) == 0) {
                x0 = MEM64(this.World + 0xE0);
                goto L_21508C4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this.World + 0xE0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_2150850;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_2150850:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_21508B4;
            if (x22 == 0) {
                x0 = t2;
                goto L_21508C4;
            }
            if (MEM8(x22 + 0x30) == 0) goto L_21508B4;
            t3 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x1B8))(x22, MEM64(MEM64(x22) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t4 = Pixelfactor.IP.billing.IAPInGameMessageGenerator.AttemptToFindSellerOfProduct(this, product, MEM64(x22 + 0x20), x3);
            if (message == 0) {
                x0 = t4;
                goto L_21508C4;
            }
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSubjectUnitAndPosition(message, t4); // tail call
            return;
            L_21508B4:
            return;
            L_21508C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21508C8 Offset: 0x21508C8
        private Unit AttemptToFindSellerOfProduct(IPProduct product, Sector originSector, Vector3 originSectorPosition)
        {
            if ((*(0x3B0BF72) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = product;
                x19 = originSector;
                x2 = originSector;
                x20 = this;
                x21 = product;
                x23 = &slot(typeof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.<>c__DisplayClass5_0));
                x3 = originSectorPosition;
                goto L_2150950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.<>c__DisplayClass5_0.<AttemptToFindSellerOfProduct>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.<>c__DisplayClass5_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BF72) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.<>c__DisplayClass5_0));
            L_2150950:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2150A34;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = product;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), product);
            if (this.World == 0) goto L_2150A34;
            if (MEM64(this.World + 0xE0) == 0) goto L_2150A34;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_2150A34;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.billing.IAPInGameMessageGenerator.<>c__DisplayClass5_0.<AttemptToFindSellerOfProduct>b__0()));
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(this.World + 0xE0) + 0x618), x0);
            if (this.World == 0) {
                x0 = t1;
                goto L_2150A34;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.World + 0xE0);
                goto L_21509FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = t1;
            x21 = MEM64(this.World + 0xE0);
            L_21509FC:
            return Pixelfactor.IP.Engine.WorldHelper.GetNearestSellerOfUnitClass(x21, originSector, x20, 0); // tail call
            L_2150A34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2150A40 Offset: 0x2150A40
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
