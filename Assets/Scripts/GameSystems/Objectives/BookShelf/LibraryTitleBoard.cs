using System;
using TMPro;
using UnityEngine;

// PasswordText still writes the original colour keys. Only their presentation changes.
[ExecuteAlways]
public sealed class LibraryTitleBoard : MonoBehaviour, ITextPreprocessor
{
    [Serializable]
    public struct Entry
    {
        public Book book;
        public string title;
    }

    public Entry[] catalogue;
    public PasswordText source;

    void OnEnable()
    {
        if (!source || source.passwordText == null) return;
        foreach (var label in source.passwordText)
        {
            if (!label) continue;
            label.textPreprocessor = this;
            label.SetAllDirty();
        }
    }

    public string PreprocessText(string text)
    {
        if (catalogue != null)
            foreach (var entry in catalogue)
                if (entry.book && string.Equals(entry.book.bookColor, text, StringComparison.OrdinalIgnoreCase))
                    return entry.title;
        return text;
    }
}
