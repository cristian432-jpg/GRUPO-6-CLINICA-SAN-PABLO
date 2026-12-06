using ClinicaCitasAPI.Middleware;
using ClinicaCitasAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Clínica San Pablo - API de Citas Médicas",
        Version = "v1",
        Description = "API REST académica para gestionar citas médicas en memoria."
    });
});
builder.Services.AddSingleton<ICitaService, CitaService>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
