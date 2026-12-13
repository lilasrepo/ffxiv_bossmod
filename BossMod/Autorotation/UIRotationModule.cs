using Dalamud.Interface.Utility.Raii;
using Dalamud.Utility;
using Dalamud.Bindings.ImGui;

namespace BossMod.Autorotation;

public sealed class UIRotationModule
{
    public static void DescribeModule(Type type, RotationModuleDefinition definition)
    {
        ImGui.TextUnformatted(definition.DisplayName);
        ImGui.TextUnformatted(definition.Description);
        ImGui.TextUnformatted(TcLoc.T($"L{definition.MinLevel}-{definition.MaxLevel} {string.Join(" ", definition.Classes.SetBits().Select(b => (Class)b))}"));
        ImGui.TextUnformatted(TcLoc.T($"Author/contributors: {definition.Author}"));
        ImGui.TextUnformatted(TcLoc.T($"Quality: {(int)definition.Quality}/{(int)RotationModuleQuality.Count - 1} {definition.Quality.GetAttribute<PropertyDisplayAttribute>()?.Label ?? ""}"));
        using (ImRaii.Disabled())
        {
            ImGui.TextUnformatted(TcLoc.T($"Class: {type.FullName}"));
            ImGui.TextUnformatted(TcLoc.T($"Order group: {definition.Order}"));
        }
    }
}
