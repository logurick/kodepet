using KodePet.Domain;

namespace KodePet.Application;

public sealed class PetStateManager
{
    public PetState Current { get; private set; } = PetState.Idle;

    public void Set(PetState state)
    {
        Current = state;
    }
}
