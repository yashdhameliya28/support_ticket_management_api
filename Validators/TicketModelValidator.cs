using FluentValidation;
using support_ticket_management_api.Models;

namespace support_ticket_management_api.Validators
{
    public class TicketModelValidator : AbstractValidator<Tickets>
    {
        public TicketModelValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title required...")
                .MinimumLength(5).WithMessage("Atlest title minimun length is 5...");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("description required...")
                .MinimumLength(10).WithMessage("Atlest description minimun length is 10...");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status required...")
                .Must(status => new[] {"OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED"}.Contains(status))
                .WithMessage("Invalid ticket status...");

            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Priority required...")
                .Must(priority => new[] {"LOW", "MEDIUM", "HIGH"}.Contains(priority))
                .WithMessage("Invalid priority..."); 
        }
    }
}