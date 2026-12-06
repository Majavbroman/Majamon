using UnityEngine;

[CreateAssetMenu(fileName = "NewPokemonAbility", menuName = "Abilities")]
public class PokemonAbility : ScriptableObject{
  public string Name;
  [TextArea(3,5)] public string Description;
  public Effect[] Effects;
}
