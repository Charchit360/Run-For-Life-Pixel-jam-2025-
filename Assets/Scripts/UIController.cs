using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    Player player;
    Text distanceText;
    GameObject resultsPanel;
    
    bool escPress = false;


    Text finalDistanceText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        distanceText = GameObject.Find("Distance Text").GetComponent<Text>();
        finalDistanceText = GameObject.Find("FinalDistanceText").GetComponent<Text>();

        resultsPanel = GameObject.Find("Results");
        resultsPanel.SetActive(false);

        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int distance = (int)player.distance;
        distanceText.text = distance + (" m");

        //if (!player.isDead && SceneManager.GetActiveScene().name == "SampleScene" && !escPress)
        //{                                                                                    // Pause Menu
        //    if(Input.GetKeyDown(KeyCode.Escape))
        //    {
        //        pauseMenuPanel.SetActive(true);
        //        player.velocity.x = 0;
        //        escPress = true;
        //    }
        //    if (Input.GetKeyUp(KeyCode.Escape))
        //    {
        //        escPress = false;
        //    }
        //}

        if (player.isDead)
        {
            resultsPanel.SetActive(true);
            finalDistanceText.text = distance + " m";
        }                                                                                // Result Panel

    }

    public void Quit()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Retry()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
