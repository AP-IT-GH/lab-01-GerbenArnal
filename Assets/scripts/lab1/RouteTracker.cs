using UnityEngine;

public class RouteTracker : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 6.0f;
    public float reachDistance = 0.5f;

    public Transform tankToWaitFor; // Sleep je ECHTE tank hierin
    float maxDistanceGap = 10.0f;
    
    private int currentIdx = 0;

    void Update()
    {
        if (waypoints.Length == 0) return;


        if (Vector3.Distance(transform.position, tankToWaitFor.position) > maxDistanceGap) 
   {
       return; // Stop met bewegen tot de tank dichterbij is
   }
        // Het doel van de tracker
        Vector3 target = waypoints[currentIdx].position;
        // We houden de hoogte gelijk aan de tracker zelf (voorkomt grond-problemen)
        target.y = transform.position.y;

        // Beweeg de tracker direct naar het punt (zonder rotatie/fysica gedoe)
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // Check of de tracker er is
        if (Vector3.Distance(transform.position, target) < reachDistance)
        {
            currentIdx = (currentIdx + 1) % waypoints.Length;
        }
    }
}