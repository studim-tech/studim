using System.Security.Claims;
using Studim.Api.Features.Auth;

namespace Studim.Api.Common.Extensions;

/// <summary>
/// Extension methods for extracting user claims from HttpContext
/// </summary>
public static class HttpContextExtensions
{
    /// <summary>
    /// Gets the current user's ID from claims
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when user is not authenticated or claim is missing</exception>
    public static long GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(AuthExtensions.CustomClaimTypes.UserId)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
        {
            throw new InvalidOperationException("User ID claim is missing or invalid");
        }
        
        return userId;
    }
    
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
    /// Tries to get the current student's ID from claims
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public static long? TryGetStudentId(this ClaimsPrincipal user)
    {
        var studentIdClaim = user.FindFirst(AuthExtensions.CustomClaimTypes.StudentId)?.Value;
        if (string.IsNullOrEmpty(studentIdClaim) || !long.TryParse(studentIdClaim, out var studentId))
        {
            return null;
        }
        
        return studentId;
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
    /// Gets the current student's ID from claims (if user is a student)
    /// </summary>
    public static long? GetStudentId(this ClaimsPrincipal user)
    {
        var studentIdClaim = user.FindFirst(AuthExtensions.CustomClaimTypes.StudentId)?.Value;
        if (string.IsNullOrEmpty(studentIdClaim) || !long.TryParse(studentIdClaim, out var studentId))
            return null;

        return studentId;
    }
    
    /// <summary>
    /// Gets the current curator's ID from claims (if user is a curator)
    /// </summary>
    public static long? GetCuratorId(this ClaimsPrincipal user)
    {
        var curatorIdClaim = user.FindFirst(AuthExtensions.CustomClaimTypes.CuratorId)?.Value;
        if (string.IsNullOrEmpty(curatorIdClaim) || !long.TryParse(curatorIdClaim, out var curatorId))
            return null;

        return curatorId;
    }
    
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
