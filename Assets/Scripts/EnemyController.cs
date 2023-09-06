using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private float eggNum = 8;
    [SerializeField] private float diffculty;
    [SerializeField] private GameObject eggPrefab;

    // Update is called once per frame
    void Update()
    {
        SpawnEgg();
    }

    void SpawnEgg()
    {
        if (Random.Range(0, diffculty) == eggNum)
        {
            Instantiate(eggPrefab, transform.position, transform.rotation);
        }
    }
}
