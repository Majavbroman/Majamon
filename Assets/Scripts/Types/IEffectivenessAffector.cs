public interface IEffectivenessAffector{
  bool Check(PokemonType defendingType, out float effectiveness);
}
