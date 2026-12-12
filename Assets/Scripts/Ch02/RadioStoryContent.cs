using System;
using System.Linq;
using UnityEngine;

namespace Shiguang.Ch02
{
    [Serializable]
    public sealed class RadioTextSet
    {
        public string id;
        public string[] lines;
    }

    [Serializable]
    public sealed class RadioStoryContent
    {
        public string notebookTitle;
        public string notebookAuthor;
        public string nextPage;
        public string recordPrompt;
        public string rewindPrompt;
        public string skipRecord;
        public string clueProgram;
        public string clueCalendar;
        public string clueLabel;
        public string blankTapeLabel;
        public string powered;
        public string completed;
        public string phoneName;
        public string phonePickup;
        public string phoneMissed;
        public string phoneSms;
        public string[] goals;
        public string[] hints;
        public RadioTextSet[] textSets;

        public static RadioStoryContent Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/radio_story");
            if (asset == null)
                throw new InvalidOperationException("Missing Resources/Content/radio_story.json");
            return JsonUtility.FromJson<RadioStoryContent>(asset.text);
        }

        public RadioTextSet Text(string id) => textSets.FirstOrDefault(item => item.id == id);
    }
}
