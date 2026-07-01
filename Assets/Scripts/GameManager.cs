using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
      public static GameManager Instance;
      
      
      private int score = 0;


      private void Awake()
      {
            if (Instance != null && Instance != this)
            {
                  Destroy(gameObject);
                  return;
            }


            Instance = this;
            DontDestroyOnLoad(gameObject);
      }




      public void AddScore()
      {
            score += 1;
            Debug.Log("Score: " + score);
      }



      public int GetScore()
      {
            return score;
      }
}
