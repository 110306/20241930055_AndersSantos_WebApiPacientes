using _20241930055_AndersSantos_WebApiPacientes.Servicios;

builder.Services.AddSingleton<PacienteDomainService>();
builder.Services.AddSingleton<PacienteAppService>();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PacienteDomainService>();
builder.Services.AddSingleton<PacienteAppService>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();