using System.Globalization;
using System.Text;

namespace TwoKSpeak.Engine.Dictation;

/// <summary>
/// Writes spoken numbers as digits, in English and Czech: "four hundred fifty crowns" → "450 crowns",
/// "dvě stě padesát" → "250". A lone "one" or "zero" (and Czech "jeden", "nula") stays a word, because alone it is
/// usually a pronoun or an idiom ("the one I want", "zero tolerance"); next to another number it is converted too.
/// Ordinals, plurals of scales ("thousands of", "tisíce lidí") and anything ambiguous stay as recognised.
/// </summary>
public static class NumberWords
{
    private enum Kind { Zero, Unit, Teen, Tens, TensUnit, Hundred, Scale }

    /// <param name="NeedsMultiplier">A scale form that only counts after a number ("set", "tisíce", "hundred").</param>
    private sealed record Word(long Value, Kind Kind, bool Czech, bool NeedsMultiplier = false);

    private static readonly Dictionary<string, Word> Lexicon = BuildLexicon();

    private static readonly HashSet<string> Ordinals =
    [
        "first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", "ninth", "tenth",
        "hundredth", "thousandth", "millionth",
    ];

    public static string Apply(string text)
    {
        var tokens = Tokenize(text);
        if (!tokens.Any(t => Parts(t) is { } parts && parts.Any(Lexicon.ContainsKey)))
        {
            return text;
        }

        var output = new StringBuilder(text.Length);
        var i = 0;
        while (i < tokens.Count)
        {
            if (TryParse(tokens, i, out var end, out var number) && !Keep(tokens, i, end, number))
            {
                output.Append(tokens[i].Before).Append(number.Text).Append(tokens[end - 1].After);
                i = end;
            }
            else
            {
                output.Append(tokens[i].Raw);
                i++;
            }
        }
        return output.ToString();
    }

    private sealed record Token(string Raw, string Before, string Core, string After)
    {
        public string Key { get; } = Core.ToLowerInvariant();
        /// <summary>A comma or full stop after this token ends any number running through it.</summary>
        public bool Breaks => After.Trim().Length > 0;
    }

    private readonly record struct Number(string Text, bool Lone);

    /// <summary>Splits on whitespace, keeping each token's own trailing whitespace so the text rebuilds exactly.</summary>
    private static List<Token> Tokenize(string text)
    {
        var tokens = new List<Token>();
        var i = 0;
        while (i < text.Length)
        {
            var start = i;
            while (i < text.Length && !char.IsWhiteSpace(text[i]))
            {
                i++;
            }
            var wordEnd = i;
            while (i < text.Length && char.IsWhiteSpace(text[i]))
            {
                i++;
            }
            var word = text[start..wordEnd];
            var coreStart = 0;
            while (coreStart < word.Length && !char.IsLetterOrDigit(word[coreStart]))
            {
                coreStart++;
            }
            var coreEnd = word.Length;
            while (coreEnd > coreStart && !char.IsLetterOrDigit(word[coreEnd - 1]))
            {
                coreEnd--;
            }
            tokens.Add(new Token(text[start..i], word[..coreStart], word[coreStart..coreEnd], word[coreEnd..] + text[wordEnd..i]));
        }
        return tokens;
    }

    /// <summary>Lone "one", "zero", "jeden", "nula" stay words unless another number stands right beside them.</summary>
    private static bool Keep(List<Token> tokens, int start, int end, Number number)
    {
        if (!number.Lone)
        {
            return false;
        }
        var before = start > 0 && !tokens[start - 1].Breaks && tokens[start].Before.Length == 0 && IsNumeric(tokens[start - 1]);
        var after = end < tokens.Count && !tokens[end - 1].Breaks && tokens[end].Before.Length == 0 && IsNumeric(tokens[end]);
        return !(before || after);
    }

    private static bool IsNumeric(Token token) =>
        token.Core.Length > 0 && (token.Core.All(char.IsDigit) || Parts(token) is { } parts && parts.All(Lexicon.ContainsKey));

    /// <summary>The words in a token: "forty-five" is two.</summary>
    private static string[]? Parts(Token token) =>
        token.Key.Length == 0 ? null : token.Key.Split('-');

