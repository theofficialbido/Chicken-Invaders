using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] float verticalInput;
    [SerializeField] float horizontalInput;
    [SerializeField] private float speed = 20f;
    private float xbounds = 21f;

    // Update is called once per frame
    void Update()
    {
        StayWithinBounds();
        GetMovement();
        SpawnBullet();
        MovePlayer();
    }

    void SpawnBullet()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);
        }
        
    }

    void MovePlayer()
    {
        transform.Translate(Vector3.right * Time.deltaTime * horizontalInput * speed);
    }

    void GetMovement()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    void StayWithinBounds()
    {
        if (transform.position.x < -xbounds )
        {
            transform.position = new Vector3(-xbounds, transform.position.y, transform.position.z);
        }
        else if (transform.position.x > xbounds)
        {
            transform.position = new Vector3(xbounds, transform.position.y, transform.position.z);
        }
    }
}
