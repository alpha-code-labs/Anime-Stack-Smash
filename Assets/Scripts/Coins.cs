using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coins : MonoBehaviour
{
    public int scoreValue = 1; // Points per coin
    public float rotationSpeed = 100f; // Speed of rotation

    private Transform parentShape; // Reference to the parent cube

    public bool scoreMode= true;
    
    void Start()
    {
        scoreValue = 1;
        parentShape = transform.parent; // Get the parent (cube)
        //Debug.Log("parentshape" + parentShape.name);
    }

    void Update()
    {
        if (parentShape != null)
        {
            // Rotate with the parent cube
            transform.RotateAround(parentShape.position, Vector3.up, rotationSpeed * Time.deltaTime);
        }
        //if (parentShape != null)
        //{
        //    // Rotate with the parent cube
        //    transform.RotateAround(parentShape.position, Vector3.up, rotationSpeed * Time.deltaTime);
        //}

        if (scoreMode)
        {
            Debug.Log(BallController.instance.coinNextPos.position);
            transform.position = Vector3.MoveTowards(transform.position, BallController.instance.coinNextPos.position, Time.deltaTime * 75f);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 3.5f);
        }
        //if (parentShape != null)
        //{
        //    // Rotate with the parent cube
        //    transform.RotateAround(parentShape.position, Vector3.up, rotationSpeed * Time.deltaTime);
        //}

        //if (scoreMode)
        //{
        //    Debug.Log(BallController.instance.coinNextPos.position);
        //    transform.position = Vector3.MoveTowards(transform.position, BallController.instance.coinNextPos.position, Time.deltaTime * 75f);
        //    transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 3.5f);
        //}
    }

   
     private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        

        if (other.CompareTag("Ball")) // Ensure the ball has the "Ball" tag
        {
            UIManager.instance.UpdateScore(scoreValue); // Update Score
            Debug.Log("Coins Animation");
;            StartCoroutine(MoveCoinAndDestroy());


            //Destroy(gameObject); // Destroy the coin
        }
    }

    private IEnumerator MoveCoinAndDestroy()
    {
        GameObject coin = gameObject;
        float duration = 0.5f;
        float elapsedTime = 0f;
        Vector3 startPosition = coin.transform.position;
        Vector3 targetPosition = BallController.instance.coinNextPos.position;

        while (elapsedTime < duration)
        {
            coin.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        coin.transform.position = targetPosition;
        Destroy(coin, 0.1f);
    }
}
