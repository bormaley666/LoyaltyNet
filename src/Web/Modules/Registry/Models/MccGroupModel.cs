using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LoyaltyNet.Web.Modules.Registry.Models;

/// <summary>
/// Категория
/// </summary>
internal sealed class MccGroupModel
{
    /// <summary>
    /// Идентификатор категории
    /// </summary>
    [Required]
    [JsonPropertyName("code")]
    public int Code { get; set; }

    /// <summary>
    /// Наименование категории
    /// </summary>
    [Required]
    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;

    /// <summary>
    /// Описание категории
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Список MCC
    /// </summary>
    [Required]
    [JsonPropertyName("mcc")]
    public IList<MccModel> Mcc { get; set; } = default!;
}
