using UnityEngine;

public class ClassPractice : MonoBehaviour
{
    [ContextMenu("클래스실습")]
    public void ShowWeapon()
    {
        Weapon sword = new Weapon("낡은 검", 2);
        for (int i = 0; i < 3; i++)
        {
            if (sword.Use())
                Debug.Log(sword.name + " 사용, 남은 내구도 " + sword.durability);
            else
                Debug.Log(sword.name + "부서짐");
        }
    }

    //public void ShowWeapon()
    //{
    //    Weapon sword;
    //    Debug.Log(Weapon);
    //    for (int i = 0; i < 3; i++)
    //    {
    //        Weapon.Use();
    //    }
    //}
}
