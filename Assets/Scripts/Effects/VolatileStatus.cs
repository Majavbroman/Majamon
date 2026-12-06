public class VolatileStatus {
  public FieldSlot ConditionSource { get; private set; }
  public VolatileRemoveCondition RemoveCondition { get; private set; }
  public bool BatonPassed { get; private set; }
  public Effect[] Effects;
  
  public int TurnsLeft { get; private set; }

  public VolatileStatus(Effect[] effects, VolatileRemoveCondition removeCondition, bool batonPassed, FieldSlot source = null){
    SetPrimaryVars(effects, removeCondition, batonPassed, source);
  }

  public VolatileStatus(Effect[] effects, VolatileRemoveCondition removeCondition, bool batonPassed, int turnCount, FieldSlot source = null){
    SetPrimaryVars(effects, removeCondition, batonPassed, source);
    TurnsLeft = turnCount > 0 ? turnCount : 1;
  }

  private void SetPrimaryVars(Effect[] effects, VolatileRemoveCondition removeCondition, bool batonPassed, FieldSlot source = null){
    Effects = effects;
    RemoveCondition = removeCondition;
    BatonPassed = batonPassed;
    ConditionSource = source;
  }

  public void TickCount(){
    if ((RemoveCondition & (VolatileRemoveCondition.TurnCount | VolatileRemoveCondition.BeforeMoveUsed | VolatileRemoveCondition.MoveUsed)) == 0) return;

    TurnsLeft -= 1;
  }
}
