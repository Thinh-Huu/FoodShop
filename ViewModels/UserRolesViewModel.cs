using System.Collections.Generic;

namespace FoodShop.ViewModels
{
    public class UserRolesViewModel
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public List<RoleInfo> Roles { get; set; } = new List<RoleInfo>();
    }

    public class RoleInfo
    {
        public string? RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
