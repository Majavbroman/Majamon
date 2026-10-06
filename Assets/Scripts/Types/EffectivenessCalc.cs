public class EffectivenessCalc{
  private PokemonType _moveType;
  private PokemonType[] _defenderTypes;
  private IEffectivenessAffector[] _affectors = null;

  public EffectivenessCalc(PokemonType moveType, PokemonType[] defenderTypes){
    _moveType = moveType;
    _defenderTypes = defenderTypes;
  }

  public EffectivenessCalc(PokemonType moveType, PokemonType[] defenderTypes, IEffectivenessAffector[] affectors){
    _moveType = moveType;
    _defenderTypes = defenderTypes;
    _affectors = affectors;
  }

  private float Calc(){
    

    return 1;
  }
}
