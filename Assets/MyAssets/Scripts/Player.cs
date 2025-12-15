using UnityEngine;

public class Player : MonoBehaviour
{

    public float speed = 5f;
    public float turnSpeed = 10f;
    

    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.Phase != RacePhase.Racing)
        {
            return;
        }

        float move = Input.GetAxis("Vertical") * Time.deltaTime * speed;
        float turn = Input.GetAxis("Horizontal") * Time.deltaTime * turnSpeed;

        transform.Translate(0, 0, move);
        transform.Rotate(0, turn, 0);
    }
}
