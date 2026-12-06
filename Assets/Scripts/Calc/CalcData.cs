using UnityEngine;

public class CalcData
{
  //General Data
  public PokemonMove Move;
  public BattlePokemon Attacker;
  public BattlePokemon Defender;

  //Accuracy Calc
  public float AccuracyMult = 1f;
  public bool CantMiss = false;

  //Crit Calc
  public int AddedCritChance = 0;
  public bool GuaranteedCrit = false;
  public bool IsCrit = false;

  //Damage Calc
  public float MovePower = 1f;
  public float StabMult = 1f;
  public float EffectivenessMult = 1f;
  public float CritMult = 1.5f;
  public float BurnMult = 1f;
  public float WeatherMult = 1f;
  public float TargetMult = 1f;
  public float ParentalMult = 1f;
  public float OtherMult = 1f;
  public float ProtectedMult = 1f;
}
