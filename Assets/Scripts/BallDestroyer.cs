using UnityEngine;

public class BallDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Ball Slot"))
        {
            BallSlot ballSlot = other.GetComponent<BallSlot>();

            if(ballSlot.ball)
            {
                Destroy(ballSlot.ball.gameObject);
            }
        }
    }

}
