using System.Threading.Channels;
using NutryFlux.Domain.Dtos.ForEmail;
using NutryFlux.Service.Interface.ForEmail;

namespace NutryFlux.Service.Implementation.ForEmail;

public class ChannelEmailQueue : IEmailQueue
{
    private readonly Channel<EmailMessage> _channel;

    public ChannelEmailQueue(Channel<EmailMessage> channel)
    {
        _channel = channel;
    }

    public async Task EnqueueAsync(EmailMessage message)
    {
        await _channel.Writer.WriteAsync(message);
    }
}