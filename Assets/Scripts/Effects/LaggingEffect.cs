using UnityEngine;

[CreateAssetMenu(fileName = "LaggingEffect", menuName = "Effects/Lagging")]
public class LaggingEffect : Effect{
  public override void Execute(EffectContext context){
    if (!context.TryGetContext(out LaggingEffectContext laggingContext)) return;

    laggingContext.IsLagging = true;
  }
}
