using Microsoft.EntityFrameworkCore;
using NatanielHub.Components;
using NatanielHub.Data;
using NatanielHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<FoodItemService>();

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
            if (!await db.FoodItems.AnyAsync())
            {
                db.FoodItems.AddRange(
                    new FoodItem { Name = "McDonalds" },
                    new FoodItem { Name = "Pizza" },
                    new FoodItem { Name = "Burgers" });
                await db.SaveChangesAsync();
            }
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning("Database not ready (attempt {Attempt}/{Max}): {Message}",
                attempt, maxAttempts, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}
