using FluentValidation;
using SantaFarmaDemo.Core.Application.Interfaces.Localization;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommandRequest>
    {
        private readonly ILanguageService languageService;

        public UpdateUserCommandValidator(ILanguageService languageService = null)
        {
            this.languageService = languageService;

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .WithName(languageService?.GetKey("Password") ?? "Password");
        }
    }
}
