namespace NoMoreTears.Modules.Trust.Domain.Enums;

/// <summary>
///     How an acceptance of a request ended.
/// </summary>
public enum RequestOutcome
{
    /// <summary>
    ///     The request was completed.
    /// </summary>
    Completed,

    /// <summary>
    ///     The client reported a no-show of the master.
    /// </summary>
    NoShow,

    /// <summary>
    ///     The master refused the accepted request.
    /// </summary>
    RefusedByMaster,

    /// <summary>
    ///     The client cancelled the request after the acceptance.
    /// </summary>
    CancelledByClient
}