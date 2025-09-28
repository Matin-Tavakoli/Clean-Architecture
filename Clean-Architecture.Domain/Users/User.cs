using Clean_Architecture.Domain.Users.ValueObjects;

namespace Clean_Architecture.Domain.Users;

public class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private  set; }
    public string Username { get; private set; }
    public string Password { get; private set; }
    public PhoneBook PhoneBook { get; private set; }

    public User(Guid id, string fullName, string username, string password, PhoneBook phoneBook)
    {
        Id = id;
        FullName = fullName;
        Username = username;
        Password = password;
        PhoneBook = phoneBook;
    }
}