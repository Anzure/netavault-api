using NetaVault.Api.Security;
using NetaVault.Api.Services;
using NetaVault.Api.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// App services
builder.Services.AddSingleton<FileService>();
builder.Services.AddSingleton<LocalFileStorage>();

// Security
builder.Services.AddSingleton(new AesEncryption(
    Convert.FromBase64String(
        builder.Configuration["EncryptionKey"]!
    )));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();