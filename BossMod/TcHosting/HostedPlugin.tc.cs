// porting-note(api13): TC-only file, NOT from upstream; see Mediator.tc.cs
using Autofac;
using DalaMock.Host.Mediator;
using DalaMock.Shared.Interfaces;
using Dalamud.Game;
using Dalamud.Interface;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace DalaMock.Host.Hosting;

public sealed class HostedPluginOptions
{
    public bool UseMediatorService { get; init; }
}

// API13 has only the synchronous IDalamudPlugin, so the container is built and every IHostedService started inside the
// constructor, and stopped (in reverse) inside Dispose. Both run on whatever thread Dalamud calls us from.
//
// It must not implement IDalamudPlugin: Dalamud starts the first type in the assembly that does, abstract or not. Upstream's
// base class sits in another dll; here it would be picked instead of Plugin, and the plugin would fail to load.
public abstract class HostedPlugin : IDisposable
{
    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(5);

    private readonly IPluginLog _log;
    private readonly IContainer _container;
    private readonly List<IHostedService> _started = [];
    private bool _disposed;

    protected HostedPlugin(IDalamudPluginInterface dalamud)
    { TcMenu.Init(dalamud);
        var services = dalamud.Create<DalamudServices>() ?? throw new InvalidOperationException("Dalamud services are unavailable");
        _log = services.Log;

        var builder = new ContainerBuilder();
        builder.RegisterInstance(dalamud).As<IDalamudPluginInterface>().ExternallyOwned();
        builder.RegisterInstance(dalamud.UiBuilder).As<IUiBuilder>().ExternallyOwned();
        services.Register(builder);
        builder.RegisterGeneric(typeof(PluginLogger<>)).As(typeof(ILogger<>)).SingleInstance();
        builder.RegisterType<WindowSystemFactory>().As<IWindowSystemFactory>().SingleInstance();
        builder.RegisterType<FileDialogManager>().As<IFileDialogManager>().SingleInstance();
        if (ConfigureOptions().UseMediatorService)
            builder.RegisterType<MediatorService>().AsSelf().SingleInstance();

        var extra = new ServiceCollection();
        ConfigureServices(extra);
        if (extra.Count > 0)
            throw new NotSupportedException("IServiceCollection registrations are not bridged on api13; use ConfigureContainer");

        ConfigureContainer(builder);

        _container = builder.Build();
        try
        {
            foreach (var service in _container.Resolve<IEnumerable<IHostedService>>())
            {
                _started.Add(service);
                RunBlocking(() => service.StartAsync(CancellationToken.None), Timeout.InfiniteTimeSpan);
            }
        }
        catch (Exception ex)
        {
            // cleaning up a half-started container can throw too, which would hide the real cause
            _log.Error(ex, "Startup failed");
            try
            {
                Dispose();
            }
            catch (Exception cleanup)
            {
                _log.Error(cleanup, "Cleanup after failed startup also failed");
            }
            throw;
        }
    }

    public abstract HostedPluginOptions ConfigureOptions();
    public abstract void ConfigureContainer(ContainerBuilder containerBuilder);
    public abstract void ConfigureServices(IServiceCollection serviceCollection);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed || !disposing)
            return;
        _disposed = true;

        for (var i = _started.Count - 1; i >= 0; --i)
        {
            var service = _started[i];
            try
            {
                if (!RunBlocking(() => service.StopAsync(CancellationToken.None), StopTimeout))
                    _log.Warning($"{service.GetType().Name} did not stop within {StopTimeout.TotalSeconds:f0}s");
            }
            catch (Exception ex)
            {
                _log.Error(ex, $"{service.GetType().Name} failed to stop");
            }
        }
        _started.Clear();
        _container.Dispose();
    }

    // Runs the synchronous part inline on this thread. The default scheduler and a null synchronization context make any
    // continuation resume on the thread pool; otherwise blocking here on the framework thread would deadlock a service
    // that awaits with ConfigureAwait(true).
    private static bool RunBlocking(Func<Task> action, TimeSpan timeout)
    {
        var context = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(null);
        try
        {
            var outer = new Task<Task>(action);
            outer.RunSynchronously(TaskScheduler.Default);
            var task = outer.GetAwaiter().GetResult();
            if (Task.WaitAny([task], timeout) < 0)
                return false;
            task.GetAwaiter().GetResult();
            return true;
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(context);
        }
    }

    private sealed class DalamudServices
    {
#pragma warning disable CS8618
        [PluginService] public IPluginLog Log { get; private set; }
        [PluginService] public IChatGui ChatGui { get; private set; }
        [PluginService] public IClientState ClientState { get; private set; }
        [PluginService] public ICommandManager CommandManager { get; private set; }
        [PluginService] public ICondition Condition { get; private set; }
        [PluginService] public IDataManager DataManager { get; private set; }
        [PluginService] public IDtrBar DtrBar { get; private set; }
        [PluginService] public IFramework Framework { get; private set; }
        [PluginService] public IGameConfig GameConfig { get; private set; }
        [PluginService] public IGameGui GameGui { get; private set; }
        [PluginService] public IGameInteropProvider GameInterop { get; private set; }
        [PluginService] public IKeyState KeyState { get; private set; }
        [PluginService] public INotificationManager Notifications { get; private set; }
        [PluginService] public IObjectTable ObjectTable { get; private set; }
        [PluginService] public IPlayerState PlayerState { get; private set; }
        [PluginService] public ISigScanner SigScanner { get; private set; }
        [PluginService] public ITargetManager TargetManager { get; private set; }
        [PluginService] public ITextureProvider TextureProvider { get; private set; }
        [PluginService] public IUnlockState UnlockState { get; private set; }
#pragma warning restore CS8618

        public void Register(ContainerBuilder builder)
        {
            void add<T>(T service) where T : class => builder.RegisterInstance(service).As<T>().ExternallyOwned();

            add(Log);
            add(ChatGui);
            add(ClientState);
            add(CommandManager);
            add(Condition);
            add(DataManager);
            add(DtrBar);
            add(Framework);
            add(GameConfig);
            add(GameGui);
            add(GameInterop);
            add(KeyState);
            add(Notifications);
            add(ObjectTable);
            add(PlayerState);
            add(SigScanner);
            add(TargetManager);
            add(TextureProvider);
            add(UnlockState);
        }
    }

    private sealed class PluginLogger<T>(IPluginLog log) : ILogger<T>
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            // IPluginLog takes a Serilog template: escape braces so they are not parsed as placeholders
            var message = $"[{typeof(T).Name}] {formatter(state, exception)}".Replace("{", "{{", StringComparison.Ordinal).Replace("}", "}}", StringComparison.Ordinal);
            switch (logLevel)
            {
                case LogLevel.Trace: log.Verbose(exception, message); break;
                case LogLevel.Debug: log.Debug(exception, message); break;
                case LogLevel.Information: log.Information(exception, message); break;
                case LogLevel.Warning: log.Warning(exception, message); break;
                case LogLevel.Error: log.Error(exception, message); break;
                case LogLevel.Critical: log.Fatal(exception, message); break;
            }
        }
    }
}
