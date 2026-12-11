using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//struct which stores level save data - very simple, level number, if it's been attempted (but no time set)
//and then the time set if there is one. We can always add more to this struct if needed.
[System.Serializable]
public class GameSaveData
{
    public int SaveVersion;
    public List<LevelSaveData> LevelSaveDataList;
}