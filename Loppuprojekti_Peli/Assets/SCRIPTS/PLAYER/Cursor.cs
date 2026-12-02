using UnityEngine;

public class CursorUI: MonoBehaviour
{
    void Start()
    {
        // Piilottaa oikean hiiren osoittimen
        Cursor.visible = false;
    }
    void Update()
    {
        // Siirt‰‰ UI-kuvan hiiren sijaintiin
        transform.position = Input.mousePosition;
    }
}

