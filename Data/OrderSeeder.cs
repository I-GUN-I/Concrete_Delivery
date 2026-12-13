using Concrete_Delivery.Helpers;
using Concrete_Delivery.Models;
using Microsoft.EntityFrameworkCore;

namespace Concrete_Delivery.Data
{
    public class OrderSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context)
        {
            
            await context.Database.MigrateAsync();

            
            if (!await context.DeliveryOrders.AnyAsync())
            {
                var orders = new List<DeliveryOrder>
                {
                    new DeliveryOrder
                    {
                        Order_number = "DO-001",
                        Order_datetime = new DateTime(2026, 12, 1, 13, 0, 0, DateTimeKind.Unspecified).FromGmt7(),
                        Order_customer = "Customer 1",
                        Order_site = "Site 1",
                        Order_bom = "BOM 1467",
                        Order_quantity = 10.5m
                    },
                    new DeliveryOrder
                    {
                        Order_number = "DO-002",
                        Order_datetime = new DateTime(2026, 8, 15, 21, 0, 0, DateTimeKind.Unspecified).FromGmt7(),
                        Order_customer = "Customer 2",
                        Order_site = "Site 2",
                        Order_bom = "BOM 5812",
                        Order_quantity = 5.25m
                    },
                    new DeliveryOrder
                    {
                        Order_number = "DO-003",
                        Order_datetime = new DateTime(2026, 9, 27, 17, 0, 0, DateTimeKind.Unspecified).FromGmt7(),
                        Order_customer = "Customer 3",
                        Order_site = "Site 3",
                        Order_bom = "BOM 1134",
                        Order_quantity = 3.2m
                    }
                };

                await context.DeliveryOrders.AddRangeAsync(orders);
                await context.SaveChangesAsync();
            }
        } 
    }
}
