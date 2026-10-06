using UnityEngine;

public class DamageCalc
{
  private AtkCalcData _attackerData;
  private DefCalcData _defenderData;
  private FieldCalcData _fieldData;

  public DamageCalc(AtkCalcData attackerData, DefCalcData defenderData){
    _attackerData = attackerData; 
    _defenderData = defenderData;
    
    GetFieldData();
  }

  private void GetFieldData(){
  }

  public int Calc(){
    int randomRoll = Random.Range(85, 100);
    

    return 1;
  }
}
