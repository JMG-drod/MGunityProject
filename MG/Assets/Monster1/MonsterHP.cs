using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterHP : MonoBehaviour
{
    [SerializeField] private int MaxHP = 30;
    [SerializeField] private int CurrentHP = 30;

    // Start is called before the first frame update
    void Start()
    {
        CurrentHP = MaxHP;
    }

    public void TakeDamage(int damage)
    {
        CurrentHP -= damage;
        CurrentHP = Mathf.Clamp(CurrentHP, 0, MaxHP);

        if (CurrentHP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy (gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
