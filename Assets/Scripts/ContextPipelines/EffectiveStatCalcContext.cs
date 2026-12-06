public class EffectiveStatCalcContext{
  public PokemonStat Stat { get; private set; }
  public float StatMult = 1f;

  public EffectiveStatCalcContext(PokemonStat stat){
    Stat = stat;
  }
}
