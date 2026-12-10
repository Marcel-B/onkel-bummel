using OnkelBummel.Api.Data;

namespace OnkelBummel.Api.Auth;

/// <summary>
/// Manages publish and read tokens and the access key from the command line, e.g.
/// <c>docker compose exec onkel-bummel dotnet OnkelBummel.Api.dll --create-token grafana alarme</c>
/// or with <c>--read</c> a key that only reads messages.
/// </summary>
public static class TokenCommands
{
    public const string Create = "--create-token";
    public const string List = "--list-tokens";
    public const string Delete = "--delete-token";
    public const string NewAccessKey = "--new-access-key";

    private const string Usage = """
        Aufruf:
          --create-token <name> [topics] [--read]   Token anlegen; topics kommagetrennt, * für alle;
                                                    --read erzeugt einen reinen Lese-Token (obr_…),
                                                    dann sind keine topics nötig
          --list-tokens                            Tokens anzeigen
          --delete-token <id>                      Token löschen
          --new-access-key                        neuer Zugangsschlüssel (nur ohne Identity-Server), meldet alle Browser ab
        """;

    public static bool IsCommand(string[] args) => args is [Create or List or Delete or NewAccessKey, ..];

    public static async Task<int> RunAsync(string[] args, IServiceProvider services, TextWriter output, TextWriter error)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OnkelBummelDbContext>();
        var time = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        // --read may follow the positional arguments; it switches the new key to read-only.
        var kind = args.Contains("--read") ? TokenKind.Read : TokenKind.Publish;
        var positional = args.Where(a => a != "--read").ToArray();

        switch (positional)
        {
            case [Create, var name, var topicList] when kind == TokenKind.Publish:
            {
                var (topics, problem) = PublishTokens.Validate(name, topicList.Split(','));
                if (topics is null)
                {
                    await error.WriteLineAsync(problem);
                    return 1;
                }
                var created = await PublishTokens.CreateAsync(db, name, topics, time, CancellationToken.None);
                await output.WriteLineAsync($"Token „{created.Name}“ ({created.Id}) für {string.Join(", ", created.Topics)}:");
                await output.WriteLineAsync(created.Token);
                await output.WriteLineAsync("Er wird nur dieses eine Mal angezeigt.");
                return 0;
            }
            case [Create, var name] when kind == TokenKind.Read:
            {
                // Read keys see every topic; they carry no topic list of their own.
                var created = await PublishTokens.CreateAsync(db, name, [TopicNames.All], time, CancellationToken.None, TokenKind.Read);
                await output.WriteLineAsync($"Lese-Token „{created.Name}“ ({created.Id}) für alle Topics:");
                await output.WriteLineAsync(created.Token);
                await output.WriteLineAsync("Er wird nur dieses eine Mal angezeigt.");
                return 0;
            }
            case [List]:
                foreach (var token in await PublishTokens.ListAsync(db, CancellationToken.None))
                {
                    var used = token.LastUsedAt is { } at ? $"zuletzt {at:yyyy-MM-dd HH:mm} UTC" : "nie benutzt";
                    var scopeLabel = token.Kind == TokenKind.Read ? "read" : string.Join(", ", token.Topics);
                    await output.WriteLineAsync($"{token.Id}  {token.Name}  [{scopeLabel}]  {token.Kind.ToString().ToLowerInvariant()}  {used}");
                }
                return 0;
            case [Delete, var id]:
                if (await PublishTokens.DeleteAsync(db, id, CancellationToken.None))
                {
                    await output.WriteLineAsync($"Token {id} gelöscht.");
                    return 0;
                }
                await error.WriteLineAsync($"Token {id} gibt es nicht.");
                return 1;
            case [NewAccessKey]:
            {
                var keys = scope.ServiceProvider.GetRequiredService<AccessKeyStore>();
                if (!keys.IsActive)
                {
                    await error.WriteLineAsync("Dieser Server meldet über den Identity-Server an (Oidc:Issuer), ein Zugangsschlüssel gilt hier nicht.");
                    return 1;
                }
                await output.WriteLineAsync("Neuer Zugangsschlüssel, der alte gilt nicht mehr:");
                await output.WriteLineAsync(keys.Create());
                await output.WriteLineAsync("Er wird nur dieses eine Mal angezeigt.");
                return 0;
            }
            default:
                await error.WriteLineAsync(Usage);
                return 2;
        }
    }
}
