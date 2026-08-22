using System;
using System.Threading;
using System.Threading.Tasks;

namespace Argus.MissionControl.LanguageModel;

/// <summary>
/// VOICE-00B:
///
/// Provider-neutral boundary for downstream natural-language rendering.
///
/// ARGUS Cognition has already established the authoritative semantic
/// Communication before this boundary is called.
///
/// Implementations may propose alternate wording only.
///
/// They do not own:
///
/// - game truth;
/// - State;
/// - Knowledge;
/// - Memory;
/// - Understanding;
/// - Judgement;
/// - authority;
/// - intended action;
/// - the semantic answer.
///
/// During VOICE-00B1 all provider output is shadow diagnostic evidence only.
/// </summary>
public interface INaturalExpressionProvider :
    IDisposable
{
    Task<string?> RenderAsync(
        string authoritativeCommunication,
        CancellationToken cancellationToken = default);
}