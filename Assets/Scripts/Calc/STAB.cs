public static class STAB{
  public static float CalcMult(PokemonType moveType, PokemonType[] attackerTypes){
    foreach (var attackerType in attackerTypes){
      if (moveType.Equals(attackerType)) return 1.5f;
    }

    return 1;
  }
}