    /// <summary>Parses the longest number starting at <paramref name="start"/>; <paramref name="end"/> is the token after it.</summary>
    private static bool TryParse(List<Token> tokens, int start, out int end, out Number number)
    {
        end = start;
        number = default;
        var parser = new Parser();
        var consumedWords = 0;
        var i = start;
        while (i < tokens.Count)
        {
            var token = tokens[i];
            if (i > start && (tokens[i - 1].Breaks || token.Before.Length > 0))
            {
                break;
            }
            // English "a hundred", "four hundred and fifty": glue words that only count inside a number.
            if (token.Key == "a" && consumedWords == 0 && i + 1 < tokens.Count && !token.Breaks
                && Lexicon.TryGetValue(tokens[i + 1].Key, out var next) && !next.Czech && next.Kind is Kind.Hundred or Kind.Scale)
            {
                parser.Article();
                i++;
                continue;
            }
            if (token.Key == "and" && consumedWords > 0 && parser.AcceptsAnd && i + 1 < tokens.Count && !token.Breaks
                && Lexicon.TryGetValue(tokens[i + 1].Key, out var after) && !after.Czech && after.Kind is Kind.Unit or Kind.Teen or Kind.Tens)
            {
                i++;
                continue;
            }
            if (token.Key == "point" && consumedWords > 0 && !token.Breaks && parser.AcceptsPoint
                && TryDecimals(tokens, i + 1, out var decimalsEnd, out var digits))
            {
                parser.Decimals = digits;
                i = decimalsEnd;
                end = i;
                break;
            }

            var parts = Parts(token);
            if (parts is null || !parts.All(Lexicon.ContainsKey) || !parser.TryAdd(parts.Select(p => Lexicon[p])))
            {
                break;
            }
            consumedWords += parts.Length;
            i++;
            end = i;
            // "twenty first" is an ordinal; leave the whole thing as words.
            if (i < tokens.Count && !token.Breaks && Ordinals.Contains(tokens[i].Key))
            {
                return false;
            }
        }

        if (consumedWords == 0 || !parser.Complete)
        {
            return false;
        }
        number = new Number(parser.Format(), Lone: consumedWords == 1 && parser.IsLoneUnit && end - start == 1);
        return true;
    }

    /// <summary>"point five two": single digits after "point".</summary>
    private static bool TryDecimals(List<Token> tokens, int start, out int end, out string digits)
    {
        var builder = new StringBuilder();
        end = start;
        for (var i = start; i < tokens.Count; i++)
        {
            if (i > start && (tokens[i - 1].Breaks || tokens[i].Before.Length > 0))
            {
                break;
            }
            if (!Lexicon.TryGetValue(tokens[i].Key, out var word) || word.Czech || word.Kind is not (Kind.Unit or Kind.Zero))
            {
                break;
            }
            builder.Append(word.Value);
            end = i + 1;
        }
        digits = builder.ToString();
        return digits.Length > 0;
    }

    /// <summary>
    /// Accumulates one number word by word and refuses a word that can't continue it ("five six" is two numbers).
    /// </summary>
    private sealed class Parser
    {
        private long _total;
        private long _current;
        private Kind? _last;
        private long _lastScale = long.MaxValue;
        private bool _article;
        private bool _czech;
        private long? _yearHead; // English years: "nineteen ninety" keeps the first pair here

        public string? Decimals { get; set; }

        public bool Complete => _last is not null && !_article;
        public bool IsLoneUnit => _last is Kind.Unit or Kind.Zero && _total == 0 && _current <= 1;
        public bool AcceptsAnd => _last is Kind.Hundred or Kind.Scale && !_czech;
        public bool AcceptsPoint => !_czech && Decimals is null && _yearHead is null;

        public void Article() => _article = true;

        public bool TryAdd(IEnumerable<Word> words)
        {
            // A hyphenated token is accepted whole or not at all.
            var snapshot = (_total, _current, _last, _lastScale, _article, _czech, _yearHead);
            foreach (var word in words)
            {
                if (!Add(word))
                {
                    (_total, _current, _last, _lastScale, _article, _czech, _yearHead) = snapshot;
                    return false;
                }
            }
            return true;
        }

        private bool Add(Word word)
        {
            if (_last is not null && word.Czech != _czech)
            {
                return false;
            }
            switch (word.Kind)
            {
                case Kind.Zero:
                    if (_last is not null)
                    {
                        return false;
                    }
                    break;
                case Kind.Unit:
                    if (_last is not (null or Kind.Hundred or Kind.Scale or Kind.Tens))
                    {
                        return false;
                    }
                    _current += word.Value;
                    break;
                case Kind.Teen or Kind.Tens or Kind.TensUnit:
                    if (_last is Kind.Teen or Kind.Tens or Kind.TensUnit or Kind.Unit && !_czech && _yearHead is null
                        && _total == 0 && _current is >= 10 and < 100 && word.Kind is Kind.Teen or Kind.Tens)
                    {
                        // "nineteen ninety nine", "twenty twenty four": a year said in pairs.
                        _yearHead = _current;
                        _current = word.Value;
                        break;
                    }
                    if (_last is not (null or Kind.Hundred or Kind.Scale))
                    {
                        return false;
                    }
                    _current += word.Value;
                    break;
                case Kind.Hundred:
                    if (_yearHead is not null || _last is Kind.Hundred || _current >= 100)
                    {
                        return false;
                    }
                    if (_last is null or Kind.Scale && _current == 0)
                    {
                        if (word.NeedsMultiplier && !_article)
                        {
                            return false;
                        }
                        _current = 1;
                    }
                    _current *= word.Value;
                    break;
                case Kind.Scale:
                    if (_yearHead is not null || word.Value >= _lastScale)
                    {
                        return false;
                    }
                    if (_current == 0)
                    {
                        if (_last is not null || (word.NeedsMultiplier && !_article))
                        {
                            return false;
                        }
                        _current = 1;
                    }
                    _total += _current * word.Value;
                    _current = 0;
                    _lastScale = word.Value;
                    break;
            }
            _czech = word.Czech;
            _last = word.Kind;
            _article = false;
            return true;
        }

