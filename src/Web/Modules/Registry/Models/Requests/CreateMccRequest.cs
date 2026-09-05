using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using LoyaltyNet.Web.Infrastructure.Validation;

namespace LoyaltyNet.Web.Modules.Registry.Models.Requests;

internal sealed class CreateMccRequest
{
    [Required]
    [MccCode]
    [JsonPropertyName("code")]
    public string Code { get; set; } = default!;

    [Required]
    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;
}
