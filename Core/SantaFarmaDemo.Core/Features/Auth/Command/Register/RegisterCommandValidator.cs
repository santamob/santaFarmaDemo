using FluentValidation;
using SantaFarmaDemo.Core.Application.Interfaces.Localization;

namespace SantaFarmaDemo.Core.Application.Features.Auth.Command.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommandRequest>
    {
        private readonly ILanguageService languageService;

        public RegisterCommandValidator(ILanguageService languageService)
        {
            this.languageService = languageService;
        }
        public RegisterCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(60)
                .EmailAddress()
                .MinimumLength(8)
                .WithName(languageService.GetKey("Eposta"));

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .WithName(languageService.GetKey("Password"));
        }
    }
}
