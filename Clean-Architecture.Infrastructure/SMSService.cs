using Clean_Architecture.Contracts.SMSSender;
using Clean_Architecture.Contracts.SMSSender.DTO;

namespace Clean_Architecture.Infrastructure;

public class SMSService : ISMSService
{
    public void SendSMS(SMSRequest smsRequest)
    {
        // Here you would integrate with an actual SMS sending service.
    }
}