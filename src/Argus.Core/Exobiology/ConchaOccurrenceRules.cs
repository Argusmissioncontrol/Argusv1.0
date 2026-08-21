namespace Argus.Core;

/// <summary>
/// ARGUS-owned Concha specialist occurrence Knowledge.
///
/// CODEX-04 begins Concha production with the conservative
/// Concha Biconcavis path approved from current specialist evidence.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Concha Biconcavis is present on
/// the current body.
///
/// Coverage remains Partial.
///
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class ConchaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Conchas_04",
            SpeciesName:
                "Concha Biconcavis",
            Genus:
                ExobiologyGenus.Concha,

            // Explicit ConditionSets own matching for this shelf.

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Research + EDMC-BioScan",
            SourceVersionOrDate:
                "current Concha Biconcavis sources reconciled 2026-08-21",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Concha Biconcavis Partial Knowledge. ARGUS represents Nitrogen / Rocky-or-High-Metal-Content / inclusive maximum-0.27-g support. Temperature, minimum gravity, pressure, volcanism, region, stellar occurrence and material occurrence remain outside represented production law. Commander Warehouse searched 105 journals and found zero Biconcavis evidence, so FieldCorroborated is not earned.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        AtmosphereTypes =
                            new[]
                            {
                                "Nitrogen"
                            },

                        PlanetClasses =
                            new[]
                            {
                                "Rocky body",
                                "High metal content body"
                            },

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "current Concha Biconcavis sources reconciled 2026-08-21",

                        ProvenanceNotes =
                            "ARGUS represents only the approved Nitrogen / Rocky-or-High-Metal-Content / inclusive maximum-0.27-g path. The observed 42-52 K population, minimum gravity, pressure, volcanism, region, stellar occurrence and material occurrence are not promoted into universal occurrence law. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}