using Clean_Architecture.Contracts.SMSSender.DTO;

namespace Clean_Architecture.Contracts.SMSSender;

public interface ISMSService
{
    void SendSMS(SMSRequest smsRequest);
}