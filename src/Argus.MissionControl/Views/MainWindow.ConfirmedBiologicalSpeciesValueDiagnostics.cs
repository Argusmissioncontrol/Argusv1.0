using Argus.Core;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Understanding;

namespace Argus.MissionControl.Views;

/// <summary>
/// FM-032 developer projection.
///
/// Mission Control supplies fresh Observations to the Core-owned
/// ConfirmedBiologicalSpeciesValueResolver.
///
/// Core establishes exact species/value Understanding.
///
/// This partial only exposes that meaning for development diagnostics and
/// returns it to the existing autonomous cognition orchestration path.
///
/// Mission Control does not:
///
/// - parse ScanOrganic biological identity;
/// - look up biological value;
/// - classify value significance;
/// - decide whether ARGUS should communicate;
/// - generate the final reaction.
/// </summary>
public partial class MainWindow
{
    private readonly ConfirmedBiologicalSpeciesValueResolver
        _confirmedBiologicalSpeciesValueResolver =
            new();


    private ConfirmedBiologicalSpeciesValueUnderstanding?
        DiagnoseFreshConfirmedBiologicalSpeciesValue(
            IReadOnlyList<Observation> observations)
    {
        ConfirmedBiologicalSpeciesValueUnderstanding? understanding =
            _confirmedBiologicalSpeciesValueResolver.Resolve(
                observations);


        if (understanding is null)
        {
            return null;
        }


        string catalogueValue =
            understanding.CatalogueBaseValue.HasValue
                ? $"{understanding.CatalogueBaseValue.Value:N0} Cr"
                : CommanderBriefing.Unknown;


        AddDevDiagnostic(
            "UNDERSTANDING",
            $"BIO EXACT | " +
            $"Species={understanding.SpeciesName} | " +
            $"SpeciesId={understanding.SpeciesId} | " +
            $"CatalogueBase={catalogueValue}");


        return understanding;
    }
}
