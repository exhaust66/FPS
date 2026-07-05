using UnityEngine;

public class ArrowBowScript : MonoBehaviour
{
    private Rigidbody rb;

    private float speed = 30f;

    private float deactivate_timer = 3f;

    private float damage = 15f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody> ();

    }
    private void Start()
    {
        Invoke("DeactivateGameObject", deactivate_timer);
    }
    
    public void Launch(Camera main_camera)
    {
        rb.linearVelocity = main_camera.transform.forward * speed;

        transform.LookAt (rb.position + rb.linearVelocity);
    }
    void DeactivateGameObject()
    {
        if (gameObject.activeInHierarchy)
        {
            gameObject.SetActive (false);
        }
    }

    private void OnTriggerEnter(Collider target)
    {
        //later
    }


}
