namespace Argus.Core;

/// <summary>
/// ARGUS-owned Fonticulua specialist occurrence Knowledge.
///
/// CODEX-04 begins Fonticulua population with conservative,
/// provenance-backed Partial paths.
///
/// This is predictive specialist Knowledge.
///
/// It is not Frontier evidence that a represented species is present on the
/// current body.
///
/// Coverage remains Partial.
/// A failed represented path does not prove biological impossibility.
/// </summary>
internal static class FonticuluaOccurrenceRules
{
    private static readonly ExobiologyOccurrenceRule[] Rules =
    {
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_02",
            SpeciesName:
                "Fonticulua Campestris",
            Genus:
                ExobiologyGenus.Fonticulua,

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
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Strong Fonticulua Campestris Argon / Icy-Rocky-Ice baseline. The conservative below-0.27-g specialist boundary is represented. Empirical temperature, minimum-gravity, pressure and volcanism observations are provenance evidence and are not promoted into universal eligibility conditions.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // DSN, current Canonn and current BioScan align on
                        // Argon for Campestris.
                        //
                        // No ArgonRich path is inferred.

                        AtmosphereTypes =
                            new[]
                            {
                                "Argon"
                            },

                        // All three current-source strands support the
                        // Icy / Rocky-Ice baseline.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        // ARGUS already represents the DSN-style
                        // "below 0.27 g" occurrence group as an explicit
                        // exclusive upper boundary.
                        //
                        // Current Canonn observations reach approximately
                        // 0.28 g while BioScan uses an empirical range
                        // extending to 0.276 g.
                        //
                        // Those refinements remain provenance rather than
                        // being averaged into invented biological law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // DSN does not establish a universal species
                        // temperature band.
                        //
                        // Current Canonn observations span approximately
                        // 50.00-158.73 K while BioScan uses 50-150 K.
                        //
                        // Those are empirical refinement evidence.
                        //
                        // No pressure, volcanism or galactic-region
                        // restriction is promoted.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",

                        ProvenanceNotes =
                            "Deep Space Network, current Canonn and current EDMC-BioScan align on the Fonticulua Campestris Argon / Icy-Rocky-Ice core. ARGUS retains the existing conservative below-0.27-g specialist convention. Current Canonn observations span approximately 50.00-158.73 K and reach approximately 0.28 g; BioScan represents an empirical 50-150 K and approximately 0.027-0.276 g model. Those numeric refinements are not promoted into replacement universal eligibility boundaries. No pressure, volcanism, galactic-region, stellar or spatial requirement is currently promoted. ArgonRich is not inferred. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_01",
            SpeciesName:
                "Fonticulua Segmentatus",
            Genus:
                ExobiologyGenus.Fonticulua,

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
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Fonticulua Segmentatus Icy / Neon-family Partial path. NeonRich is independently supported by DSN and BioScan. DSN-only Rocky-Ice breadth and empirical temperature, gravity, pressure and volcanism refinements remain explicit but unpromoted.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Neon is the maintained all-source atmospheric
                        // core.
                        //
                        // NeonRich is additionally supported independently
                        // by DSN and current BioScan.
                        //
                        // Current Canonn's retained population is Neon-only;
                        // that does not prove NeonRich impossible, so the
                        // separately corroborated NeonRich path remains
                        // legitimate Partial specialist Knowledge.

                        AtmosphereTypes =
                            new[]
                            {
                                "Neon",
                                "NeonRich"
                            },

                        // Icy body is the common maintained-source body
                        // class.
                        //
                        // DSN additionally carries Rocky ice body breadth.
                        // Current Canonn and BioScan do not currently
                        // reproduce that species-level breadth, so ARGUS
                        // preserves it in provenance rather than promoting
                        // it into this first path.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body"
                            },

                        // Preserve the established conservative specialist
                        // convention: strictly below 0.27 g.
                        //
                        // Current Canonn observations span approximately
                        // 0.25-0.28 g.
                        //
                        // BioScan represents approximately 0.25-0.276 g.
                        //
                        // The empirical minimum and upper extensions are
                        // refinements, not replacement biological law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn observations span approximately
                        // 50.23-74.67 K and BioScan uses 50-75 K.
                        //
                        // Those are empirical ranges rather than a defended
                        // universal Segmentatus temperature requirement.
                        //
                        // BioScan's approximately 0.006 atm maximum pressure
                        // and no-volcanism path are likewise not promoted.
                        //
                        // No galactic-region, stellar or spatial restriction
                        // is represented.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",

