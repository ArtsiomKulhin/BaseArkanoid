using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.velocity = new Vector2(Random.Range(1f, 3f), Random.Range(5f, 6f));
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Lose"))
        {
            Debug.Log("Вы проиграли!");
        }
        if (collision2D.gameObject.CompareTag("Block"))
        {
            Destroy(collision2D.gameObject);
        }
    }
}
