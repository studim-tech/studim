namespace Studim.Api.Features.Invitation.CreateInvitation;

public static class CreateInvitationUtils
{
    /// <summary>
    /// Generates a random short code of specified length.
    /// todo: to be replaced with a more secure implementation
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string GenerateToken(int length = 20)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable
            .Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)])
            .ToArray());
    }
}