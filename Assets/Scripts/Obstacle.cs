using UnityEngine;

public class Obstacle : MonoBehaviour
{
    Player player;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector2 pos = transform.position;
        pos.x -= player.velocity.x*Time.fixedDeltaTime;
        if(pos.x < -100)
        {
            Destroy(gameObject);
        }
        

        transform.position = pos;
    }
}
