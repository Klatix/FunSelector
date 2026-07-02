using FunSelector.Components;
using FunSelector.Data;
using FunSelector.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<AppState>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<WheelService>();

var app = builder.Build();

await MigrateAndSeedAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static async Task MigrateAndSeedAsync(WebApplication app)
{
    const int maxAttempts = 10;
    var factory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await using var db = await factory.CreateDbContextAsync();
            await db.Database.MigrateAsync();

            if (!await db.Wheels.AnyAsync())
            {
                db.Wheels.Add(new Wheel
                {
                    Name = "Jedzenie",
                    Items =
                    [
                        new WheelItem { Name = "McDonalds" },
                        new WheelItem { Name = "Pizza" },
                        new WheelItem { Name = "Burgers" }
                    ]
                });
                await db.SaveChangesAsync();
            }
            break;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning("Database not ready (attempt {Attempt}/{Max}): {Message}",
                attempt, maxAttempts, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }

    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<SettingsService>().LoadAsync();
}
