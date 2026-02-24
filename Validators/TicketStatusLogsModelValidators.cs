using FluentValidation;
using support_ticket_management_api.Models;

namespace support_ticket_management_api.Validators
{
    public class TicketStatusLogsModelValidators : AbstractValidator<TicketStatusLogs>
    {
        public TicketStatusLogsModelValidators()
        {
            
            RuleFor(x => x.OldStatus)
                .NotEmpty().WithMessage("old status required...")
                .Must(oldStatus => new[] {"OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED"}.Contains(oldStatus))
                .WithMessage("Invalid old status...");

            RuleFor(x => x.NewStatus)
                .NotEmpty().WithMessage("new status required...")
                .Must(newStatus => new[] {"OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED"}.Contains(newStatus))
                .WithMessage("Invalid new status...");
        }
    }
}