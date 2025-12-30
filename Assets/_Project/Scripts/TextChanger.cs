using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _duration;

    private float _delay = 2f;
    private string _message;

    private void Start()
    {
        _message = "123456";
        _text.DOText(_message, _duration).OnComplete(StartNextAnimation);
    }

    private void StartNextAnimation()
    {
        _message = " Text";
        _text.DOText(_message, _duration).SetRelative().SetDelay(_delay).OnComplete(StartFinalAnimation);
    }

    private void StartFinalAnimation()
    {
        _message = "Grechka";
        _text.DOText(_message, _duration, true, ScrambleMode.All).SetDelay(_delay);
    }
}
