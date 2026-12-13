namespace Concrete_Delivery.Helpers
{
    public static class TimeHelper
    {
        public static DateTime ToGmt7(this DateTime utc) =>
            DateTime.SpecifyKind(utc, DateTimeKind.Utc).AddHours(7);

        public static DateTime FromGmt7(this DateTime local) =>
            DateTime.SpecifyKind(local.AddHours(-7), DateTimeKind.Utc);
    }
}
