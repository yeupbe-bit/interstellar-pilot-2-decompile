// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2027
// ============================================================================
private class FactionStationBuildRequestProcessor.RequestFleetSearch
{
    // ---- Fields ----
    public float BestScore; // 0x10
    public Fleet BestFleet; // 0x18
    public int CurrentProcessFleetIndex; // 0x20
    public FactionAIBuildStationRequest BuildStationRequest; // 0x28

    // ---- Methods ----

    // RVA: 0x210AFEC Offset: 0x210AFEC
    public static FactionStationBuildRequestProcessor.RequestFleetSearch Start(FactionAIBuildStationRequest buildStationRequest)
    {
        il2cpp_helper_0x2113F94(buildStationRequest); // tail call
        return x0;
    }

    // RVA: 0x210B598 Offset: 0x210B598
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }
}
