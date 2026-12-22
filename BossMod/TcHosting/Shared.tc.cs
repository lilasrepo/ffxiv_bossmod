// porting-note(api13): TC-only file, NOT from upstream; see Mediator.tc.cs
using Autofac;
using Autofac.Builder;
using Dalamud.Interface.Windowing;

namespace DalaMock.Shared.Extensions
{
    public static class ContainerBuilderExtensions
    {
        public static IRegistrationBuilder<T, ConcreteReflectionActivatorData, SingleRegistrationStyle> RegisterSingletonSelf<T>(this ContainerBuilder builder) where T : notnull
            => builder.RegisterType<T>().AsSelf().SingleInstance();

        public static IRegistrationBuilder<T, ConcreteReflectionActivatorData, SingleRegistrationStyle> RegisterSingletonSelfAndInterfaces<T>(this ContainerBuilder builder) where T : notnull
            => builder.RegisterType<T>().AsSelf().AsImplementedInterfaces().SingleInstance();
    }
}

namespace DalaMock.Shared.Interfaces
{
    public interface IWindowSystem
    {
        bool HasAnyFocus { get; }
        IReadOnlyList<Window> Windows { get; }
        void AddWindow(Window window);
        void RemoveWindow(Window window);
        void Draw();
    }

    public interface IWindowSystemFactory
    {
        IWindowSystem Create(string name);
    }

    public interface IFileDialogManager
    {
        void OpenFileDialog(string title, string filters, Action<bool, List<string>> callback, int selectionCountMax, string? startPath = null, bool isModal = false);
        void OpenFolderDialog(string title, Action<bool, string> callback, string? startPath = null, bool isModal = false);
        void Draw();
    }

    internal sealed class WindowSystemFactory : IWindowSystemFactory
    {
        private sealed class NamedWindowSystem(string name) : WindowSystem(name), IWindowSystem;

        public IWindowSystem Create(string name) => new NamedWindowSystem(name);
    }

    internal sealed class FileDialogManager : Dalamud.Interface.ImGuiFileDialog.FileDialogManager, IFileDialogManager;
}
