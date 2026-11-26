using UnityEngine;

public class Weapon
{
    public string name;
    public int durability;

    public Weapon(string name, int durability)
    {
        this.name = name;
        this.durability = durability;
    }
    public bool Use()
    {
        if (durability <= 0) return false;
        durability--;
        return true;
    }

    //public string name = "낡은 검";
    //public int durability = 2;

    //public Weapon(string name, int durability)
    //{
    //    name = "낡은 검";
    //    durability = 2;
    //}
    //public bool Use()
    //{
    //    if (durability <= 0)
    //    {
    //        Debug.Log(name + " 부서짐");
    //        return false;
    //    }
    //    durability--;
    //    Debug.Log(name + " 시용, 남은 내구도" + durability);
    //    return true;
    //}
}
