using System;
using System.Threading.Tasks;

namespace Controls.SiteActionBar;

/// <inheritdoc/>
public class RefreshStartedEventArgs : EventArgs
{
    public Task Loading { get; set; } = Task.CompletedTask;
}
