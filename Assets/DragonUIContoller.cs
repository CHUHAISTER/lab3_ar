using UnityEngine;

public class DragonUIController : MonoBehaviour
{
    public void TakeOff()
    {
        if (DragonController.ActiveDragon != null)
            DragonController.ActiveDragon.OnTakeOff();
    }

    public void Land()
    {
        if (DragonController.ActiveDragon != null)
            DragonController.ActiveDragon.OnLand();
    }

    public void Attack()
    {
        if (DragonController.ActiveDragon != null)
            DragonController.ActiveDragon.OnAttack();
    }
}