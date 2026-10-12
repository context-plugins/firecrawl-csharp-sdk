using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Requests.Scraping;

/// <summary>
/// The inputs of the ParseFile operation.
/// </summary>
public sealed record ParseFileRequest
{
    /// <summary>
    /// The file bytes to parse. Supported extensions: .html, .htm, .xhtml, .pdf, .docx, .doc, .docm, .odt, .ods, .odp, .rtf, .xlsx, .xls, .xlsm, .xlsb, .pptx, .ppt, .pptm, .epub, .csv.
    /// </summary>
    public required BinaryContent File { get; init; }

    /// <summary>
    /// Optional parse options sent as JSON in the multipart <c>options</c> field.
    /// </summary>
    public ParseOptions? Options { get; init; }
}
