using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Concrete_Delivery.Models
{
    [Table("Delivery Order")]
    public class DeliveryOrder
    {
        [Key]
        public int Order_Id { get; set; }

        [Required(ErrorMessage = "Number is required")]
        [Display(Name = "Order Number")]
        public string Order_number { get; set; } = "";

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Order Date and Time")]
        public DateTime Order_datetime { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Customer is required")]
        [Display(Name = "Customer")]
        public string Order_customer { get; set; } = "";

        [Required(ErrorMessage = "Site is required")]
        [Display(Name = "Site")]
        public string Order_site { get; set; } = "";

        [Required(ErrorMessage = "BOM is required")]
        [Display(Name = "BOM")]
        public string Order_bom { get; set; } = "";

        [Required(ErrorMessage = "Quantity is required")]
        [Range(typeof(decimal), "0.01", "9999999999999999", ErrorMessage = "Order quantity must be greater than zero")]
        [Display(Name = "Quantity")]
        public decimal Order_quantity { get; set; } = 0;

        [ForeignKey(nameof(TruckMixer))]
        public int? TruckId { get; set; }
        [Display(Name = "Truck Mixer Number")]
        public TruckMixer? TruckMixer { get; set; }
    }
}
