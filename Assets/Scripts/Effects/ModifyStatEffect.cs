using System;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStatModEffect", menuName = "Effects/Stat Modification")]
public class ModifyStatEffect : Effect{
  [SerializeField] private EffectTarget _target;
  
  [Space(5)]
  [Header("EffectSettings")]
  [SerializeField] private StatModificataion[] _modifications;

  public override void Execute(EffectContext context){
    BattlePokemon[] targets = GetTargets(_target, context);
    targets = targets.GetSpeedOrder();
    foreach (var target in targets){
      foreach (var mod in _modifications){
        Debug.Log($"Trying to modify {mod.Stat} of {target.BaseData.Name} with modifier: {mod.Modification}");
      }
    }
  }
}

[Serializable]
public struct StatModificataion{
  public PokemonStat Stat;
  public sbyte Modification;
}
