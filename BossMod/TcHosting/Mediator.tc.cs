// porting-note(api13): TC-only file, NOT from upstream.
//
// Upstream BossMod composes itself with the DalaMock.Host / DalaMock.Shared NuGets, which are net10-only and carry no
// licence, so they can be neither referenced nor vendored here. TcHosting/ is an independent implementation of just the
// surface BossMod uses, under the same namespaces, so upstream's own files compile unmodified:
//   Mediator.tc.cs     DalaMock.Host.Mediator
//   HostedPlugin.tc.cs DalaMock.Host.Hosting
//   Shared.tc.cs       DalaMock.Shared.Extensions / DalaMock.Shared.Interfaces
using Dalamud.Plugin.Services;
using Microsoft.Extensions.Logging;

namespace DalaMock.Host.Mediator;

public abstract record MessageBase;

public interface IMediatorSubscriber
{
    MediatorService MediatorService { get; }
}

// Handlers run synchronously when published from the framework thread (UI, slash commands), otherwise on its next tick.
public sealed class MediatorService(IPluginLog log, IFramework framework)
{
    private readonly System.Threading.Lock _lock = new();
    private readonly List<(IMediatorSubscriber Owner, Type Message, Action<MessageBase> Handler)> _subscriptions = [];

    public void Subscribe<T>(IMediatorSubscriber subscriber, Action<T> handler) where T : MessageBase
    {
        lock (_lock)
            _subscriptions.Add((subscriber, typeof(T), m => handler((T)m)));
    }

    public void UnsubscribeAll(IMediatorSubscriber subscriber)
    {
        lock (_lock)
            _subscriptions.RemoveAll(s => ReferenceEquals(s.Owner, subscriber));
    }

    public void Publish<T>(T message) where T : MessageBase
    {
        if (framework.IsInFrameworkUpdateThread)
            Dispatch(message);
        else
            _ = framework.RunOnFrameworkThread(() => Dispatch(message));
    }

    private void Dispatch(MessageBase message)
    {
        List<Action<MessageBase>> handlers;
        lock (_lock)
            handlers = [.. _subscriptions.Where(s => s.Message == message.GetType()).Select(s => s.Handler)];

        foreach (var handler in handlers)
        {
            try
            {
                handler(message);
            }
            catch (Exception ex)
            {
                log.Error(ex, $"Handler for {message.GetType().Name} failed");
            }
        }
    }
}

public abstract class DisposableMediatorSubscriberBase(ILogger<DisposableMediatorSubscriberBase> logger, MediatorService mediatorService) : IMediatorSubscriber, IDisposable
{
    protected ILogger<DisposableMediatorSubscriberBase> Logger { get; } = logger;
    public MediatorService MediatorService { get; } = mediatorService;

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
            MediatorService.UnsubscribeAll(this);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
