using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TooltipUI : MonoBehaviour
{
    [SerializeField] private Transform tooltipTextList;
    [SerializeField] private TMP_Text tooltipHeader;
    [SerializeField] private GameObject tooltipTextItem;
    [SerializeField] public Canvas canvas;

    private Tooltip tooltip;

    private bool isOpen = false;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isOpen)
        {
            Vector2 mousePosition = Input.mousePosition;
            transform.position = new Vector2(mousePosition.x + 100, mousePosition.y - 60);
        }
    }

    public void OpenTooltip(Tooltip tooltip)
    {
        this.tooltip = tooltip;
        isOpen = true;
        RedrawTooltip();
        gameObject.SetActive(true);
    }

    public void CloseTooltip()
    {
        ClearTooltipData();
        isOpen = false;
        tooltip = null;
        gameObject.SetActive(false);
    }

    public void UpdateTooltipData(Tooltip tooltip)
    {
        if (isOpen)
        {
            this.tooltip = tooltip;
            RedrawTooltip();
        }
    }

    private void RedrawTooltip()
    {
        ClearTooltipData();
        tooltipHeader.text = tooltip.Header;
        foreach (var item in tooltip.TooltipDatas)
        {
            var tooltipItem = Instantiate(tooltipTextItem, tooltipTextList);
            var textboxes = tooltipItem.GetComponentsInChildren<TMP_Text>();
            textboxes[0].text = item.Label;
            textboxes[1].text = item.Value;
        }
    }

    private void ClearTooltipData()
    {
        foreach (Transform child in tooltipTextList)
        {
            Destroy(child.gameObject);
        }
    }
}
