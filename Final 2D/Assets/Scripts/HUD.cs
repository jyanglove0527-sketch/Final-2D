using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _timerText;
        [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    private void Awake()
    {
        if (_timerText == null)
        {
            _timerText = GameObject.Find("Text_Timer").GetComponent<TMP_Text>();
        }
    }

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items', create a new ChecklistItemUI GameObject
        //      under _checklistParent and set up its required item.
        foreach (GameObject item in items)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab, _checklistParent);
            checklistItem.SetItem(item);
            _checklistItems.Add(checklistItem);
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem whose required item matches the kicked item.
        // (The kicked item is a copy of the prefab in the scene, so we compare sprites.)
        Sprite kickedSprite = item.GetComponent<SpriteRenderer>().sprite;
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            Sprite requiredSprite = checklistItem._requiredItem.GetComponent<SpriteRenderer>().sprite;
            if (requiredSprite == kickedSprite)
            {
                // Tell that item we found it!
                checklistItem.FoundItem();
            }
        }
    }

    // ------------------------------------------------------------------------
        public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text. (Milestone 2)
        _commonPointsText.text = "Common: " + commonPoints;
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        _rarePointsText.text = "Rare: " + rarePoints;
    }
    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        if (timeLeft < 0f) timeLeft = 0f;
        _timerText.text = timeLeft.ToString("00.00");
    }
}
