using FluentValidation;
using FluentValidation.Validators;
using JobBoard.Application.DTOs.JobVacancy;
using JobBoard.Domain.Entities.Enums;

namespace JobBoard.Application.Validators.JobVacancies;

public class CreateJobVacancyRequestValidator : AbstractValidator<CreateJobVacancyRequest>
{
    private static readonly JobVacanciesType[] AllowedTypes = [JobVacanciesType.Contract, JobVacanciesType.FullTime, JobVacanciesType.Hybrid];
    public CreateJobVacancyRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required");
        RuleFor(x => x.Salary)
            .GreaterThan(0).When(x => x.Salary!.HasValue).WithMessage("Salary must be greater than 0");
        RuleFor(x => x.Type)
            .Must(type => AllowedTypes.Contains(type));
       RuleFor(x => x.ExpiresAt)
           .GreaterThan(DateTime.UtcNow).WithMessage("Expiration date must be in the future.");
        
    }
}