using Microsoft.AspNetCore.Identity;

namespace TicketFlow.Api.Features.Auth;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}