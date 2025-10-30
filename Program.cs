var tests = new[]
     {
            ("dogcatcatcodecatdog", ["cat","dog"], [0,13]),
            ("barfoobazbitbyte", ["dog","cat"], []),
            ("catdogcat", ["cat","dog"], [0]),
            ("a", new[] {"a"}, new[] {0})
        };

foreach (var (s, words, expected) in tests)
{
    var ans = SubstringFinder.FindSubstring(s, words);
    bool ok = SubstringFinder.ArraysEqual(ans.ToArray(), expected);

    Console.WriteLine($"[{string.Join(",", ans)}]  {(ok ? "OK" : "FAIL")}");
}

public class SubstringFinder
{
    public static IList<int> FindSubstring(string s, string[] words)
    {
        var result = new List<int>();
        if (string.IsNullOrEmpty(s) || words.Length == 0) return result;

        int wordLen = words[0].Length;
        int numWords = words.Length;
        int totalLen = wordLen * numWords;

        if (s.Length < totalLen) return result;

        // Count required frequency
        var required = new Dictionary<string, int>();
        foreach (string w in words)
            required[w] = required.GetValueOrDefault(w, 0) + 1;

        // Try every possible starting position
        for (var i = 0; i <= s.Length - totalLen; i++)
        {
            var seen = new Dictionary<string, int>();
            var j = 0;

            // Check k words in this window
            while (j < numWords)
            {
                var start = i + j * wordLen;
                var word = s.Substring(start, wordLen);

                if (!required.ContainsKey(word)) break;

                seen[word] = seen.GetValueOrDefault(word, 0) + 1;
                if (seen[word] > required[word]) break;

                j++;
            }

            if (j == numWords && DictionariesEqual(seen, required))
                result.Add(i);
        }

        return result;
    }

    private static bool DictionariesEqual(Dictionary<string, int> a, Dictionary<string, int> b)
    {
        if (a.Count != b.Count) return false;
        foreach (var kvp in a)
            if (!b.TryGetValue(kvp.Key, out int count) || count != kvp.Value)
                return false;
        return true;
    }

    public static bool ArraysEqual(int[] a, int[] b)
    {
        if (a.Length != b.Length) return false;
        Array.Sort(a); Array.Sort(b);
        for (var i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }
}