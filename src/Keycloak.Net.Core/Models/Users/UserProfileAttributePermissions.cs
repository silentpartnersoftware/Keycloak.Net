namespace Keycloak.Net.Models.Users;

public class UserProfileAttributePermissions
{
	[JsonPropertyName("view")]
	public IEnumerable<string>? View { get; set; }

	[JsonPropertyName("edit")]
	public IEnumerable<string>? Edit { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
