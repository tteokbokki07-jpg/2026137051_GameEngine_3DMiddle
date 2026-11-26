using UnityEngine;

public class FunctionPractice : MonoBehaviour
{
    public int score = 0;
    string GetGrade(int score)
    {
        if (score >= 90) return "A";
        if (score >= 70) return "B";
        return "C";
    }

    [ContextMenu("함수실습")]
    public void ShowGrades()
    {
        Debug.Log(score + "점 : " +  GetGrade(score));
        
        Debug.Log("90점 : " +  GetGrade(90) +
            "\n70점 : " +  GetGrade(70) + 
            "\n0점 : " +  GetGrade(0));
    }




}
