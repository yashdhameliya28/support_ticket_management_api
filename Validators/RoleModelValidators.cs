using FluentValidation;
using support_ticket_management_api.Models;

namespace support_ticket_management_api.Validators
{
    public class RoleModelValidator : AbstractValidator<Roles>
    {
        public RoleModelValidator()
        {
            
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name required...")
                .Must(name => new[] {"MANAGER", "SUPPORT", "USER"}.Contains(name))
                .WithMessage("Invalid Role name...");

            
        }
    }
}