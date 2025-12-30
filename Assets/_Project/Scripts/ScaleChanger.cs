using DG.Tweening;
using UnityEngine;

public class ScaleChanger : MonoBehaviour
{
    [SerializeField] private float _scaleValue;
    [SerializeField] private float _duration;

    private void Start()
    {
        Change();
    }

    private void Change()
    {
        transform.DOScale(_scaleValue, _duration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
