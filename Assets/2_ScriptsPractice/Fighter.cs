using UnityEngine;

public class Fighter
{
    string name;
    int hp;
    int attack;
    int defence;

    public Fighter(string name, int hp, int attack, int defence)
    {
        this.name = name;
        this.hp = hp;
        this.attack = attack;
        this.defence = defence;
    }
    public int GetDamageTo(Fighter target)
    {  //내 attack 에서 target 의 defense 를 뺀 값을 돌려줌.
        //그 값이 1 보다 작으면 1 을 돌려줌
        Mathf.Max(attack - target.defence, 1);
        return 0;
    }
    public void TakeDamage(int damage)
    {  //내 hp 에서 damage 를 뺌. 0 보다 작아지면 0 으로 바꿈
        Mathf.Max(hp -  damage, 0);
        return;
    }
    public bool IsDead()
    {  //hp 가 0 이하이면 true, 아니면 false 를 돌려줌
        if (hp > 0) return false;
        return true;
    }
}
