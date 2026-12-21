using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Velake;
using Velake.Core;
using Velake.Endpoints;
using Velake.EntityFrameworkCore;
using Velake.Iceberg;
using Velake.Keto;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.TryAddScoped<ICurrentUser, DefaultCurrentUser>();
builder.Services.AddAuthentication("Development")
    .AddScheme<AuthenticationSchemeOptions, DevelopmentAuthenticationHandler>("Development", null);
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

builder.Services.AddVelake<Guid>()
    .AddEntityFrameworkStores(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Velake")))
    .AddIceberg(builder.Configuration.GetSection("Iceberg").Bind)
    .AddKeto(builder.Configuration.GetSection("Keto").Bind);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapWorkspaceEndpoints();
app.MapCatalogEndpoints();
app.MapSchemaEndpoints();

await app.RunAsync();
