namespace Qec.Application.Common.Interface.INotificationService;
public interface INotificationService
{
    public Task SendOTPNotification(string email, string subject, string OTP);
}