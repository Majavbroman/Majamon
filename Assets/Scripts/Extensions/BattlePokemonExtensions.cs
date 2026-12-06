using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEditor;

public enum PokemonEffectTypes{
  AllMoves,
  CurrentMove,
  Ability,
  Item,
  FieldSlot
}

public static class BattlePokemonExtensions{
  public static Effect[] GetPokemonEffects(this BattlePokemon pokemon, params PokemonEffectTypes[] extraTypes){
    List<Effect> effects = new();

    effects.AddRange(pokemon.Effects);
    if (extraTypes.Contains(PokemonEffectTypes.AllMoves)) effects.AddRange(pokemon.GetMoveEffects());
    if (extraTypes.Contains(PokemonEffectTypes.Ability)) effects.AddRange(pokemon.GetAbilityEffects());

    return effects.ToArray();
  }

  public static bool IsLagging(this BattlePokemon pokemon){
    LaggingEffectContext laggingContext = new();
    EffectContext context = new(){
      Actor = pokemon,
      EffectOwner = pokemon
    };
    context.TryAddContext(laggingContext);

    PokemonEffectTypes[] checkedEffects = new PokemonEffectTypes[]{
      PokemonEffectTypes.Ability,
      PokemonEffectTypes.FieldSlot,
      PokemonEffectTypes.Item
    };
    BattleEngine.Instance.TryTriggerEffects(Effect.Triggers.OnLaggingGet, context, pokemon.GetPokemonEffects(checkedEffects)); 
        
    return laggingContext.IsLagging;
  }

  public static BattlePokemon[] GetSpeedOrder(this BattlePokemon[] pokemonArray, bool reversed = true){
    Dictionary<uint, List<BattlePokemon>> speedDict = new();

    foreach(var pokemon in pokemonArray){
      uint speedStat = pokemon.GetEffectiveStat(PokemonStat.Speed); 
      
      if (!speedDict.ContainsKey(speedStat)) speedDict.Add(speedStat, new());
      speedDict[speedStat].Add(pokemon);
    }
    
    List<BattlePokemon> order = new();
    List<BattlePokemon> laggingOrder = new();
    uint[] sortedSpeeds = speedDict.Keys.ToArray();
    Array.Sort(sortedSpeeds, (a,b) => b.CompareTo(a));

    for (int i = 0; i < sortedSpeeds.Length; i++){
      var array = speedDict[sortedSpeeds[i]];
      if (array.Count > 1) array.Shuffle();

      for (int j = 0; j < array.Count; j++){
        var orderedPokemon = array[j];
        if (BattleField.Instance.IsPokemonLagging(orderedPokemon)){
          laggingOrder.Add(orderedPokemon);
          continue;
        }
        order.Add(orderedPokemon);
      }
    }

    order.AddRange(laggingOrder);
    if (reversed) order.Reverse();
    return order.ToArray();
  }

  public static BattlePokemon[] GetMoveOrder(this BattlePokemon[] pokemonArray){
    Effect.Triggers trigger = Effect.Triggers.OnPrioCalc;
    BattleEngine engine = BattleEngine.Instance;
    Dictionary<sbyte, List<BattlePokemon>> prioDict = new();

    foreach(var pokemon in pokemonArray){
      PriorityCalcContext prioContext = new();
      EffectContext context = new(){
        Actor = pokemon,
        EffectOwner = pokemon
      };
      context.TryAddContext(prioContext);
      
      PokemonEffectTypes[] checkedEffects = new PokemonEffectTypes[]{
        PokemonEffectTypes.Ability,
        PokemonEffectTypes.FieldSlot,
        PokemonEffectTypes.Item,
        PokemonEffectTypes.CurrentMove
      };
      engine.TryTriggerEffects(trigger, context, pokemon.GetPokemonEffects(checkedEffects));

      if (BattleField.Instance.TryGetAlly(pokemon, out var ally)){
        EffectContext allyContext = new(){
          Actor = pokemon,
          EffectOwner = ally
        };
        allyContext.TryAddContext(prioContext);

        PokemonEffectTypes[] allyCheckedEffects = new PokemonEffectTypes[]{
          PokemonEffectTypes.Ability,
          PokemonEffectTypes.FieldSlot
        };
        engine.TryTriggerEffects(trigger, allyContext, ally.GetPokemonEffects(allyCheckedEffects));
      } 
      
      var prio = prioContext.Prio;
      if (!prioDict.ContainsKey(prio)) prioDict.Add(prio, new());
      prioDict[prio].Add(pokemon);
    }
    
    List<BattlePokemon> order = new();
    sbyte[] sortedPrio = prioDict.Keys.ToArray();
    Array.Sort(sortedPrio, (a,b) => b.CompareTo(a));
    for (int i = 0; i < sortedPrio.Length; i++){
      order.AddRange(prioDict[sortedPrio[i]].ToArray().GetSpeedOrder());
    }

    return order.ToArray();
  }
  
  public static uint GetEffectiveStat(this BattlePokemon pokemon, PokemonStat stat, bool ignoreMod = false){
    Effect.Triggers trigger = Effect.Triggers.OnStatCalc;
    BattleEngine engine = BattleEngine.Instance;

    EffectiveStatCalcContext statContext = new(stat);
    EffectContext context = new(){
      Actor = pokemon,
      EffectOwner = pokemon
    };
    context.TryAddContext(statContext);
    
    PokemonEffectTypes[] checkedEffects = new PokemonEffectTypes[]{
      PokemonEffectTypes.Ability,
      PokemonEffectTypes.FieldSlot,
      PokemonEffectTypes.Item
    };
    engine.TryTriggerEffects(trigger, context, pokemon.GetPokemonEffects(checkedEffects));

    if (BattleField.Instance.TryGetAlly(pokemon, out var ally)){
      EffectContext allyContext = new(){
        Actor = pokemon,
        EffectOwner = ally
      };
      allyContext.TryAddContext(statContext);

      engine.TryTriggerEffects(trigger, allyContext, ally.GetPokemonEffects(PokemonEffectTypes.Ability));
    }

    if (BattleField.Instance.TryGetOpponents(pokemon, out var opponents)){
      foreach (var opponent in opponents){
        EffectContext opponentContext = new(){
          Actor = pokemon,
          EffectOwner = opponent
        };
        opponentContext.TryAddContext(statContext);

        engine.TryTriggerEffects(trigger, opponentContext, opponent.GetPokemonEffects(PokemonEffectTypes.Ability)); 
      }
    }

    (var rawStat, var modifier) = pokemon.GetStat(stat);
    
    float usedStat = ignoreMod ? rawStat : rawStat * modifier;
    uint finalStat = (uint)(usedStat * statContext.StatMult);
    
    return finalStat;
  }
}
