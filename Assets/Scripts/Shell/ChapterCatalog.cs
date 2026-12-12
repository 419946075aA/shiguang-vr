using System;
using System.Linq;
using UnityEngine;

namespace Shiguang.Shell
{
    [Serializable]
    public sealed class CatalogChapter
    {
        public string id;
        public int index;
        public string title;
        public string accent;
        public bool released;
        public string duration;
        public int endingCount;
        public string[] tags;
        public string blurb;
        public string cover;
        public string scene;
        public CatalogEnding[] endings;
    }

    [Serializable]
    public sealed class CatalogEnding
    {
        public string id;
        public string name;
    }

    [Serializable]
    public sealed class CatalogData
    {
        public int version;
        public int slots;
        public CatalogChapter[] chapters;
    }

    public sealed class ChapterCatalog
    {
        private readonly CatalogData data;

        public ChapterCatalog()
        {
            TextAsset asset = Resources.Load<TextAsset>("chapters");
            if (asset == null)
            {
                Debug.LogError("SHIGUANG_CATALOG_MISSING");
                data = new CatalogData { slots = 12, chapters = Array.Empty<CatalogChapter>() };
                return;
            }
            data = JsonUtility.FromJson<CatalogData>(asset.text);
            Debug.Log("SHIGUANG_CATALOG_OK " + data.chapters.Length);
        }

        public int Slots => data.slots;
        public CatalogChapter[] Chapters => data.chapters;
        public CatalogChapter Get(string id) => data.chapters.FirstOrDefault(chapter => chapter.id == id);
    }
}
