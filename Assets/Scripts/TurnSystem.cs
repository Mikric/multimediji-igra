using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class TurnSystem : MonoBehaviour
{
    private int turnNumber=1;
    public static TurnSystem Instance {get; private set;}

    public event EventHandler OnTurnChanged;

    private void Awake()
    {
        if(Instance != null)
        {
            Debug.LogError("There is more that one TurnSystem" + transform +" - " +Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void NextTurn()
    {
        turnNumber++;

        OnTurnChanged?.Invoke(this, EventArgs.Empty);
    }
    public int GetTurnNumber()
    {
        return turnNumber;
    }
}
