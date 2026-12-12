using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<GameObject> OnTankSpawned;
    public static void CallOnTankSpawned(GameObject gameObject) { OnTankSpawned?.Invoke(gameObject); }

    public static event Action<GameObject> OnTankRemoved;
    public static void CallOnTankRemoved(GameObject gameObject) { OnTankRemoved?.Invoke(gameObject); }

    public static event Action<GameObject, float, float> OnTankDamaged;
    public static void CallOnTankDamaged(GameObject tank, float currentHealth, float maxHealth)
    {
        OnTankDamaged?.Invoke(tank, currentHealth, maxHealth);
    }

    public static event Action<GameObject> OnTankDied;
    public static void CallOnTankDied(GameObject tank) { OnTankDied?.Invoke(tank); }
}
