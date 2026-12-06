using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Effect : ScriptableObject
{
  public enum Triggers{
    OnSwitchIn,
    OnLaggingGet,
    OnStatCalc,
    OnPrioCalc,
    ProtectedAffector,
    BasePowerCalc,
    MultiplierCalc,
    OnDamageDealt,
    OnDamageTaken,
    OnSwitchingOut,
    OnSwitchOut,
    OnVolatileStatusEnded,
    OnTurnEnd
  }
  
  [field: SerializeField] public Triggers EffectTrigger { get; protected set; }

  public virtual bool Condition(EffectContext context) => true;   
  public abstract void Execute(EffectContext context);

  protected BattlePokemon[] GetTargets(EffectTarget target, EffectContext context){
    List<BattlePokemon> targets = new();

    if (target.Equals(EffectTarget.Actor)) targets.Add(context.Actor);
    if (target.Equals(EffectTarget.Subject)) targets.Add(context.Subject);
    if (target.Equals(EffectTarget.Owner) || target.Equals(EffectTarget.OwnerAndAlly)) targets.Add(context.EffectOwner);
    if (target.Equals(EffectTarget.WholeField)) targets.AddRange(context.Field.GetPokemonOnField());
    if ((target.Equals(EffectTarget.OwnerFoes) || target.Equals(EffectTarget.AllButOwner)) 
        && context.Field.TryGetOpponents(context.EffectOwner, out var opps)) targets.AddRange(opps);
    if ((target.Equals(EffectTarget.AllButOwner) || target.Equals(EffectTarget.OwnerAndAlly) || target.Equals(EffectTarget.OwnerAlly))
        && context.Field.TryGetAlly(context.EffectOwner, out var ally)) targets.Add(ally);
    if (target.Equals(EffectTarget.AcrossFromOwner) && context.Field.TryGetOpponentAcross(context.EffectOwner, out var opp)) targets.Add(opp);

    return targets.ToArray();
  }
}

public enum EffectTarget{
  Actor,
  Subject,
  Owner,
  WholeField,
  OwnerFoes,
  AllButOwner,
  OwnerAndAlly,
  OwnerAlly,
  AcrossFromOwner
}
