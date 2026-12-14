namespace AdobeCampaign.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Adobe Campaign Standard Production
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
