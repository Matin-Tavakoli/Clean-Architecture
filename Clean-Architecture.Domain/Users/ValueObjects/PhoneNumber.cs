using Clean_Architecture.Domain.Shared.ValueObjects;

namespace Clean_Architecture.Domain.Users.ValueObjects;

public class PhoneNumber : BaseValueObject
{
    public string Phone { get; }

    public PhoneNumber(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length != 11 || !phone.StartsWith("09") || !long.TryParse(phone, out _))
        {
            throw new ArgumentException("Invalid phone number format. It should be 11 digits and start with '09'.");
        }
        Phone = phone;
    }
}