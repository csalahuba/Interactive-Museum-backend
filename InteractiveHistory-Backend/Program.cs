using Museum;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IArtifactRepository, ArtifactRepository>();
builder.Services.AddScoped<IBeaconRepository, BeaconRepository>();
builder.Services.AddScoped<IMuseumRepository, MuseumRepository>();

builder.Services.AddScoped<IArtifactService, ArtifactService>();
builder.Services.AddScoped<IBeaconService, BeaconService>();
builder.Services.AddScoped<IMuseumService, MuseumService>();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();

