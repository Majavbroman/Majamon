using System;

public static class PokemonStatModifier{
  public static int ModifyStat(this ref sbyte modifier, sbyte modification){
    int preMod = modifier;
    
    modifier = Math.Clamp(modifier += modification, (sbyte)-6, (sbyte)6);
    modifier = Math.Clamp(modifier += modification, (sbyte)-6, (sbyte)6);
    return modifier - preMod;
  }

  public static float GetModification(this sbyte modifier){
    int numerator = 2;
    int denominator = 2;

    if (modifier > 0) numerator += modifier;
    else if (modifier < 0) denominator += modifier;
    else return 1;

    return numerator / denominator;
  }

  public static float GetAccuracyModification(this sbyte modifier){
    int numerator = 3;
    int denominator = 3;

    if (modifier > 0) numerator += modifier;
    else if (modifier < 0) denominator += modifier;
    else return 1;

    return numerator / denominator;
  }

  public static float GetEvasionModification(this sbyte modifier){
    int numerator = 3;
    int denominator = 3;

    if (modifier > 0) denominator += modifier;
    else if (modifier < 0) numerator += modifier;
    else return 1;

    return numerator / denominator;
  }
}
