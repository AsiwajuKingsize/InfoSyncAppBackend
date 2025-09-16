using System.Security;
using System.Text.Json.Serialization;

namespace InfoSyncAppBackend.Domain.Entities;

public class MemberContactUpdate
{
    public Guid Id { get; set; }

    // Tier 1 (Required)
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Suffix { get; set; }
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string PhoneType { get; set; } = default!;
    public DateTime DateOfBirth { get; set; }
    public string Sex { get; set; } = default!;

    public string Role { get; set; } = default!;

    // Care giver 1
    public string? CaregiverFirstName { get; set; } = default!;
    public string? CaregiverLastName { get; set; } = default!;
    public string? CaregiverSuffix { get; set; }
    public string? CaregiverEmail { get; set; } = default!;
    public string? CaregiverPhoneNumber { get; set; } = default!;
    public string? CaregiverPhoneType { get; set; } = default!;

    // Tier 2
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }

    // Tier 3
    public string? PolicyNumber { get; set; }
    public string? GroupNumber { get; set; }

    // Consent and metadata
    public bool AgreedToPrivacyPolicy { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public bool AgreedToEmailMessage { get; set; }

    public bool AgreedToTextMessage { get; set; }
    

    //QR Paraameter
    public string? QRParameter1 { get; set; }
    public string? QRParameter2 { get; set; }
    public string? QRParameter3 { get; set; }
    public string? QRParameter4 { get; set; }

    //Metrics
    public decimal? LocationLatitude { get; set; }
    public decimal? LocationLongitude { get; set; }
    [JsonIgnore]
    public MemberContactAnalytics MemberContactAnalytics { get; set; }


}