                        ProvenanceNotes =
                            "Current maintained evidence supports Fonticulua Segmentatus on Icy bodies with Neon. DSN and current BioScan additionally support NeonRich, so that separately corroborated atmosphere is represented within this Partial path. DSN also carries Rocky ice body breadth, while current Canonn and BioScan are Icy-only at species level; Rocky ice body therefore remains source-sensitive evidence and is not promoted. Current Canonn observations span approximately 50.23-74.67 K and 0.25-0.28 g. BioScan represents approximately 50-75 K, 0.25-0.276 g and a maximum pressure around 0.006 atm. Those numeric refinements, empirical minimum gravity and observed volcanism characteristics are not promoted into universal eligibility conditions. No regional, stellar or spatial restriction is currently represented. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_05",
            SpeciesName:
                "Fonticulua Fluctus",
            Genus:
                ExobiologyGenus.Fonticulua,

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
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Fonticulua Fluctus Oxygen / Icy Partial path. DSN additionally supports Rocky-Ice breadth, while maintained current Canonn and BioScan species evidence is Icy-only. Empirical temperature, gravity, pressure and volcanism refinements remain explicit but unpromoted.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Oxygen is the maintained cross-source
                        // atmospheric core.

                        AtmosphereTypes =
                            new[]
                            {
                                "Oxygen"
                            },

