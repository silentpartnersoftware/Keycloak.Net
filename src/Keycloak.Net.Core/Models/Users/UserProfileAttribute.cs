namespace Keycloak.Net.Models.Users;

public class UserProfileAttribute
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("displayName")]
	public string? DisplayName { get; set; }

	[JsonPropertyName("validations")]
	public IDictionary<string, IDictionary<string, object>>? Validations { get; set; }

	[JsonPropertyName("annotations")]
	public IDictionary<string, object>? Annotations { get; set; }

	[JsonPropertyName("required")]
	public UserProfileAttributeRequired? Required { get; set; }

	[JsonPropertyName("permissions")]
	public UserProfileAttributePermissions? Permissions { get; set; }

	[JsonPropertyName("selector")]
	public UserProfileAttributeSelector? Selector { get; set; }

	[JsonPropertyName("group")]
	public string? Group { get; set; }

	[JsonPropertyName("multivalued")]
	public bool? Multivalued { get; set; }

	[JsonExtensionData]
	public IDictionary<string, object>? AdditionalProperties { get; set; }
}
