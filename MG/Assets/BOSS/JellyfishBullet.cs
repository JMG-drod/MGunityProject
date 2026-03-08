using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JellyfishBullet : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private int damage;

    // 보스가 총알을 만들 때 호출하는 설정 함수
    public void Setup(Vector2 dir, float moveSpeed, int bulletDamage)
    {
        direction = dir.normalized;
        speed = moveSpeed;
        damage = bulletDamage;

        // 5초 뒤 자동 소멸
        Destroy(gameObject, 5f);
    }

    private void Update()
    {
        // 설정된 방향과 속도로 이동
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 플레이어와 충돌하면 데미지를 주고 삭제
        if (collision.CompareTag("Player"))
        {
            // 플레이어의 체력바 컴포넌트를 가져와 데미지 전달
            var playerHp = collision.GetComponent<PlayerHealthbar>();
            if (playerHp != null) playerHp.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}