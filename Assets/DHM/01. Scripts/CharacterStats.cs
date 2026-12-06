using KDH.Scripts.Systems.Data;
using System;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public string characterName;

    [Header("½ºÅÈ ¼³Á¤")]
    public float maxHunger = 10f;
    public float currentHunger = 10f;
    public float maxThirst = 5f;
    public float currentThirst = 5f;

    [Header("ÀÏÀÏ °¨¼Ò·®")]
    public float hungerDecreasePerDay = 2.5f;
    public float thirstDecreasePerDay = 1.5f;

    public bool IsDead { get; private set; }

    public Action OnDead { get; set; }

    private bool _isZeroHunger => currentHunger <= 0f;
    private bool _isZeroThirst => currentThirst <= 0f;

    public void Init()
    {
        currentHunger = maxHunger;
        currentThirst = maxThirst;
    }

    public void PassDay()
    {
        if (IsDead == true)
        {
            return;
        }

        currentHunger -= hungerDecreasePerDay;
        currentThirst -= thirstDecreasePerDay;

        currentHunger = Mathf.Max(0f, currentHunger);
        currentThirst = Mathf.Max(0f, currentThirst);
    }

    public void SetDead(Action action = null)
    {
        if (_isZeroThirst && _isZeroHunger)
        {
            IsDead = true;
#if UNITY_EDITOR
            Debug.Log(characterName + "»ç¸Á");
            action?.Invoke();
#endif
        }
    }

    public void RestoreHunger(float amount)
    {
        if (IsDead == true)
        {
            return;
        }

        if (_isZeroThirst)
        {
            currentHunger += amount / 2;
        }
        else
        {
            currentHunger += amount;
        }

        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
    }

    public void RestoreThirst(float amount)
    {
        if (IsDead == true)
        {
            return;
        }

        if (_isZeroHunger)
        {
            currentThirst += amount / 2;
        }
        else
        {
            currentThirst += amount;
        }
        
        currentThirst = Mathf.Clamp(currentThirst, 0f, maxThirst);
    }

    public PlayerData.PlayerStatus ToStatus()
    {
        return new PlayerData.PlayerStatus
        {
            currentHunger = currentHunger,
            currentThirst = currentThirst,
            isDead = IsDead
        };
    }

    public void FromStatus(PlayerData.PlayerStatus status)
    {
        currentHunger = status.currentHunger;
        currentThirst = status.currentThirst;
        IsDead = status.isDead;
    }
}
