using UnityEngine;

namespace FallingWizard.World
{
    public static class SaveKey
    {
        const float StepsPerBox = 4f;

        public static string For(string prefix, string scene, string id) => $"{prefix}{scene}:{id}";

        public static string For(string prefix, string scene, Vector2 point) =>
            For(prefix, scene, $"{Mathf.RoundToInt(point.x * StepsPerBox)}," +
                               $"{Mathf.RoundToInt(point.y * StepsPerBox)}");
    }
}
