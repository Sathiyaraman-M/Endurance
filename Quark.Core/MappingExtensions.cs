using Quark.Core.Features.Checkouts.Commands;
using Quark.Core.Features.Patrons.Commands;

namespace Quark.Core;

public static class MappingExtensions
{
    public static Patron ToPatron(this AddEditPatronCommand source)
    {
        if (source is null) return null;

        return new Patron
        {
            Id = source.Id,
            RegisterId = source.RegisterId,
            FirstName = source.FirstName,
            LastName = source.LastName,
            Address = source.Address,
            DateOfBirth = source.DateOfBirth ?? DateTime.MinValue,
            Email = source.Email,
            Mobile = source.Mobile,
            Issued = source.Issued ?? DateTime.MinValue,
            MultipleCheckoutLimit = source.MultipleCheckoutLimit
        };
    }

    public static PatronResponse ToPatronResponse(this Patron source)
    {
        if (source is null) return null;

        return new PatronResponse
        {
            Id = source.Id,
            FirstName = source.FirstName,
            LastName = source.LastName,
            Address = source.Address,
            DateOfBirth = source.DateOfBirth,
            Email = source.Email,
            Mobile = source.Mobile,
            RegisterId = source.RegisterId,
            Issued = source.Issued,
            CurrentFees = source.CurrentFees,
            MultipleCheckoutLimit = source.MultipleCheckoutLimit
        };
    }

    public static Checkout ToCheckout(this AddCheckoutCommand source)
    {
        if (source is null) return null;

        return new Checkout
        {
            Id = source.Id,
            BookHeaderId = source.BookHeaderId,
            PatronId = source.PatronId,
            CheckedOutSince = source.CheckedOutSince ?? DateTime.MinValue,
            ExpectedCheckInDate = source.ExpectedCheckInDate ?? DateTime.MinValue
        };
    }

    public static List<BookHeaderResponse> ToBookHeaderResponses(this IEnumerable<BookHeader> source)
    {
        return source?.Select(header => header is null ? null : new BookHeaderResponse
        {
            Id = header.Id,
            Barcode = header.Barcode,
            Condition = header.Condition,
            BookId = header.BookId
        }).ToList() ?? new List<BookHeaderResponse>();
    }

    public static PermissionRequest ToPermissionRequest(this PermissionResponse source)
    {
        if (source is null) return null;

        return new PermissionRequest
        {
            RoleId = source.RoleId,
            RoleClaims = source.RoleClaims?
                .Select(claim => claim.ToRoleClaimRequest())
                .ToList() ?? new List<RoleClaimRequest>()
        };
    }

    private static RoleClaimRequest ToRoleClaimRequest(this RoleClaimResponse source)
    {
        if (source is null) return null;

        return new RoleClaimRequest
        {
            Id = source.Id,
            RoleId = source.RoleId,
            Type = source.Type,
            Value = source.Value,
            Description = source.Description,
            Group = source.Group,
            Selected = source.Selected
        };
    }
}
