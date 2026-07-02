using Microsoft.EntityFrameworkCore;
using NatanielHub.Data;

namespace NatanielHub.Services;

public class FoodItemService(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<List<FoodItem>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.FoodItems.OrderBy(f => f.Id).ToListAsync();
    }

    public async Task<string?> AddAsync(string name)
    {
        name = name.Trim();
        if (name.Length == 0)
            return "Podaj nazwę.";
        if (name.Length > 100)
            return "Nazwa jest za długa.";

        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.FoodItems.AnyAsync(f => f.Name.ToLower() == name.ToLower()))
            return $"„{name}” już jest na kole.";

        db.FoodItems.Add(new FoodItem { Name = name });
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

    public async Task RemoveAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.FoodItems.Where(f => f.Id == id).ExecuteDeleteAsync();
    }

    public async Task SetEnabledAsync(int id, bool enabled)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.FoodItems.Where(f => f.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.IsEnabled, enabled));
    }
}
