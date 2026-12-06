using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleField : Singleton<BattleField>
{
  public FieldData Data { get; private set; }
  public FieldSlot[][] Field { get; private set; } = new FieldSlot[2][];
  [SerializeField] private BattleSlot[] SideOneSlots;
  [SerializeField] private BattleSlot[] SideTwoSlots;

  [NonSerialized] public Dictionary<BattlePokemon, bool> LaggingPokemon = new();

  public void Init(int slotsPerSide){
    Field[0] = new FieldSlot[slotsPerSide];
    Field[1] = new FieldSlot[slotsPerSide]; 

    for (int i = 0; i < Field.Length; i++){
      BattleSlot[] graphicsSlots = i == 0 ? SideOneSlots : SideTwoSlots;
      for (int j = 0; j < Field[i].Length; j++){
        FieldSlot newSlot = new();
        Field[i][j] = newSlot;
        newSlot.GraphicsSlot = graphicsSlots[j];
      }
    }
  }
 
  public void SetWeather(WeatherType newWeather){
    if (Data.Weather.Equals(newWeather)) return;

    Data.Weather = newWeather;
  }

  public void SwitchIn(BattlePokemon pokemon, FieldSlot slot){
    slot.Pokemon = pokemon; 
    
    Effect[] effects = slot.Effects.Concat(pokemon.GetPokemonEffects()).ToArray();

    EffectContext context = new(){
      Actor = pokemon,
      EffectOwner = pokemon
    };
    BattleEngine.Instance.TryTriggerEffects(Effect.Triggers.OnSwitchIn, context, effects);
  }

  public void QueueSwitch(FieldSlot slot){
    foreach (var pokemon in GetPokemonOnField()){
      EffectContext context = new(){
        Actor = slot.Pokemon,
        EffectOwner = pokemon
      };
      BattleEngine.Instance.TryTriggerEffects(Effect.Triggers.OnSwitchingOut, context, pokemon.GetPokemonEffects());
    }
  }

  public void SwitchOut(FieldSlot slot){

  }

  public bool TryGetSlot(BattlePokemon pokemon, out (int side, int slot) fieldSlot){
    fieldSlot = (0,0);
    for (int i = 0; i < Field.Length; i++){
      for (int j = 0; j < Field[i].Length; j++){
        BattlePokemon slotPokemon = Field[i][j].Pokemon;
        if (pokemon == slotPokemon){
          fieldSlot = (i, j);
          return true;
        }
      }
    }
    
    return false;
  }

  public bool TryGetAlly(BattlePokemon source, out BattlePokemon ally){
    ally = null;
    if (!TryGetSlot(source, out var sourceSlot)) return false;
    int allySlot = sourceSlot.slot == 0 ? 1 : 0;
    var allyPokemon = Field[sourceSlot.side][allySlot]?.Pokemon;
    ally = allyPokemon ?? allyPokemon;
    if (ally != null) return true;
    return false;
  }

  public bool TryGetOpponentAcross(BattlePokemon source, out BattlePokemon opponent){
    opponent = null;
    if (!TryGetSlot(source, out var sourceSlot)) return false;
    int oppSide = sourceSlot.side == 0 ? 1 : 0;
    var oppPokemon = Field[oppSide][sourceSlot.slot]?.Pokemon;
    opponent = oppPokemon ?? oppPokemon;
    if (opponent != null) return true;
    return false;    
  }

  public bool TryGetOpponents(BattlePokemon source, out BattlePokemon[] opponents){
    opponents = new BattlePokemon[0];
    List<BattlePokemon> opps = new();
    if (!TryGetSlot(source, out var sourceSlot)) return false;
    int oppsSide = sourceSlot.side == 0 ? 1 : 0;
    foreach(var slot in Field[oppsSide]){
      var oppPokemon = slot.Pokemon;
      if (oppPokemon != null) opps.Add(oppPokemon);
    }
    
    opponents = opps.ToArray();
    if (opponents.Length > 0) return true; 
    return false;
  }

  public bool IsPokemonLagging(BattlePokemon pokemon){
    if (!LaggingPokemon.TryGetValue(pokemon, out var result)){
      bool value = pokemon.IsLagging();
      LaggingPokemon.Add(pokemon, value);
      return value;
    }

    return result;
  }

  public BattlePokemon[] GetPokemonOnField(){
    List<BattlePokemon> pokemon = new();
    
    foreach (var slot in GetFieldSlots()){
      if (slot.Pokemon != null) pokemon.Add(slot.Pokemon); 
    }

    return pokemon.ToArray();
  }

  public bool SealedMove(BattlePokemon source, PokemonMove move){
    foreach (var slot in GetFieldSlots()){
      BattlePokemon pokemon = slot.Pokemon;
      if (pokemon == source) continue;

      foreach (var check in pokemon.Moves){
        if (move == check) return true;
      } 
    }

    return false;
  }

  public FieldSlot[] GetFieldSlots(){
    List<FieldSlot> slots = new();
    foreach (var row in Field){
      foreach (var slot in row) slots.Add(slot);
    }

    return slots.ToArray();
  }
}
