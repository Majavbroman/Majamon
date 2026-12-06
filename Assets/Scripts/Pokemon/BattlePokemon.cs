using System;
using System.Collections.Generic;

public class BattlePokemon{
  public PokemonData BaseData { get; private set; }

  public BattlePokemon(PokemonData baseData, PokemonAbility ability, Dictionary<PokemonStat, uint> stats){
    BaseData = baseData;
    Types.AddRange(new PokemonType[]{baseData.PrimaryType, baseData.SecondaryType});
    
    Ability = ability;
    _stats = stats;
  }

  public uint Level { get; private set; }
  public List<PokemonType> Types { get; private set; } = new();
  public PokemonMove[] Moves = new PokemonMove[4];
  public PokemonAbility Ability;
  
  public Dictionary<PokemonStat, sbyte> StatModifiers = new();
  private readonly Dictionary<PokemonStat, uint> _stats = new();

  public List<Effect> Effects = new();

  private List<MoveContext> _moveHistory = new(); 

  public (uint statValue, float modifier) GetStat(PokemonStat stat){
    if (!_stats.TryGetValue(stat, out var value)) return (1,0);
    if (!StatModifiers.TryGetValue(stat, out var mod)) return (value, 1);

    float modMult;
    switch (stat){
      case PokemonStat.Accuracy:
        modMult = mod.GetAccuracyModification();
        break;
      case PokemonStat.Evasion:
        modMult = mod.GetEvasionModification();
        break;
      default:
        modMult = mod.GetModification();
        break;
    }
    
    return (value, modMult);
  }

  public Effect[] GetMoveEffects(){
    List<Effect> effects = new();
    foreach (var move in Moves){
      effects.AddRange(move.Effects);
    }

    return effects.ToArray();
  }

  public Effect[] GetAbilityEffects() => Ability.Effects;
}

public struct StatMultiplier{
  public PokemonStat AffectedStat;
  public float Mult;
}
