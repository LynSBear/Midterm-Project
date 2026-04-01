using UnityEngine;

public class MouseClickScript : MonoBehaviour
{
   Vector3 mousePosition;
   RaycastHit2D raycasthit2D;
   Transform preHoverObject, nextHoverObject;



   void Update()
   {
        mousePosition = Input.mousePosition;

        Ray mouseRay = Camera.main.ScreenPointToRay(mousePosition);

        preHoverObject = nextHoverObject;

        raycasthit2D = Physics2D.Raycast(mouseRay.origin, mouseRay.direction);
        nextHoverObject = raycasthit2D ? raycasthit2D.collider.transform : null;

        if (nextHoverObject)
        {
            nextHoverObject.GetComponent<SpriteRenderer>().color = Color.green;

            if (preHoverObject && nextHoverObject && preHoverObject.GetInstanceID() != nextHoverObject.GetInstanceID())
            {
                preHoverObject.GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
        else
        {
            if (preHoverObject)
            {
                preHoverObject.GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
    }
}
