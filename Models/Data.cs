using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FirecrawlApi.Models;

public record Data
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// HTML version of the content on page if <c>html</c> is in <c>formats</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public string? Html { get; init; }

    /// <summary>
    /// Raw HTML content of the page if <c>rawHtml</c> is in <c>formats</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rawHtml")]
    public string? RawHtml { get; init; }

    /// <summary>
    /// Screenshot of the page if <c>screenshot</c> is in <c>formats</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenshot")]
    public string? Screenshot { get; init; }

    /// <summary>
    /// List of links on the page if <c>links</c> is in <c>formats</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public IReadOnlyList<string>? Links { get; init; }

    /// <summary>
    /// Results of the actions specified in the <c>actions</c> parameter. Only present if the <c>actions</c> parameter was provided in the request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public Actions? Actions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public Metadata? Metadata { get; init; }

    /// <summary>
    /// Displayed when using LLM Extraction. Extracted data from the page following the schema defined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("llm_extraction")]
    public object? LlmExtraction { get; init; }

    /// <summary>
    /// Can be displayed when using LLM Extraction. Warning message will let you know any issues with the extraction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warning")]
    public string? Warning { get; init; }

    /// <summary>
    /// Change tracking information if <c>changeTracking</c> is in <c>formats</c>. Only present when the <c>changeTracking</c> format is requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changeTracking")]
    public ChangeTracking? ChangeTracking { get; init; }

    /// <summary>
    /// Brand identity information derived from executing on-page javascript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branding")]
    public Branding? Branding { get; init; }
}
