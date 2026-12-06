using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewVolatileStatus", menuName = "VolatileStatus")]
public class VolatileStatusData : ScriptableObject {
  public int Id;
  [Tooltip("The amount of this volatile status that can be put on a Pokemon at once \n\nKeep at -1 for unlimited stacks")] 
  public int StackCount = -1;

  public VolatileRemoveCondition RemoveCondition;
  public bool CanBeBatonPassed = false;
  
  [Space(5)]
  [Header("Turn Counts:")]
  [Tooltip("Will only be used if remove condition is one of\n - TurnCount\n - BeforeMoveUsed\n - MoveUsed")]
  public int _maxTurns = 1;
  [Tooltip("Will only be used if remove condition is one of\n - TurnCount\n - BeforeMoveUsed\n - MoveUsed")]
  public int _minTurns = 1;

  [Space(5)]
  public Effect[] Effects;
}

[Flags]
public enum VolatileRemoveCondition{
  None = 0,
  TurnCount = 1,
  BeforeMoveUsed = 1 << 1,
  MoveUsed = 1 << 2,
  RapidSpin = 1 << 3,
  OnSourceDisappear = 1 << 4,
  DefogFoe = 1 << 5,
  DefogAll = 1 << 6
}

