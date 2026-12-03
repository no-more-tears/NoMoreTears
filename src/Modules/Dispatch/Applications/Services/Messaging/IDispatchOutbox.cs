namespace NoMoreTears.Modules.Dispatch.Applications.Services.Messaging;

/// <summary>
///     Marker of the Dispatch module for <c>IEventPublisher&lt;T&gt;</c>: events are published through the transactional
///     outbox of the Dispatch DbContext, so they are committed together with the Dispatch data.
/// </summary>
public interface IDispatchOutbox;