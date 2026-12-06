using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName  = "NewPokemonData", menuName = "Pokemon")]
public class PokemonData : ScriptableObject{
  public string Name;
  public uint Id;
  public string Species;
  public string Description;
  public float Height;
  public float Weight;

  public GenderRatio GenderRatio;
  public int CatchRate;

  public EggGroup EggGroups;
  public int HatchTime;

  public int BaseExp;
  public byte BaseFriendship;
  public GrowthRate GrowthRate;
  [SerializeField] public Dictionary<PokemonStat, sbyte> EVYield;

  public PokemonType PrimaryType;
  public PokemonType SecondaryType;

  public PokemonAbility AbilityOne; 
  public PokemonAbility AbilityTwo;
  public PokemonAbility HiddenAbility;

  public Sprite Sprite;

  [SerializeField] public Dictionary<PokemonStat, byte> BaseStats = new Dictionary<PokemonStat, byte>{
    {PokemonStat.Health, 1},
    {PokemonStat.Attack, 1},
    {PokemonStat.Defense, 1},
    {PokemonStat.SpecialAttack, 1},
    {PokemonStat.SpecialDefense, 1},
    {PokemonStat.Speed, 1}
  };
}

[Serializable]
public struct GenderRatio{
  public bool Genderless;
  public int Male;
  public int Female;

  public readonly float GetRatio(){
    return Male / (Male + Female) * 100; 
  }
}
