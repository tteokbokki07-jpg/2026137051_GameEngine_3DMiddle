using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속실습")]
    public void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        Potion potion = new Potion();
        potion.name = "물약";
        potion.heal = 30;

        stone.Use();
        potion.Use();
    }
}
