using UnityEngine;

public class TankWaypointFollower : MonoBehaviour
{
    [Header("Instellingen")]
    public Transform[] waypoints; 
    public float speed = 4.0f;     
    public float rotSpeed = 3.0f;     
    public float stopDistance = 2f;  

    private int currentIndex = 0;   

   void Update()
{
    if (waypoints.Length == 0) return;

    // Pak de positie van de tank en het waypoint, maar negeer de hoogte (Y)
    Vector3 flatTankPos = new Vector3(transform.position.x, 0, transform.position.z);
    Vector3 flatWaypointPos = new Vector3(waypoints[currentIndex].position.x, 0, waypoints[currentIndex].position.z);

    // 1. Richting bepalen (nu op basis van de platte posities)
    Vector3 targetDirection = flatWaypointPos - flatTankPos;

    if (targetDirection != Vector3.zero)
    {
        Quaternion lookRotation = Quaternion.LookRotation(targetDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotSpeed);
    }

    // 2. Altijd vooruit rijden
    transform.Translate(0, 0, speed * Time.deltaTime);

    // 3. Afstand checken (ook op de platte vlakte)
    float distance = Vector3.Distance(flatTankPos, flatWaypointPos);
    
    // TIP: Zet deze stopDistance in de inspector op minimaal 1.5
    if (distance < stopDistance)
    {
        currentIndex = (currentIndex + 1) % waypoints.Length;
    }
}
}