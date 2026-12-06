using System;

public class EffectivenessCalc{
  private readonly PokemonType _moveType;
  private readonly PokemonType[] _defenderTypes;
  private readonly IEffectivenessAffector[] _affectors = null;

  public EffectivenessCalc(PokemonType moveType, PokemonType[] defenderTypes){
    _moveType = moveType;
    _defenderTypes = defenderTypes;  
  }

  public EffectivenessCalc(PokemonType moveType, PokemonType[] defenderTypes, IEffectivenessAffector[] affectors){
    _moveType = moveType; 
    _defenderTypes = defenderTypes;
    _affectors = affectors;
  }

  public MoveEffectiveness Calc(){
    MoveEffectiveness moveEffectiveness = new MoveEffectiveness{
      Mult = 1f,
      Displayed = Effectiveness.Regular
    };

    if (_moveType.Equals(PokemonType.Typeless) || _defenderTypes.Length == 0) return moveEffectiveness;

    foreach (PokemonType type in _defenderTypes){      
      if (moveEffectiveness.Mult == 0) break;

      bool affected = false;
      foreach(IEffectivenessAffector affector in _affectors){
        if (moveEffectiveness.Mult == 0) break;
        if (!affector.Check(type, out Effectiveness effect)) continue;

        affected = true;
        moveEffectiveness.Mult *= effect.GetEffectivenessValue();
        moveEffectiveness.Displayed = GetNewDisplayedEffectiveness(moveEffectiveness.Displayed, effect);
      }
      if (affected) continue;
      
      Effectiveness matchupEffectiveness = _moveType.GetMatchup(type);
      float matchupMult = matchupEffectiveness.GetEffectivenessValue();
      moveEffectiveness.Mult *= matchupMult;
      moveEffectiveness.Displayed = GetNewDisplayedEffectiveness(moveEffectiveness.Displayed, matchupEffectiveness);
    }
    
    return moveEffectiveness;
  }

  private Effectiveness GetNewDisplayedEffectiveness(Effectiveness old, Effectiveness added){
    if (added == Effectiveness.Immune || old == Effectiveness.Immune) return Effectiveness.Immune;

    int enumInt = (int)old + ((int)added - (int)Effectiveness.Regular);

    if (enumInt <= 0) return Effectiveness.MostlyIneffective;
    if (enumInt >= Enum.GetValues(typeof(Effectiveness)).Length) return Effectiveness.ExtremelyEffective;

    return (Effectiveness)enumInt;
  }
}
