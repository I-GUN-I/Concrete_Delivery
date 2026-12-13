using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Concrete_Delivery.Models

{
    [Flags]
    public enum AvailableDays
    {
        None = 0, // Unavailable
        Weekday = 1,   // Mon-Fri
        Weekend = 2,   // Sat-Sun
        Daily = 3    // Mon-Sun
    }

    [Table("Truck Mixer")]
    public class TruckMixer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Truck number is required")]
        [Display(Name = "Number")]
        public string Truck_number { get; set; } = "";

        [Required(ErrorMessage = "Truck capacity is required")]
        [Display(Name = "Capacity")]
        public decimal Truck_capacity { get; set; }

        [Required(ErrorMessage = "Truck available time is required")]
        [Display(Name = "Available time")]
        public TimeOnly Truck_time { get; set; }

        [Required(ErrorMessage = "Truck available days is required")]
        [Display(Name = "Available Days")]
        public AvailableDays Truck_day { get; set; } = AvailableDays.None;
        public bool IsAvailableOn(DateTime date)
        {
            bool isWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var requiredDay = isWeekend ? AvailableDays.Weekend : AvailableDays.Weekday;

            return Truck_day.HasFlag(requiredDay);
        }

        public bool IsAvailableAt(DateTime dateTime)
        {
            return IsAvailableOn(dateTime.Date)
                && TimeOnly.FromDateTime(dateTime) >= Truck_time;
        }
    }
}
