using UnityEngine;

public class Spectators : MonoBehaviour
{

    private CrowdScript crowd;

    private float angle;
    private float startingYPosition;

    private float yOffset;




    private void Start()
    {
        crowd = FindAnyObjectByType<CrowdScript>();

        startingYPosition = transform.position.y;
    }



    private void Update()
    {
        if (crowd == null) return;
        float yBase = startingYPosition + crowd.maximumHeight;
        angle += crowd.currentSpeedFactor * 5f * Time.unscaledDeltaTime;
        transform.position = new Vector3(transform.position.x,
            yBase + Mathf.Sin(angle) * crowd.maximumHeight, transform.position.z);
    }




}
