using UnityEngine;
using UnityEngine.EventSystems;

// SAHİBİ: Hamza — ana menü butonları: üstüne gelince hafifçe büyür
public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private float target = 1f;

    public void OnPointerEnter(PointerEventData eventData) { target = 1.06f; }
    public void OnPointerExit(PointerEventData eventData) { target = 1f; }

    void Update()
    {
        float s = Mathf.Lerp(transform.localScale.x, target, Time.unscaledDeltaTime * 12f);
        transform.localScale = new Vector3(s, s, 1f);
    }
}
