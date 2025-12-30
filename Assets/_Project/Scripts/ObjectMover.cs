using DG.Tweening;
using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    [SerializeField] private Vector3 _position;
    [SerializeField] private float _duration;

    private void Start()
    {
        Move();
    }

    private void Move()
    {
        transform.DOMove(_position, _duration).SetEase(Ease.Linear);
    }
}
