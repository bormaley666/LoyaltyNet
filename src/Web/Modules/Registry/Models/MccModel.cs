using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LoyaltyNet.Web.Modules.Registry.Models;

/// <summary>
/// MCC
/// </summary>
internal sealed class MccModel
{
    /// <summary>
    /// MCC-код
    /// </summary>
    [Required]
    [JsonPropertyName("code")]
    public string Code { get; set; } = default!;

    /// <summary>
    /// Наименование MCC
    /// </summary>
    [Required]
    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;
}
