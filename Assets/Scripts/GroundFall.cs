using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;


public class GroundFall : MonoBehaviour
{
    bool shouldFall = false;           // Flag for if ground should fall or not
    public float fallSpeed = 1.0f;     // Speed at which grund falls;
    public Player player;
    public List<Obstacle> obstacles = new List<Obstacle>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (shouldFall)
        {
            Vector2 pos = transform.position;
            pos.y -= fallSpeed * Time.fixedDeltaTime;
            transform.position = pos;

            if(player != null)
            {
                Vector2 playerPos = player.transform.position;
                playerPos.y-=fallSpeed * Time.fixedDeltaTime;
                player.transform.position = playerPos;
                
            }

            foreach (Obstacle obstacle in obstacles)
            {
                if (obstacle != null)
                {
                    Vector2 obsPos = obstacle.transform.position;
                    obsPos.y-=fallSpeed * Time.fixedDeltaTime;
                    obstacle.transform.position = obsPos;
                }
            }

        }

        else 
        {
            if (player != null)
            {
                shouldFall = true;
            }
        }


    }
}
