using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Localization
{
    [CreateAssetMenu(menuName = "Falling Wizard/Game Text", fileName = "Game Text")]
    public class GameText : ScriptableObject
    {
        public const string ResourcePath = "Language/Game Text";

        [Tooltip("Every line of words in the game, in English and Spanish, found by Key.")]
        public List<Line> lines = new List<Line>();

        public Line Find(string key) => lines.Find(line => line != null && line.key == key);

        [Serializable]
        public class Line
        {
            [Tooltip("The name labels ask for this line by; renaming it breaks those labels.")]
            public string key = "";

            [TextArea(1, 8)] public string english = "";

            [TextArea(1, 8)] public string spanish = "";
        }
    }
}
