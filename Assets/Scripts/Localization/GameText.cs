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
        [SerializeField] List<Line> lines = new List<Line>();

        public IReadOnlyList<Line> Lines => lines;

        [Serializable]
        public class Line
        {
            [Tooltip("The name labels ask for this line by; renaming it breaks those labels.")]
            [SerializeField] string key = "";

            [Tooltip("The words shown when the game is in English.")]
            [SerializeField, TextArea(1, 8)] string english = "";

            [Tooltip("The words shown when the game is in Spanish.")]
            [SerializeField, TextArea(1, 8)] string spanish = "";

            public string Key => key;

            public string WordsIn(Language language) => language == Language.Spanish ? spanish : english;
        }
    }
}
