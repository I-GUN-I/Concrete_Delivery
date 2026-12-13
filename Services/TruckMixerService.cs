using Concrete_Delivery.Data;
using Concrete_Delivery.Models;
using Microsoft.EntityFrameworkCore;

namespace Concrete_Delivery.Services;

public sealed class TruckMixerService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    public async Task<List<TruckMixer>> GetAllAsync()
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.TruckMixers
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<TruckMixer?> GetByIdAsync(int truckId)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.TruckMixers
            .AsNoTracking()
            .FirstOrDefaultAsync(truck => truck.Id == truckId);
    }
}
