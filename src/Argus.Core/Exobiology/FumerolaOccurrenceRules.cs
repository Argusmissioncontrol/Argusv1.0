namespace Argus.Core;


/// <summary>
/// ARGUS-owned Fumerola specialist occurrence Knowledge.
///
/// CODEX-04 begins Fumerola population with one deliberately conservative,
/// provenance-backed Fumerola Nitris Partial path.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that Nitris is present on the current body.
///
/// Coverage remains Partial.
/// Failure to match this represented path does not prove biological
/// impossibility.
/// </summary>
internal static class FumerolaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fumerolas_03",
            SpeciesName:
                "Fumerola Nitris",
            Genus:
                ExobiologyGenus.Fumerola,

            // Explicit ConditionSets own matching for this shelf.
            //
            // Legacy flat fields remain intentionally empty.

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
                "focused current-source reconciliation 2026-08-21",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative specialist Fumerola Nitris Partial Knowledge. ARGUS represents only the defended Nitrogen-atmosphere / Icy-body / nitrogen-or-ammonia-volcanism / inclusive maximum-0.27-g path. Rocky-Ice, Rocky, other atmosphere families, minimum gravity, temperature, pressure, region, material and site-local fumarole placement remain outside represented production law. Commander Warehouse searched 105 Frontier journals and found zero Nitris evidence, so FieldCorroborated is not earned.",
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
                                "Icy body"
                            },

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    true),

                        VolcanismRequirement =
                            ExobiologyVolcanismRequirement.ContainsAny,

                        VolcanismContainsAny =
                            new[]
                            {
                                "nitrogen",
                                "ammonia"
                            },

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "focused current-source reconciliation 2026-08-21",

                        ProvenanceNotes =
                            "ARGUS represents only the conservative shared Nitrogen-atmosphere / Icy-body / nitrogen-or-ammonia-volcanism / inclusive maximum-0.27-g path. Rocky-Ice and Rocky breadth, Neon and other atmosphere families, empirical minimum gravity, empirical temperature and pressure ranges, region, material and site-local placement are not promoted into universal occurrence law. Commander Warehouse searched 105 Frontier journals and found zero Nitris evidence. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}