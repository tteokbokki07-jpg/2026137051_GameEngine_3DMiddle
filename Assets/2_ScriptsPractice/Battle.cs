using UnityEngine;

public class Battle : MonoBehaviour
{
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefence = 10;
    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefence = 5;


    void Attack(int turn, Fighter attacker, Fighter target)
    {
        attacker.GetDamageTo(target);
    }
    
    [ContextMenu("전투")]
    void StartBattle()
    {
        Fighter fight = new Fighter("용사", heroHp, heroAttack, heroDefence);
        Fighter monster = new Fighter("슬라임", monsterHp, monsterAttack, monsterDefence);
        //Attack(1, heroAttack, );
    }
}
