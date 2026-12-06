using System;
using System.Collections.Generic;

public struct EffectContext
{
  public BattlePokemon Actor;
  public BattlePokemon Subject;
  public BattlePokemon EffectOwner;

  public BattleEngine Engine;
  public BattleField Field;
  
  private Dictionary<Type, object> _ekstraContext;

  public void TryAddContext<T>(T context){
    var dict = _ekstraContext;
    _ekstraContext = dict ?? new();

    if (_ekstraContext.ContainsKey(typeof(T))) return;

    _ekstraContext.Add(typeof(T), context);
  }

  public readonly bool TryGetContext<T>(out T data)
  {
    data = default;
    if (!_ekstraContext.TryGetValue(typeof(T), out object result)) return false;

    if (result is T value){
      data = value;
      return true;
    } 

    return false;
  }
}
