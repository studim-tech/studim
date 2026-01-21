using Studim.Api.Common.Extensions;
using Studim.Api.Features.Address;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Contact;
using Studim.Api.Features.Curator;
using Studim.Api.Features.Document;
using Studim.Api.Features.DocumentType;
using Studim.Api.Features.Enrollment;
using Studim.Api.Features.Invitation;
using Studim.Api.Features.Student;
using Studim.Api.Features.University;
using Studim.Api.Features.User;

var builder = WebApplication.CreateBuilder(args);

builder.Services.BindRabbitMqSettings(builder.Configuration);

builder.Services.AddCacheHeaders(builder.Configuration);
builder.Services.AddSwagger(builder.Configuration);
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddMinioStorage(builder.Configuration);
builder.Services.AddAuthProviders(builder.Configuration);

builder.Services.AddAuthPolicies();
builder.Services.AddAuthServices();
builder.Services.AddUserServices();
builder.Services.AddStudentServices();
builder.Services.AddCuratorServices();
builder.Services.AddInvitationServices();
builder.Services.AddDocumentServices();
builder.Services.AddDocumentTypeServices();
builder.Services.AddAddressServices();
builder.Services.AddEnrollmentServices();
builder.Services.AddUniversityServices();
builder.Services.AddContactServices();

var app = builder.Build();
await app.ApplyMigrationsAsync();
await app.ApplySeedDataAsync();

app.UseSwaggerInDevelopment();
app.UseCorsPolicy();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthCheckEndpoint();
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapStudentEndpoints();
app.MapCuratorEndpoints();
app.MapInvitationEndpoints();
app.MapDocumentEndpoints();
app.MapDocumentTypeEndpoints();
app.MapAddressEndpoints();
app.MapEnrollmentEndpoints();
app.MapUniversityEndpoints();
app.MapContactEndpoints();

app.Run();

public partial class Program { };
