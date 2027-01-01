// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1303
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public interface IPatrolPathNode
    {
        // ---- Methods ----

        public abstract Vector3 get_SectorPosition();

        public abstract void set_SectorPosition(Vector3 value);

        public abstract Sector get_Sector();
    }
}
