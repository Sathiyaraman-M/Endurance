using Quark.Core;
using Quark.Core.Domain.Entities;
using Quark.Core.Features.Checkouts.Commands;
using Quark.Core.Features.Patrons.Commands;
using Quark.Core.Requests.Identity;
using Quark.Core.Responses.Identity;
using Quark.Infrastructure;
using Quark.Infrastructure.Models.Identity;
using Xunit;

namespace Quark.Tests;

public class MappingExtensionsTests
{
    [Fact]
    public void ToPatron_copies_command_fields_and_preserves_the_birth_date_default()
    {
        var dateOfBirth = new DateTime(1990, 4, 5);
        var issued = new DateTime(2024, 2, 3);
        var command = new AddEditPatronCommand
        {
            Id = Guid.NewGuid(),
            RegisterId = "P-17",
            FirstName = "Ari",
            LastName = "Rivera",
            Address = "1 Main St",
            DateOfBirth = dateOfBirth,
            Email = "ari@example.test",
            Mobile = "555-0101",
            Issued = issued,
            MultipleCheckoutLimit = 4
        };

        var result = command.ToPatron();

        Assert.Equal(command.Id, result.Id);
        Assert.Equal(command.RegisterId, result.RegisterId);
        Assert.Equal(command.FirstName, result.FirstName);
        Assert.Equal(command.LastName, result.LastName);
        Assert.Equal(command.Address, result.Address);
        Assert.Equal(dateOfBirth, result.DateOfBirth);
        Assert.Equal(command.Email, result.Email);
        Assert.Equal(command.Mobile, result.Mobile);
        Assert.Equal(issued, result.Issued);
        Assert.Equal(command.MultipleCheckoutLimit, result.MultipleCheckoutLimit);
    }

    [Fact]
    public void ToPatron_uses_minimum_values_for_null_dates()
    {
        var result = new AddEditPatronCommand().ToPatron();

        Assert.Equal(DateTime.MinValue, result.DateOfBirth);
        Assert.Equal(DateTime.MinValue, result.Issued);
    }

