using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public GameObject playerPrefab; // 플레이어 원본 파일(Prefab)
    public Transform respawnPoint;  // 부활할 위치 오브젝트

    public void RequestRespawn(GameObject player)
    {
        StartCoroutine(RespawnRoutine(player));
    }

    IEnumerator RespawnRoutine(GameObject player)
    {
        yield return new WaitForSeconds(5.0f); // 5초 대기

        // 새로운 플레이어 복사본 생성
        player.transform.position = respawnPoint.position;
        player.SetActive(true);

        player.GetComponent<PlayerHealthbar>().ResetHealth();
    }
}