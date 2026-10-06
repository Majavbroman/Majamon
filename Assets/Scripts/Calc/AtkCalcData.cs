using UnityEngine;

public struct AtkCalcData
{
  //Pokemon Oriented Data
  public int Level;
  public int EffectiveAttack;
  public float CritMult;
  public PokemonType[] AttackerType;

  //Move Oriented Data
  public float BasePower;
  public PokemonType MoveType;
  public MoveEffect[] MoveEffects;

  //Other Data
  public float TargetMult;
  public float ParentalMult;
  public float BurnMult;
}
