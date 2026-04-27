namespace Spring2026_Final_SkyPark.Models
{
    public class UserRoleListItem
    {
        public string Id { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public IList<string> Roles { get; set; } = new List<string>();
    }
    public class EditUserRolesViewModel
    {
        public string UserId { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public List<RoleSelection> Roles { get; set; } = new();
    }
    public class RoleSelection
    {
        public string RoleName { get; set; } = "";
        public bool Selected { get; set; }
    }
}