using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AICharacterSpawner : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private GameObject characterGameObject;
    private GameObject _instantiatedGameObject;

    private void Awake()
    {
        
    }

    private void Start()
    {
        WorldAIManager.instance.SpawnCharacter(this);
        gameObject.SetActive(false);
    }

    public void AttemptToSpawnCharacter()
    {
        if (characterGameObject != null)
        {
            _instantiatedGameObject = Instantiate(characterGameObject);
            _instantiatedGameObject.transform.position = transform.position;
            _instantiatedGameObject.transform.rotation = transform.rotation;
        }
    }
}
