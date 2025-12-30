using DG.Tweening;
using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    [SerializeField] private float _targetAngle;
    [SerializeField] private float _duration;

    private void Start()
    {
        Rotate();
    }

    private void Rotate()
    {
        transform.DORotate(new Vector3(0, _targetAngle, 0), _duration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
    }
}
