// ...existing code...
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AirBB.Models;

namespace AirBB.Models
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class OwnerCheckAttribute : ValidationAttribute
    {
        public string RequiredCategory { get; set; } = "owner";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || (value is string s && string.IsNullOrWhiteSpace(s)))
            {
                return new ValidationResult(ErrorMessage ?? "OwnerId is required.");
            }

            var db = (ResidenceContext?)validationContext.GetService(typeof(ResidenceContext));
            if (db == null)
            {
                // optionally fail instead of silently succeeding
                return ValidationResult.Success;
            }

            string valueString = value.ToString() ?? string.Empty;

            // Match Client model: UserID is a string and category property is UserType
            bool exists = db.Clients.Any(c => c.ClientID.ToString() == valueString && c.UserType == RequiredCategory);

            return exists
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage ?? $"OwnerId must reference an existing user with category '{RequiredCategory}'.");
        }
    }
}
// ...existing code...