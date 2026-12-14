using System.Xml.Linq;
using System.Xml;
using System.Text;
using Screenwriter.Core.Documents;

namespace Screenwriter.Editor;

public static class ScreenplayImportParser
{
    public const long MaximumImportFileBytes = 25L * 1024 * 1024;

    public static ScriptDocument Parse(string path, string content)
    {
        if (Encoding.UTF8.GetByteCount(content) > MaximumImportFileBytes)
            throw new InvalidDataException("Screenplay files cannot be larger than 25 MB.");

        var document = Path.GetExtension(path).Equals(".fdx", StringComparison.OrdinalIgnoreCase)
            ? ParseFinalDraft(content)
            : ParseText(content);
        document.Title = Path.GetFileNameWithoutExtension(path);
        return document;
    }

    private static ScriptDocument ParseFinalDraft(string content)
    {
        using var textReader = new StringReader(content);
        using var xmlReader = XmlReader.Create(textReader, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = MaximumImportFileBytes,
            MaxCharactersFromEntities = MaximumImportFileBytes
        });
        var xml = XDocument.Load(xmlReader, LoadOptions.None);
        var paragraphs = xml.Descendants().Where(element => element.Name.LocalName == "Paragraph");
        var elements = new List<ScriptElement>();
        foreach (var paragraph in paragraphs)
        {
            var type = paragraph.Attribute("Type")?.Value switch
            {
                "Scene Heading" => ScriptElementType.SceneHeading,
                "Character" => ScriptElementType.Character,
                "Dialogue" => ScriptElementType.Dialogue,
                "Parenthetical" => ScriptElementType.Parenthetical,
                "Transition" => ScriptElementType.Transition,
                "Shot" => ScriptElementType.Shot,
                "Act" => ScriptElementType.ActHeading,
                "Lyrics" => ScriptElementType.Lyrics,
                _ => ScriptElementType.Action
            };
            var text = string.Concat(paragraph.Descendants().Where(element => element.Name.LocalName == "Text")
                .Select(element => element.Value))
                .Trim();
            if (text.Length > 0)
                elements.Add(new ScriptElement { Type = type, Text = text });
        }

        return new ScriptDocument { FormatProfile = "movie", Text = string.Join('\n', elements.Select(element => element.Text)), Elements = elements };
    }

    private static ScriptDocument ParseText(string content)
    {
        var lines = content.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
        var elements = new List<ScriptElement>(lines.Length);
        var inDialogue = false;
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index].TrimEnd();
            var trimmed = line.Trim();
            var type = ScriptElementType.Action;
            if (IsSceneHeading(trimmed))
            {
                type = ScriptElementType.SceneHeading;
                inDialogue = false;
            }
            else if (trimmed.StartsWith('>'))
            {
                type = ScriptElementType.Transition;
                inDialogue = false;
            }
            else if (trimmed.StartsWith('(') && trimmed.EndsWith(')'))
                type = ScriptElementType.Parenthetical;
            else if (IsCharacterCue(lines, index))
            {
                type = ScriptElementType.Character;
                inDialogue = true;
            }
            else if (string.IsNullOrWhiteSpace(trimmed))
            {
                if (elements.LastOrDefault()?.Type is not (ScriptElementType.Character or ScriptElementType.Parenthetical))
                    inDialogue = false;
            }
            else if (inDialogue)
                type = ScriptElementType.Dialogue;

            elements.Add(new ScriptElement { Type = type, Text = line.TrimStart('.') });
        }

        return new ScriptDocument { FormatProfile = "movie", Text = string.Join('\n', elements.Select(element => element.Text)), Elements = elements };
    }

    private static bool IsSceneHeading(string value) =>
        value.StartsWith('.') ||
        value.StartsWith("INT.", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("EXT.", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("INT/EXT.", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("I/E.", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("EST.", StringComparison.OrdinalIgnoreCase);

    private static bool IsCharacterCue(string[] lines, int index)
    {
        var value = lines[index].Trim();
        if (value.Length is 0 or > 38 || value != value.ToUpperInvariant() || IsSceneHeading(value)
            || value.StartsWith('(') || value.StartsWith('>') || value.EndsWith(':'))
            return false;

        var next = index + 1;
        while (next < lines.Length && string.IsNullOrWhiteSpace(lines[next]))
            next++;
        return next < lines.Length && !string.IsNullOrWhiteSpace(lines[next]);
    }

}
