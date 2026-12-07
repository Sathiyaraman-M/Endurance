namespace Quark.Infrastructure;

public static class MappingExtensions
{
    public static List<RoleResponse> ToRoleResponses(this IEnumerable<ApplicationRole> source)
    {
        return source?.Select(role => role.ToRoleResponse()).ToList() ?? new List<RoleResponse>();
    }

    public static RoleResponse ToRoleResponse(this ApplicationRole source)
    {
        if (source is null) return null;

        return new RoleResponse
        {
            Id = source.Id,
            Name = source.Name,
            Description = source.Description
        };
    }

    public static List<RoleClaimResponse> ToRoleClaimResponses(this IEnumerable<ApplicationRoleClaim> source)
    {
        return source?.Select(claim => claim.ToRoleClaimResponse()).ToList() ?? new List<RoleClaimResponse>();
    }

    public static RoleClaimResponse ToRoleClaimResponse(this ApplicationRoleClaim source)
    {
        if (source is null) return null;

        return new RoleClaimResponse
        {
            Id = source.Id,
            RoleId = source.RoleId,
            Type = source.ClaimType,
            Value = source.ClaimValue,
            Description = source.Description,
            Group = source.Group
        };
    }

    public static ApplicationRoleClaim ToApplicationRoleClaim(this RoleClaimRequest source)
    {
        if (source is null) return null;

        return new ApplicationRoleClaim
        {
            Id = source.Id,
            RoleId = source.RoleId,
            ClaimType = source.Type,
            ClaimValue = source.Value,
            Description = source.Description,
            Group = source.Group
        };
    }

    public static List<UserResponse> ToUserResponses(this IEnumerable<ApplicationUser> source)
    {
        return source?.Select(user => user.ToUserResponse()).ToList() ?? new List<UserResponse>();
    }

    public static UserResponse ToUserResponse(this ApplicationUser source)
    {
        if (source is null) return null;

        return new UserResponse
        {
            Id = source.Id,
            UserName = source.UserName,
            FullName = source.FullName,
            Email = source.Email,
            IsActive = source.IsActive,
            EmailConfirmed = source.EmailConfirmed,
            PhoneNumber = source.PhoneNumber,
            ProfilePictureDataUrl = source.ProfilePictureDataUrl
        };
    }
}
