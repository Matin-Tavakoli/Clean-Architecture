namespace Clean_Architecture.Contracts.SMSSender.DTO;

public class SMSRequest
{
    public string PhoneNumber { get; set; }
    public string Message { get; set; }
}