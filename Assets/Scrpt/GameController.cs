using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class GameController : MonoBehaviour
{
    enum State
    {
        Ready, Play, GameOver
    }
    State state;

    public AzarashiController azarashi;
    public GameObject blocks;
    void Start()
    {
        Ready();
    }
    void LateUpdate()
    {
        switch (state)
        {
            case State.Ready:
                if (Input.GetButtonDown("Fire1")) GameStart();
                break;
            case State.Play:
                if (azarashi.IsDead()) GameOver();
                break;
            case State.GameOver:
                if (Input.GetButtonDown("Fire1")) Reroad();
                break;
        }
    }
    void Ready()
    {
        state = State.Ready;
        azarashi.SetSteerActive(false);
        blocks.SetActive(false);
    }
    void GameStart()
    {
        state = State.Play;
        azarashi.SetSteerActive(true);
        blocks.SetActive(true);
        azarashi.Flap();
    }
    void GameOver()
    {
        state = State.GameOver;
        ScrollObjcts[] scrollObjects = FindObjectsOfType<ScrollObjcts>();
    }
    void Reroad()
    {
        
    }
}
