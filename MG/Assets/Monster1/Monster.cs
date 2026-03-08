using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public int damage = 15;

    // Enter 대신 Stay를 사용하면 닿아있는 동안 매 프레임 체크합니다.
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealthbar player = collision.GetComponent<PlayerHealthbar>();

            if (player != null)
            {
                // 플레이어의 TakeDamage 함수 안에 '무적 체크' 로직이 이미 있으므로
                // 닿아있는 동안 계속 호출해도 무적일 때는 데미지가 안 들어갑니다!
                player.TakeDamage(damage);
            }
        }
    }
}