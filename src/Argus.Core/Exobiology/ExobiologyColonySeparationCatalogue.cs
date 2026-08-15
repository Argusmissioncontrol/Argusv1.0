namespace Argus.Core;

/// <summary>
/// Operation CODEX VII / RANGE:
///
/// Specialist exobiology Knowledge describing the currently corroborated
/// minimum genetic-separation distance between accepted samples.
///
/// These values are not emitted by Status.json.
///
/// They are specialist game Knowledge, independently cross-checked during
/// Operation SCAVENGER / CODEX against maintained exobiology references.
///
/// Radicoida deliberately remains Unknown because available specialist evidence
/// is conflicting/provisional.
///
/// Unknown is preferable to inventing a distance.
/// </summary>
public static class ExobiologyColonySeparationCatalogue
{
    public static int? GetRequiredDistanceMeters(
        ExobiologyGenus genus)
    {
        return genus switch
        {
            ExobiologyGenus.Aleoida =>
                150,

            ExobiologyGenus.Bacterium =>
                500,

            ExobiologyGenus.Cactoida =>
                300,

            ExobiologyGenus.Clypeus =>
                150,

            ExobiologyGenus.Concha =>
                150,

            ExobiologyGenus.Electricae =>
                1000,

            ExobiologyGenus.Fonticulua =>
                500,

            ExobiologyGenus.Frutexa =>
                150,

            ExobiologyGenus.Fumerola =>
                100,

            ExobiologyGenus.Fungoida =>
                300,

            ExobiologyGenus.Osseus =>
                800,

            ExobiologyGenus.Recepta =>
                150,

            ExobiologyGenus.Stratum =>
                500,

            ExobiologyGenus.Tubus =>
                800,

            ExobiologyGenus.Tussock =>
                200,

            // CODEX VI verified Radicoida identity.
            //
            // It did NOT verify a trustworthy genetic-separation distance.
            ExobiologyGenus.Radicoida =>
                null,

            _ =>
                null
        };
    }
}