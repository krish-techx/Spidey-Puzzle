using UnityEngine;

public class Spidey : MonoBehaviour
{
    [HideInInspector] public Transform target = null;

    private void Update()
    {
        if (target == null)
            return;

        if (transform.position != target.position)
            transform.position = Vector3.MoveTowards(transform.position, target.position, 5.0f * Time.deltaTime);
    }
}
