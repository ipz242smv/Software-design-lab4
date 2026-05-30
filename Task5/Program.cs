using System;
using System.Collections.Generic;

public class DocumentMemento
{
    private readonly string _content;
    private readonly DateTime _savedAt;

    internal DocumentMemento(string content)
    {
        _content = content;
        _savedAt = DateTime.Now;
    }

    public string GetContent() => _content;
    public DateTime GetSavedAt() => _savedAt;

    public override string ToString()
        => $"[{_savedAt:HH:mm:ss}] \"{TruncateContent(20)}\"";

    private string TruncateContent(int maxLen)
        => _content.Length > maxLen
            ? _content[..maxLen] + "…"
            : _content;
}

public class TextDocument
{
    public string Content { get; private set; } = string.Empty;

    public void SetContent(string content)
    {
        Content = content;
    }

    public DocumentMemento CreateSnapshot()
        => new DocumentMemento(Content);

    public void RestoreFromSnapshot(DocumentMemento memento)
    {
        Content = memento.GetContent();
    }
}

public class TextEditor
{
    private readonly TextDocument _document = new TextDocument();

    public string Content => _document.Content;

    public void TypeText(string text)
    {
        var newContent = _document.Content + text;
        _document.SetContent(newContent);
    }

    public void DeleteCharacter()
    {
        if (_document.Content.Length == 0) return;

        var newContent = _document.Content[..^1];
        _document.SetContent(newContent);
    }

    public void ReplaceAll(string newContent)
        => _document.SetContent(newContent);

    public DocumentMemento Save()
        => _document.CreateSnapshot();

    public void Restore(DocumentMemento memento)
        => _document.RestoreFromSnapshot(memento);
}

public class HistoryManager
{
    private readonly TextEditor _editor;
    private readonly Stack<DocumentMemento> _history = new Stack<DocumentMemento>();

    public int HistoryCount => _history.Count;

    public HistoryManager(TextEditor editor)
        => _editor = editor;

    public void Backup()
    {
        var snapshot = _editor.Save();
        _history.Push(snapshot);
        Console.WriteLine($"  Збережено: {snapshot}");
    }

    public bool Undo()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("  Немає що скасовувати.");
            return false;
        }

        var snapshot = _history.Pop();
        _editor.Restore(snapshot);
        Console.WriteLine($"  Відновлено: {snapshot}");
        return true;
    }

    public void PrintHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("  (Історiя порожня)");
            return;
        }

        int i = _history.Count;
        foreach (var entry in _history)
            Console.WriteLine($"  {i--}. {entry}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var editor = new TextEditor();
        var history = new HistoryManager(editor);

        PrintState("Початковий стан", editor);

        history.Backup();

        editor.TypeText("Hello");
        PrintState("Після введення «Hello»", editor);

        history.Backup();

        editor.TypeText(", world!");
        PrintState("Після введення «, world!»", editor);

        history.Backup();

        editor.TypeText(" Як справи?");
        PrintState("Після введення « Як справи?»", editor);

        Console.WriteLine("\nДоступна iсторiя:");
        history.PrintHistory();

        Console.WriteLine("\nСкасування змiн");

        history.Undo();
        PrintState("Після Undo #1", editor);

        history.Undo();
        PrintState("Після Undo #2", editor);

        history.Undo();
        PrintState("Після Undo #3 (до порожнього)", editor);

        history.Undo();

        history.Backup();

        editor.TypeText("Добрий день!");
        PrintState("Після нового введення", editor);

        history.Backup();

        editor.ReplaceAll("Повнiстю новий текст документа.");
        PrintState("Після ReplaceAll", editor);

        history.Undo();
        PrintState("Після Undo в новiй гiлцi", editor);
    }

    static void PrintState(string label, TextEditor editor)
    {
        Console.WriteLine($"\n[{label}]");
        Console.WriteLine($"  Текст: \"{editor.Content}\"");
    }
}