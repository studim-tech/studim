using FluentValidation;
using Studim.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwagger();
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddStudentServices();

var app = builder.Build();
await app.ApplyMigrationsAsync();

app.UseSwaggerInDevelopment();
app.UseCorsPolicy();
app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new 
{ 
    Status = "Healthy", 
    Timestamp = DateTime.UtcNow,
    Service = "Studim API"
}))
.WithName("HealthCheck")
.WithTags("Health");

app.MapStudentEndpoints();
app.Run();
