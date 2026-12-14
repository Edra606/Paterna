using PharmaKos.Api.Extensions;
using PharmaKos.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddJwtAuthentication();
builder.Services.AddApi(builder.Configuration);

var app = builder.Build();

app.UseApi();

app.Run();
