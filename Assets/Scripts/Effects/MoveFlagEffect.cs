using UnityEngine;

public class MoveFlagEffect : Effect
{
  public MoveFlags Flags;
  public float BasePowerMult;

  public override bool Condition(EffectContext context){
    if ((Flags & context.Engine.MoveOperation.CurrentMove.Flags) == 0) return false;

    return true;
  }

  public override void Execute(EffectContext context){

  }
}
