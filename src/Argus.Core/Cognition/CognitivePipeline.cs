using Argus.Core.Cognition.Communication;
using Argus.Core.Cognition.Concepts;
using Argus.Core.Cognition.Information;
using Argus.Core.Cognition.Understanding;

namespace Argus.Core.Cognition;

/// <summary>
/// Operation COGNITIVE PIPELINE:
///
/// Provides the Core-level entry point for Commander language.
///
/// This class coordinates proven cognition components.
/// It does not own authoritative Commander state.
/// It does not perform presentation.
/// It does not directly access Mission Control UI.
///
/// Additional routing paths should be introduced only when
/// accepted scenarios prove they are necessary.
/// </summary>
public sealed class CognitivePipeline
{
    private readonly CommanderRequestInterpreter _requestInterpreter =
        new();

    private readonly InformationResolver _informationResolver =
        new();

    private readonly InformationExpression _informationExpression =
        new();

    public string Process(
        string commanderText,
        CommanderState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            commanderText);

        ArgumentNullException.ThrowIfNull(
            state);

        var utterance =
            new CommanderUtterance(
                commanderText);

        CommanderRequestInterpretation interpretation =
            _requestInterpreter.Interpret(
                utterance);

        if (interpretation.Kind ==
            CommanderRequestKind.InformationRequest)
        {
            InformationResolution resolution =
                _informationResolver.Resolve(
                    interpretation.InformationSubject,
                    state);

            return _informationExpression.Express(
                resolution);
        }

        return "I don't understand that yet.";
    }
}