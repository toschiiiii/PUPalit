using System.ComponentModel.DataAnnotations;
using PUPalit.Models;

namespace PUPalit.Tests;

public class ModelTests
{
    [TestCase(ItemType.Perishable, 3)]
    [TestCase(ItemType.NonPerishable, 60)]
    public void ActiveDays_ReturnsDaysForItemType(ItemType type, int expected)
    {
        // Act
        var days = Listing.ActiveDays(type);

        // Assert
        Assert.That(days, Is.EqualTo(expected));
    }

    [TestCase(0, true)]
    [TestCase(-1, false)]
    public void IsSellingToday_IsTrueOnlyForToday(int dayOffset, bool expected)
    {
        // Arrange
        var profile = new SellerProfile { SellingTodayDate = SellerProfile.PhilippineToday().AddDays(dayOffset) };

        // Act
        var result = profile.IsSellingToday;

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(DayOfWeek.Monday, 1)]
    [TestCase(DayOfWeek.Sunday, 7)]
    public void SortOrder_PutsSundayLast(DayOfWeek day, int expected)
    {
        // Arrange
        var slot = new SellerSchedule { Day = day };

        // Act
        var order = slot.SortOrder;

        // Assert
        Assert.That(order, Is.EqualTo(expected));
    }

    [TestCase(50, true)]
    [TestCase(51, false)]
    public void CourseSubject_AllowsUpTo50Characters(int length, bool expected)
    {
        // Arrange
        var listing = new Listing { CourseSubject = new string('a', length) };
        var context = new ValidationContext(listing) { MemberName = nameof(Listing.CourseSubject) };

        // Act
        var isValid = Validator.TryValidateProperty(listing.CourseSubject, context, new List<ValidationResult>());

        // Assert
        Assert.That(isValid, Is.EqualTo(expected));
    }
}