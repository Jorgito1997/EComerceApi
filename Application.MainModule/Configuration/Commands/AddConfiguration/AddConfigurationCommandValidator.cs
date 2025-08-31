using FluentValidation;

namespace Application.MainModule.Configuration.Commands.AddConfiguration
{
    public class AddConfigurationCommandValidator: AbstractValidator<AddConfigurationCommand>
    {
        public AddConfigurationCommandValidator()
        {
            RuleFor(p => p.Key).NotEmpty();
            RuleFor(p => p.Value).NotEmpty();
        }
    }
}
