using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LetterBox : MonoBehaviour
{
    [SerializeField] private GameObject outline;
    [SerializeField] private Image letterImage;

    public bool HasLetter => letterImage.gameObject.activeSelf;

    public void Initialize(bool isEmpty)
    {
        outline.SetActive(!isEmpty);
        letterImage.gameObject.SetActive(false);
    }

    public void SetLetter(Sprite sprite)
    {
        if(sprite == null)
        {
            letterImage.gameObject.SetActive(false);
        }
        else
        {
            letterImage.gameObject.SetActive(true);
            letterImage.sprite = sprite;
        }
    }

    public void Clear()
    {
        SetLetter(null);
    }
}