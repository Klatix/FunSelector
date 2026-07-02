using FunSelector.Data;
using Microsoft.EntityFrameworkCore;

namespace FunSelector.Services;

public class SettingsService(IDbContextFactory<AppDbContext> dbFactory, AppState state)
{
    private const string AppNameKey = "AppName";

    public async Task LoadAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var setting = await db.Settings.FindAsync(AppNameKey);
        if (setting is null)
        {
            setting = new Setting { Key = AppNameKey, Value = AppState.DefaultAppName };
            db.Settings.Add(setting);
            await db.SaveChangesAsync();
        }
        state.SetAppName(setting.Value);
    }

    public async Task<string?> SetAppNameAsync(string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return "Podaj nazwę aplikacji.";
        if (name.Length > 50)
            return "Nazwa jest za długa.";

        await using var db = await dbFactory.CreateDbContextAsync();
        var setting = await db.Settings.FindAsync(AppNameKey);
        if (setting is null)
            db.Settings.Add(new Setting { Key = AppNameKey, Value = name });
        else
            setting.Value = name;
        await db.SaveChangesAsync();

        state.SetAppName(name);
        return null;
    }
}
