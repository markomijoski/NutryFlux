using Microsoft.AspNetCore.Mvc;
using NutryFlux.Domain.Dtos.ForEmail;
using NutryFlux.Service.Interface.ForEmail;

namespace NutryFlux.Web.Controllers.Test;

[ApiController]
[Route("api/[controller]")]
public class TestEmailController : ControllerBase
{
    private readonly IEmailQueue _emailQueue;

    public TestEmailController(IEmailQueue emailQueue)
    {
        _emailQueue = emailQueue;
    }

    [HttpPost("send-test")]
    public async Task<IActionResult> SendTest([FromQuery] string to)
    {
        await _emailQueue.EnqueueAsync(new EmailMessage
        {
            To = to,
            Subject = "NutriFlux Test Email",
            Body = "<h1>Тест</h1><p>Ако го гледаш ова, queue + SMTP логиката работи исправно.</p>",
            IsHtml = true
        });

        return Ok(new { Message = "Email enqueued — провери ги logs и inbox" });
    }
}