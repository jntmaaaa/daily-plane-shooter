using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpShooting : MonoBehaviour
{
    [SerializeField] private AudioClip clipToPlay;
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(clipToPlay, transform.position, 1f);
            PlayerShoot player = collision.GetComponent<PlayerShoot>();
            player.IncreaseUpgrade(1);
            Destroy(gameObject);
        }
    }
}
