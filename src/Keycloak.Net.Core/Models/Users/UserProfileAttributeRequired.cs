namespace Keycloak.Net.Models.Users;

public class UserProfileAttributeRequired
{
	[JsonPropertyName("roles")]
	public IEnumerable<string>? Roles { get; set; }

	[JsonPropertyName("scopes")]
	public IEnumerable<string>? Scopes { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
