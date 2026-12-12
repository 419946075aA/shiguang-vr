using System;
using System.IO;
using Shiguang.Ch02;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class RadioValidate
    {
        public static void ValidateContentAndEndings()
        {
            RadioSegmentContent content = JsonUtility.FromJson<RadioSegmentContent>(File.ReadAllText("Assets/Resources/Content/radio_segments.json"));
            RadioWordcardData cards = JsonUtility.FromJson<RadioWordcardData>(File.ReadAllText("Assets/Resources/Content/radio_wordcards.json"));
            RadioEndingData endings = JsonUtility.FromJson<RadioEndingData>(File.ReadAllText("Assets/Resources/Content/radio_endings.json"));
            if (content == null || content.segments.Length != 5 || cards.groups.Length != 3 || endings.endings.Length != 3)
                throw new Exception("CH02 content tables are incomplete");
            ExpectEnding(true, true, true, "full");
            ExpectEnding(true, false, true, "listen");
            ExpectEnding(true, false, false, "blank");
            Debug.Log("CH02_LOGIC_OK segments=5 wordcards=9 endingPaths=3");
        }

        private static void ExpectEnding(bool threeSegments, bool hidden, bool recorded, string expected)
        {
            GameObject item = new GameObject("CH02 Ending Validation");
            RadioChapterController chapter = item.AddComponent<RadioChapterController>();
            chapter.Load(JsonUtility.ToJson(new RadioSave
            {
                segA = threeSegments,
                segB = threeSegments,
                segC = threeSegments,
                segD = hidden,
                recorded = recorded
            }));
            chapter.Finish();
            if (chapter.State.ending != expected)
                throw new Exception("Radio ending mismatch: expected " + expected + ", got " + chapter.State.ending);
            UnityEngine.Object.DestroyImmediate(item);
        }

        [Serializable]
        private sealed class RadioSegmentContent
        {
            public RadioSegmentData[] segments;
        }

        [Serializable]
        private sealed class RadioSegmentData
        {
            public string id;
        }
    }
}
