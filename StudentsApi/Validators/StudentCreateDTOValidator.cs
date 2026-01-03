using FluentValidation;
using StudentsApi.DTOs;

namespace StudentsApi.Validators
{
    public class StudentCreateDTOValidator : AbstractValidator<StudentCreateDTO>
    {
        public StudentCreateDTOValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50)
                .NotNull();

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Abeg type something")
                .MaximumLength(50).WithMessage("Relax naso your name long reach")
                .MinimumLength(1);

            RuleFor(x => x.MatricNumber)
                .NotEmpty()
                .MaximumLength(5)
                .MinimumLength(1);
        }
    }
}
