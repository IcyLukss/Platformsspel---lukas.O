using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] int playerHealth = 5;
    [SerializeField] float  invulnerableTime= 3f;
    bool isInvulnerble;
    int startHealth;

    void Start()
    {
        startHealth = playerHealth;
    }

    public void RestartHealth()
    {
        playerHealth = startHealth;
    }

    public void ChangeHealth()
    {
        if(playerHealth <=0)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if(!isInvulnerble)
        {
            playerHealth--;
            isInvulnerble = true;
            Invoke("CancelIvulnerability", invulnerableTime);
            Debug.Log(playerHealth);
        }
    }

    void CancelIvulnerability()
    {
        isInvulnerble = false;
    }
    


}

