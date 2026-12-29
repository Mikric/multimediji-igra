using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class DestructableCrate : MonoBehaviour
{
    [SerializeField] private Transform crateDestroyedPrefab;
    public static event EventHandler OnAnyDestroy;

    private GridPosition gridPosition;

    private void Start()
    {
       gridPosition= LevelGrid.Instance.GetGridPosition(transform.position);
    }

    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }
    public void Damage()
    {
        Transform crateDestroyedTransform=Instantiate(crateDestroyedPrefab,transform.position,transform.rotation);
        ApplyExplosionToChildren(crateDestroyedTransform,150f,transform.position,10);
        Destroy(gameObject);
        OnAnyDestroy.Invoke(this, EventArgs.Empty);
    }
    private void ApplyExplosionToChildren(Transform root, float explosionForce, Vector3 explosionPosition, float explosionRange)
    {
        foreach (Transform child in root)
        {
            if (child.TryGetComponent<Rigidbody>(out Rigidbody childRigidbody))
            {
                childRigidbody.AddExplosionForce(explosionForce, explosionPosition, explosionRange);
            }
            ApplyExplosionToChildren(child, explosionForce, explosionPosition, explosionRange);
        }
    }
}
