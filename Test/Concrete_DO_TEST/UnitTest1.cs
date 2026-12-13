using System.ComponentModel.DataAnnotations;
using Concrete_Delivery.Data;
using Concrete_Delivery.Models;
using Concrete_Delivery.Services;
using Microsoft.EntityFrameworkCore;

namespace Concrete_DO_TEST;

public class DeliveryOrderValidationTests
{
    [Fact]
    public void EmptyRequiredFields_AreRejected()
    {
        var order = ValidOrder();
        order.Order_number = "";
        order.Order_customer = "";
        order.Order_site = "";
        order.Order_bom = "";

        var results = Validate(order);

        Assert.Equal(4, results.Count);
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(DeliveryOrder.Order_number)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(DeliveryOrder.Order_customer)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(DeliveryOrder.Order_site)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(DeliveryOrder.Order_bom)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveQuantity_IsRejected(decimal quantity)
    {
        var order = ValidOrder();
        order.Order_quantity = quantity;

        var results = Validate(order);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(DeliveryOrder.Order_quantity)));
    }

    [Fact]
    public void PositiveQuantity_IsAccepted()
    {
        var order = ValidOrder();
        order.Order_quantity = 1.25m;

        Assert.Empty(Validate(order));
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void OrderQuantity_IsCheckedAgainstTruckCapacity(decimal quantity, bool isEligible)
    {
        var order = ValidOrder();
        order.Order_datetime = new DateTime(2026, 12, 14, 8, 0, 0);
        order.Order_quantity = quantity;
        var truck = ValidTruck();

        Assert.Equal(isEligible, IsEligible(order, truck));
    }

    [Theory]
    [InlineData(14, AvailableDays.Weekday, true)]
    [InlineData(14, AvailableDays.Weekend, false)]
    [InlineData(19, AvailableDays.Weekend, true)]
    [InlineData(19, AvailableDays.Weekday, false)]
    [InlineData(20, AvailableDays.Weekend, true)]
    public void TruckAvailability_IsCheckedAgainstOrderDate(int day, AvailableDays availableDays, bool isEligible)
    {
        var order = ValidOrder();
        order.Order_datetime = new DateTime(2026, 12, day, 8, 0, 0);
        var truck = ValidTruck();
        truck.Truck_day = availableDays;

        Assert.Equal(isEligible, IsEligible(order, truck));
    }

    [Theory]
    [InlineData(7, 59, false)]
    [InlineData(8, 0, true)]
    [InlineData(8, 1, true)]
    public void TruckAvailability_IsCheckedAgainstOrderTime(int hour, int minute, bool isEligible)
    {
        var order = ValidOrder();
        order.Order_datetime = new DateTime(2026, 12, 14, hour, minute, 0);
        var truck = ValidTruck();

        Assert.Equal(isEligible, IsEligible(order, truck));
    }

    private static bool IsEligible(DeliveryOrder order, TruckMixer truck)
    {
        var service = new DeliveryOrderService(new UnusedDbContextFactory());
        return service.GetEligibleTruckMixers(order, [truck]).Any();
    }

    private static TruckMixer ValidTruck() => new()
    {
        Truck_number = "TRUCK-001",
        Truck_capacity = 10m,
        Truck_time = new TimeOnly(8, 0),
        Truck_day = AvailableDays.Weekday
    };

    private sealed class UnusedDbContextFactory : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => throw new NotSupportedException();

        public Task<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private static List<ValidationResult> Validate(DeliveryOrder order)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(order, new ValidationContext(order), results, validateAllProperties: true);
        return results;
    }

    private static DeliveryOrder ValidOrder() => new()
    {
        Order_number = "ORD-001",
        Order_customer = "Customer",
        Order_site = "Site",
        Order_bom = "BOM",
        Order_quantity = 1m
    };
}
