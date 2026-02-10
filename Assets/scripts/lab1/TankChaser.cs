using UnityEngine;

public class TankChaser : MonoBehaviour
{
    public Transform trackerTarget; // Sleep hier je 'Ghost' object in
    public float speed = 5.0f;
    public float rotSpeed = 2.0f;

    void Update()
    {
        if (trackerTarget == null) return;

        // 1. Richting bepalen naar de Tracker (Negeer weer de hoogte!)
        Vector3 flatTarget = new Vector3(trackerTarget.position.x, transform.position.y, trackerTarget.position.z);
        Vector3 direction = flatTarget - transform.position;

        // 2. Roteren (Smooth)
        if (direction != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * rotSpeed);
        }

        // 3. Rijden
        transform.Translate(0, 0, speed * Time.deltaTime);
    }
}