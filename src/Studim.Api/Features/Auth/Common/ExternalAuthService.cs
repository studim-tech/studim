using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Auth.Common;

public interface IExternalAuthService
{
    /// <summary>
    /// Processes an external login using the provided claims principal and external provider.
    /// </summary>
    /// <param name="principal"></param>
    /// <param name="provider"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Result<Domain.User>> ProcessExternalLoginAsync(
        ClaimsPrincipal principal,
        ExternalProvider provider,
        CancellationToken cancellationToken);
}

public class ExternalAuthService(AppDbContext dbContext) : IExternalAuthService
{
    public async Task<Result<Domain.User>> ProcessExternalLoginAsync(
        ClaimsPrincipal principal, 
        ExternalProvider provider, 
        CancellationToken cancellationToken)
    {
        var email = principal.FindFirst(ClaimTypes.Email)?.Value;
        var providerId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(providerId))
            return AuthErrors.MissingClaims();

        var user = await dbContext.Users
                // .Include(u => u.Student)
                // .Include(u => u.Curator)
            .FirstOrDefaultAsync(u =>
                u.ExternalProviderId == providerId &&
                u.Provider == provider,
                cancellationToken);

        if (user is null)
        {
            var invitation = await dbContext.Invitations
                .FirstOrDefaultAsync(i =>
                    i.Email.ToLower() == email.ToLower() &&
                    i.State == InvitationState.Pending,
                    cancellationToken);
            if (invitation is null)
                return AuthErrors.NoInvitation(email);

            user = Domain.User.Create(
                email: email.ToLowerInvariant(),
                externalProviderId: providerId,
                provider: provider,
                role: invitation.Role,
                invitationId: invitation.Id
            );
            invitation.ChangeState(InvitationState.Completed);

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        user.UpdateLastLogin();
        await dbContext.SaveChangesAsync(cancellationToken);

        return user;
    }

    public static void EnrichPrincipalWithClaims(ClaimsPrincipal principal, Domain.User user)
    {
        var identity = (ClaimsIdentity)principal.Identity!;
        
        identity.AddClaim(new Claim(AuthExtensions.CustomClaimTypes.UserId, user.Id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));

        switch (user.Role)
        {
            case UserRole.Student when user.Student is not null:
                identity.AddClaim(new Claim(AuthExtensions.CustomClaimTypes.StudentId, user.Student.Id.ToString()));
                break;
            case UserRole.Curator when user.Curator is not null:
                identity.AddClaim(new Claim(AuthExtensions.CustomClaimTypes.CuratorId, user.Curator.Id.ToString()));
                break;
        }
    }
}