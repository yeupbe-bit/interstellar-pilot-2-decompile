// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1287
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AIPatrolPathNodeBehaviour : MonoBehaviour, IPatrolPathNode
    {
        // ---- Fields ----
        public int Order; // 0x18
        private AIPatrolPath patrolPath; // 0x20

        // ---- Methods ----

        // RVA: 0x1F7571C Offset: 0x1F7571C
        public Vector3 get_SectorPosition()
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F75738;
            }
            return UnityEngine.Transform.get_position(t1); // tail call
            L_1F75738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F7573C Offset: 0x1F7573C
        public void set_SectorPosition(Vector3 value)
        {
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F75780;
            }
            UnityEngine.Transform.set_position(t1, 0); // tail call
            return;
            L_1F75780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75784 Offset: 0x1F75784
        public Sector get_Sector()
        {
            if ((*(0x3B0AF32) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F757B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF32) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F757B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.patrolPath;
                goto L_1F757CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.patrolPath;
            L_1F757CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F757F4;
            }
            if (this.patrolPath == 0) {
                x0 = 0;
                goto L_1F75800;
            }
            x0 = MEM64(this.patrolPath + 0x30);
            L_1F757F4:
            return x0;
            L_1F75800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F75804 Offset: 0x1F75804
        public AIPatrolPath get_Path()
        {
            return this.patrolPath;
        }

        // RVA: 0x1F7580C Offset: 0x1F7580C
        public void set_Path(AIPatrolPath value)
        {
            this.patrolPath = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1F75814 Offset: 0x1F75814
        public void FindParents()
        {
            if ((*(0x3B0AF33) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<AIPatrolPath>()));
                goto L_1F75848;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<AIPatrolPath>()));
            *(0x3B0AF33) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<AIPatrolPath>()));
            L_1F75848:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            this.patrolPath = t2;
            IL2CPP_WRITE_BARRIER((this + 0x20), t2); // tail call
            return;
        }

        // RVA: 0x1F75874 Offset: 0x1F75874
        private void Awake()
        {
            if ((*(0x3B0AF34) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F758A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AF34) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F758A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.patrolPath;
                goto L_1F758BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.patrolPath;
            L_1F758BC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F758E0;
            Pixelfactor.IP.Engine.AIPatrolPathNodeBehaviour.FindParents(this); // tail call
            return;
            L_1F758E0:
            return;
        }

        // RVA: 0x1F758EC Offset: 0x1F758EC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
