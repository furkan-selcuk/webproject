using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using webproje.application.Interface;

namespace webproje.application.services;

public class Authservice : IAuthService
{
    private static User user = new()
    {
        Name = "admin",
        Password = "admin"
    };

    public User? ValidateUser(string Name, string Password)
    {

        if (Name == null || Password == null)
        {
            return null;
        }
        if(user.Name == Name && user.Password == Password)
        {
            return user;
        }
        return null;
    }

}