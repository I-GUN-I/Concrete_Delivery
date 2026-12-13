using Concrete_Delivery.Data;
using Concrete_Delivery.Helpers;
using Concrete_Delivery.Models;
using Microsoft.EntityFrameworkCore;

namespace Concrete_Delivery.Services;

public sealed class DeliveryOrderService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    public async Task<List<DeliveryOrder>> GetAllAsync()
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.DeliveryOrders
            .Include(order => order.TruckMixer)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<DeliveryOrder?> GetByIdAsync(int orderId)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.DeliveryOrders
            .Include(order => order.TruckMixer)
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.Order_Id == orderId);
    }

    public async Task<List<TruckMixer>> GetTruckMixersAsync()
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.TruckMixers
            .AsNoTracking()
            .OrderBy(truck => truck.Truck_number)
            .ToListAsync();
    }

    public IEnumerable<TruckMixer> GetEligibleTruckMixers(DeliveryOrder order, IEnumerable<TruckMixer> trucks)
    {
        return trucks.Where(truck => IsEligible(order, truck));
    }

    public async Task<string?> CreateAsync(DeliveryOrder order)
    {
        var validationError = await ValidateSelectedTruckAsync(order);
        if (validationError is not null)
        {
            return validationError;
        }

        order.Order_datetime = order.Order_datetime.FromGmt7();

        await using var context = await dbFactory.CreateDbContextAsync();
        context.DeliveryOrders.Add(order);
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateAsync(DeliveryOrder order)
    {
        var validationError = await ValidateSelectedTruckAsync(order);
        if (validationError is not null)
        {
            return validationError;
        }

        order.Order_datetime = order.Order_datetime.FromGmt7();

        await using var context = await dbFactory.CreateDbContextAsync();
        var existingOrder = await context.DeliveryOrders.FindAsync(order.Order_Id);
        if (existingOrder is null)
        {
            context.Attach(order).State = EntityState.Modified;
        }
        else
        {
            existingOrder.Order_number = order.Order_number;
            existingOrder.Order_datetime = order.Order_datetime;
            existingOrder.Order_customer = order.Order_customer;
            existingOrder.Order_site = order.Order_site;
            existingOrder.Order_bom = order.Order_bom;
            existingOrder.Order_quantity = order.Order_quantity;
            existingOrder.TruckId = order.TruckId;
        }

        await context.SaveChangesAsync();
        return null;
    }

    public async Task<bool> ExistsAsync(int orderId)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        return await context.DeliveryOrders.AnyAsync(order => order.Order_Id == orderId);
    }

    public async Task DeleteAsync(int orderId)
    {
        await using var context = await dbFactory.CreateDbContextAsync();
        var order = await context.DeliveryOrders.FindAsync(orderId);
        if (order is null)
        {
            return;
        }

        context.DeliveryOrders.Remove(order);
        await context.SaveChangesAsync();
    }

    private async Task<string?> ValidateSelectedTruckAsync(DeliveryOrder order)
    {
        if (!order.TruckId.HasValue)
        {
            return null;
        }

        await using var context = await dbFactory.CreateDbContextAsync();
        var truck = await context.TruckMixers
            .AsNoTracking()
            .FirstOrDefaultAsync(truck => truck.Id == order.TruckId.Value);
        if (truck is null)
        {
            return "The selected truck mixer no longer exists.";
        }

        if (order.Order_quantity > truck.Truck_capacity)
        {
            return $"The order quantity ({order.Order_quantity}) exceeds truck {truck.Truck_number}'s capacity ({truck.Truck_capacity}).";
        }

        if (!IsEligible(order, truck))
        {
            if (!truck.IsAvailableOn(order.Order_datetime))
            {
                return $"Truck {truck.Truck_number} is not available on the selected date.";
            }

            return $"Truck {truck.Truck_number} is available from " +
                   $"{truck.Truck_time:HH:mm} GMT+7, which is later than the order time.";
        }

        return null;
    }

    private static bool IsEligible(DeliveryOrder order, TruckMixer truck)
    {
        return order.Order_quantity <= truck.Truck_capacity
            && truck.IsAvailableAt(order.Order_datetime);
    }
}
