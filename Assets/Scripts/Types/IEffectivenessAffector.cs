public interface IEffectivenessAffector{
  bool Check(PokemonType defendingType, out Effectiveness effectiveness);
}
