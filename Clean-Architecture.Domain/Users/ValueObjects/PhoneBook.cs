using Clean_Architecture.Domain.Shared.ValueObjects;

namespace Clean_Architecture.Domain.Users.ValueObjects;

public class PhoneBook : BaseValueObject
{
    public PhoneNumber Mobile { get; }
    public PhoneNumber Fax { get;  }
    public PhoneNumber Home { get;  }

    public PhoneBook(PhoneNumber mobile, PhoneNumber fax, PhoneNumber home)
    {
        Mobile = mobile;
        Fax = fax;
        Home = home;
    }
}