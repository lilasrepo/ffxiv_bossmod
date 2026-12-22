// porting-note(api13): TC-only file, NOT from upstream sourpuh/ffxiv_pictomancy (vendored at 70611d1 = 1.0.10).
//
// Upstream's PctOverlayNode/TextureImageNode implement AutoDraw.NativeOverlay on top of the KamiToolKit NuGet, which is
// net10-only. That output is opt-in (PctOptions.EnableKtkOutput, default false) and BossMod never opts in, so the two
// files are dropped and this inert node keeps PctDrawList's signature; NativeOverlay falls back to ImGuiOverlay, which is
// upstream's own documented behaviour when the KTK output is off.
using SharpDX.Direct3D11;

namespace Pictomancy;

internal sealed class PctOverlayNode
{
    public bool IsVisible { get; set; }
    public void UpdateTexture(Texture2D texture2D, ShaderResourceView shaderResourceView) { }
}

internal static unsafe class TcApi13ClientStructs
{
    // CS 6966 already has this field at the same offset, still under its old name Unk70 (renamed upstream in 52df3e11e)
    extension(ref FFXIVClientStructs.FFXIV.Client.Graphics.Render.RenderTargetManager rtm)
    {
        internal FFXIVClientStructs.FFXIV.Client.Graphics.Kernel.Texture* DepthStencil
        {
            get
            {
                fixed (FFXIVClientStructs.FFXIV.Client.Graphics.Render.RenderTargetManager* p = &rtm)
                    return *(FFXIVClientStructs.FFXIV.Client.Graphics.Kernel.Texture**)((byte*)p + 0x70);
            }
        }
    }
}
