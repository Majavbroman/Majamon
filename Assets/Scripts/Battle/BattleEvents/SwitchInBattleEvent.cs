public class SwitchInBattleEvent : BattleEvent{
  private BattlePokemon _switch;
  private FieldSlot _slot;

  public SwitchInBattleEvent(BattlePokemon @switch, FieldSlot slot){
    _switch = @switch;
    _slot = slot;
  }

  public override void Execute(BattleEngine engine){
    
  }
}
