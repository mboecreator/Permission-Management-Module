namespace PermissionsModule.Shared
{
    public enum ProfileType
    {
        Individual,
        Corporate
    }

    public enum RoleType
    {
        Owner,
        Agent,
        POA,
        Admin,
        Custom
    }

    public class ApiResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? ProfileId { get; set; }
        public List<ProfileDto> Profiles { get; set; } = new List<ProfileDto>();
    }

    public class ProfileDto
    {
        public int Id { get; set; }
        public ProfileType Type { get; set; }
        public string Name { get; set; }
        public int UserId { get; set; }
        public List<RoleDto> Roles { get; set; } = new List<RoleDto>();
    }

    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public RoleType Type { get; set; }
        public int ProfileId { get; set; }
        public bool IsSystemRole { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
    }

    public class PermissionDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsComprehensive { get; set; } // For Owner/Admin full access
    }

    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    // LoginViewModel added for local authentication
}
