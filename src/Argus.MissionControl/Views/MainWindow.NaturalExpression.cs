using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Cognition.Concepts;
using Argus.MissionControl.LanguageModel;

namespace Argus.MissionControl.Views;

// -----------------------------------------------------------------------------
// VOICE-00B1
//
// Shadow natural Expression orchestration.
//
// ARGUS Cognition has already established authoritative deterministic
// Communication before anything in this partial class is called.
//
// Commander-facing presentation remains deterministic during this slice.
//
// Local-model output is diagnostic evidence only.
//
// This separation allows live testing to expose:
//
// - model latency;
// - provider failure;
// - semantic drift;
// - useful naturalisation;
// - validation requirements;
//
// without granting a stochastic model ownership of ARGUS meaning.
// -----------------------------------------------------------------------------

public partial class MainWindow
{
    private const string NaturalExpressionModel =
        "qwen3:8b";

    private INaturalExpressionProvider?
        _naturalExpressionProvider;

    private CancellationTokenSource?
        _naturalExpressionLifetime;

    private long _naturalExpressionSequence;


    private void InitializeNaturalExpression()
    {
        if (_naturalExpressionProvider is not null)
        {
            return;
        }


        try
        {
            _naturalExpressionLifetime =
                new CancellationTokenSource();

            _naturalExpressionProvider =
                new OllamaNaturalExpressionProvider(
                    NaturalExpressionModel);


            AddDevDiagnostic(
                "MODEL",
                "Shadow natural Expression ready | " +
                "Provider=Ollama | " +
                $"Model={NaturalExpressionModel} | " +
                "Commander output remains deterministic.");
        }
        catch (Exception exception)
        {
            _naturalExpressionProvider?.Dispose();

            _naturalExpressionProvider =
                null;

            _naturalExpressionLifetime?.Dispose();

            _naturalExpressionLifetime =
                null;


            AddDevDiagnostic(
                "MODEL",
                "Shadow natural Expression unavailable | " +
                $"{exception.Message} | " +
                "deterministic Communication preserved.");
        }
    }


    private void ShutdownNaturalExpression()
    {
        _naturalExpressionLifetime?.Cancel();

        _naturalExpressionProvider?.Dispose();

        _naturalExpressionProvider =
            null;

        _naturalExpressionLifetime?.Dispose();

        _naturalExpressionLifetime =
            null;
    }


    private void ObserveNaturalExpression(
        string authoritativeCommunication,
        CommunicationExpressionEligibility expressionEligibility)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            authoritativeCommunication);


        long sequence =
            Interlocked.Increment(
                ref _naturalExpressionSequence);


        // Truth-side evidence is recorded before any model call.
        //
        // This is the exact deterministic Communication already delivered
        // to the Commander.
        AddDevDiagnostic(
            "COGN",
            $"#{sequence} | " +
            $"Expression={expressionEligibility} | " +
            authoritativeCommunication);


        // VOICE-00B2D:
        //
        // Core owns whether this established Communication may even be
        // considered for natural variation.
        //
        // DeterministicOnly fails closed before any provider call.
        //
        // Eligibility does not make a model candidate authoritative and does
        // not itself prove semantic preservation.
        if (
            expressionEligibility !=
            CommunicationExpressionEligibility
                .CandidateForNaturalVariation
        )
        {
            AddDevDiagnostic(
                "MODEL",
                $"#{sequence} | skipped | " +
                $"Expression={expressionEligibility} | " +
                "deterministic Communication preserved.");

            return;
        }


        INaturalExpressionProvider? provider =
            _naturalExpressionProvider;

        CancellationTokenSource? lifetime =
            _naturalExpressionLifetime;


        if (
            provider is null ||
            lifetime is null
        )
        {
            AddDevDiagnostic(
                "MODEL",
                $"#{sequence} | unavailable | " +
                "deterministic Communication preserved.");

            return;
        }


        _ =
            ObserveNaturalExpressionCandidateAsync(
                sequence,
                authoritativeCommunication,
                provider,
                lifetime.Token);
    }


    private async Task ObserveNaturalExpressionCandidateAsync(
        long sequence,
        string authoritativeCommunication,
        INaturalExpressionProvider provider,
        CancellationToken cancellationToken)
    {
        var clock =
            Stopwatch.StartNew();


        try
        {
            string? candidate =
                await provider
                    .RenderAsync(
                        authoritativeCommunication,
                        cancellationToken);


            clock.Stop();


            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }


            if (string.IsNullOrWhiteSpace(
                    candidate))
            {
                AddDevDiagnostic(
                    "MODEL",
                    $"#{sequence} | " +
                    $"{clock.Elapsed.TotalSeconds:F3}s | " +
                    "provider requested fallback | " +
                    "deterministic Communication preserved.");

                return;
            }


            // SHADOW ONLY.
            //
            // Candidate wording is deliberately NOT passed to:
            //
            // - AddConversationMessage;
            // - ISpeechOutput;
            // - ARGUS Cognition;
            // - persistent Memory;
            // - authoritative State.
            AddDevDiagnostic(
                "MODEL",
                $"#{sequence} | " +
                $"{clock.Elapsed.TotalSeconds:F3}s | " +
                candidate);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Application shutdown owns cancellation.
            //
            // No diagnostic is required once Mission Control is closing.
        }
        catch (Exception exception)
        {
            clock.Stop();


            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }


            // External model/provider failure remains contained here.
            //
            // The Commander has already received deterministic ARGUS
            // Communication before this asynchronous shadow work occurs.
            AddDevDiagnostic(
                "MODEL",
                $"#{sequence} | " +
                $"{clock.Elapsed.TotalSeconds:F3}s | " +
                $"shadow provider failed: {exception.Message} | " +
                "deterministic Communication preserved.");
        }
    }
}