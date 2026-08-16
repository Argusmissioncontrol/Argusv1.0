namespace Argus.Core.Memory;

/// <summary>
/// Persistence capability required by durable Biological Sweep Memory.
///
/// BiologicalSweepMemory owns semantic Memory.
///
/// Implementations of this interface own loading and saving that semantic
/// state.
///
/// This boundary exists so durability and rollback behaviour can be tested
/// deterministically without moving persistence semantics into Cognition or
/// Memory itself.
/// </summary>
public interface IBiologicalSweepMemoryStore
{
    BiologicalSweepMemory Load();


    void Save(
        BiologicalSweepMemory memory);
}