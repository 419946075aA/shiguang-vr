using System;
using System.IO;
using Shiguang.Ch01;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class EchoValidate
    {
        public static void ValidateContentAndEndings()
        {
            EchoMessageData messages = JsonUtility.FromJson<EchoMessageData>(File.ReadAllText("Assets/Resources/Content/messages_ec0788.json"));
            EchoQuestionData questions = JsonUtility.FromJson<EchoQuestionData>(File.ReadAllText("Assets/Resources/Content/questions.json"));
            EchoEndingData endings = JsonUtility.FromJson<EchoEndingData>(File.ReadAllText("Assets/Resources/Content/endings.json"));
            if (messages.messages.Length != 75 || questions.questions.Length != 7 || endings.endings.Length != 5)
                throw new Exception("CH01 content tables are incomplete");
            ExpectDeliver();
            ExpectEnding("freeze", flow => flow.Freeze());
            ExpectEnding("freeze", flow => flow.ReportLocation());
            ExpectEnding("double", flow => flow.PromiseCover());
            ExpectEnding("misjudge", flow => flow.FreezeFamily());
            ExpectEnding("timeout", flow => flow.Timeout());
            Debug.Log("CH01_LOGIC_OK messages=75 questions=7 endingPaths=6");
        }

        private static void ExpectDeliver()
        {
            EchoFlowController flow = Create(new EchoFlowSave { verifyPassed = true, probeSeen = true });
            flow.ToggleRecipient("regulator");
            flow.Deliver();
            flow.CloseCase(0);
            if (flow.State.ending != "deliver")
                throw new Exception("Echo delivery path failed");
            UnityEngine.Object.DestroyImmediate(flow.gameObject);
        }

        private static void ExpectEnding(string expected, Action<EchoFlowController> action)
        {
            EchoFlowController flow = Create(new EchoFlowSave { probeSeen = true });
            action(flow);
            if (flow.State.ending != expected)
                throw new Exception("Echo ending mismatch: expected " + expected + ", got " + flow.State.ending);
            UnityEngine.Object.DestroyImmediate(flow.gameObject);
        }

        private static EchoFlowController Create(EchoFlowSave save)
        {
            GameObject item = new GameObject("CH01 Ending Validation");
            EchoFlowController flow = item.AddComponent<EchoFlowController>();
            flow.Load(JsonUtility.ToJson(save));
            return flow;
        }
    }
}
