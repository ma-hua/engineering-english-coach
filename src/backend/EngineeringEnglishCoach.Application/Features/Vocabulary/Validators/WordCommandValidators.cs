using EngineeringEnglishCoach.Application.Features.Vocabulary.Commands;
using FluentValidation;

namespace EngineeringEnglishCoach.Application.Features.Vocabulary.Validators;

public sealed class CreateWordCommandValidator : AbstractValidator<CreateWordCommand>
{
    public CreateWordCommandValidator()
    {
        RuleFor(x => x.Term)
            .NotEmpty().WithMessage("Term is required.")
            .MaximumLength(200).WithMessage("Term must not exceed 200 characters.");

        RuleFor(x => x.Meaning)
            .NotEmpty().WithMessage("Meaning is required.")
            .MaximumLength(1000).WithMessage("Meaning must not exceed 1000 characters.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid category.");

        RuleFor(x => x.Difficulty)
            .IsInEnum().WithMessage("Invalid difficulty.");

        RuleFor(x => x.Source)
            .MaximumLength(500).WithMessage("Source must not exceed 500 characters.")
            .When(x => x.Source is not null);

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters.")
            .When(x => x.Notes is not null);
    }
}

public sealed class UpdateWordCommandValidator : AbstractValidator<UpdateWordCommand>
{
    public UpdateWordCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Term)
            .NotEmpty().WithMessage("Term is required.")
            .MaximumLength(200).WithMessage("Term must not exceed 200 characters.");

        RuleFor(x => x.Meaning)
            .NotEmpty().WithMessage("Meaning is required.")
            .MaximumLength(1000).WithMessage("Meaning must not exceed 1000 characters.");

        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Difficulty).IsInEnum();
    }
}
