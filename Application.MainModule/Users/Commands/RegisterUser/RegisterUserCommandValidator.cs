using FluentValidation;

namespace Application.MainModule.Users.Commands.RegisterUser
{
    public class RegisterUserCommandValidator: AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {

            //RuleFor(p => p.Email)
            //    .NotEmpty()
            //    .EmailAddress();

            RuleFor(p => p.Password)
                .NotEmpty();

        }
    }
}
