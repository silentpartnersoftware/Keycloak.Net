using Keycloak.Net.Models.Users;

namespace Keycloak.Net;

public partial class KeycloakClient
{
    /// <summary>Gets the realm's user-profile configuration, including provider-specific settings.</summary>
    public async Task<UserProfileConfiguration> GetUserProfileAsync(string realm, CancellationToken cancellationToken = default) =>
        await GetBaseUrl(realm).AppendPathSegment($"/admin/realms/{realm}/users/profile")
            .GetJsonAsync<UserProfileConfiguration>(cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>Replaces the realm's user-profile configuration. Preserve existing settings when updating it.</summary>
    public async Task<bool> UpdateUserProfileAsync(string realm, UserProfileConfiguration configuration, CancellationToken cancellationToken = default) =>
        (await GetBaseUrl(realm).AppendPathSegment($"/admin/realms/{realm}/users/profile")
            .PutJsonAsync(configuration, cancellationToken: cancellationToken).ConfigureAwait(false))
        .ResponseMessage.IsSuccessStatusCode;
}
