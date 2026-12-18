namespace Keycloak.Net.Models.Users;

public class UserProfileAttributeGroup
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("displayHeader")]
	public string? DisplayHeader { get; set; }

	[JsonPropertyName("displayDescription")]
	public string? DisplayDescription { get; set; }

	[JsonPropertyName("annotations")]
	public IDictionary<string, object>? Annotations { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
