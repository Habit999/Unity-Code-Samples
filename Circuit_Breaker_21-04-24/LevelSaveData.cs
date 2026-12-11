using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelSaveData
{
    //a placeholder thing,  so in futuer we can deal with different save versions if we need to add more stuff
    //in future. can create a method that'll upgrade the save file to the later version without losing
    //a players best times.
    //which level it is
    public int LevelNumber;
    //if the level has been attempted but not completed
    public bool LevelAttempted;
    //if the level has been beaten, what time they beat it
    public float LevelTime;
}