    [Fact]
    public void ToPatronResponse_copies_domain_fields_and_leaves_query_counts_at_default()
    {
        var source = new Patron
        {
            Id = Guid.NewGuid(),
            RegisterId = "P-18",
            FirstName = "Kai",
            LastName = "Stone",
            Address = "2 Main St",
            DateOfBirth = new DateTime(1987, 7, 8),
            Email = "kai@example.test",
            Mobile = "555-0102",
            CurrentFees = 12.5m,
            Issued = new DateTime(2023, 1, 2),
            MultipleCheckoutLimit = 3
        };

        var result = source.ToPatronResponse();

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.RegisterId, result.RegisterId);
        Assert.Equal(source.FirstName, result.FirstName);
        Assert.Equal(source.LastName, result.LastName);
        Assert.Equal("Kai Stone", result.Name);
        Assert.Equal(source.Address, result.Address);
        Assert.Equal(source.DateOfBirth, result.DateOfBirth);
        Assert.Equal(source.Email, result.Email);
        Assert.Equal(source.Mobile, result.Mobile);
        Assert.Equal(source.CurrentFees, result.CurrentFees);
        Assert.Equal(source.Issued, result.Issued);
        Assert.Equal(source.MultipleCheckoutLimit, result.MultipleCheckoutLimit);
        Assert.Equal(0, result.CheckoutsCount);
        Assert.Equal(0, result.CheckoutsPending);
    }

    [Fact]
    public void ToCheckout_copies_ids_and_dates_and_defaults_null_dates()
    {
        var command = new AddCheckoutCommand
        {
            Id = Guid.NewGuid(),
            BookHeaderId = Guid.NewGuid(),
            PatronId = Guid.NewGuid(),
            CheckedOutSince = null,
            ExpectedCheckInDate = new DateTime(2025, 6, 7)
        };

        var result = command.ToCheckout();

        Assert.Equal(command.Id, result.Id);
        Assert.Equal(command.BookHeaderId, result.BookHeaderId);
        Assert.Equal(command.PatronId, result.PatronId);
        Assert.Equal(DateTime.MinValue, result.CheckedOutSince);
        Assert.Equal(command.ExpectedCheckInDate, result.ExpectedCheckInDate);
    }

    [Fact]
    public void ToBookHeaderResponses_copies_fields_and_maps_null_collections_to_empty()
    {
        var header = new BookHeader
        {
            Id = Guid.NewGuid(),
            Barcode = "B-19",
            Condition = "Good",
            BookId = Guid.NewGuid()
        };

        var result = new[] { header }.ToBookHeaderResponses();

        var mapped = Assert.Single(result);
        Assert.Equal(header.Id, mapped.Id);
        Assert.Equal(header.Barcode, mapped.Barcode);
        Assert.Equal(header.Condition, mapped.Condition);
        Assert.Equal(header.BookId, mapped.BookId);
        Assert.Empty(((IEnumerable<BookHeader>)null).ToBookHeaderResponses());
    }

    [Fact]
    public void ToPermissionRequest_maps_claim_fields_and_null_claim_collections_to_empty()
    {
        var claim = new RoleClaimResponse
        {
            Id = 23,
            RoleId = "role-1",
            Type = "permission",
            Value = "books.view",
            Description = "View books",
            Group = "Books",
            Selected = true
        };
        var source = new PermissionResponse
        {
            RoleId = "role-1",
            RoleName = "Librarian",
            RoleClaims = new List<RoleClaimResponse> { claim }
        };

        var result = source.ToPermissionRequest();

        Assert.Equal(source.RoleId, result.RoleId);
        var mappedClaim = Assert.Single(result.RoleClaims);
        Assert.Equal(claim.Id, mappedClaim.Id);
        Assert.Equal(claim.RoleId, mappedClaim.RoleId);
        Assert.Equal(claim.Type, mappedClaim.Type);
        Assert.Equal(claim.Value, mappedClaim.Value);
        Assert.Equal(claim.Description, mappedClaim.Description);
        Assert.Equal(claim.Group, mappedClaim.Group);
        Assert.Equal(claim.Selected, mappedClaim.Selected);
        Assert.Empty(new PermissionResponse { RoleClaims = null }.ToPermissionRequest().RoleClaims);
    }

    [Fact]
    public void ToRoleClaimResponse_maps_identity_claim_names_to_response_names()
    {
        var source = new ApplicationRoleClaim
        {
            Id = 31,
            RoleId = "role-2",
            ClaimType = "permission",
            ClaimValue = "patrons.edit",
            Description = "Edit patrons",
            Group = "Patrons"
        };

        var result = source.ToRoleClaimResponse();

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.RoleId, result.RoleId);
        Assert.Equal(source.ClaimType, result.Type);
        Assert.Equal(source.ClaimValue, result.Value);
        Assert.Equal(source.Description, result.Description);
        Assert.Equal(source.Group, result.Group);
        Assert.False(result.Selected);
    }

    [Fact]
    public void ToRoleResponse_copies_role_fields()
    {
        var source = new ApplicationRole
        {
            Id = "role-4",
            Name = "Archivist",
            Description = "Manage archives"
        };

        var result = source.ToRoleResponse();

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.Name, result.Name);
        Assert.Equal(source.Description, result.Description);
    }

    [Fact]
    public void ToApplicationRoleClaim_maps_request_claim_names_to_identity_names()
    {
        var source = new RoleClaimRequest
        {
            Id = 32,
            RoleId = "role-3",
            Type = "permission",
            Value = "patrons.view",
            Description = "View patrons",
            Group = "Patrons",
            Selected = true
        };

        var result = source.ToApplicationRoleClaim();

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.RoleId, result.RoleId);
        Assert.Equal(source.Type, result.ClaimType);
        Assert.Equal(source.Value, result.ClaimValue);
        Assert.Equal(source.Description, result.Description);
        Assert.Equal(source.Group, result.Group);
    }

    [Fact]
    public void ToUserResponse_copies_public_user_fields()
    {
        var source = new ApplicationUser
        {
            Id = "user-1",
            UserName = "reader",
            FullName = "Rae Reader",
            Email = "rae@example.test",
            IsActive = false,
            EmailConfirmed = true,
            PhoneNumber = "555-0103",
            ProfilePictureDataUrl = "data:image/png;base64,abc"
        };

        var result = source.ToUserResponse();

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.UserName, result.UserName);
        Assert.Equal(source.FullName, result.FullName);
        Assert.Equal(source.Email, result.Email);
        Assert.Equal(source.IsActive, result.IsActive);
        Assert.Equal(source.EmailConfirmed, result.EmailConfirmed);
        Assert.Equal(source.PhoneNumber, result.PhoneNumber);
        Assert.Equal(source.ProfilePictureDataUrl, result.ProfilePictureDataUrl);
    }

    [Fact]
    public void Collection_mappings_preserve_null_sources_and_null_items()
    {
        var headers = new BookHeader[] { null }.ToBookHeaderResponses();
        var roles = new ApplicationRole[] { null }.ToRoleResponses();
        var claims = new ApplicationRoleClaim[] { null }.ToRoleClaimResponses();
        var users = new ApplicationUser[] { null }.ToUserResponses();

        Assert.Null(Assert.Single(headers));
        Assert.Null(Assert.Single(roles));
        Assert.Null(Assert.Single(claims));
        Assert.Null(Assert.Single(users));
        Assert.Empty(((IEnumerable<ApplicationRole>)null).ToRoleResponses());
        Assert.Empty(((IEnumerable<ApplicationRoleClaim>)null).ToRoleClaimResponses());
        Assert.Empty(((IEnumerable<ApplicationUser>)null).ToUserResponses());
    }

    [Fact]
    public void Scalar_mapping_methods_return_null_for_null_sources()
    {
        Assert.Null(((AddEditPatronCommand)null).ToPatron());
        Assert.Null(((Patron)null).ToPatronResponse());
        Assert.Null(((AddCheckoutCommand)null).ToCheckout());
        Assert.Null(((PermissionResponse)null).ToPermissionRequest());
        Assert.Null(((ApplicationRole)null).ToRoleResponse());
        Assert.Null(((ApplicationRoleClaim)null).ToRoleClaimResponse());
        Assert.Null(((RoleClaimRequest)null).ToApplicationRoleClaim());
        Assert.Null(((ApplicationUser)null).ToUserResponse());
    }
}
