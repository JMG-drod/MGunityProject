using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private int damage;

    public void Setup(Vector2 dir, float spd, int dmg)
    {
        this.direction = dir;
        this.speed = spd;
        this.damage = dmg;

        Destroy(gameObject, 3f);
    }
    // Start is called before the first frame update
    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            MonsterHP monster = collision.gameObject.GetComponent<MonsterHP>();
            if (monster != null)
            {
                monster.TakeDamage(damage); // 일반 몬스터에게 데미지
            }

            JellyfishBossContext Boss = collision.gameObject.GetComponent<JellyfishBossContext>();

            if (Boss != null)
            {
                Boss.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
}
