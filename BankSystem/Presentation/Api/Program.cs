using Api;
using Api.Extensions;
using Application;
using Persistence;
using Security;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.CookiePolicy;
using Persistence.DataMigrations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddSecurityServices(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

if (args.Contains("--migrate-phone-numbers"))
{
    await app.Services.MigratePhoneNumbersAsync();
    return;
}

app.UseExceptionHandler();

app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
    HttpOnly = HttpOnlyPolicy.Always,
    Secure = CookieSecurePolicy.Always
});

app.UseAuthentication();
app.UseAuthorization();

app.MapEndpoints();

if (app.Environment.IsDevelopment())
{
    //DevInitializer.Initialize(app.Services);

    app.MapOpenApi();
    app.MapScalarApiReference("/scalar-dashboard");

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}
    
app.Run();
