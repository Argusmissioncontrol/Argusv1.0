namespace Argus.Core;

public class CommanderBriefingService
{
    private CommanderState _state =
        new();

    private readonly CommanderKnowledge _knowledge =
        new();

    private readonly CommanderStateReconstructor _reconstructor =
        new();

    private readonly BiologicalSurveyKnowledge _biologicalSurveyKnowledge =
        new();

    private readonly BodyEnvironmentKnowledge _bodyEnvironmentKnowledge =
        new();

    private readonly StellarRelationshipKnowledge _stellarRelationshipKnowledge =
        new();

    private readonly SystemSurveyKnowledge _systemSurveyKnowledge =
        new();

    private readonly SystemPositionKnowledge _systemPositionKnowledge =
        new();

    private readonly ShipJumpCapabilityKnowledge _shipJumpCapabilityKnowledge =
        new();

    private readonly HistoricalTraversalKnowledge _historicalTraversalKnowledge =
        new();
    private readonly OrganicSaleKnowledge _organicSaleKnowledge =
        new();
    private readonly UnsoldBiologicalHoldingsKnowledge
        _unsoldBiologicalHoldingsKnowledge =
            new();


    /// <summary>
    /// Operation STATE OWNERSHIP:
    ///
    /// Exposes the authoritative Commander state reconstructed by
    /// the most recent journal build.
    ///
    /// Consumers may observe this state but ownership remains with
    /// CommanderBriefingService.
    ///
    /// Cognition should reason from this authoritative state rather
    /// than reverse-engineering presentation values from
    /// CommanderBriefing.
    /// </summary>
    public CommanderState State =>
        _state;


    /// <summary>
    /// Operation CODEX III:
    ///
    /// Accumulated body-level biological survey Knowledge.
    ///
    /// This is deliberately separate from CommanderState because surveyed
    /// world facts are not current Commander-held sampling state.
    ///
    /// Durable recovery across process restart remains a separate persistence
    /// concern.
    /// </summary>
    public BiologicalSurveyKnowledge BiologicalSurvey =>
        _biologicalSurveyKnowledge;


    /// <summary>
    /// Operation EXOBIOLOGICAL OPPORTUNITY INTELLIGENCE:
    ///
    /// Accumulated body-level planetary environmental World Knowledge from
    /// Frontier Scan evidence.
    ///
    /// Environmental facts remain independent from biological presence,
    /// prediction and Judgement.
    /// </summary>
    public BodyEnvironmentKnowledge BodyEnvironment =>
        _bodyEnvironmentKnowledge;

    /// <summary>
    /// CODEX-02:
    ///
    /// Authoritative stellar/body relationship World Knowledge from
    /// Frontier Scan evidence.
    ///
    /// This remains independent from planetary environment,
    /// biological occurrence, Commander State and Judgement.
    /// </summary>
    public StellarRelationshipKnowledge StellarRelationships =>
        _stellarRelationshipKnowledge;


    /// <summary>
    /// Accumulated system-level survey completion Knowledge.
    ///
    /// FSSAllBodiesFound establishes authoritative system-completion evidence.
    ///
    /// This is deliberately separate from biological body Knowledge because
    /// system completion is not itself a biological fact.
    /// </summary>
    public SystemSurveyKnowledge SystemSurvey =>
        _systemSurveyKnowledge;

    /// <summary>
    /// Accumulated authoritative Frontier star-system position World Knowledge.
    /// SystemAddress is the stable correlation key.
    /// </summary>
    public SystemPositionKnowledge SystemPositions =>
        _systemPositionKnowledge;

    /// <summary>
    /// BSR-05:
    ///
    /// Latest authoritative Frontier-reported ordinary ship jump capability
    /// recovered from Loadout evidence.
    ///
    /// This is reported capability Knowledge, not guaranteed current
    /// reachability, neutron-supercharged reach or route feasibility.
    /// </summary>
    public ShipJumpCapabilityKnowledge ShipJumpCapability =>
        _shipJumpCapabilityKnowledge;

    /// <summary>
    /// BSR-06:
    ///
    /// Authoritative historical directed traversal observations reconstructed
    /// from Frontier journal evidence.
    ///
    /// This is historical Knowledge only.
    ///
    /// It does not establish current reachability, reverse traversal, route
    /// recommendation or navigation authority.
    /// </summary>
    public HistoricalTraversalKnowledge HistoricalTraversals =>
        _historicalTraversalKnowledge;

    /// <summary>
    /// Operation CODEX V:
    ///
    /// Realized Vista Genomics transaction Knowledge.
    ///
    /// Frontier Value and Bonus remain separate transaction facts.
    /// </summary>
    public OrganicSaleKnowledge OrganicSales =>
        _organicSaleKnowledge;

    /// <summary>
    /// Completed but not yet reconciled biological holdings reconstructed
    /// from Frontier journal evidence.
    ///
    /// This is expedition Knowledge, not current Genetic Sampler State and
    /// not realized Vista transaction truth.
    /// </summary>
    public UnsoldBiologicalHoldingsKnowledge UnsoldBiologicalHoldings =>
        _unsoldBiologicalHoldingsKnowledge;