                        // Icy body is the common maintained-source
                        // body class.
                        //
                        // DSN additionally supports Rocky ice body.
                        // Current Canonn and BioScan are Icy-only at the
                        // species level, so the additional breadth remains
                        // provenance rather than first-path production law.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body"
                            },

                        // Preserve ARGUS's established conservative
                        // specialist convention: strictly below 0.27 g.
                        //
                        // Current Canonn observations span approximately
                        // 0.24-0.27 g.
                        //
                        // BioScan represents approximately 0.235-0.276 g.
                        //
                        // Those empirical edges are not normalized into a
                        // replacement universal threshold.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn observations span approximately
                        // 143.80-199.44 K while BioScan uses 143-200 K.
                        //
                        // Those are empirical refinement ranges.
                        //
                        // Current pressure evidence and BioScan's empirical
                        // minimum-pressure refinement are not promoted.
                        //
                        // Current Canonn calls volcanism insignificant while
                        // BioScan imposes no universal volcanism condition.
                        //
                        // No galactic-region, stellar or spatial restriction
                        // is represented.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",

                        ProvenanceNotes =
                            "Current maintained evidence supports Fonticulua Fluctus with Oxygen on Icy bodies. Deep Space Network additionally supports Rocky ice body breadth, while current Canonn and BioScan are Icy-only at species level; Rocky ice body therefore remains source-sensitive evidence and is not promoted. Current Canonn observations span approximately 143.80-199.44 K and 0.24-0.27 g. BioScan represents approximately 143-200 K and 0.235-0.276 g and adds an empirical minimum-pressure refinement. Those numeric conditions are not promoted into universal eligibility law. Current Canonn describes volcanism as insignificant while BioScan imposes no universal volcanism requirement, so no mandatory volcanism condition is represented. No region, stellar or spatial restriction is currently represented. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_06",
            SpeciesName:
                "Fonticulua Digitos",
            Genus:
                ExobiologyGenus.Fonticulua,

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
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Fonticulua Digitos Methane / Icy-Rocky-Ice Partial path. DSN additionally supports MethaneRich. Narrow empirical temperature, gravity and pressure models remain provenance rather than replacement universal eligibility law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // Methane is the maintained cross-source
                        // atmospheric core.
                        //
                        // DSN additionally carries MethaneRich breadth.
                        // Current Canonn and BioScan use Methane at the
                        // species level, so MethaneRich remains provenance
                        // rather than being promoted into this first path.

                        AtmosphereTypes =
                            new[]
                            {
                                "Methane"
                            },

                        // Icy and Rocky-Ice are supported across the
                        // maintained Digitos evidence set.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        // Preserve the established DSN specialist ceiling:
                        // strictly below 0.27 g.
                        //
                        // Current Canonn observations cluster much lower at
                        // approximately 0.03-0.06 g.
                        //
                        // BioScan represents approximately 0.025-0.07 g.
                        //
                        // Those narrower empirical models are preserved as
                        // refinement evidence, not silently substituted for
                        // the broader sourced specialist baseline.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn observations span approximately
                        // 82.71-108.60 K and BioScan uses 83-109 K.
                        //
                        // Those ranges remain empirical refinements.
                        //
                        // Empirical pressure and volcanism observations are
                        // likewise not promoted.
                        //
                        // No galactic-region, stellar or spatial restriction
                        // is represented.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked 2026-08-19",

                        ProvenanceNotes =
                            "Current maintained evidence supports Fonticulua Digitos with Methane on Icy and Rocky ice body classes. Deep Space Network additionally supports MethaneRich; current Canonn and BioScan use Methane at species level, so MethaneRich remains source-sensitive breadth and is not promoted. DSN supplies the broad specialist below-0.27-g ceiling. Current Canonn observations cluster around 0.03-0.06 g while BioScan represents approximately 0.025-0.07 g. Current Canonn observations span approximately 82.71-108.60 K and BioScan uses 83-109 K. These narrower empirical temperature, gravity and pressure refinements are not promoted into replacement universal eligibility law. No mandatory volcanism, region, stellar or spatial restriction is currently represented. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_03",
            SpeciesName:
                "Fonticulua Upupam",
            Genus:
                ExobiologyGenus.Fonticulua,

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
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked and conflict autopsied 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Fonticulua Upupam ArgonRich / Icy-Rocky-Ice Partial path. DSN and BioScan independently support ArgonRich and Canonn descriptive prose agrees, while Canonn's structured atmosphere field says plain Argon. ARGUS preserves that internal Canonn conflict and does not promote plain Argon.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // DSN and current BioScan independently support
                        // ArgonRich.
                        //
                        // Current Canonn descriptive prose also says
                        // argon-rich, while its structured atmosphere field
                        // says plain Argon.
                        //
                        // ARGUS does not collapse those tokens into synonyms
                        // and does not manufacture a plain-Argon path merely
                        // to make the source internally consistent.

                        AtmosphereTypes =
                            new[]
                            {
                                "ArgonRich"
                            },

                        // DSN, current BioScan and current Canonn population
                        // evidence all support both Icy and Rocky-Ice body
                        // classes.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        // Preserve the established conservative specialist
                        // convention: strictly below 0.27 g.
                        //
                        // Current Canonn observations reach approximately
                        // 0.28 g while BioScan uses approximately
                        // 0.209-0.276 g.
                        //
                        // Those empirical edges remain provenance rather
                        // than being averaged into replacement biological
                        // law.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn observations span approximately
                        // 60.76-123.13 K and BioScan uses 61-125 K.
                        //
                        // BioScan's approximately 0.0175-atm minimum
                        // pressure and empirical minimum gravity are also
                        // refinement evidence.
                        //
                        // No mandatory volcanism, region, stellar or
                        // spatial requirement is represented.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Research + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked and conflict autopsied 2026-08-19",

                        ProvenanceNotes =
                            "Deep Space Network and current EDMC-BioScan independently support Fonticulua Upupam in ArgonRich atmosphere on Icy and Rocky ice body classes. Current Canonn descriptive prose also says argon-rich, but its structured atmosphere field says plain Argon. ARGUS preserves that internal Canonn conflict: plain Argon is not promoted and Argon/ArgonRich are not treated as synonyms. DSN supplies the conservative below-0.27-g specialist ceiling. Current Canonn observations span approximately 60.76-123.13 K and 0.21-0.28 g. BioScan represents approximately 61-125 K, 0.209-0.276 g and a minimum pressure around 0.0175 atm. Those empirical temperature, gravity and pressure refinements are not promoted into replacement universal eligibility law. No mandatory volcanism, galactic-region, stellar or spatial restriction is represented. Coverage remains Partial."
                    }
                }),
        new ExobiologyOccurrenceRule(
            SpeciesId:
                "$Codex_Ent_Fonticulus_04",
            SpeciesName:
                "Fonticulua Lapida",
            Genus:
                ExobiologyGenus.Fonticulua,

            AtmosphereTypes:
                Array.Empty<string>(),
            PlanetClasses:
                Array.Empty<string>(),
            MinimumSurfaceTemperatureExclusiveK:
                null,
            MaximumSurfaceGravityG:
                null,

            Source:
                "Deep Space Network + Canonn Bioforge + EDMC-BioScan",
            SourceVersionOrDate:
                "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked and Bioforge gravity autopsied 2026-08-19",
            Confidence:
                ExobiologyOccurrenceConfidence.SpecialistReference,
            Coverage:
                ExobiologyOccurrenceCoverage.Partial,
            Notes:
                "Conservative Fonticulua Lapida Nitrogen / Icy-Rocky-Ice Partial path. The source-backed strictly-below-0.27-g specialist ceiling is retained. Live Canonn Bioforge carries an isolated extreme gravity/pressure tail in the Amethyst aggregate; that evidence is preserved without converting aggregate extrema into replacement universal biological law.",
            ConditionSets:
                new[]
                {
                    new ExobiologyOccurrenceConditionSet
                    {
                        // DSN, current Canonn population evidence and
                        // current BioScan support the Nitrogen core.

                        AtmosphereTypes =
                            new[]
                            {
                                "Nitrogen"
                            },

                        // Icy and Rocky-Ice are supported across the
                        // maintained Lapida evidence set.

                        PlanetClasses =
                            new[]
                            {
                                "Icy body",
                                "Rocky ice body"
                            },

                        // Preserve the established conservative specialist
                        // convention: strictly below 0.27 g.
                        //
                        // DSN supplies the explicit 0.27-g specialist
                        // ceiling.
                        //
                        // Current BioScan represents approximately
                        // 0.19-0.276 g.
                        //
                        // The live Canonn Bioforge response contains
                        // ordinary variant maxima around the familiar
                        // approximately-0.27-g population, while its
                        // Amethyst aggregate carries an isolated extreme
                        // maximum of approximately 0.620059549 g.
                        //
                        // That extreme is retained as disagreement evidence.
                        // It does not earn a replacement universal ceiling
                        // or a second high-gravity occurrence path.
                        //
                        // Because coverage remains Partial, bodies outside
                        // this represented path remain Indeterminate rather
                        // than being declared biologically impossible.

                        SurfaceGravityG =
                            new ExobiologyNumericConstraint(
                                Maximum:
                                    0.27,
                                MaximumInclusive:
                                    false),

                        // No SurfaceTemperatureK:
                        //
                        // Current Canonn observations span approximately
                        // 50.00-89.50 K and BioScan uses 50-81 K.
                        //
                        // Those are empirical population refinements, not
                        // promoted universal eligibility law.
                        //
                        // No pressure condition:
                        //
                        // The live Bioforge Amethyst aggregate reports a
                        // maximum pressure around 1492.063913 atm while
                        // normal returned variant maxima are dramatically
                        // lower. Variant-level aggregate statistics cannot
                        // establish whether the extreme gravity and pressure
                        // maxima belong to the same underlying observation.
                        //
                        // No mandatory volcanism, region, stellar or spatial
                        // restriction is represented.

                        ProvenanceSource =
                            "Deep Space Network + Canonn Bioforge + EDMC-BioScan",

                        ProvenanceVersionOrDate =
                            "DSN baseline researched 2026-08-12; Canonn/BioScan rechecked and Bioforge gravity autopsied 2026-08-19",

                        ProvenanceNotes =
                            "Maintained evidence supports Fonticulua Lapida with Nitrogen on Icy and Rocky ice body classes. Deep Space Network supplies the conservative strictly-below-0.27-g specialist ceiling; current EDMC-BioScan represents an empirical approximately 0.19-0.276-g model. Live Canonn Bioforge reproduces the anomalous Amethyst aggregate maximum gravity of approximately 0.620059549 g and maximum pressure of approximately 1492.063913 atm while the returned population distribution remains concentrated around the ordinary sub-0.28-g range. The Amethyst aggregate also contains a tiny number of noncanonical atmosphere categories alongside the dominant Thin Nitrogen population, making the extreme tail data-quality-sensitive without proving that any individual record is malformed. Variant-level aggregate statistics cannot establish whether the 0.620059549-g and 1492.063913-atm maxima belong to the same underlying observation. ARGUS therefore retains the source-backed below-0.27-g Partial path, does not invent a second high-gravity path, and does not promote empirical temperature, pressure, volcanism or regional conditions. Nonmatching known cases remain Indeterminate rather than impossible. Coverage remains Partial."
                    }
                })
    };


    public static IReadOnlyList<ExobiologyOccurrenceRule> All { get; } =
        Array.AsReadOnly(
            Rules);
}