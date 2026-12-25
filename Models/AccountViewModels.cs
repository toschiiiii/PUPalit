using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class RegisterViewModel
{
    [Required, StringLength(60), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, Display(Name = "PUP webmail")]
    [RegularExpression(@"(?i)^[^@\s]+@iskolarngbayan\.pup\.edu\.ph$",
        ErrorMessage = "Use your @iskolarngbayan.pup.edu.ph webmail.")]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "Student ID")]
    [RegularExpression(@"^\d{4}-\d{5}-[A-Za-z]{2}-\d$",
        ErrorMessage = "Format: 2023-00123-MN-0")]
    public string StudentId { get; set; } = string.Empty;


    [Required, StringLength(100)]
    public string College { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Program")]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select your year level."), Range(1, 5), Display(Name = "Year level")]
    public int? YearLevel { get; set; }

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password), Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "I also want to sell items")]
    public bool WantsToSell { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the privacy notice.")]
    [Display(Name = "I agree to the privacy notice (Data Privacy Act of 2012)")]
    public bool AgreeToPrivacy { get; set; }
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}

public class ForgotPasswordViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "New password")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password), Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    [Required, StringLength(60), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string College { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Program")]
    public string Course { get; set; } = string.Empty;

    [Range(1, 5), Display(Name = "Year level")]
    public int? YearLevel { get; set; }

    [Display(Name = "Contact preference")]
    public ContactMethod ContactPreference { get; set; }

    public string? PhotoPath { get; set; }

    [Display(Name = "Profile photo")]
    public IFormFile? Photo { get; set; }

    [Display(Name = "Profile Handle")]
    public string ProfileHandle { get; set; } = string.Empty;
}
public class SellerProfileViewModel
{
    [Required, StringLength(100), Display(Name = "Shop Name")]
    public string ShopName { get; set; } = string.Empty;

    [Display(Name = "Shop photo")]
    public IFormFile? Photo { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, Display(Name = "Seller Type")]
    public SellerType SellerType { get; set; }

    [Display(Name = "Categories")]
    public List<int> SelectedCategoryIds { get; set; } = [];
    public List<Category> AvailableCategories { get; set; } = [];
}

public class CreateStallOwnerViewModel
{
    [Required, StringLength(60), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public class UserRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? StudentId { get; set; }
    public UserType UserType { get; set; }
    public bool EmailConfirmed { get; set; }
    public string Roles { get; set; } = string.Empty;
    public bool IsSuspended { get; set; }
}