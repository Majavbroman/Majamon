using UnityEngine;

public static class DamageCalc
{
  public static int Calc(this CalcData calcData){
    float effectivenessMult = calcData.EffectivenessMult;

    //Attacker Data
    uint level = calcData.Attacker.Level;
    uint attackStat = calcData.Attacker.GetEffectiveStat(PokemonStat.Attack);
    float power = calcData.MovePower;
    float targetMult = calcData.TargetMult;
    float parentelMult = calcData.ParentalMult;
    float criticalMult = calcData.CritMult;
    float stabMult = calcData.StabMult;
    float burnMult = calcData.BurnMult;

    //Defender Data
    uint defenseStat = calcData.Defender.GetEffectiveStat(PokemonStat.Defense);
    float protectedMult = calcData.ProtectedMult;
   
    //Field Data
    float weatherMult = calcData.WeatherMult;

    float other = calcData.OtherMult;
    float randomRoll = Random.Range(85, 100) / 100;

    float levelMult = (2 * level / 5) + 2;
    float powerCalc = (levelMult * power * (attackStat / defenseStat) / 50) + 2;
    float finalCalc = powerCalc * targetMult * parentelMult * weatherMult * criticalMult * randomRoll * stabMult 
                      * effectivenessMult * burnMult * other * protectedMult;

    Debug.Log("Final Calc is: " + finalCalc);

    return (int)finalCalc;
  }
}
