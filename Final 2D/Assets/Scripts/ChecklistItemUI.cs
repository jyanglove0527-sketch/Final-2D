using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    private void Awake()
    {
        if (_itemImage == null) _itemImage = GetComponent<Image>();
        if (_checkImage == null) _checkImage = transform.Find("Check").GetComponent<Image>();
    }

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.
        _requiredItem = itemObject;

        // Change our item sprite to the itemObject's SpriteRenderer's sprite.
        _itemImage.sprite = itemObject.GetComponent<SpriteRenderer>().sprite;
    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        // Change our checkbox sprite to the filled checkbox version.
        _checkImage.sprite = _filledCheckSprite;
    }

}
