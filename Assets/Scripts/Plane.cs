using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Plane : MonoBehaviour
{
   private bool isLevelCompleted = false;
    void OnCollisionEnter(Collision other)
    {
        Debug.Log("Ball collided with plane");
        // Check if the colliding object has the "Ball" tag.
        if (other.gameObject.tag == "Ball")
        {
            
            Debug.Log("Ball collided on plane");
             int currentLevel = GameManager.instance.currentLevel;
             //if(currentLevel == 23)
             //{
             //   StartCoroutine(RedirectToMainMenu());
             //}

           if(!isLevelCompleted)
           {
              
                UIManager.instance.UpdateSuccessPanel();
                Debug.Log("UpdateSucess");
              isLevelCompleted= true;
           }
           
        }
    }


    private IEnumerator RedirectToMainMenu(){
        yield return new WaitForSeconds(2f);
        UIManager.instance.OnPressMainMenuButton();
    }

    
}
