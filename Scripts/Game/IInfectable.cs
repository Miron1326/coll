public interface IInfectable
{
    bool RequiresHold { get; }
    bool IsInfected { get; }
    float Progress { get; }
    float InfectionTime { get; }

    void TickInfection(float deltaTime);
    void InfectInstant();
    void DecayInfection(float deltaTime);
    UnityEngine.Transform GetTransform();
}