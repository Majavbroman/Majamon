using TMPro;
using UnityEngine;

public class BattleSlot : MonoBehaviour
{
  [SerializeField] private SpriteRenderer _sr;
  [SerializeField] private TextMeshProUGUI _typeOne, _typeTwo, _speed, _order;

  public void SetSprite(Sprite sprite){
    _sr.sprite = sprite;
  }

  public void SetText(PokemonType typeOne, PokemonType typeTwo, uint speed, int order){
    _typeOne.text = typeOne.ToString();
    _typeTwo.text = typeTwo.Equals(PokemonType.Typeless) ? "" : typeTwo.ToString();
    _speed.text = "Speed: " + speed.ToString();
    _order.text = "Order: " + order.ToString();
  }
}
