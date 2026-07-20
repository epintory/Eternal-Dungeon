using UnityEngine;
using PathCreation;

public class Ball : MonoBehaviour
{
    private GameProperties gameProperties;
    public bool isSpawning;
    private float upScaleCounter;

    private void Start()
    {
        gameProperties = FindFirstObjectByType<GameProperties>();
    }
    private void Update()
    {
        if(isSpawning)
        {
            upScaleCounter += gameProperties.ballUpScaleSpeed * Time.deltaTime;
            if (upScaleCounter >= 1)
            {
                isSpawning = false;
                return;
            }
            transform.localScale = Vector3.one * upScaleCounter;

        }
    }

}
