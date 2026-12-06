public static class BaseStatCalc{
  public static uint CalcHpStat(this byte baseStat, byte statPoints){
    return (uint)baseStat + statPoints + 75;
  }

  public static uint CalcStat(this byte baseStat, byte statPoints, float mult){
    return (uint)((baseStat + statPoints + 20) * mult);
  }
}
