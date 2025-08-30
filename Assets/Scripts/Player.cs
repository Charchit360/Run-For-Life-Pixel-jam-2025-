using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float gravity = 10.0f;        //Custom gravity for jump to feel better
    public float groundHeight;  // Height of the platform
    public bool isGrounded = false;     // Check if player is on ground
    public float jumpVelocity = 10.0f;   //Jump Force
    public Vector2 velocity;             // To differentiate force direrction while adding it to player
    public bool isHoldingJump = false;
    public float maxHoldJumpTime = 0.4f;
    public float maxMaxHoldJumpTime = 0.4f;
    public float holdJumpTimer = 0.0f;
    public float jumpGroundThreshold = 3;         // To provide a illusion to player that he has landed before he has landed 
    public float acceleration = 10.0f;
    public float maxAcceleration = 10.0f;
    public float maxVelocity = 100.0f;
    public float distance = 0.0f;
    public LayerMask groundLayer;
    public LayerMask obstacleLayer;
    GroundFall fall;

    public bool isDead = false;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 pos = transform.position;
        float groundDistance = Mathf.Abs(pos.y - groundHeight);     // to provide player a slight benifit to make him jump even before he exactly touches the ground
        if (isGrounded || groundDistance <= jumpGroundThreshold)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                isGrounded = false;
                velocity.y = jumpVelocity;
                isHoldingJump = true;
                holdJumpTimer = 0;

                if(fall != null)
                {
                    fall.player = null;                               // Ground Fall doesnt apply to player when he is airborne
                    fall = null;
                }

            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isHoldingJump = false;
        }
    }

    private void FixedUpdate()
    {
        Vector2 pos = transform.position;   // player's position

        if (isDead)
        {
            return;
        }

        if(pos.y < -20)
        {
            
            isDead = true;
        }



        if (!isGrounded)
        {
            if (isHoldingJump)
            {
                holdJumpTimer += Time.fixedDeltaTime;         // jump hold timer
                if (holdJumpTimer >= maxHoldJumpTime)
                {
                    isHoldingJump = false;
                }
                groundHeight = -100;


            }
            pos.y += velocity.y * Time.fixedDeltaTime;     // Add jump force

            if (!isHoldingJump)
            {
                velocity.y += gravity * Time.fixedDeltaTime;  // Add gravity only if player is not holding jump
            }

            Vector2 rayorigin = new Vector2(pos.x + 0.7f, pos.y);            // Ray casting for collsion detection and ground height
            Vector2 rayDirection = Vector2.up;
            float rayDistance = velocity.y * Time.fixedDeltaTime;
            RaycastHit2D hit2D = Physics2D.Raycast(rayorigin, rayDirection, rayDistance,groundLayer);    // Checks for collider

            if (hit2D.collider != null)
            {
                Ground ground = hit2D.collider.gameObject.GetComponent<Ground>();     
                if (ground != null)
                {
                    if (pos.y >= ground.groundHeight)
                    {

                        groundHeight = ground.groundHeight;                   // Check if the player has landed on ground
                        pos.y = groundHeight;
                        velocity.y = 0;
                        isGrounded = true;
                    }

                    fall = ground.GetComponent<GroundFall>();
                    if (fall != null)
                    {
                        fall.player = this;
                    }
                 
                }
            }


            Vector2 wallHitOrg = new Vector2(pos.x, pos.y);
            RaycastHit2D wallHit = Physics2D.Raycast(wallHitOrg,Vector2.right,velocity.x*Time.fixedDeltaTime,groundLayer);
            if (wallHit.collider != null)
            {
                Ground ground = wallHit.collider.gameObject.GetComponent<Ground>();
                if (ground != null)
                {
                    if (pos.y < ground.groundHeight)
                    {
                        velocity.x = 0;
                    }
                }
            }



                                                                         // Check for collision with side wall to check when the player falls and dies

           
        }
        distance += velocity.x * Time.fixedDeltaTime;           // distance meter 

        if (isGrounded)
        {
            float velocityRatio = velocity.x / maxVelocity;
            acceleration  = maxAcceleration*(1-velocityRatio);  // acceleration decreases as velocity increases
            maxHoldJumpTime = maxMaxHoldJumpTime * velocityRatio;
 
            velocity.x += acceleration * Time.fixedDeltaTime;       // velocity of player

            if(velocity.x >= maxVelocity)
            {
                velocity.x = maxVelocity;                          
            }

            Vector2 rayorigin = new Vector2(pos.x - 0.7f, pos.y);
            Vector2 rayDirection = Vector2.up;
            float rayDistance = velocity.y * Time.fixedDeltaTime;
            if (fall != null)
            {
                rayDistance = -fall.fallSpeed * Time.fixedDeltaTime;
            }

            RaycastHit2D hit2D = Physics2D.Raycast(rayorigin, rayDirection, rayDistance);

            if (hit2D.collider == null)              // If hit2D is null it means player is off ground and no collider is detected
            {
                isGrounded = false;
            }
        }


        //Obstacle Collision Check for X axis

        Vector2 obstOrg = new Vector2(pos.x, pos.y);
        RaycastHit2D obstHitX = Physics2D.Raycast(obstOrg,Vector2.right,velocity.x*Time.fixedDeltaTime,obstacleLayer);

        if(obstHitX.collider != null)
        {
            Obstacle obstacle = obstHitX.collider.GetComponent<Obstacle>();
            if(obstacle != null)
            {
                hitObstacle(obstacle);
            }
        }




        //Obstacle Collision Check for Y axis


        
        RaycastHit2D obstHitY = Physics2D.Raycast(obstOrg, Vector2.up, velocity.y * Time.fixedDeltaTime,obstacleLayer);

        if (obstHitY.collider != null)
        {
            Obstacle obstacle = obstHitY.collider.GetComponent<Obstacle>();
            if (obstacle != null)
            {
                hitObstacle(obstacle);
            }
        }









        transform.position = pos;





    }

    void hitObstacle(Obstacle obstacle)
    {
        Destroy(obstacle.gameObject);
        velocity.x *= 0.7f;
    }
}
