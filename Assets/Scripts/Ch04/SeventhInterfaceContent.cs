using System;
using System.Linq;
using UnityEngine;

namespace Shiguang.Ch04
{
    [Serializable]
    public sealed class SeventhTextSet
    {
        public string id;
        public string[] lines;
    }

    [Serializable]
    public sealed class SeventhVersion
    {
        public string name;
        public string time;
        public string author;
        public string note;
        public string courtyard;
        public string ramp;
        public string glass;
        public string title;
    }

    [Serializable]
    public sealed class SeventhMail
    {
        public string id;
        public string sender;
        public string recipient;
        public string time;
        public string subject;
        public string body;
        public string attachment;
    }

    [Serializable]
    public sealed class SeventhMailData
    {
        public SeventhMail[] mail;
    }

    [Serializable]
    public sealed class SeventhOption
    {
        public string text;
        public string effect;
        public string[] replies;
    }

    [Serializable]
    public sealed class SeventhConversation
    {
        public string id;
        public string name;
        public string[] initial;
        public SeventhOption[] options;
    }

    [Serializable]
    public sealed class SeventhConversationData
    {
        public SeventhConversation[] conversations;
    }

    [Serializable]
    public sealed class SeventhInterfaceContent
    {
        public string cadApp;
        public string driveApp;
        public string plotterApp;
        public string platformApp;
        public string mailApp;
        public string imApp;
        public string smsApp;
        public string calendarApp;
        public string versionLabel;
        public string missingLabel;
        public string xrefPath;
        public string[] todos;
        public string[] compare;
        public SeventhVersion[] versions;
        public string[] plotterTasks;
        public string[] advisorOptions;
        public string[] sourceOptions;
        public string[] confirmations;
        public SeventhTextSet[] textSets;

        public static SeventhInterfaceContent Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/ch04_interfaces");
            if (asset == null)
                throw new InvalidOperationException("Missing Content/ch04_interfaces.json");
            return JsonUtility.FromJson<SeventhInterfaceContent>(asset.text);
        }

        public SeventhTextSet Text(string id) => textSets.FirstOrDefault(item => item.id == id);
        public string Lines(string id) => string.Join("\n", Text(id).lines);

        public static SeventhMailData LoadMail()
        {
            return JsonUtility.FromJson<SeventhMailData>(Resources.Load<TextAsset>("Content/ch04_messages").text);
        }

        public static SeventhConversationData LoadConversations()
        {
            return JsonUtility.FromJson<SeventhConversationData>(Resources.Load<TextAsset>("Content/ch04_messages").text);
        }
    }
}
