using FluentValidation;
using InfoSyncAppBackend.Application.DTOs;

namespace InfoSyncAppBackend.Application.Validation;

public class MemberSubmissionValidator : AbstractValidator<MemberSubmissionDto>
{
    public MemberSubmissionValidator()
    {
        // Tier 1 - Required
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        //RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Email).NotEmpty().Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
                .WithMessage("Please enter a valid email address.");
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(15);
        RuleFor(x => x.PhoneType).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DateOfBirth).NotEmpty();        
        RuleFor(x => x.Sex).NotEmpty().Must(x => x == "Male" || x == "Female" || x == "Other");
        RuleFor(x => x.Role).NotEmpty().Must(x => x.ToLower() == "patient" || x.ToLower() == "caregiver");

        // Care giver 1

        // Care giver 1
        RuleFor(x => x.CaregiverFirstName).MaximumLength(100);
        RuleFor(x => x.CaregiverLastName).MaximumLength(100);
        RuleFor(x => x.CaregiverEmail).Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
                .WithMessage("Please enter a valid caregiver email address.").Unless(x => string.IsNullOrWhiteSpace(x.CaregiverEmail));
        RuleFor(x => x.CaregiverPhoneNumber).MaximumLength(15);
        RuleFor(x => x.CaregiverPhoneType).MaximumLength(20);



    // Tier 2 - Optional but length constrained
    RuleFor(x => x.AddressLine1).MaximumLength(200);
        RuleFor(x => x.AddressLine2).MaximumLength(200);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.State).MaximumLength(100);
        RuleFor(x => x.ZipCode).MaximumLength(10);

        // Tier 3 - Optional
        RuleFor(x => x.PolicyNumber).MaximumLength(50);
        RuleFor(x => x.GroupNumber).MaximumLength(50);

        // Consent
        RuleFor(x => x.AgreedToPrivacyPolicy)
            .Equal(true).WithMessage("You must agree to the privacy policy.");

        // QR Parameters
        RuleFor(x => x.QRParameter1).MaximumLength(50);
        RuleFor(x => x.QRParameter2).MaximumLength(50);
        RuleFor(x => x.QRParameter3).MaximumLength(50);
        RuleFor(x => x.QRParameter4).MaximumLength(50);
    }
}