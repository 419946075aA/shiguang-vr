using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Shiguang.Ch04
{
    [Serializable]
    public sealed class SeventhStatementFragment
    {
        public string id;
        public string name;
        public string text;
    }

    [Serializable]
    public sealed class SeventhStatementData
    {
        public string initial;
        public int initialDisplayCount;
        public int minimum;
        public int maximum;
        public SeventhStatementFragment[] fragments;
    }

    [Serializable]
    public sealed class SeventhEndingContent
    {
        public string id;
        public string title;
        public string card;
        public string mail;
        public string luo;
        public string zhou;
        public string monologue;
        public string glassExtra;
    }

    [Serializable]
    public sealed class SeventhEndingData
    {
        public string back;
        public SeventhEndingContent[] endings;
    }

    public sealed class SeventhContent
    {
        public SeventhStatementData Statements { get; }
        public SeventhEndingData Endings { get; }

        private SeventhContent(SeventhStatementData statements, SeventhEndingData endings)
        {
            Statements = statements;
            Endings = endings;
        }

        public static SeventhContent Load()
        {
            TextAsset statementAsset = Resources.Load<TextAsset>("Content/ch04_statements");
            TextAsset endingAsset = Resources.Load<TextAsset>("Content/ch04_endings");
            if (statementAsset == null || endingAsset == null)
                throw new InvalidOperationException("CH04 content is missing");
            return new SeventhContent(
                JsonUtility.FromJson<SeventhStatementData>(statementAsset.text),
                JsonUtility.FromJson<SeventhEndingData>(endingAsset.text));
        }

        public SeventhEndingContent Ending(string id) => Endings.endings.FirstOrDefault(item => item.id == id);

        public int StatementCount(string[] ids)
        {
            int count = Statements.initialDisplayCount;
            foreach (string id in ids ?? Array.Empty<string>())
            {
                SeventhStatementFragment fragment = Statements.fragments.FirstOrDefault(item => item.id == id);
                if (fragment != null)
                    count += CountWithoutPunctuation(fragment.text);
            }
            return count;
        }

        public int FragmentLength(string id)
        {
            SeventhStatementFragment fragment = Statements.fragments.FirstOrDefault(item => item.id == id);
            return fragment == null ? 0 : CountWithoutPunctuation(fragment.text);
        }

        public string StatementType(string[] ids)
        {
            if (ids == null || ids.Length == 0) return "glass";
            bool legacy = ids.Contains("A") || ids.Contains("B") || ids.Contains("E");
            bool glass = ids.Contains("C");
            bool renewal = ids.Contains("F");
            if (renewal) return "renewal";
            if (legacy && (glass || ids.Contains("D"))) return "mixed";
            if (legacy) return "legacy";
            return glass ? "glass" : "mixed";
        }

        private static int CountWithoutPunctuation(string value)
        {
            return Regex.Replace(value ?? string.Empty, "[\\s，。；：“”、（）《》—…！？,.!?;:\\-]", string.Empty).Length;
        }
    }
}
