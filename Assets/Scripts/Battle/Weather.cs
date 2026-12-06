using System.Collections.Generic;
using UnityEngine;

public static class Weather
{
  private static readonly Dictionary<WeatherType, Dictionary<PokemonType, float>> _weatherMultDict = new();

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
  private static void Init(){
    _weatherMultDict.Add(WeatherType.Sun, new Dictionary<PokemonType, float>());
    _weatherMultDict[WeatherType.Sun].Add(PokemonType.Fire, 2f);
    _weatherMultDict[WeatherType.Sun].Add(PokemonType.Water, 0.5f);
    
    _weatherMultDict.Add(WeatherType.Rain, new Dictionary<PokemonType, float>());
    _weatherMultDict[WeatherType.Rain].Add(PokemonType.Water, 2f);
    _weatherMultDict[WeatherType.Rain].Add(PokemonType.Fire, 0.5f);
  }

  public static float GetWeatherMult(this WeatherType weather, PokemonType moveType){
    if (BattleField.Instance.Data.Cloud9) return 1;

    if (!_weatherMultDict.TryGetValue(weather, out var typeMults)) return 1;
    if (!typeMults.TryGetValue(moveType, out var result)) return 1;

    return result;
  }
}
