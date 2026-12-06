using UnityEngine;
using System.Collections.Generic;

public class BattleCreator : MonoBehaviour
{
  [SerializeField] private PokemonData[] _sideOne = new PokemonData[6];
  [SerializeField] private PokemonData[] _sideTwo = new PokemonData[6];
  [SerializeField] private BattleType type = BattleType.Doubles;

  public void Start(){
    List<BattlePokemon> sideOne = new();
    List<BattlePokemon> sideTwo = new();

    foreach(var pokemon in _sideOne){
      sideOne.Add(CreatePokemon(pokemon));
    }

    foreach(var pokemon in _sideTwo){
      sideTwo.Add(CreatePokemon(pokemon));
    }

    BattleInitData battleData = new(){
      SideOne = sideOne.ToArray(),
      SideTwo = sideTwo.ToArray(),
      BattleType = type
    };

    BattleInitializer.InitializeBattle(battleData);
  }

  private BattlePokemon CreatePokemon(PokemonData data){
    Dictionary<PokemonStat, uint> stats = new();
    foreach (var stat in data.BaseStats.Keys){
      if (stat.Equals(PokemonStat.Health)) stats.Add(stat, data.BaseStats[stat].CalcHpStat(0));
      else stats.Add(stat, data.BaseStats[stat].CalcStat(0, 1f));
    }

    BattlePokemon pokemon = new(data, data.AbilityOne, stats);
    return pokemon;
  }
}
