namespace Keycloak.Net.Models.Users;

public class UserProfileAttributeSelector
{
	[JsonPropertyName("scopes")]
	public IEnumerable<string>? Scopes { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
