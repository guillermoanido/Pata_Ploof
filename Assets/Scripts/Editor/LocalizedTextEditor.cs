using FallingWizard.Localization;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace FallingWizard.EditorTools
{
    [CustomEditor(typeof(LocalizedText))]
    public class LocalizedTextEditor : Editor
    {
        const string KeyField = "key";
        const string LinesField = "lines";
        const string EnglishField = "english";
        const string SpanishField = "spanish";

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty key = serializedObject.FindProperty(KeyField);
            EditorGUILayout.PropertyField(key);
            serializedObject.ApplyModifiedProperties();

            GameText book = Resources.Load<GameText>(GameText.ResourcePath);

            if (book == null)
            {
                EditorGUILayout.HelpBox($"There is no Game Text at {TextBook.AssetPath}.", MessageType.Warning);
                return;
            }

            if (string.IsNullOrEmpty(key.stringValue))
            {
                EditorGUILayout.HelpBox("No Key, so this label is left alone in every language.", MessageType.Info);
                return;
            }

            ShowLine(new SerializedObject(book), key.stringValue);
        }

        void ShowLine(SerializedObject book, string key)
        {
            SerializedProperty line = FindLine(book, key);

            if (line == null)
            {
                OfferNewLine(book, key);
                return;
            }

            SerializedProperty english = line.FindPropertyRelative(EnglishField);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(english);
            EditorGUILayout.PropertyField(line.FindPropertyRelative(SpanishField));

            if (EditorGUI.EndChangeCheck() && book.ApplyModifiedProperties())
                ShowInLabel(english.stringValue);

            if (GUILayout.Button("Show every line in Game Text"))
                Selection.activeObject = book.targetObject;
        }

        static SerializedProperty FindLine(SerializedObject book, string key)
        {
            SerializedProperty lines = book.FindProperty(LinesField);

            for (int i = 0; i < lines.arraySize; i++)
            {
                SerializedProperty line = lines.GetArrayElementAtIndex(i);

                if (line.FindPropertyRelative(KeyField).stringValue == key)
                    return line;
            }

            return null;
        }

        void OfferNewLine(SerializedObject book, string key)
        {
            EditorGUILayout.HelpBox($"Game Text has no line keyed '{key}' yet, so the game " +
                                    "would show the key itself.", MessageType.Warning);

            if (!GUILayout.Button("Add this line to Game Text"))
                return;

            SerializedProperty lines = book.FindProperty(LinesField);
            lines.arraySize++;

            SerializedProperty line = lines.GetArrayElementAtIndex(lines.arraySize - 1);
            line.FindPropertyRelative(KeyField).stringValue = key;
            line.FindPropertyRelative(EnglishField).stringValue = LabelWords();
            line.FindPropertyRelative(SpanishField).stringValue = string.Empty;
            book.ApplyModifiedProperties();
        }

        void ShowInLabel(string english)
        {
            TMP_Text text = Label();

            if (text == null)
                return;

            Undo.RecordObject(text, "Edit text");
            text.text = english;
            PrefabUtility.RecordPrefabInstancePropertyModifications(text);
        }

        string LabelWords()
        {
            TMP_Text text = Label();
            return text != null ? text.text : string.Empty;
        }

        TMP_Text Label() => ((LocalizedText)target).GetComponent<TMP_Text>();
    }
}
