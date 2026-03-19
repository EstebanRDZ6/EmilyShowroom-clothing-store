using EmilyShowroom.Application.DTOs.Crm;
using FluentValidation;

namespace EmilyShowroom.Application.Validators;

public class UpdateOpportunityStageDtoValidator : AbstractValidator<UpdateOpportunityStageDto>
{
    public UpdateOpportunityStageDtoValidator()
    {
        RuleFor(x => x.Stage).NotEmpty();
    }
}
