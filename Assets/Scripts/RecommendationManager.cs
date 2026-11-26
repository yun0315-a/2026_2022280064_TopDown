
using UnityEngine;

public class RecommendationManager : MonoBehaviour
{
    public bool hasRecommendation = false;

    public void GetRecommendation()
    {
        hasRecommendation = true;
        Debug.Log("촌장의 추천서를 획득했습니다!");
    }

    public bool HasRecommendation()
    {
        return hasRecommendation;
    }
}
