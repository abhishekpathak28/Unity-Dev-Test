using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;

[Serializable]
public class BottomTab
{
    [Header("UI References")]
    public Button tabButton;           
    public RectTransform iconRect;     
    // public CanvasGroup textAlpha;      
    public Image bgPanel;
    [Header("Game Panel")]
    public GameObject associatedPanel;
}

public class FooterTabsManager : MonoBehaviour
{
    public List<BottomTab> tabs = new List<BottomTab>();
    
    [Header("Animation Settings")]
    public float animDuration = 0.3f;
    public float activeYOffset = 25f;  
    public float inactiveYOffset = 0f; 
    public float activeScale = 1.2f; 
    public float inactiveScale = 1.0f;

    [Header("Colors (Optional)")]
    public Color activeBgColor = new Color(0.4f, 0.7f, 1f, 1f);
    public Color inactiveBgColor = new Color(0.1f, 0.4f, 0.8f, 1f);

    private int currentTabIndex = -1;
    
    void Start()
    {
        for(int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            tabs[i].tabButton.onClick.AddListener(()=>SelectTab(index));
        }
        SelectTab(1, true);
    }

    public void SelectTab(int index, bool instant = false)
    {

        if (index == currentTabIndex) return; 
        currentTabIndex = index;
        
        float duration = instant ? 0f : animDuration;

        for (int i = 0; i < tabs.Count; i++)
        {
            bool isActive = (i == index);
            BottomTab tab = tabs[i];

            tab.iconRect.DOKill();
            // if (tab.textAlpha != null) tab.textAlpha.DOKill();
            if (tab.bgPanel != null) tab.bgPanel.DOKill();

            float targetY = isActive ? activeYOffset : inactiveYOffset;
            tab.iconRect.DOAnchorPosY(targetY, duration).SetEase(Ease.OutBack);


            float targetScale = isActive ? activeScale : inactiveScale;
            tab.iconRect.DOScale(targetScale, duration).SetEase(Ease.OutBack);

            // if (tab.textAlpha != null)
            // {
            //     float targetAlpha = isActive ? 1f : 0f;
            //     tab.textAlpha.DOFade(targetAlpha, duration);
            // }

            if (tab.bgPanel != null)
            {
                Color targetColor = isActive ? activeBgColor : inactiveBgColor;
                tab.bgPanel.DOColor(targetColor, duration);
            }
            if (tab.associatedPanel != null)
            {
                tab.associatedPanel.SetActive(isActive);
            }
        }
    }
}
