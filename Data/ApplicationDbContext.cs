using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Concrete_Delivery.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Concrete_Delivery.Models.DeliveryOrder> DeliveryOrders { get; set; }
        public DbSet<Concrete_Delivery.Models.TruckMixer> TruckMixers { get; set; }
    }
}
