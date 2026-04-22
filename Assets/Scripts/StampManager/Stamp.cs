using UnityEngine;
using UnityEngine.EventSystems;
using System;
using ClumsyWizard.Audio;
using ClumsyWizard.Utilities;

[Flags]
public enum StampType
{
    Reject = 2,
    Accept = 4,
    Guilty = 8,
    Clean = 16
}

public class Stamp : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public enum StampState
    {
        Normal,
        Picked,
        Stamping,
        Moving
    }

    private Animator animator;
    [SerializeField] private CW_AudioPlayer audioPlayer;
    private StampState state;

    private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float moveTime;
    private float currentTime;
    private Vector3 lerpStart;
    private Vector3 lerpTarget;

    private Vector2 startingPosition;
    private Vector2 originalPosition;
    private StampArea area;

    private void Start()
    {
        startingPosition = transform.position;
        originalPosition = transform.position;
        animator = GetComponent<Animator>();   

        rectTransform = GetComponent<RectTransform>(); 

        state = StampState.Normal;
    }

    private void Update()
    {
        if(state != StampState.Moving)
            return;

        if(currentTime >= moveTime)
        {
            state = StampState.Normal;
            startingPosition = transform.position;
            return;
        }
        else
        {
            currentTime += Time.deltaTime;
            transform.position = Vector3.Lerp(lerpStart, lerpTarget, currentTime / moveTime);
        }
    }

    //Stamping
    private void StampPressed()
    {
        if(area == null|| state != StampState.Normal)
            return;

        state = StampState.Stamping;
        animator.SetTrigger("Stamp");
        Invoke("PlaceStamp", 0.3f);
    }

    private void PlaceStamp()
    {
        if(area == null)
            return;
            
        audioPlayer.Play("Stamp");

        Invoke("CompleteStamp", 0.3f);
        Invoke("RemoveStamp", 0.1f);
    }

    private void RemoveStamp()
    {
        MoveTo(originalPosition);
    }

    private void CompleteStamp()
    {
        area.Stamped();
        area = null;
    }

    public void SetArea(StampArea area)
    {
        this.area = area;
    }

    //Events
    public void OnPointerDown(PointerEventData eventData)
    {
        if(state == StampState.Normal)
            StampPressed();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        audioPlayer.Play("Drop");
        StampManager.Instance.SetStamp(this);
        startingPosition = transform.position;

        animator.SetBool("Pick", true);
        canvasGroup.blocksRaycasts = false;

        SetArea(null);

        state = StampState.Picked;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        audioPlayer.Play("Drop");
        state = StampState.Normal;
        StampManager.Instance.SetStamp(null);
        startingPosition = transform.position;

        animator.SetBool("Pick", false);
        canvasGroup.blocksRaycasts = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / StampManager.Instance.CanvasScaleFactor;
    }

    //Movement
    private void MoveTo(Vector3 targetPos)
    {
        state = StampState.Moving;
        lerpStart = transform.position;
        lerpTarget = targetPos;
        currentTime = 0.0f;
    }
    public void ResetPosition()
    {
        transform.position = startingPosition;
    }
}