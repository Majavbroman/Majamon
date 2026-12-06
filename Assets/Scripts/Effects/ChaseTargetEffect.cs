using System.Linq;
using UnityEngine;

public class ChaseTargetEffect : Effect{
  public override bool Condition(EffectContext context){
    if (!MoveController.Instance.TryGetMoveContext(context.EffectOwner, out var move)) return false;

    if (!move.Targets.Contains(context.Actor)) return false;

    return true;
  }

  public override void Execute(EffectContext context){ 
  }
}
