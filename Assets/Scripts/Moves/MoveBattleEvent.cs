public class MoveBattleEvent : BattleEvent{
  public override void Execute(BattleEngine engine){
    MoveContext context = MoveController.Instance.GetNextMove();

    engine.MoveOperation = context;
  }
}
