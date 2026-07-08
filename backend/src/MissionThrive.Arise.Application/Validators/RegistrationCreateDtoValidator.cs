using FluentValidation;
using MissionThrive.Arise.Application.Common;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Application.Interfaces;

namespace MissionThrive.Arise.Application.Validators;

public class RegistrationCreateDtoValidator : AbstractValidator<RegistrationCreateDto>
{
    public RegistrationCreateDtoValidator(IRegistrationRepository repository)
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(200);

        RuleFor(x => x.MobileNumber)
            .NotEmpty().WithMessage("Mobile number is required.")
            .Matches(@"^\d{10}$").WithMessage("Mobile number must be exactly 10 digits.")
            .MustAsync(async (mobile, cancellation) => !await repository.MobileExistsAsync(mobile, cancellation))
            .WithMessage("This mobile number has already been registered.");

        RuleFor(x => x.WhatsAppNumber)
            .Matches(@"^\d{10}$").WithMessage("WhatsApp number must be exactly 10 digits.")
            .When(x => !string.IsNullOrWhiteSpace(x.WhatsAppNumber));

        RuleFor(x => x)
            .Must(x => string.IsNullOrWhiteSpace(x.WhatsAppNumber) || x.WhatsAppNumber != x.MobileNumber)
            .WithMessage("WhatsApp number cannot be same as Mobile number.")
            .WithName("WhatsAppNumber");

        RuleFor(x => x.EmailAddress)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("Please enter a valid email address.")
            .MaximumLength(250)
            .MustAsync(async (email, cancellation) => !await repository.EmailExistsAsync(email, cancellation))
            .WithMessage("This email address has already been registered.");

        RuleFor(x => x.Occupation)
            .NotEmpty().WithMessage("Please select your occupation.")
            .Must(o => RegistrationOptions.OccupationOptions.Contains(o))
            .WithMessage("Please select a valid occupation.");

        RuleFor(x => x.OccupationOther)
            .NotEmpty().WithMessage("Please specify your occupation.")
            .When(x => x.Occupation == RegistrationOptions.Other);

        RuleFor(x => x.EngagementTypes)
            .NotEmpty().WithMessage("Please select at least one engagement option.");

        RuleForEach(x => x.EngagementTypes)
            .Must(e => RegistrationOptions.EngagementOptions.Contains(e))
            .WithMessage("Please select valid engagement options.");

        RuleFor(x => x.EngagementOther)
            .NotEmpty().WithMessage("Please specify your engagement.")
            .When(x => x.EngagementTypes != null && x.EngagementTypes.Contains(RegistrationOptions.Other));

        RuleFor(x => x.ReferralSource)
            .NotEmpty().WithMessage("Please select how you heard about ARISE.")
            .Must(r => RegistrationOptions.ReferralSourceOptions.Contains(r))
            .WithMessage("Please select a valid referral source.");

        RuleFor(x => x.ReferralSourceOther)
            .NotEmpty().WithMessage("Please specify how you heard about ARISE.")
            .When(x => x.ReferralSource == RegistrationOptions.Other);

        RuleFor(x => x.ReferralPersonMobile)
            .Matches(@"^\d{10}$").WithMessage("Please enter a valid 10-digit mobile number.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReferralPersonMobile));

        RuleFor(x => x.ConsentGiven)
            .Equal(true).WithMessage("Consent is required to submit this registration.");
    }
}
