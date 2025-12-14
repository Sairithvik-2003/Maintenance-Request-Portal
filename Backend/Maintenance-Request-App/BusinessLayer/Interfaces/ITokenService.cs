using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
