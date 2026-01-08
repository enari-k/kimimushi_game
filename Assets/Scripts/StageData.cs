// StageData.cs
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Wave
{
    public List<EnemyData> enemies; // このウェーブで出現する敵のリスト
}

[CreateAssetMenu(fileName = "New Stage Data", menuName = "MyGame/Stage Data")]
public class StageData : ScriptableObject
{
    public List<Wave> waves;
}