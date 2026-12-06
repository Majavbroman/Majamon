using System;
using System.Linq;
using UnityEngine;

public class PokemonMove : ScriptableObject
{
  public string Name;
  public string Description;
  public PokemonType Type;
  public MoveCategory Category;
  public int PowerPoints;
  public float BasePower;
  [Tooltip("The accuracy of the move.\n-1 means it can't miss.")]
  [Range(0,100)] public float Accuracy;
  public MoveFlags Flags;
  public int Priority;
  public TargetingCategory Targeting;
  public Effect[] Effects;

  public bool CanBeSleepTalked = true;

  public float GetPower(){
    return BasePower;
  }
}

public enum MoveCategory
{
  Physical,
  Special,
  Support
}

[Flags]
public enum MoveFlags{
  None = 0,
  Contact = 1,
  Sound = 1 << 1,
  Punching = 1 << 2,
  Biting = 1 << 3,
  Snatchable = 1 << 4,
  Slicing = 1 << 5,
  Bullet = 1 << 6,
  Wind = 1 << 7,
  Powder = 1 << 8,
  Metronome = 1 << 9,
  Gravity = 1 << 10,
  Defrosts = 1 << 11,
  Reflectable = 1 << 12,
  Protectable = 1 << 13,
  Copyable = 1 << 14,
  Healing = 1 << 15,
  HealTarget = 1 << 16,
  Dance
}
