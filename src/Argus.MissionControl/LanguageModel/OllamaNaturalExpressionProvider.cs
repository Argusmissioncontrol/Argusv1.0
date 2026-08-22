using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Argus.MissionControl.LanguageModel;

/// <summary>
/// VOICE-00B:
///
/// Local Ollama adapter for downstream natural Expression.
///
/// This class is replaceable external-model plumbing.
///
/// It receives only an already-established authoritative ARGUS
/// Communication string.
///
/// It does not receive Commander State, Knowledge, Memory, Judgement,
/// operational authority, raw Elite telemetry, or a Commander request
/// from which it could independently determine the answer.
/// </summary>
public sealed class OllamaNaturalExpressionProvider :
    INaturalExpressionProvider
{
    private static readonly Uri DefaultBaseAddress =
        new(
            "http://127.0.0.1:11434/");

    private const string SystemPrompt =
        """
        You are downstream Expression machinery for ARGUS.

        ARGUS has already determined the authoritative semantic answer.

        Your only job is to render that established communication more
        naturally.

        Preserve every factual claim.
        Preserve every uncertainty or limitation.
        Preserve every comparison.
        Preserve every refusal or qualification.
        Preserve the original semantic conclusion.

        Preserve every system, body, target and identifier verbatim.

        Preserve digit sequences exactly as written.
        Do not convert digits into number words.
        Do not convert number words into digits.

        Do not add facts.
        Do not remove caveats.
        Do not strengthen uncertainty into certainty.
        Do not weaken certainty into uncertainty.
        Do not change rankings.
        Do not change authority.
        Do not invent recommendations.
        Do not invent game truth.
        Do not answer a different question.

        Return only the rewritten Commander-facing wording.

        If you cannot preserve the established meaning, return:
        [FALLBACK]
        """;

    private readonly HttpClient _httpClient;

    private readonly string _model;

    private bool _disposed;


    public OllamaNaturalExpressionProvider(
        string model,
        Uri? baseAddress = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            model);

        _model =
            model;

        _httpClient =
            new HttpClient
            {
                BaseAddress =
                    baseAddress ??
                    DefaultBaseAddress,

                Timeout =
                    TimeSpan.FromSeconds(
                        8)
            };
    }


    public async Task<string?> RenderAsync(
        string authoritativeCommunication,
        CancellationToken cancellationToken = default)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(
                nameof(
                    OllamaNaturalExpressionProvider));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(
            authoritativeCommunication);


        var request =
            new OllamaGenerateRequest(
                Model:
                    _model,

                System:
                    SystemPrompt,

                Prompt:
                    $"""
                    AUTHORITATIVE ARGUS COMMUNICATION:

                    {authoritativeCommunication}

                    Render this meaning naturally.
                    """,

                Stream:
                    false,

                Think:
                    false,

                KeepAlive:
                    "5m");


        using HttpResponseMessage response =
            await _httpClient
                .PostAsJsonAsync(
                    "api/generate",
                    request,
                    cancellationToken);


        response.EnsureSuccessStatusCode();


        OllamaGenerateResponse? payload =
            await response.Content
                .ReadFromJsonAsync<
                    OllamaGenerateResponse>(
                        cancellationToken:
                            cancellationToken);


        string candidate =
            payload?
                .Response?
                .Trim()
            ?? string.Empty;


        if (
            string.IsNullOrWhiteSpace(
                candidate) ||
            string.Equals(
                candidate,
                "[FALLBACK]",
                StringComparison.Ordinal)
        )
        {
            return null;
        }


        return candidate;
    }


    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }


        _disposed =
            true;

        _httpClient.Dispose();
    }


    private sealed record OllamaGenerateRequest(
        [property: JsonPropertyName("model")]
        string Model,

        [property: JsonPropertyName("system")]
        string System,

        [property: JsonPropertyName("prompt")]
        string Prompt,

        [property: JsonPropertyName("stream")]
        bool Stream,

        [property: JsonPropertyName("think")]
        bool Think,

        [property: JsonPropertyName("keep_alive")]
        string KeepAlive);


    private sealed record OllamaGenerateResponse(
        [property: JsonPropertyName("response")]
        string? Response);
}