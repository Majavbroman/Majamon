using System;
using System.Collections.Generic;

public class BattleEngine : Singleton<BattleEngine> { 
  public MoveContext MoveOperation { get; set; } = null;

  private readonly Stack<BattleEvent> _eventStack = new();

  public void AddBattleEvent(BattleEvent @event) => _eventStack.Push(@event);

  public void AddEvents(BattleEvent[] @event){
    for (int i = @event.Length - 1; i >= 0; i--){
      _eventStack.Push(@event[i]);
    }
  }

  public void CallEvents(){
    while(_eventStack.Count > 0){
      var next = _eventStack.Pop();
      next.Execute(this);
    }
  }

  public void TryTriggerEffects(Effect.Triggers trigger, EffectContext context, params Effect[] effects){
    context.Engine = this;
    context.Field = BattleField.Instance;

    foreach (var effect in effects){
      if (effect.EffectTrigger.Equals(trigger) && effect.Condition(context)) effect.Execute(context);
    }
  }
}

public class MoveContext{ 
  public PokemonMove CurrentMove;
  public BattlePokemon Attacker;
  public BattlePokemon[] Targets;
  public List<BattlePokemon> HitTargets;

  private readonly Dictionary<BattlePokemon, CalcData> _calcDataDict = new();
  public CalcData CurrentCalc;

  public MoveContext(PokemonMove move, BattlePokemon attacker, params BattlePokemon[] targets){
    CurrentMove = move;
    Attacker = attacker;
    Targets = targets;

    foreach (var target in targets){
      CalcData data = new(){
        Move = move,
        Attacker = attacker,
        Defender = target
      };
      _calcDataDict.Add(target, data);
    }
  }
}
