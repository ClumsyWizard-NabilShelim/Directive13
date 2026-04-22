using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

public class StampArea : MonoBehaviour, IDropHandler
{
    [SerializeField]private StampType stampType;
    public Action<StampType> OnStamped;

    [SerializeField] private Image mark;

    private bool canBeStamped;

    public void OnDrop(PointerEventData data)
    {
        if (data.pointerDrag != null && canBeStamped)
        {
            if(data.pointerDrag.CompareTag("Stamp"))
                data.pointerDrag.GetComponent<Stamp>().SetArea(this);
        }
    }

    public void Stamped()
    {
        mark.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
        Invoke("DelayedStampComplete", 1.0f);
    }

    private void DelayedStampComplete()
    {
        OnStamped?.Invoke(stampType);
    }

    public void Clear()
    {
        Destroy(mark.gameObject);
    }

    public void SetCanBeStamped(bool canBeStamped)
    {
        this.canBeStamped = canBeStamped;
    }
}
