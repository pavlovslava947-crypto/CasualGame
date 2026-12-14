using UnityEngine;

public class LineDrawler : MonoBehaviour
{
    [SerializeField] private float _lineLength = 100f;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, Vector3.up * _lineLength);
    }
}
