using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BattleInitializer{
  public static async void InitializeBattle(BattleInitData data){
    await SceneManager.LoadSceneAsync("BattleScene", LoadSceneMode.Single);

    BattleField field = BattleField.Instance;
    BattleEngine engine = BattleEngine.Instance;
    int slots = data.BattleType.Equals(BattleType.Singles) ? 1 : 2;
    field.Init(slots);

    for (int i = 0; i < 2; i++){
      BattlePokemon[] side = i == 0 ? data.SideOne : data.SideTwo;
      for (int j = 0; j < slots; j++){
        field.Field[i][j].Pokemon = side[j];
      }
    }

    BattlePokemon[] fieldPokemon = field.GetPokemonOnField();

    fieldPokemon = fieldPokemon.GetSpeedOrder(false);
    fieldPokemon.ToList().ForEach(i => Debug.Log(i.BaseData.Name.ToString()));

    fieldPokemon = fieldPokemon.Reverse().ToArray();
    foreach (var pokemon in fieldPokemon){
      Effect[] effects = pokemon.GetAbilityEffects();

      Debug.Log($"Triggering Effect in {pokemon.BaseData.Name} with Ability: {pokemon.Ability.Name}");
      EffectContext context = new(){
        Actor = pokemon,
        EffectOwner = pokemon
      };
      engine.TryTriggerEffects(Effect.Triggers.OnSwitchIn, context, effects);
    }
  }
}

public struct BattleInitData{
  public BattleType BattleType;
  public BattlePokemon[] SideOne;
  public BattlePokemon[] SideTwo;
}

public enum BattleType{
  Singles,
  Doubles
}
