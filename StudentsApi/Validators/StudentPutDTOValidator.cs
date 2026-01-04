using FluentValidation;
using StudentsApi.DTOs;
using System.Data;

namespace StudentsApi.Validators
{
    public class StudentPutDTOValidator : AbstractValidator<StudentPutDTO>
    {
        public StudentPutDTOValidator()
        {
            RuleFor (x => x.Id)
                .NotEmpty()
                .NotNull();

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Firstname field is empty requires characters")
                .MaximumLength(50).WithMessage("max characters reached")
                .MinimumLength(1).WithMessage("No way you were given a name witn one letter is so abeg add S for back ")
                .NotNull();

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Abeg type something")
                .MaximumLength(50).WithMessage("Relax naso your name long reach")
                .MinimumLength(1);

            RuleFor(x => x.MatricNumber)
                .NotEmpty()
                .MaximumLength(5).WithMessage("Enter a valid matric number ")
                .MinimumLength(1).WithMessage("Enter a valid matric number ");
        }
    }
}
