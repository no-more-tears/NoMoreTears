namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Registration;

/// <summary>
///     Configures the HTTP pipeline of the SignalR host.
/// </summary>
public static class HostPipelineRegistrar
{
    extension(WebApplication application)
    {
        public WebApplication UseSignalRHostPipeline()
        {
            application
                .UseCors(HostRegistrar.CorsPolicyName)
                .UseAuthentication()
                .UseAuthorization();

            application.MapHealthChecks("/health");
            // The session is checked only when the connection is authenticated, so a connection must not outlive
            // its access token: the client reconnects with a fresh token, and a revoked session cannot reconnect.
            application.MapHub<Hubs.NotificationsHub>(
                Contracts.Constants.NotificationHub.Route,
                hub => hub.CloseOnAuthenticationExpiration = true);

            return application;
        }
    }
}