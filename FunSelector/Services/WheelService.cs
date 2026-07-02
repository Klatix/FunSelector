using FunSelector.Data;
using Microsoft.EntityFrameworkCore;

namespace FunSelector.Services;

public class WheelService(IDbContextFactory<AppDbContext> dbFactory, AppState state)
{
    public async Task<List<Wheel>> GetWheelsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Wheels.OrderBy(w => w.Id).ToListAsync();
    }

    public async Task<Wheel?> GetWheelAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Wheels
            .Include(w => w.Items.OrderBy(i => i.Id))
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<(int? Id, string? Error)> AddWheelAsync(string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return (null, "Podaj nazwę strony.");
        if (name.Length > 100)
            return (null, "Nazwa jest za długa.");

        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.Wheels.AnyAsync(w => w.Name.ToLower() == name.ToLower()))
            return (null, $"Strona „{name}” już istnieje.");

        var wheel = new Wheel { Name = name };
        db.Wheels.Add(wheel);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (null, $"Strona „{name}” już istnieje.");
        }

        state.NotifyWheelsChanged();
        return (wheel.Id, null);
    }

    public async Task<string?> RenameWheelAsync(int id, string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return "Podaj nazwę strony.";
        if (name.Length > 100)
            return "Nazwa jest za długa.";

        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.Wheels.AnyAsync(w => w.Id != id && w.Name.ToLower() == name.ToLower()))
            return $"Strona „{name}” już istnieje.";

        var wheel = await db.Wheels.FindAsync(id);
        if (wheel is null)
            return "Nie znaleziono strony.";

        wheel.Name = name;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return $"Strona „{name}” już istnieje.";
        }

        state.NotifyWheelsChanged();
        return null;
    }

    public async Task DeleteWheelAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Wheels.Where(w => w.Id == id).ExecuteDeleteAsync();
        state.NotifyWheelsChanged();
    }

    public async Task<List<WheelItem>> GetItemsAsync(int wheelId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.WheelItems.Where(i => i.WheelId == wheelId).OrderBy(i => i.Id).ToListAsync();
    }

    public async Task<string?> AddItemAsync(int wheelId, string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return "Podaj nazwę.";
        if (name.Length > 100)
            return "Nazwa jest za długa.";

        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.WheelItems.AnyAsync(i => i.WheelId == wheelId && i.Name.ToLower() == name.ToLower()))
            return $"„{name}” już jest na kole.";

        db.WheelItems.Add(new WheelItem { WheelId = wheelId, Name = name });
        try
        {
            await db.SaveChangesAsync();
            return null;
        }
        catch (DbUpdateException)
        {
            return $"„{name}” już jest na kole.";
        }
    }

    public async Task SetItemEnabledAsync(int id, bool enabled)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.WheelItems.Where(i => i.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsEnabled, enabled));
    }

    public async Task RemoveItemAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.WheelItems.Where(i => i.Id == id).ExecuteDeleteAsync();
    }
}