        public string Format()
        {
            if (_yearHead is { } head)
            {
                return $"{head}{_current:00}";
            }
            var value = _total + _current;
            var text = value >= 10_000
                ? value.ToString("#,0", _czech ? CzechGroups : CultureInfo.InvariantCulture)
                : value.ToString(CultureInfo.InvariantCulture);
            return Decimals is null ? text : $"{text}.{Decimals}";
        }

        private static readonly NumberFormatInfo CzechGroups = new() { NumberGroupSeparator = " " };
    }

    private static Dictionary<string, Word> BuildLexicon()
    {
        var lexicon = new Dictionary<string, Word>();
        void Add(Kind kind, long value, bool czech, params string[] forms)
        {
            foreach (var form in forms)
            {
                lexicon[form] = new Word(value, kind, czech);
            }
        }

        string[] englishUnits = ["one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];
        string[] englishTeens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"];
        string[] englishTens = ["twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
        Add(Kind.Zero, 0, false, "zero");
        for (var i = 0; i < 9; i++)
        {
            Add(Kind.Unit, i + 1, false, englishUnits[i]);
        }
        for (var i = 0; i < 10; i++)
        {
            Add(Kind.Teen, i + 10, false, englishTeens[i]);
        }
        for (var i = 0; i < 8; i++)
        {
            Add(Kind.Tens, (i + 2) * 10, false, englishTens[i]);
        }
        lexicon["hundred"] = new Word(100, Kind.Hundred, false, NeedsMultiplier: true);
        lexicon["thousand"] = new Word(1_000, Kind.Scale, false, NeedsMultiplier: true);
        lexicon["million"] = new Word(1_000_000, Kind.Scale, false, NeedsMultiplier: true);
        lexicon["billion"] = new Word(1_000_000_000, Kind.Scale, false, NeedsMultiplier: true);

        // Czech, with the case forms dictation actually produces. "jednou" (once) is left out on purpose.
        Add(Kind.Zero, 0, true, "nula");
        Add(Kind.Unit, 1, true, "jeden", "jedna", "jedno", "jednoho", "jedné", "jednomu", "jedním", "jednom", "jednu");
        Add(Kind.Unit, 2, true, "dva", "dvě", "dvou", "dvěma");
        Add(Kind.Unit, 3, true, "tři", "tří", "třem", "třemi");
        Add(Kind.Unit, 4, true, "čtyři", "čtyř", "čtyřem", "čtyřmi");
        Add(Kind.Unit, 5, true, "pět", "pěti");
        Add(Kind.Unit, 6, true, "šest", "šesti");
        Add(Kind.Unit, 7, true, "sedm", "sedmi");
        Add(Kind.Unit, 8, true, "osm", "osmi");
        Add(Kind.Unit, 9, true, "devět", "devíti");
        string[] czechTeens = ["deset", "jedenáct", "dvanáct", "třináct", "čtrnáct", "patnáct", "šestnáct", "sedmnáct", "osmnáct", "devatenáct"];
        for (var i = 0; i < 10; i++)
        {
            Add(Kind.Teen, i + 10, true, czechTeens[i], czechTeens[i] + "i");
        }
        string[] czechTens = ["dvacet", "třicet", "čtyřicet", "padesát", "šedesát", "sedmdesát", "osmdesát", "devadesát"];
        string[] czechCompoundUnits = ["jedn", "dva", "tři", "čtyři", "pět", "šest", "sedm", "osm", "devět"];
        for (var i = 0; i < 8; i++)
        {
            var tens = (i + 2) * 10;
            string[] forms = [czechTens[i], czechTens[i] + "i"];
            Add(Kind.Tens, tens, true, forms);
            for (var u = 0; u < 9; u++)
            {
                // "pětadvacet", "jednadvacet": the unit comes first, joined by "a".
                Add(Kind.TensUnit, tens + u + 1, true, forms.Select(f => czechCompoundUnits[u] + "a" + f).ToArray());
            }
        }
        lexicon["sto"] = new Word(100, Kind.Hundred, true);
        foreach (var form in new[] { "sta", "stě", "set", "stech", "stům", "sty" })
        {
            lexicon[form] = new Word(100, Kind.Hundred, true, NeedsMultiplier: true);
        }
        // Scales alone stay words ("tisíc díků", "miliony lidí"); "sto lidí" is 100.
        foreach (var form in new[] { "tisíc", "tisíce", "tisíci", "tisících", "tisícem", "tisícům" })
        {
            lexicon[form] = new Word(1_000, Kind.Scale, true, NeedsMultiplier: true);
        }
        foreach (var form in new[] { "milion", "milión", "miliony", "milionů", "milionu", "milióny", "miliónů", "miliónu" })
        {
            lexicon[form] = new Word(1_000_000, Kind.Scale, true, NeedsMultiplier: true);
        }
        foreach (var form in new[] { "miliarda", "miliardy", "miliard", "miliardu" })
        {
            lexicon[form] = new Word(1_000_000_000, Kind.Scale, true, NeedsMultiplier: true);
        }
        return lexicon;
    }
}
