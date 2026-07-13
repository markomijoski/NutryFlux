using NutryFlux.Domain.Dtos.ForEmail;

namespace NutryFlux.Service.Interface.ForEmail;

public interface IEmailService
{
    Task SendEmailAsync(EmailMessage message, CancellationToken cancellationToken = default);
}