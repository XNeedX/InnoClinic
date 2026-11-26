using InnoClinic.Profiles.Api.Extensions;
using Profiles.Infrastructure.Extensions;
using Profiles.Application.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddApplicationLayer();

builder.Services.AddControllers();
builder.Services.AddHttpClient("Appointments", client =>
{
    var url = builder.Configuration["AppointmentsApiBaseUrl"] ?? "http://localhost:5203";
    client.BaseAddress = new Uri(url.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(2);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddKeycloakAuth(builder.Configuration);
builder.Services.AddSwaggerWithAuth(builder.Configuration);

var app = builder.Build();

app.UseWebApplicationPipeline();

app.Run();
