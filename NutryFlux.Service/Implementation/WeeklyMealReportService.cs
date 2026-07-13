using NutryFlux.Domain.Dtos.ForEmail;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForEmail;

namespace NutryFlux.Service.Implementation;

public class WeeklyMealReportService : IWeeklyMealReportService
{
    private readonly IMealPlanService _mealPlanService;
    private readonly IUserProfileService _userProfileService;
    private readonly IEmailQueue _emailQueue;

    public WeeklyMealReportService(IMealPlanService mealPlanService,
        IUserProfileService userProfileService, IEmailQueue emailQueue)
    {
        _mealPlanService = mealPlanService;
        _userProfileService = userProfileService;
        _emailQueue = emailQueue;
    }

    public async Task GenerateAndSendReportAsync(Guid userId)
    {
        var user = await _userProfileService.GetProfileNotNullAsync(userId);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var activePlan = await _mealPlanService.GetActiveByUserIdAsync(userId, today);

        var body = activePlan == null
            ? "<p>Немате активен план за исхрана оваа недела.</p>"
            : $"<p>Вашиот план е активен од {activePlan.StartDate} до {activePlan.EndDate}.</p>";

        var message = new EmailMessage
        {
            To = user.Email!,
            Subject = "NutriFlux - Неделен извештај",
            Body = body,
            IsHtml = true
        };

        await _emailQueue.EnqueueAsync(message);
    }
}