namespace Argus.Core;

// -----------------------------------------------------------------------------
// Exobiology value catalogue provenance
//
// Base organic values in this catalogue are adapted from:
// EDDiscovery / EliteDangerousCore
// EliteDangerous/FrontierData/Enumerations/EstimatedValues.cs
//
// Copyright 2021-2023 EDDiscovery development team.
//
// Source project licensed under the Apache License, Version 2.0.
// ARGUS preserves this provenance because these values are adapted
// domain data rather than original ARGUS observations.
//
// Values are treated as external specialist knowledge and must never
// be mistaken for evidence supplied by the Elite Dangerous journal.
// -----------------------------------------------------------------------------
public sealed record ExobiologyValueEntry(
    string SpeciesId,
    string SpeciesName,
    int BaseValue);

public static class ExobiologyValueCatalogue
{
    private static readonly ExobiologyValueEntry[] Entries =
[
    new("$Codex_Ent_Aleoids_01", "Aleoida Arcus", 7_252_500),
    new("$Codex_Ent_Aleoids_02", "Aleoida Coronamus", 6_284_600),
    new("$Codex_Ent_Aleoids_03", "Aleoida Spica", 3_385_200),
    new("$Codex_Ent_Aleoids_04", "Aleoida Laminiae", 3_385_200),
    new("$Codex_Ent_Aleoids_05", "Aleoida Gravis", 12_934_900),

    new("$Codex_Ent_Bacterial_01", "Bacterium Aurasus", 1_000_000),
    new("$Codex_Ent_Bacterial_02", "Bacterium Nebulus", 5_289_900),
    new("$Codex_Ent_Bacterial_03", "Bacterium Scopulum", 4_934_500),
    new("$Codex_Ent_Bacterial_04", "Bacterium Acies", 1_000_000),
    new("$Codex_Ent_Bacterial_05", "Bacterium Vesicula", 1_000_000),
    new("$Codex_Ent_Bacterial_06", "Bacterium Alcyoneum", 1_658_500),
    new("$Codex_Ent_Bacterial_07", "Bacterium Tela", 1_949_000),
    new("$Codex_Ent_Bacterial_08", "Bacterium Informem", 8_418_000),
    new("$Codex_Ent_Bacterial_09", "Bacterium Volu", 7_774_700),
    new("$Codex_Ent_Bacterial_10", "Bacterium Bullaris", 1_152_500),
    new("$Codex_Ent_Bacterial_11", "Bacterium Omentum", 4_638_900),
    new("$Codex_Ent_Bacterial_12", "Bacterium Cerbrus", 1_689_800),
    new("$Codex_Ent_Bacterial_13", "Bacterium Verrata", 3_897_000),

    new("$Codex_Ent_Cactoid_01", "Cactoida Cortexum", 3_667_600),
    new("$Codex_Ent_Cactoid_02", "Cactoida Lapis", 2_483_600),
    new("$Codex_Ent_Cactoid_03", "Cactoida Vermis", 16_202_800),
    new("$Codex_Ent_Cactoid_04", "Cactoida Pullulanta", 3_667_600),
    new("$Codex_Ent_Cactoid_05", "Cactoida Peperatis", 2_483_600),

    new("$Codex_Ent_Clypeus_01", "Clypeus Lacrimam", 8_418_000),
    new("$Codex_Ent_Clypeus_02", "Clypeus Margaritus", 11_873_200),
    new("$Codex_Ent_Clypeus_03", "Clypeus Speculumi", 16_202_800),

    new("$Codex_Ent_Conchas_01", "Concha Renibus", 4_572_400),
    new("$Codex_Ent_Conchas_02", "Concha Aureolas", 7_774_700),
    new("$Codex_Ent_Conchas_03", "Concha Labiata", 2_352_400),
    new("$Codex_Ent_Conchas_04", "Concha Biconcavis", 19_010_800),

    new("$Codex_Ent_Cone", "Bark Mound", 1_471_900),

    new("$Codex_Ent_Electricae_01", "Electricae Pluma", 6_284_600),
    new("$Codex_Ent_Electricae_02", "Electricae Radialem", 6_284_600),

    new("$Codex_Ent_Fonticulus_01", "Fonticulua Segmentatus", 19_010_800),
    new("$Codex_Ent_Fonticulus_02", "Fonticulua Campestris", 1_000_000),
    new("$Codex_Ent_Fonticulus_03", "Fonticulua Upupam", 5_727_600),
    new("$Codex_Ent_Fonticulus_04", "Fonticulua Lapida", 3_111_000),
    new("$Codex_Ent_Fonticulus_05", "Fonticulua Fluctus", 20_000_000),
    new("$Codex_Ent_Fonticulus_06", "Fonticulua Digitos", 1_804_100),

    new("$Codex_Ent_Fumerolas_01", "Fumerola Carbosis", 6_284_600),
    new("$Codex_Ent_Fumerolas_02", "Fumerola Extremus", 16_202_800),
    new("$Codex_Ent_Fumerolas_03", "Fumerola Nitris", 7_500_900),
    new("$Codex_Ent_Fumerolas_04", "Fumerola Aquatis", 6_284_600),

    new("$Codex_Ent_Fungoids_01", "Fungoida Setisis", 1_670_100),
    new("$Codex_Ent_Fungoids_02", "Fungoida Stabitis", 2_680_300),
    new("$Codex_Ent_Fungoids_03", "Fungoida Bullarum", 3_703_200),
    new("$Codex_Ent_Fungoids_04", "Fungoida Gelata", 3_330_300),

    new("$Codex_Ent_Ground_Struct_Ice", "Crystalline Shards", 1_628_800),

    new("$Codex_Ent_Osseus_01", "Osseus Fractus", 4_027_800),
    new("$Codex_Ent_Osseus_02", "Osseus Discus", 12_934_900),
    new("$Codex_Ent_Osseus_03", "Osseus Spiralis", 2_404_700),
    new("$Codex_Ent_Osseus_04", "Osseus Pumice", 3_156_300),
    new("$Codex_Ent_Osseus_05", "Osseus Cornibus", 1_483_000),
    new("$Codex_Ent_Osseus_06", "Osseus Pellebantus", 9_739_000),

    new("$Codex_Ent_Recepta_01", "Recepta Umbrux", 12_934_900),
    new("$Codex_Ent_Recepta_02", "Recepta Deltahedronix", 16_202_800),
    new("$Codex_Ent_Recepta_03", "Recepta Conditivus", 14_313_700),

    new("$Codex_Ent_Seed", "Roseum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedABCD_01", "Gypseeum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedABCD_02", "Ostrinum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedABCD_03", "Viride Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedEFGH_01", "Aureum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedEFGH_02", "Puniceum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedEFGH_03", "Lindigoticum Brain Tree", 1_593_700),
    new("$Codex_Ent_SeedEFGH", "Lividum Brain Tree", 1_593_700),

    new("$Codex_Ent_Shrubs_01", "Frutexa Flabellum", 1_808_900),
    new("$Codex_Ent_Shrubs_02", "Frutexa Acus", 7_774_700),
    new("$Codex_Ent_Shrubs_03", "Frutexa Metallicum", 1_632_500),
    new("$Codex_Ent_Shrubs_04", "Frutexa Flammasis", 10_326_000),
    new("$Codex_Ent_Shrubs_05", "Frutexa Fera", 1_632_500),
    new("$Codex_Ent_Shrubs_06", "Frutexa Sponsae", 5_988_000),
    new("$Codex_Ent_Shrubs_07", "Frutexa Collum", 1_639_800),

    new("$Codex_Ent_Sphere", "Luteolum Anemone", 1_499_900),
    new("$Codex_Ent_SphereABCD_01", "Croceum Anemone", 1_499_900),
    new("$Codex_Ent_SphereABCD_02", "Puniceum Anemone", 1_499_900),
    new("$Codex_Ent_SphereABCD_03", "Roseum Anemone", 1_499_900),
    new("$Codex_Ent_SphereEFGH_01", "Rubeum Bioluminescent Anemone", 1_499_900),
    new("$Codex_Ent_SphereEFGH_02", "Prasinum Bioluminescent Anemone", 1_499_900),
    new("$Codex_Ent_SphereEFGH_03", "Roseum Bioluminescent Anemone", 1_499_900),
    new("$Codex_Ent_SphereEFGH", "Blatteum Bioluminescent Anemone", 1_499_900),

    new("$Codex_Ent_Stratum_01", "Stratum Excutitus", 2_448_900),
    new("$Codex_Ent_Stratum_02", "Stratum Paleas", 1_362_000),
    new("$Codex_Ent_Stratum_03", "Stratum Laminamus", 2_788_300),
    new("$Codex_Ent_Stratum_04", "Stratum Araneamus", 2_448_900),
    new("$Codex_Ent_Stratum_05", "Stratum Limaxus", 1_362_000),
    new("$Codex_Ent_Stratum_06", "Stratum Cucumisis", 16_202_800),
    new("$Codex_Ent_Stratum_07", "Stratum Tectonicas", 19_010_800),
    new("$Codex_Ent_Stratum_08", "Stratum Frigus", 2_637_500),

    new("$Codex_Ent_Tube", "Roseum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeABCD_01", "Prasinum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeABCD_02", "Albidum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeABCD_03", "Caeruleum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeEFGH_01", "Lindigoticum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeEFGH_02", "Violaceum Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeEFGH_03", "Viride Sinuous Tubers", 1_514_500),
    new("$Codex_Ent_TubeEFGH", "Blatteum Sinuous Tubers", 1_514_500),

    new("$Codex_Ent_Tubus_01", "Tubus Conifer", 2_415_500),
    new("$Codex_Ent_Tubus_02", "Tubus Sororibus", 5_727_600),
    new("$Codex_Ent_Tubus_03", "Tubus Cavas", 11_873_200),
    new("$Codex_Ent_Tubus_04", "Tubus Rosarium", 2_637_500),
    new("$Codex_Ent_Tubus_05", "Tubus Compagibus", 7_774_700),

    new("$Codex_Ent_Tussocks_01", "Tussock Pennata", 5_853_800),
    new("$Codex_Ent_Tussocks_02", "Tussock Ventusa", 3_227_700),
    new("$Codex_Ent_Tussocks_03", "Tussock Ignis", 1_849_000),
    new("$Codex_Ent_Tussocks_04", "Tussock Cultro", 1_766_600),
    new("$Codex_Ent_Tussocks_05", "Tussock Catena", 1_766_600),
    new("$Codex_Ent_Tussocks_06", "Tussock Pennatis", 1_000_000),
    new("$Codex_Ent_Tussocks_07", "Tussock Serrati", 4_447_100),
    new("$Codex_Ent_Tussocks_08", "Tussock Albata", 3_252_500),
    new("$Codex_Ent_Tussocks_09", "Tussock Propagito", 1_000_000),
    new("$Codex_Ent_Tussocks_10", "Tussock Divisa", 1_766_600),
    new("$Codex_Ent_Tussocks_11", "Tussock Caputus", 3_472_400),
    new("$Codex_Ent_Tussocks_12", "Tussock Triticum", 7_774_700),
    new("$Codex_Ent_Tussocks_13", "Tussock Stigmasis", 19_010_800),
    new("$Codex_Ent_Tussocks_14", "Tussock Virgam", 14_313_700),
    new("$Codex_Ent_Tussocks_15", "Tussock Capillum", 7_025_800),

    new("$Codex_Ent_Vents", "Amphora Plant", 1_628_800),

    new("$Codex_Ent_Thargoid_Coral_Tree_Name", "Coral Tree", 1_896_800),
    new("$Codex_Ent_Thargoid_Coral_Root_Name", "Coral Root", 1_924_600),
    new("$Codex_Ent_Thargoid_Tower_High_Name", "Major Thargoid Spire", 2_247_100),
    new("$Codex_Ent_Thargoid_Tower_Low_Name", "Minor Thargoid Spire", 2_247_100),
    new("$Codex_Ent_Thargoid_Tower_ExtraHigh_Name", "Primary Thargoid Spire", 2_247_100),
    new("$Codex_Ent_Thargoid_Barnacle_Matrix_Name", "Thargoid Mega Barnacles", 2_313_500),
    new("$Codex_Ent_Thargoid_Tower_Med_Name", "Thargoid Spire", 2_247_100),
    new("$Codex_Ent_Thargoid_Tower_Name", "Thargoid Spires", 2_247_100)
];
    private static readonly IReadOnlyList<ExobiologyValueEntry>
        ReadOnlyEntries =
            Array.AsReadOnly(
                Entries);


    /// <summary>
    /// Read-only specialist catalogue population.
    ///
    /// Exposed so ARGUS-owned cognition may derive behavioural value bands
    /// from the actual specialist evidence base rather than duplicating magic
    /// monetary thresholds elsewhere.
    /// </summary>
    public static IReadOnlyList<ExobiologyValueEntry> All =>
        ReadOnlyEntries;

    public static ExobiologyValueEntry? Find(
           string speciesId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            speciesId);

        return Entries.FirstOrDefault(
            entry =>
                speciesId.StartsWith(
                    entry.SpeciesId,
                    StringComparison.OrdinalIgnoreCase));
    }
}