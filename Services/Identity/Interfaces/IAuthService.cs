using BusinessObjects.Identity;
using System.Threading.Tasks;

namespace Services.Identity.Interfaces
{
    public interface IAuthService
    {
        User Login(string email, string password);
        TDto Login<TDto>(string email, string password);
    }
}
