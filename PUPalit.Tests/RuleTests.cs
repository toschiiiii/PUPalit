using System.ComponentModel.DataAnnotations;
using PUPalit.Models;

namespace PUPalit.Tests;

public class RuleTests
{
    [TestCase(LookingForStatus.Open, 1, true, false)]
    [TestCase(LookingForStatus.Open, -1, false, true)]
    [TestCase(LookingForStatus.Found, 1, false, false)]
    [TestCase(LookingForStatus.Cancelled, -1, false, false)]
    public void LookingForPost_ActiveAndExpired_FollowStatusAndDate(
        LookingForStatus status, int daysFromNow, bool expectedActive, bool expectedExpired)
    {
        // Arrange
        var post = new LookingForPost { Status = status, ExpiresAt = DateTime.UtcNow.AddDays(daysFromNow) };

        // Act
        var isActive = post.IsActive;
        var isExpired = post.IsExpired;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(isActive, Is.EqualTo(expectedActive));
            Assert.That(isExpired, Is.EqualTo(expectedExpired));
        });
    }

    [TestCase(0.01, true)]
    [TestCase(0, false)]
    [TestCase(100000, true)]
    [TestCase(100001, false)]
    public void LookingForPost_Budget_MustBeBetweenOneCentAnd100000(double budget, bool expected)
    {
        // Arrange
        var post = new LookingForPost { Budget = (decimal)budget };
        var context = new ValidationContext(post) { MemberName = nameof(LookingForPost.Budget) };

        // Act
        var isValid = Validator.TryValidateProperty(post.Budget, context, new List<ValidationResult>());

        // Assert
        Assert.That(isValid, Is.EqualTo(expected));
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(500, true)]
    [TestCase(501, false)]
    public void Message_Body_MustBeBetween1And500Characters(int length, bool expected)
    {
        // Arrange
        var message = new Message { Body = new string('a', length) };
        var context = new ValidationContext(message) { MemberName = nameof(Message.Body) };

        // Act
        var isValid = Validator.TryValidateProperty(message.Body, context, new List<ValidationResult>());

        // Assert
        Assert.That(isValid, Is.EqualTo(expected));
    }

    [TestCase("Zyrah", "Dotollo", "Zyrah Dotollo")]
    [TestCase("Zyrah", "", "Zyrah")]
    public void ApplicationUser_FullName_JoinsAndTrimsTheNames(string first, string last, string expected)
    {
        // Arrange
        var user = new ApplicationUser { FirstName = first, LastName = last };

        // Act
        var fullName = user.FullName;

        // Assert
        Assert.That(fullName, Is.EqualTo(expected));
    }

    [Test]
    public void SellerProfile_IsSellingToday_IsFalseWhenNoDateWasSet()
    {
        // Arrange
        var profile = new SellerProfile { SellingTodayDate = null };

        // Act
        var result = profile.IsSellingToday;

        // Assert
        Assert.That(result, Is.False);
    }
}