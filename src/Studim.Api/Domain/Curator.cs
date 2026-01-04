using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class Curator
{
    public long Id { get; init; }

    [Required, MaxLength(100)]
    public string FirstName { get; private set; } = null!;

    [Required, MaxLength(100)]
    public string LastName { get; private set; } = null!;

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; private set; }
}