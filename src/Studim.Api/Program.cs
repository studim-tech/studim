using FluentValidation;
using Studim.Api.Common.Extensions;
using Studim.Api.Extensions;
using Studim.Api.Features.Document;
using Studim.Api.Features.Invitation;
using Studim.Api.Features.Student;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwagger();
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddStudentServices();
builder.Services.AddInvitationServices();
builder.Services.AddDocumentServices();

var app = builder.Build();
await app.ApplyMigrationsAsync();

app.UseSwaggerInDevelopment();
app.UseCorsPolicy();
app.UseHttpsRedirection();

app.MapHealthCheckEndpoint();
app.MapStudentEndpoints();
app.MapInvitationEndpoints();
app.MapDocumentEndpoints();

app.Run();

// Make Program class accessible for WebApplicationFactory in tests
public partial class Program { };
