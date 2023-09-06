using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject chickenPrefab;
    [SerializeField] private GameObject eggPrefab;

    private float difficulty;
    private float eggNum;
    // Start is called before the first frame update
    

    // Update is called once per frame
    void Update()
    {
        float num = Random.Range(0, difficulty);
        Debug.Log("num was chosen");
        if (num == eggNum)
        {
            Instantiate(eggPrefab);
        }    
    }
}
