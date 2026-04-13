using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RSMS.API.Hubs;

[Authorize]
public sealed class RfidHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}

public static class RfidHubMethods
{
    public const string SendTagRead = "SendTagRead";
    public const string SendBookInProgress = "SendBookInProgress";
    public const string SendBookOutProgress = "SendBookOutProgress";
    public const string SendTransferProgress = "SendTransferProgress";
    public const string SendCountProgress = "SendCountProgress";
    public const string SendAlert = "SendAlert";
    public const string SendDashboardUpdate = "SendDashboardUpdate";
    public const string SendReaderStatus = "SendReaderStatus";
}
