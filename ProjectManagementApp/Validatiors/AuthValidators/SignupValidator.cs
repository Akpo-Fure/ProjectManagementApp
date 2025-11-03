using FluentValidation;
using ProjectManagementApp.Models.Dto.AuthDto;

namespace ProjectManagementApp.Validatiors.AuthValidators
{
    public class SignupValidator: AbstractValidator<SignupDto>
    {
        public SignupValidator()
        {
            RuleFor(x => x.Name).NotEmpty().Length(2, 30);

            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);

            RuleFor(x => x.ConfirmPassword).NotEmpty().Equal(x => x.Password).WithMessage("Passwords do not match");
        }
    }
}
