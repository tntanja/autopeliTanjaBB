using UnityEngine;

public class AIauto : MonoBehaviour
{

    public Transform[] waypoints;
    public float speed = 10f;
    public float turnSpeed = 5f;

    private int currentWaypointIndex = 0;


    // Update is called once per frame
    void Update()
    {
         if(GameManager.Instance.Phase != RacePhase.Racing)
        {
            return;
        }
        
        Transform target = waypoints[currentWaypointIndex];

        Vector3 targetxz = new Vector3(target.position.x, transform.position.y, target.position.z);
        Vector3 direction = (targetxz - transform.position).normalized;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation,
                            lookRotation, turnSpeed * Time.deltaTime);

        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}
