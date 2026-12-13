 using Concrete_Delivery.Models;
using Microsoft.EntityFrameworkCore;

namespace Concrete_Delivery.Data
{
    public class TruckSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context)
        {

            await context.Database.MigrateAsync();


            var trucks = new List<TruckMixer>
            {
                new()
                {
                    Truck_number = "1AB-118",
                    Truck_capacity = 3m,
                    Truck_time = new TimeOnly(4, 0, 0),
                    Truck_day = AvailableDays.Weekday
                },
                new()
                {
                    Truck_number = "3BA-174",
                    Truck_capacity = 7.25m,
                    Truck_time = new TimeOnly(8, 0, 0),
                    Truck_day = AvailableDays.Weekend
                },
                new()
                {
                    Truck_number = "5CD-231",
                    Truck_capacity = 15.2m,
                    Truck_time = new TimeOnly(9, 0, 0),
                    Truck_day = AvailableDays.Daily
                }
            };

            var existingTruckNumbers = await context.TruckMixers
                .Select(truck => truck.Truck_number)
                .ToHashSetAsync();
            var missingTrucks = trucks
                .Where(truck => !existingTruckNumbers.Contains(truck.Truck_number))
                .ToList();

            if (missingTrucks.Count > 0)
            {
                await context.TruckMixers.AddRangeAsync(missingTrucks);
                await context.SaveChangesAsync();
            }
        }
    }
}
