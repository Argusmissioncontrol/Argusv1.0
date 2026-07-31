namespace Argus.MissionControl.Cognition;

/// <summary>
/// Behaviour modes describe how ARGUS expresses
/// the same underlying identity.
///
/// They are not different personalities.
///
/// They are different operating modes chosen
/// by the Judgement Engine.
/// </summary>
public enum BehaviourMode
{
    Observer,

    Crewmate,

    Specialist,

    Guardian
}