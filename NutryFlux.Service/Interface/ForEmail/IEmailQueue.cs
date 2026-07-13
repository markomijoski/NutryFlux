using NutryFlux.Domain.Dtos.ForEmail;

namespace NutryFlux.Service.Interface.ForEmail;

public interface IEmailQueue
{
    Task EnqueueAsync(EmailMessage message);
}