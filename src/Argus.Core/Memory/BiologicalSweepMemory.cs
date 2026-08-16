using Argus.Core;

namespace Argus.Core.Memory;

/// <summary>
/// Semantic owner of the currently active Biological Sweep.
///
/// Biological Sweep Memory owns:
///
/// - whether a sweep is active;
/// - when that sweep began;
/// - stable biological body identities that belong to that sweep.
///
/// Candidate identity is SystemAddress + BodyID through BodyBiologyKey.
///
/// This Memory deliberately does not own:
///
/// - biological body facts;
/// - biological signal counts;
/// - surveyed genera or species;
/// - environmental facts;
/// - biological value;
/// - candidate rankings;
/// - CommanderObjective;
/// - route planning;
/// - ship capability;
/// - dialogue.
///
/// Biological World Knowledge remains authoritative for biological facts.
/// </summary>
public sealed class BiologicalSweepMemory
{
    private readonly List<BodyBiologyKey> _candidateBodyKeys =
        new();


    public BiologicalSweep? ActiveSweep { get; private set; }


    public IReadOnlyList<BodyBiologyKey> CandidateBodyKeys =>
        _candidateBodyKeys.AsReadOnly();


    /// <summary>
    /// Starts a new biological sweep.
    ///
    /// False means a sweep was already active.
    ///
    /// Repeating the start request is deliberately idempotent and does not
    /// replace the original StartedAtUtc value.
    /// </summary>
    public bool TryStart(
        DateTimeOffset startedAtUtc)
    {
        if (ActiveSweep is not null)
        {
            return false;
        }


        ActiveSweep =
            new BiologicalSweep(
                StartedAtUtc:
                    startedAtUtc.ToUniversalTime());


        return true;
    }


    /// <summary>
    /// Attempts to retain one stable biological body identity as a member of
    /// the active sweep.
    ///
    /// False means either:
    ///
    /// - no sweep is active; or
    /// - that exact SystemAddress + BodyID identity is already retained.
    ///
    /// This method stores identity only.
    ///
    /// Biological facts remain owned by BiologicalSurveyKnowledge.
    /// </summary>
    public bool TryAddCandidate(
        BodyBiologyKey bodyKey)
    {
        if (ActiveSweep is null)
        {
            return false;
        }


        if (_candidateBodyKeys.Contains(
                bodyKey))
        {
            return false;
        }


        _candidateBodyKeys.Add(
            bodyKey);


        return true;
    }


    internal static BiologicalSweepMemory Restore(
        BiologicalSweep? activeSweep,
        IEnumerable<BodyBiologyKey>? candidateBodyKeys =
            null)
    {
        var memory =
            new BiologicalSweepMemory();


        if (activeSweep is null)
        {
            return memory;
        }


        memory.ActiveSweep =
            new BiologicalSweep(
                StartedAtUtc:
                    activeSweep
                        .StartedAtUtc
                        .ToUniversalTime());


        if (candidateBodyKeys is not null)
        {
            memory._candidateBodyKeys.AddRange(
                candidateBodyKeys);
        }


        return memory;
    }
}