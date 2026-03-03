using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    private void Update()
    {
        transform.Translate(moveSpeed * Vector3.right * Input.GetAxis("Horizontal") * Time.deltaTime);
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -7.8f, 7.8f), transform.position.y, transform.position.z);
    }
}
