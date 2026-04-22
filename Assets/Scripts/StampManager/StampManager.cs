using UnityEngine;
using ClumsyWizard.Core;

public class StampManager : CW_Singleton<StampManager>
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform stampArea;
    public float CanvasScaleFactor => canvas.scaleFactor;
    private Canvas canvas;
    private Stamp currentStamp;

    private void Start()
    {
        canvas = canvasRect.GetComponent<Canvas>();    
    }

    public void SetStamp(Stamp stamp)
    {
        if(stamp == null)
        {
            if(!RectTransformUtility.RectangleContainsScreenPoint(stampArea, Input.mousePosition, canvas.worldCamera) && currentStamp != null)
            {
                currentStamp.ResetPosition();
                currentStamp = null;
            }
            return;   
        }
        currentStamp = stamp;
        currentStamp.transform.SetSiblingIndex(3);
    }
}