using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameobjectScroller : MonoBehaviour
{
    [SerializeField] private List<GameObject> objectsToEnable = new();
    [SerializeField] private UnityEvent onComplete;

    private int _currentIndex = -1;

    public void StartSequence()
    {
        _currentIndex = -1;
        Next();
    }

    public void Next()
    {
        if (_currentIndex >= 0 && _currentIndex < objectsToEnable.Count)
            objectsToEnable[_currentIndex].SetActive(false);

        _currentIndex++;

        if (_currentIndex >= objectsToEnable.Count)
        {
            onComplete?.Invoke();
            return;
        }

        objectsToEnable[_currentIndex].SetActive(true);
    }
}