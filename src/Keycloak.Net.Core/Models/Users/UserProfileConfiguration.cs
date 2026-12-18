namespace Keycloak.Net.Models.Users;

public class UserProfileConfiguration
{
	[JsonPropertyName("attributes")]
	public IEnumerable<UserProfileAttribute>? Attributes { get; set; }

	[JsonPropertyName("groups")]
	public IEnumerable<UserProfileAttributeGroup>? Groups { get; set; }

	[JsonPropertyName("unmanagedAttributePolicy")]
	public string? UnmanagedAttributePolicy { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
