using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MyJira.Api.Hubs;

[Authorize]
public class BoardHub : Hub
{
}
