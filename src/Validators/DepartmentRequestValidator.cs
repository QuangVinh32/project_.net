using FluentValidation;
using Project3.Model.Request;

namespace Project3.Validators;

public class DepartmentRequestValidator : AbstractValidator<DepartmentRequest>
{
    public DepartmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên phòng ban không được để trống.")
            .MaximumLength(150).WithMessage("Tên phòng ban không được vượt quá 150 ký tự.");
    }
}