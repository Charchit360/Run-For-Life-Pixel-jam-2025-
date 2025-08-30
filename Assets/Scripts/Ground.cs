using Unity.VisualScripting;
using UnityEngine;

public class Ground : MonoBehaviour
{
    public float groundHeight;
    BoxCollider2D boxCollider;
    public float groundRightSide;              // Right side of the ground position
    public float screenRightSide;              // Right side of the camera position
    bool didGenerate = false;

    public Obstacle obstacle;

    Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        
        screenRightSide = Camera.main.transform.position.x * 2;
        player = GameObject.Find("Player").GetComponent<Player>();
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        groundHeight = transform.position.y + (boxCollider.size.y / 2);
    }
    private void FixedUpdate()
    {
        groundRightSide = transform.position.x + (boxCollider.size.x/2);

        Vector2 pos = transform.position;
        pos.x -= player.velocity.x*Time.fixedDeltaTime;

        if (groundRightSide < 0)
        {
            Destroy(gameObject);
            return;
        }
        
        
        if (!didGenerate)
        {
            if (groundRightSide < screenRightSide)
            {
                didGenerate = true;
                generateGround();
            }
        }
        transform.position = pos;   
    }
    void generateGround()
    {
        GameObject go = Instantiate(gameObject);
        BoxCollider2D goCollider = go.GetComponent<BoxCollider2D>();       // Box collider for proceduraly gen grounds
        Vector2 pos;


        // Height Platform Procedural Generation 
        float h1 = player.jumpVelocity * player.maxHoldJumpTime;
        float t = player.jumpVelocity / -player.gravity;
        float h2 = player.jumpVelocity * t + (0.5f * (player.gravity * (t * t)));
        float maxJumpHeight = h1 + h2;
        float maxY = 0.5f*maxJumpHeight;
        float minY = 1;
        maxY += groundHeight;
        float actualY = Random.Range(minY, maxY);

        pos.y = actualY - goCollider.size.y / 2;
        if(pos.y > 2.7f){
            pos.y = 2.7f;
        }



        //// Distance Platform Procedural Generation
        float t1 = t + player.maxHoldJumpTime;
        float t2 = Mathf.Sqrt((2.0f * (maxY - actualY)) / -player.gravity);
        float totalTime = t1 + t2;
        float maxX = totalTime * player.velocity.x;
        maxX *= 0.5f;
        maxX += groundRightSide;
        float minX = screenRightSide + 5;
        float actualX = Random.Range(minX, maxX);


        pos.x = actualX + goCollider.size.x / 2;
        
        //pos.y = Random.Range(2.5f,28.0f) - goCollider.size.y / 2;

        go.transform.position = pos;

        Ground goGround = go.GetComponent<Ground>();
        goGround.groundHeight = go.transform.position.y + goCollider.size.y/2;

        // Ground Fall Random Selection
        GroundFall groundFall = go.GetComponent<GroundFall>();

        if(groundFall!= null)
        {
            Destroy(groundFall);
            groundFall = null;
        }
        if (Random.Range(0, 3) == 0)
        {
            groundFall = go.AddComponent<GroundFall>();
            groundFall.fallSpeed = Random.Range(1.0f, 3.0f);
        }


        // Generating Obstacles on ground

        int numObstacles = Random.Range(-1, 1);

        for(int i = 0; i <= numObstacles; i++)
        {
            GameObject box = Instantiate(obstacle.gameObject);

            float y = goGround.groundHeight;

            float halfWidth = goCollider.size.x / 2 - 1;

            float leftSide = go.transform.position.x - halfWidth;
            float rightSide = go.transform.position.x + halfWidth;  
            float x = Random.Range(leftSide, rightSide);

            Vector2 boxPos = new Vector2(x, y);

            box.transform.position = boxPos;

            if(groundFall != null)
            {
                Obstacle o = box.GetComponent<Obstacle>();
                groundFall.obstacles.Add(o);                       // Adding obstacles to falling ground 
            }

        }



    }
}
