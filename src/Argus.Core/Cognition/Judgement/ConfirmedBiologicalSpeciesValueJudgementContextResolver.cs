using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Context;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition.Judgement;

/// <summary>
/// FM-032:
///
/// Interprets exact confirmed species catalogue value for autonomous Judgement.
///
/// Understanding has already established:
///
///     exact Frontier species identity
///         +
///     trusted specialist catalogue base value
///
/// This resolver asks whether that known value is behaviourally significant
/// enough to become an autonomous attention candidate.
///
/// Routine value remains valid Understanding but does not claim attention.
///
/// Unknown specialist value cannot establish value significance.
///
/// This class does not:
///
/// - inspect ScanOrganic JSON;
/// - establish species identity;
/// - establish catalogue value;
/// - decide communication;
/// - generate wording;
/// - claim rarity;
/// - claim completed sampling;
/// - claim realized sale payout.
/// </summary>
public sealed class ConfirmedBiologicalSpeciesValueJudgementContextResolver
{
    public AutonomousJudgementContext? Resolve(
        ConfirmedBiologicalSpeciesValueUnderstanding understanding,
        CommanderAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(
            understanding);


        if (!understanding.CatalogueBaseValue.HasValue)
        {
            return null;
        }


        ExobiologyValueBand band =
            ExobiologyValueBandClassifier.Classify(
                understanding.CatalogueBaseValue.Value);


        if (band ==
            ExobiologyValueBand.Routine)
        {
            return null;
        }


        AutonomousAttentionReason reason =
            band ==
                ExobiologyValueBand.High
                ? AutonomousAttentionReason
                    .ConfirmedHighValueSpecies
                : AutonomousAttentionReason
                    .ConfirmedNoteworthyValueSpecies;


        return new AutonomousJudgementContext(
            Attention:
                AttentionTarget.Environment,

            AttentionReason:
                reason,

            Availability:
                availability,

            Significance:
                AutonomousAttentionSignificance.Noteworthy);
    }
}
