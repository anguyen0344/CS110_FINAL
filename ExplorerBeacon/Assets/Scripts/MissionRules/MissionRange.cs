using UnityEngine;

  // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static class MissionRange
    {
        public static bool IsInRange(float distance, float maxDistance)
        {
            return distance <= maxDistance;
        }
    }
