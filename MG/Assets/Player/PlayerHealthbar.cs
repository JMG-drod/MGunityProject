using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthbar : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Image Healthbar;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthbar();
    }

    public void TakeDamage(int damage)
    {
        // 1. 무적 상태라면 데미지를 아예 계산하지 않고 여기서 종료!
        if (isInvincible) return;

        // 2. 데미지 계산 및 최소/최대치 고정
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // 3. UI 업데이트 (이게 없으면 화면의 피가 안 줄어들어요!)
        UpdateHealthbar();

        // 4. 사망 판정
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // 5. 죽지 않았을 때만 무적 코루틴 시작
            StartCoroutine(BecomeInvincible());
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthbar();
    }
    public void UpdateHealthbar()
    {
        if (Healthbar != null)
        {
            Healthbar.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        RespawnManager mgr = FindObjectOfType<RespawnManager>();

        if (mgr != null)
        {
            mgr.RequestRespawn(gameObject);
        }
        gameObject.SetActive(false);
    }

    public bool isInvincible = false; // 무적 상태인지 확인할 변수

    IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        // 1.0초 동안 무적 상태 유지
        yield return new WaitForSeconds(1.0f);
        isInvincible = false;
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthbar();
        isInvincible = false; // 혹시 모르니 무적도 풀어줍니다.
    }
}
