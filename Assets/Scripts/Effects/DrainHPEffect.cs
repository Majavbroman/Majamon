using UnityEngine;

public class DrainHPEffect : Effect
{
  [Range(0, 100)] public float DrainPercentage;

  public override void Execute(EffectContext context){

  }

  public virtual float GetDrainAmount(float damageDealt)
  {
    return damageDealt * DrainPercentage / 100;
  }
}
