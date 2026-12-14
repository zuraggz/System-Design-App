namespace SystemSim.Core.Model;

/// <summary>
/// The list of every component type. Adding a new type to the app means adding
/// a value to <see cref="ComponentType"/>, one entry here, and its icon in
/// SystemSim.App/Assets/Icons.axaml.
/// </summary>
public static class Catalog
{
    // Listed in sidebar order.
    public static IReadOnlyList<CatalogEntry> All { get; } =
    [
        new(ComponentType.Client, "Client", ComponentCategory.Clients,
            "A user's browser or mobile app. It sends requests into your system."),

        new(ComponentType.Dns, "DNS", ComponentCategory.Edge,
            "Turns a name like api.example.com into the address of your entry point."),
        new(ComponentType.Cdn, "CDN", ComponentCategory.Edge,
            "Serves static files (images, scripts) from servers close to the user."),
        new(ComponentType.LoadBalancer, "Load Balancer", ComponentCategory.Edge,
            "Spreads incoming requests across several servers."),
        new(ComponentType.ApiGateway, "API Gateway", ComponentCategory.Edge,
            "Single entry point for your APIs: routes each request to the right service."),

        new(ComponentType.Server, "Server", ComponentCategory.Services,
            "Runs your application code and handles requests."),
        new(ComponentType.AuthService, "Auth Service", ComponentCategory.Services,
            "Checks who the user is (login, tokens) before a request goes further."),
        new(ComponentType.RateLimiter, "Rate Limiter", ComponentCategory.Services,
            "Rejects clients that send too many requests in a short time."),
        new(ComponentType.NotificationService, "Notification Service", ComponentCategory.Services,
            "Sends emails, push notifications or text messages."),
        new(ComponentType.ExternalApi, "External API", ComponentCategory.Services,
            "A third-party service you call, e.g. payments or maps."),

        new(ComponentType.Cache, "Cache", ComponentCategory.Data,
            "Fast in-memory store (e.g. Redis) for data that is read often."),
        new(ComponentType.SqlDatabase, "SQL Database", ComponentCategory.Data,
            "Relational database with tables and joins (e.g. PostgreSQL, MySQL)."),
        new(ComponentType.NoSqlDatabase, "NoSQL Database", ComponentCategory.Data,
            "Non-relational store for flexible or very large data (e.g. MongoDB, Cassandra)."),
        new(ComponentType.ObjectStorage, "Object Storage", ComponentCategory.Data,
            "Stores files such as images and videos (e.g. Amazon S3)."),
        new(ComponentType.SearchIndex, "Search Index", ComponentCategory.Data,
            "Full-text search over your data (e.g. Elasticsearch)."),
    ];

    // Must come after All: static fields are initialized top to bottom.
    private static readonly Dictionary<ComponentType, CatalogEntry> ByType = All.ToDictionary(entry => entry.Type);

    public static IReadOnlyList<CatalogGroup> Groups { get; } =
        All.GroupBy(entry => entry.Category)
           .OrderBy(group => group.Key)
           .Select(group => new CatalogGroup(group.Key, group.ToList()))
           .ToList();

    public static CatalogEntry Get(ComponentType type) => ByType[type];

    /// <summary>
    /// The first Server is called "Server", the next ones "Server 2", "Server 3"...
    /// A freed-up number (after a delete) is reused, so names stay short.
    /// </summary>
    public static string NewComponentName(ComponentType type, IEnumerable<string> existingNames)
    {
        var label = Get(type).Label;
        var taken = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (!taken.Contains(label))
        {
            return label;
        }

        for (var number = 2; ; number++)
        {
            var candidate = $"{label} {number}";
            if (!taken.Contains(candidate))
            {
                return candidate;
            }
        }
    }
}
