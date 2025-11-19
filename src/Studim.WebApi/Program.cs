using Azure.Storage.Blobs;
using Studim.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600;
});

builder.Services.AddSingleton(
    new BlobServiceClient(builder.Configuration["BlobStorage:ConnectionString"]));

builder.Services.AddScoped(sp =>
{
    var service = sp.GetRequiredService<BlobServiceClient>();
    return service.GetBlobContainerClient(builder.Configuration["BlobStorage:ContainerName"]);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Studim API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.MapPost("/upload", async (IFormFile file, BlobContainerClient container) =>
{
    await container.CreateIfNotExistsAsync();

    if (file.Length == 0)
    {
        return Results.BadRequest("No file uploaded or file is empty");
    }

    var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
    var blobClient = container.GetBlobClient(uniqueFileName);

    await using var stream = file.OpenReadStream();
    await blobClient.UploadAsync(stream, overwrite: true);

    return Results.Ok(new { 
        OriginalFileName = file.FileName,
        StoredFileName = uniqueFileName,
        Size = file.Length,
        ContentType = file.ContentType,
        Message = "File uploaded successfully!",
        BlobUrl = blobClient.Uri.ToString()
    });
})
.WithName("UploadFile")
.WithDescription("Upload a file to blob storage")
.DisableAntiforgery();

app.MapGet("/files", async (BlobContainerClient container) =>
{
    var files = new List<object>();
    await foreach (var blobItem in container.GetBlobsAsync())
    {
        var blobClient = container.GetBlobClient(blobItem.Name);
        files.Add(new
        {
            Name = blobItem.Name,
            Size = blobItem.Properties.ContentLength,
            CreatedOn = blobItem.Properties.CreatedOn,
            ContentType = blobItem.Properties.ContentType,
            Url = blobClient.Uri.ToString()
        });
    }
    return Results.Ok(files);
})
.WithName("ListFiles")
.WithDescription("List all uploaded files");

app.MapGet("/files/{fileName}", async (string fileName, BlobContainerClient container) =>
{
    var blobClient = container.GetBlobClient(fileName);
    if (!await blobClient.ExistsAsync())
    {
        return Results.NotFound("File not found");
    }
    var download = await blobClient.DownloadAsync();
    var properties = await blobClient.GetPropertiesAsync();
    return Results.File(download.Value.Content, properties.Value.ContentType, fileName);
})
.WithName("DownloadFile")
.WithDescription("Download a file by name");

app.UseHttpsRedirection();
app.MapTestEndpoints();
app.Run();
