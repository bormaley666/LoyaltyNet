using System.Text.Json.Serialization;

namespace LoyaltyNet.Web.Modules.Registry.Models;

/// <summary>
/// Параметры фильтрации MCC
/// </summary>
internal sealed class MccFilterModel
{
    /// <summary>
    /// MCC или наименование
    /// </summary>
    [JsonPropertyName("query")]
    public string? Query { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("withCategory")]
    public bool? WithCategory { get; set; }
}
