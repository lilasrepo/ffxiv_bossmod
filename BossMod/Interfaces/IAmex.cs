namespace BossMod.Services;

public interface IAmex
{
    public ActionTweaksConfig Config { get; }

    float EffectiveAnimationLock { get; }
    float AnimationLockDelayEstimate { get; }
    float ComboTimeLeft { get; }
    bool MacroCapture { get; set; }
    bool MoveMightInterruptCast { get; } // porting-note(TC): read by the legacy AIController

    void QueueManualActions();
    void FinishActionGather();

    ActionID AdjustAction(ActionID action);
}

internal sealed class MockAmex : IAmex
{
    public ActionTweaksConfig Config { get; } = Service.Config.Get<ActionTweaksConfig>();

    public float EffectiveAnimationLock => 0;
    public float AnimationLockDelayEstimate => 0.02f;
    public float ComboTimeLeft => 0;
    public bool MacroCapture { get; set; }
    public bool MoveMightInterruptCast => false;

    public void QueueManualActions() { }
    public void FinishActionGather() { }
    public ActionID AdjustAction(ActionID action) => action;
}
