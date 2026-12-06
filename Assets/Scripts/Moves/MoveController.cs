using UnityEngine;
using System;
using System.Collections.Generic;

public class MoveController : Singleton<MoveController>{
  private readonly List<MoveContext> _selectedMoves = new();
  private readonly Queue<MoveContext> _moveQueue = new();
  private readonly Dictionary<BattlePokemon, MoveContext> _pokemonToMoveUsedDictionary = new();

  public bool ReverseOrder = false;

  public void AddSelectedMove(MoveContext context){
    if (_selectedMoves.Contains(context)) return;

    _selectedMoves.Add(context);
  }

  public void RemoveSelectedMove(MoveContext context){
    if (!_selectedMoves.Contains(context)) return;

    _selectedMoves.Remove(context);
  }

  public void AddSelectedToQueue(){
    foreach (var move in _selectedMoves){
      _moveQueue.Enqueue(move);
      _pokemonToMoveUsedDictionary.Add(move.Attacker, move);
    } 
    _selectedMoves.Clear();

    CalculateOrder();
  }

  public void CalculateOrder(){
    if (_moveQueue.Count <= 0) return;
  }

  public MoveContext GetNextMove(){
    MoveContext next = _moveQueue.Dequeue();
    BattlePokemon user = next.Attacker;
    if (_pokemonToMoveUsedDictionary.ContainsKey(user)) _pokemonToMoveUsedDictionary.Remove(user);

    return next;
  }

  public bool TryGetMoveContext(BattlePokemon user, out MoveContext move) {
    if (_pokemonToMoveUsedDictionary.TryGetValue(user, out move)) return true;

    return false;
  }
}
