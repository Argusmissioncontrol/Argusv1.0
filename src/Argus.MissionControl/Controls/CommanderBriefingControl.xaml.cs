using System.Windows;
using System.Windows.Controls;
using Argus.Core;

namespace Argus.MissionControl.Controls;

public partial class CommanderBriefingControl : UserControl
{
    public static readonly DependencyProperty BriefingProperty =
        DependencyProperty.Register(
            nameof(Briefing),
            typeof(CommanderBriefing),
            typeof(CommanderBriefingControl),
            new PropertyMetadata(null));

    public CommanderBriefingControl()
    {
        InitializeComponent();
    }

    public CommanderBriefing? Briefing
    {
        get => (CommanderBriefing?)GetValue(BriefingProperty);
        set => SetValue(BriefingProperty, value);
    }
}