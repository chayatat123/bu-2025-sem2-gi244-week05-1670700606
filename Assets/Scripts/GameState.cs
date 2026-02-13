using JetBrains.Annotations;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public int hitCount = 0;
    public const string dog_tag="dog";
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == dog_tag) 
        {
        
        hitCount++;
            Debug.Log("hit =" +  hitCount);

        }
        if (hitCount >= 5) 
        {
            Debug.Log("GAME OVER");
            Time.timeScale = 0;
        }
    }
}
