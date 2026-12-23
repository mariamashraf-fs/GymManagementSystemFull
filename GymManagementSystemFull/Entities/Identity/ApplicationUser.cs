using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemFull.Entities.Identity
{
    public class ApplicationUser:IdentityUser
    {
        //Id:string calculated [NewGuid()] unique Id hashed genearted every time with new value
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
    }
}
