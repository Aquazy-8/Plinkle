using System;
using UnityEngine;

public class BumperHit : MonoBehaviour
{
    [SerializeField] private int scoreValue = 5;
    public static event Action<string, int> onBumperHit;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ball"))
        {
            onBumperHit?.Invoke(gameObject.tag, scoreValue);    //bericht versturen dat er een bumper geraakt is. De tag en waarde sturen we mee
        }

    }
    private void schizophrenia()
    {
        Debug.Log("meow");
    }

}
