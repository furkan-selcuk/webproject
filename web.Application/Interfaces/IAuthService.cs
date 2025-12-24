using webproje.application.services;
namespace webproje.application.Interface;

public interface IAuthService
{
     User? ValidateUser(string Name, string Password);
}
