using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EndpointGetActivity>))]
public sealed class EndpointGetActivity : OpenStringEnum<EndpointGetActivity>
{
    private EndpointGetActivity(string value) : base(value)
    {
    }

    public static readonly EndpointGetActivity Scrape = new("scrape");

    public static readonly EndpointGetActivity Crawl = new("crawl");

    public static readonly EndpointGetActivity BatchScrape = new("batch_scrape");

    public static readonly EndpointGetActivity Search = new("search");

    public static readonly EndpointGetActivity Extract = new("extract");

    public static readonly EndpointGetActivity Llmstxt = new("llmstxt");

    public static readonly EndpointGetActivity DeepResearch = new("deep_research");

    public static readonly EndpointGetActivity Map = new("map");

    public static readonly EndpointGetActivity Agent = new("agent");

    public static readonly EndpointGetActivity Browser = new("browser");

    public static readonly EndpointGetActivity Interact = new("interact");

    public TResult Match<TResult>(Func<TResult> onScrape,
        Func<TResult> onCrawl,
        Func<TResult> onBatchScrape,
        Func<TResult> onSearch,
        Func<TResult> onExtract,
        Func<TResult> onLlmstxt,
        Func<TResult> onDeepResearch,
        Func<TResult> onMap,
        Func<TResult> onAgent,
        Func<TResult> onBrowser,
        Func<TResult> onInteract,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scrape => onScrape(),
            _ when this == Crawl => onCrawl(),
            _ when this == BatchScrape => onBatchScrape(),
            _ when this == Search => onSearch(),
            _ when this == Extract => onExtract(),
            _ when this == Llmstxt => onLlmstxt(),
            _ when this == DeepResearch => onDeepResearch(),
            _ when this == Map => onMap(),
            _ when this == Agent => onAgent(),
            _ when this == Browser => onBrowser(),
            _ when this == Interact => onInteract(),
            _ => otherwise(Value)
        };

    public void Match(Action onScrape,
        Action onCrawl,
        Action onBatchScrape,
        Action onSearch,
        Action onExtract,
        Action onLlmstxt,
        Action onDeepResearch,
        Action onMap,
        Action onAgent,
        Action onBrowser,
        Action onInteract,
        Action<string> otherwise)
    {
        if (this == Scrape) onScrape();
        else if (this == Crawl) onCrawl();
        else if (this == BatchScrape) onBatchScrape();
        else if (this == Search) onSearch();
        else if (this == Extract) onExtract();
        else if (this == Llmstxt) onLlmstxt();
        else if (this == DeepResearch) onDeepResearch();
        else if (this == Map) onMap();
        else if (this == Agent) onAgent();
        else if (this == Browser) onBrowser();
        else if (this == Interact) onInteract();
        else otherwise(Value);
    }
}