    /// <summary>
    /// Operation CODEX IV:
    ///
    /// Recover body-level biological World Knowledge from historical journal
    /// evidence without reconstructing or mutating current CommanderState.
    ///
    /// Available Elite journals remain the source of truth.
    ///
    /// This is restart recovery, not a separate database authority.
    /// </summary>
    public void RecoverBiologicalSurvey(
        IEnumerable<string> journalLines)
    {
        _biologicalSurveyKnowledge.Observe(
            journalLines);
    }


    /// <summary>
    /// Recover planetary environmental World Knowledge from historical
    /// Frontier Scan evidence.
    ///
    /// This does not mutate CommanderState and does not infer biological
    /// eligibility.
    /// </summary>
    public void RecoverBodyEnvironment(
        IEnumerable<string> journalLines)
    {
        _bodyEnvironmentKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// CODEX-02:
    ///
    /// Recover stellar/body relationship World Knowledge from
    /// historical Frontier Scan evidence.
    ///
    /// This does not mutate CommanderState and does not infer
    /// biological eligibility.
    /// </summary>
    public void RecoverStellarRelationships(
        IEnumerable<string> journalLines)
    {
        _stellarRelationshipKnowledge.Observe(
            journalLines);
    }


    /// <summary>
    /// Recover system-level survey completion Knowledge from available
    /// historical Frontier journal evidence.
    ///
    /// This does not mutate CommanderState.
    /// </summary>
    public void RecoverSystemSurvey(
        IEnumerable<string> journalLines)
    {
        _systemSurveyKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// Recover system-position World Knowledge from historical Frontier journals.
    /// This does not mutate CommanderState.
    /// </summary>
    public void RecoverSystemPositions(
        IEnumerable<string> journalLines)
    {
        _systemPositionKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// BSR-05:
    ///
    /// Recover the latest authoritative Frontier-reported ordinary ship jump
    /// capability from available historical Loadout evidence.
    ///
    /// Frontier journal replay remains authority.
    ///
    /// This does not mutate CommanderState and does not calculate current
    /// reachability.
    /// </summary>
    public void RecoverShipJumpCapability(
        IEnumerable<string> journalLines)
    {
        _shipJumpCapabilityKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// BSR-06:
    ///
    /// Recover directed historical traversal Knowledge from available
    /// chronological Frontier journal history.
    ///
    /// Frontier journals remain durable authority.
    ///
    /// This does not mutate CommanderState and does not establish current
    /// route feasibility or navigation authority.
    /// </summary>
    public void RecoverHistoricalTraversals(
        IEnumerable<string> journalLines)
    {
        _historicalTraversalKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// Operation CODEX V:
    ///
    /// Recover realized biological transaction Knowledge from available
    /// historical Frontier journal evidence.
    ///
    /// This does not mutate current CommanderState.
    /// </summary>
    public void RecoverOrganicSales(
        IEnumerable<string> journalLines)
    {
        _organicSaleKnowledge.Observe(
            journalLines);
    }

    /// <summary>
    /// Recover completed-but-unsold biological holdings from available
    /// chronological Frontier journal evidence.
    ///
    /// This does not mutate current CommanderState.
    /// </summary>
    public void RecoverUnsoldBiologicalHoldings(
        IEnumerable<string> journalLines)
    {
        _unsoldBiologicalHoldingsKnowledge.Observe(
            journalLines);
    }

    public CommanderBriefing Build(
        IEnumerable<string> journalLines)
    {
        IReadOnlyList<string> history =
            journalLines as IReadOnlyList<string> ??
            new List<string>(
                journalLines);


        // World Knowledge domains observe authoritative evidence independently
        // of current Commander State reconstruction.
        //
        // Replaying overlapping history is safe and idempotent.

        _biologicalSurveyKnowledge.Observe(
            history);

        _bodyEnvironmentKnowledge.Observe(
            history);

        _stellarRelationshipKnowledge.Observe(
            history);

        _systemSurveyKnowledge.Observe(
            history);

        _systemPositionKnowledge.Observe(
            history);

        _shipJumpCapabilityKnowledge.Observe(
            history);

        _historicalTraversalKnowledge.Observe(
            history);
        _organicSaleKnowledge.Observe(
            history);
        _unsoldBiologicalHoldingsKnowledge.Observe(
            history);


        _state =
            _reconstructor.Reconstruct(
                history);


        // Operation SECOND CHANCE:
        //
        // Reconstruction owns the temporal truth that a Died event separates
        // current Commander-held biology from older journal history.
        //
        // World Knowledge above is deliberately unaffected.

        if (_reconstructor.VolatileExobiologyInvalidated)
        {
            _knowledge.InvalidateVolatileExobiology();
        }


        var projector =
            new CommanderBriefingProjector();


        var briefing =
            projector.Project(
                _state);


        _knowledge.PreserveAndRestore(
            _state);


        return briefing;
    }
}
