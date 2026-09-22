using System.Collections.Generic;
using UnityEngine;

public class DirectorV2 : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnPoints = new();
    
    
    [SerializeField] private GameObject bloodHoundPack;
    
    [SerializeField] private float spawnRadiusMin = 18f;
    [SerializeField] private float spawnRadiusMax = 28f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
