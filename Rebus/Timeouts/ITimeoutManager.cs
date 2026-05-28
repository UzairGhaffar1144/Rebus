using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rebus.Timeouts;

/// <summary>
/// Abstraction for a mechanism that is capable of storing deferred messages until the time where it's appropriate for it to be delivered.
/// </summary>
public interface ITimeoutManager
{
    /// <summary>
    /// Stores the message with the given headers and body data, delaying it until the specified <paramref name="approximateDueTime"/>
    /// </summary>
    Task Defer(DateTimeOffset approximateDueTime, Dictionary<string, string> headers, byte[] body);

    /// <summary>
    /// Gets due messages as of now, given the approximate due time that they were stored with when <see cref="Defer"/> was called
    /// </summary>
    Task<DueMessagesResult> GetDueMessages();
}

/// <summary>
/// Optional extension of <see cref="ITimeoutManager"/> for storage backends that support
/// returning a bounded number of due messages per polling cycle.
/// <para>
/// When implemented by the configured <see cref="ITimeoutManager"/>, the
/// <c>HandleDeferredMessagesStep</c> background task will call this overload each tick
/// and process at most <see cref="Options.DueMessagesBatchSize"/> messages, handling
/// large deferred-message backlogs gracefully
/// </para>
/// <para>
/// Storage backends that do not implement this interface fall back to the original
/// <see cref="ITimeoutManager.GetDueMessages"/> call, preserving full backward compatibility.
/// </para>
/// </summary>
public interface ITimeoutManagerWithBatching : ITimeoutManager
{
    /// <summary>
    /// Gets up to <paramref name="maxCount"/> messages that are due as of now, ordered by
    /// ascending due time so that the oldest messages are dispatched first.
    /// Each returned <see cref="DueMessage"/> must have
    /// <see cref="DueMessage.MarkAsCompleted"/> called after it has been successfully
    /// forwarded to the transport.
    /// </summary>
    /// <param name="maxCount">Maximum number of due messages to return in this call.</param>
    Task<IReadOnlyList<DueMessage>> GetDueMessages(int maxCount);
}