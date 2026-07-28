namespace Argus.Core;

public class CommanderBriefing
{
    public const string Unknown = "Unknown";
    public const string Docked = "Docked";
    public const string Flying = "Flying";
    public const string InSupercruise = "In supercruise";
    public const string Landed = "Landed";
    public const string OnFoot = "On foot";

public CommanderStatus State { get; set; } = CommanderStatus.Unknown;
    public string? Status { get; set; }
    public string? Location { get; set; }
    public string? System { get; set; }
    public string? Activity { get; set; }
    public string? Species { get; set; }
    public string? Progress { get; set; }
}