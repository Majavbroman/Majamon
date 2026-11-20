using System;
using System.Collections.Generic;
using UnityEngine;

public static class TypeChart
{
  private static Dictionary<PokemonType, Dictionary<PokemonType, Effectiveness>> ActiveChart = new();
  private static Dictionary<Effectiveness, float> EffectivenessValuesDict = new();

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
  private static void InitializeChart(){
    LoadEffectivenessDict();
    var mainChart = Resources.Load<TextAsset>("TypeChart/MainTypeChart");
    mainChart.LoadChartFromCSV();
    
    foreach(PokemonType key in ActiveChart.Keys){
      foreach(PokemonType matchup in ActiveChart[key].Keys){
        Debug.Log($"{key} vs {matchup}: {ActiveChart[key][matchup]}");
      }
    }
  }

  public static void LoadChartFromCSV(this TextAsset csv){
    Dictionary<PokemonType, Dictionary<PokemonType, Effectiveness>> newChart = new();

    var lines = csv.text.Split('\n');
    var matchups = lines[0].Split(',');
    
    try {
      for(int i = 1; i < lines.Length - 1; i++){
        var matchupData = lines[i].Split(',');

        PokemonType type = (PokemonType)Enum.Parse(typeof(PokemonType), matchupData[0]);
        newChart.Add(type, new Dictionary<PokemonType, Effectiveness>());

        for (int j = 1; j < matchupData.Length; j++){
          PokemonType defendingType = (PokemonType)Enum.Parse(typeof(PokemonType), matchups[j]);
          
          int data = int.Parse(matchupData[j]);
          if (data >= Enum.GetValues(typeof(Effectiveness)).Length) 
            throw new ArgumentOutOfRangeException(nameof(data), "The effectiveness of the given data doesn't exist.");
          
          newChart[type].Add(defendingType, (Effectiveness)data);
        }
      }
    } catch (Exception e){
      Debug.LogWarning("Failed loading new chart. Error Code: " + e);
      return;
    }

    ActiveChart = newChart;
  }

  private static void LoadEffectivenessDict(){
    EffectivenessValuesDict.Add(Effectiveness.Immune, 0f);
    EffectivenessValuesDict.Add(Effectiveness.MostlyIneffective, 0.25f);
    EffectivenessValuesDict.Add(Effectiveness.NotVeryEffective, 0.5f);
    EffectivenessValuesDict.Add(Effectiveness.Regular, 1f);
    EffectivenessValuesDict.Add(Effectiveness.SuperEffective, 2f);
    EffectivenessValuesDict.Add(Effectiveness.ExtremelyEffective, 4f);
  }

  public static Effectiveness GetMatchup(this PokemonType attackingType, PokemonType defendingType){
    if (ActiveChart.TryGetValue(attackingType, out Dictionary<PokemonType, Effectiveness> dict) &&
        dict.TryGetValue(defendingType, out Effectiveness eff)) return eff;
    
    return Effectiveness.Regular;
  }

  public static float GetEffectivenessValue(this Effectiveness effectiveness){
    if (EffectivenessValuesDict.TryGetValue(effectiveness, out float value)) return value;

    return 1f;
  }
}
