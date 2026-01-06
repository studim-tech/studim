using System.Security.Claims;
using Studim.Api.Features.Auth;

namespace Studim.Api.Common.Extensions;

/// <summary>
/// Extension methods for extracting user claims from HttpContext
/// </summary>
public static class HttpContextExtensions
{
    /// <summary>
    /// Tries to get the current user's ID from claims
    /// </summary>
    /// <returns>The user ID if found and valid, null otherwise</returns>
    public static long? TryGetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(AuthExtensions.CustomClaimTypes.UserId)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            return null;
        }
        
        return userId;
    }
    
    /// <summary>
    /// Gets the current user's email from claims
    /// </summary>
    public static string? GetEmail(this ClaimsPrincipal user)
        => user.FindFirst(ClaimTypes.Email)?.Value;
    
    /// <summary>
    /// Gets the current user's role from claims
    /// </summary>
    public static string? GetRole(this ClaimsPrincipal user)
        => user.FindFirst(ClaimTypes.Role)?.Value;
    
    
    /// <summary>
    /// Checks if the user is authenticated
    /// </summary>
    public static bool IsAuthenticated(this ClaimsPrincipal user)
        => user.Identity?.IsAuthenticated == true;
    
    /// <summary>
    /// Checks if the user has a specific role
    /// </summary>
    public static bool IsInRole(this ClaimsPrincipal user, string role)
        => user.IsInRole(role);
    
    /// <summary>
    /// Checks if the user is a student
    /// </summary>
    public static bool IsStudent(this ClaimsPrincipal user)
        => user.GetRole() == Domain.UserRole.Student.ToString();
    
    /// <summary>
    /// Checks if the user is a curator
    /// </summary>
    public static bool IsCurator(this ClaimsPrincipal user)
        => user.GetRole() == Domain.UserRole.Curator.ToString();
}
