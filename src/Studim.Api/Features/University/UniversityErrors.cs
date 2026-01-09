using Studim.Api.Common.Result;

namespace Studim.Api.Features.University;

public static class UniversityErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"University with ID: {id}, was not found.");
    
    public static Error NameAlreadyExists(string name) 
        => Error.Conflict($"University with name: '{name}', already exists.");
}

public static class SpecializationErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Specialization with ID: '{id}', was not found.");
    
    public static Error NameAlreadyExists(string name) 
        => Error.Conflict($"Specialization with name: '{name}', already exists in this university.");
}