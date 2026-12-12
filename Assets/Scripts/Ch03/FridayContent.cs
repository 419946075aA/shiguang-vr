using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Shiguang.Ch03
{
    [Serializable]
    public sealed class FridayMessageContent
    {
        public string sender;
        public string text;
        public string voice;
    }

    [Serializable]
    public sealed class FridayMessageSet
    {
        public string id;
        public FridayMessageContent[] messages;
    }

    [Serializable]
    public sealed class FridayDialogueOption
    {
        public string text;
        public string tag;
        public string[] replies;
        public string next;
        public string effect;
    }

    [Serializable]
    public sealed class FridayDialogue
    {
        public string id;
        public FridayDialogueOption[] options;
    }

    [Serializable]
    public sealed class FridayFloorContent
    {
        public string author;
        public string text;
        public int choice;
        public bool unsuitable;
        public bool laoHome;
    }

    [Serializable]
    public sealed class FridayPostContent
    {
        public string id;
        public string title;
        public string meta;
        public string category;
        public FridayFloorContent[] floors;
        public string fold;
        public string readFlag;
    }

    [Serializable]
    public sealed class FridaySearchContent
    {
        public string keyword;
        public string[] postIds;
    }

    [Serializable]
    public sealed class FridayHomePostContent
    {
        public string id;
        public string title;
        public string meta;
        public string[] lines;
        public string readFlag;
    }

    [Serializable]
    public sealed class FridayEndingContent
    {
        public string id;
        public string title;
        public string[] lines;
        public string realLine;
        public string anonymousLine;
    }

    [Serializable]
    public sealed class FridayTextSet
    {
        public string id;
        public string[] lines;
    }

    [Serializable]
    public sealed class FridayConversationContent
    {
        public string id;
        public string name;
    }

    [Serializable]
    public sealed class FridayContent
    {
        public string centerApp;
        public string leftApp;
        public string rightApp;
        public string[] centerTabs;
        public string[] leftTabs;
        public string[] rightTabs;
        public string group;
        public string groupFile;
        public string assistantName;
        public string playerName;
        public string laoName;
        public string copyDraft;
        public string searchPlaceholder;
        public string emptySearch;
        public string unsuitable;
        public string copied;
        public string jumped;
        public string chooseReply;
        public string save;
        public string saved;
        public string reply;
        public string replySent;
        public string close;
        public string goal;
        public string[] goals;
        public string countdown;
        public string click;
        public string scroll;
        public string bodyPrefix;
        public string[] candidates;
        public string draftTitle;
        public string draftStatus;
        public string draftCrumb;
        public string scheduleCrumb;
        public string slotATitle;
        public string slotBTitle;
        public string slotCTitle;
        public string emptySlot;
        public string filledSlot;
        public string findTemplate;
        public string change;
        public string needText;
        public string needSignatures;
        public string occupied;
        public string available;
        public string sign;
        public string zhouSignRow;
        public string maSignRow;
        public string pending;
        public string signed;
        public string schedule;
        public string scheduleDate;
        public string[] scheduleTicks;
        public string scheduleBlockTitle;
        public string scheduleBlockOwner;
        public string scheduleBlockConflict;
        public string scheduleBlockMoved;
        public string scheduleFree;
        public string scheduleLegend;
        public string scheduleHint;
        public string slotsIncomplete;
        public string slotsComplete;
        public string preview;
        public string publish;
        public string confirmTitle;
        public string confirmBody;
        public string confirmPublish;
        public string cancel;
        public string published;
        public string publishedLate;
        public string effective;
        public string previewSignatures;
        public string previewEffective;
        public string publisher;
        public string fastForward;
        public string fastForwarding;
        public string homeDepartment;
        public string homeYears;
        public string homeStats;
        public string homeSignature;
        public string replyReal;
        public string replyAnonymous;
        public string[] replyNames;
        public string[] replySentences;
        public string[] replyEndings;
        public string[] replyRealAuthors;
        public string tutorialDoneFlag;
        public FridayConversationContent[] conversations;
        public string[] tutorial;
        public string[] prologue;
        public FridayMessageSet[] messageSets;
        public FridayDialogue[] dialogues;
        public string[] keywords;
        public FridaySearchContent[] searches;
        public FridayPostContent[] posts;
        public FridayHomePostContent[] homePosts;
        public FridayTextSet[] monologues;
        public FridayEndingContent[] endings;
        public string[] hints;

        public static FridayContent Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/ch03_content");
            if (asset == null)
                throw new InvalidOperationException("Missing Resources/Content/ch03_content.json");
            FridayContent content = JsonUtility.FromJson<FridayContent>(asset.text);
            if (content == null)
                throw new InvalidOperationException("Unable to parse ch03_content.json");
            return content;
        }

        public FridayMessageSet Messages(string id) => messageSets.FirstOrDefault(item => item.id == id);
        public FridayDialogue Dialogue(string id) => dialogues.FirstOrDefault(item => item.id == id);
        public FridayPostContent Post(string id) => posts.FirstOrDefault(item => item.id == id);
        public FridayTextSet Monologue(string id) => monologues.FirstOrDefault(item => item.id == id);
        public FridayEndingContent Ending(string id) => endings.FirstOrDefault(item => item.id == id);
        public string ConversationName(string id) => conversations.FirstOrDefault(item => item.id == id)?.name ?? id;

        public IEnumerable<FridayPostContent> Search(string keyword)
        {
            FridaySearchContent search = searches.FirstOrDefault(item => item.keyword == keyword);
            if (search == null)
                return Enumerable.Empty<FridayPostContent>();
            return search.postIds.Select(Post).Where(post => post != null);
        }
    }
}
