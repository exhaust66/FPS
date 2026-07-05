using UnityEngine;

public class AttackScript : MonoBehaviour
{
    public float damage = 14f;
    public float radius = 1f;
    public LayerMask layerMask;

    private void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, layerMask);

        if(hits.Length > 0)
        {
            hits[0].GetComponent<HealthScript>().ApplyDamage(damage);
            gameObject.SetActive(false);
        }
    }
}
