using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [NonSerialized] public int levelNo;

    public List<Level> levels;

    private Level _curLevel;
    internal void RestartLevelManager(int levelNo)
    {
        DeleteCurrentLevel();
        CreateNewLevel(levelNo);
    }

    private void CreateNewLevel(int levelNo)
    {
        if (levelNo > levels.Count)
            levelNo = 1; // loop back to level 1

        var newLevel = Instantiate(levels[levelNo - 1]);
        newLevel.transform.position = Vector3.zero;
        _curLevel = newLevel;

        this.levelNo = levelNo; // keep the manager updated
    }




    private void DeleteCurrentLevel()
    {
        if (_curLevel != null)
        {
            Destroy(_curLevel.gameObject);
        }
    }

    public Level GetCurrentLevel()
    {
        return _curLevel;
    }

    public void StopEnemies()
    {
        _curLevel.StopEnemies();
    }
}
