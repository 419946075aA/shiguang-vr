using System;
using System.Reflection;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.UI;
using Shiguang.Interaction;
using Shiguang.Ch02;
using Shiguang.Ch03;

public class Tests
{
    const XRNode R = XRNode.RightHand, L = XRNode.LeftHand;
    static int tests;
    static void Check(bool b, string s)
    {
        if (!b)
            throw new Exception(s);
        Console.WriteLine("PASS " + ++tests + " " + s);
    }

    static void Init(object o, string method = "Awake") => o.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(o, null);
    static void Set(object o, string field, object x) => o.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(o, x);
    static T Obj<T>()
        where T : Component, new() => new GameObject(typeof(T).Name).AddComponent<T>();
    static Transform Hand(float x = 0, float y = 0, float z = -1)
    {
        var t = new GameObject("hand").transform;
        t.position = new Vector3(x, y, z);
        return t;
    }

    static RaycastHit Hit(Component c, float distance = 1, float y = 0) => new RaycastHit
    {
        distance = distance,
        point = new Vector3(0, y, 0),
        collider = c.GetComponent<Collider>() ?? c.gameObject.AddComponent<BoxCollider>()
    };
    static IVRPointerTarget Find(params RaycastHit[] samples)
    {
        Physics.samples = samples;
        return VRPointer.FindTarget(default, default, 4, out _);
    }

    static VRPointer Pointer(XRNode n = R)
    {
        var p = Obj<VRPointer>();
        p.gameObject.AddComponent<LineRenderer>();
        Set(p, "node", n);
        Init(p);
        return p;
    }

    static void Tick(VRPointer p, float trigger = 0f, float grip = 0f, bool tracked = true)
    {
        InputDevices.trigger = trigger;
        InputDevices.grip = grip;
        InputDevices.tracked = tracked;
        Init(p, "Update");
    }

    static void Radio()
    {
        var t = Hand();
        var screw = Obj<RadioScrew>();
        Init(screw, "OnEnable");
        int complete = 0, ticks = 0;
        screw.onComplete.fn += () =>
        {
            if (++complete == 2)
                screw.gameObject.SetActive(false);
        };
        screw.onTick.fn += () => ticks++;
        for (int i = 0; i < 3; i++)
        {
            screw.OnDragStart(R, t);
            for (int k = 1; k <= 25; k++)
            {
                t.rotation = Quaternion.AngleAxis((k + 25 * i) * 30f, Vector3.back);
                screw.OnDrag(R, t);
            }

            Check(complete == Math.Min(i + 1, 2), "screw " + new[] { "reject before notebook", "retry after notebook", "accepted screw disabled" }[i]);
        }

        Check(ticks == 16, "eight ticks per screw");
        var knob = Obj<RadioKnob>();
        Init(knob);
        t = Hand();
        knob.SetValue(5);
        knob.OnDragStart(R, t);
        t.position = new Vector3(0.1f, 0, -1);
        knob.OnDrag(R, t);
        t.position = new Vector3(0.1f, -0.1f, -1);
        knob.OnDrag(R, t);
        Check(knob.Value > 5f, "knob recovers after collinear start");
        t = Hand();
        knob.SetValue(10);
        knob.OnDragStart(R, t);
        for (int i = 1; i <= 4; i++)
        {
            t.rotation = Quaternion.AngleAxis(i * 30, Vector3.back);
            knob.OnDrag(R, t);
        }

        Check(knob.Value == 10f, "knob clamps upper stop");
        t.rotation = Quaternion.AngleAxis(90, Vector3.back);
        knob.OnDrag(R, t);
        Check(knob.Value < 10f, "reverse immediate after overshoot");
        t = Hand();
        knob.SetValue(0);
        knob.OnDragStart(R, t);
        t.rotation = Quaternion.AngleAxis(100, Vector3.back);
        knob.OnDrag(R, t);
        Check(knob.Value == 0, "tracking jump filtered");
        var wipe = Obj<RadioWipeTarget>();
        int strokes = 0;
        wipe.onStroke.fn += () => strokes++;
        t = Hand();
        wipe.OnDragStart(R, t);
        foreach (var x in new[]
        {
            0f,
            .01f,
            .03f,
            .05f,
            .08f,
            .079f,
            .07f
        }

        )
        {
            t.position = new Vector3(x, 0, 0);
            wipe.OnDrag(R, t);
        }

        Check(strokes == 0, "wipe forward and jitter");
        foreach (var x in new[]
        {
            .03f,
            .08f,
            .03f,
            .08f,
            .03f
        }

        )
        {
            t.position = new Vector3(x, 0, 0);
            wipe.OnDrag(R, t);
        }

        Check(strokes == 5, "five reversals on same side of initial point");
    }

    static void Scroll()
    {
        var ui = new FridayUI(null, null, null);
        var scroll = ui.Scroll(null, "list", default, new Vector2(200, 100));
        var row = scroll.AddItem("first", 80);
        var last = scroll.AddItem("last", 80);
        var third = scroll.AddItem("third", 80);
        int clicked = 0;
        var button = ui.Button(row, "button", default, new Vector2(180, 70), () => clicked++);
        var t = Hand();
        var t2 = Hand();
        Check(!third.gameObject.activeSelf && first(), "initial virtualization");
        bool first() => row.gameObject.activeSelf;
        Check(Find(Hit(button, 1, 60)) == null && Find(Hit(button, 1, 20)) == button, "viewport clips collider");
        button.OnPointerEnter(R);
        button.OnDragStart(R, t);
        t.position = new Vector3(0, 2, -1);
        button.OnDrag(R, t);
        button.OnDragEnd(R, t);
        Check(clicked == 1 && scroll.IsFullyVisible(row), "jitter preserves click and offset");
        button.OnPointerEnter(L);
        button.OnDragStart(R, t);
        button.OnPointerExit(R);
        button.OnDragEnd(R, t);
        Check(clicked == 1, "releasing off target while other hand hovers cancels click");
        button.OnPointerEnter(R);
        button.OnDragStart(R, t);
        scroll.Begin(t2);
        scroll.Drag(t2);
        Check(scroll.HasOtherController(t2), "second hand cannot steal list");
        t.position = new Vector3(0, 110, -1);
        button.OnDrag(R, t);
        Check(!first() && third.gameObject.activeSelf, "upward motion scrolls toward lower rows");
        t.position = new Vector3(0, 180, -1);
        button.OnDrag(R, t);
        button.OnDragEnd(R, t);
        Check(clicked == 1 && scroll.IsFullyVisible(third), "drag continues after source culled and never clicks");
        scroll.Begin(t);
        t.position = new Vector3(0, -20, -1);
        scroll.Drag(t);
        scroll.End();
        Check(scroll.IsFullyVisible(row), "scroll back and clamp top");
        scroll.Locked = true;
        button.OnDragStart(R, t);
        button.OnDrag(R, t);
        button.OnDragEnd(R, t);
        Check(clicked == 2, "locked list honors clicks after earlier drag");
    }

    static void PointerTests()
    {
        var p = Pointer();
        var left = Pointer(L);
        var near = Obj<VRPointerTarget>();
        var far = Obj<VRPointerTarget>();
        var child = Obj<VRPointerTarget>();
        child.transform.parent = near.transform;
        Physics.calls = 0;
        Check(Find(Enumerable.Repeat(Hit(far, 2), 40).Append(Hit(near, 1)).ToArray()) == near && Physics.calls == 2, "raycast grows buffer and selects omitted nearest");
        Check(Find(Hit(near), Hit(child, 1.0001f)) == child, "same surface child preferred");
        child.enabled = false;
        Check(Find(Hit(near), Hit(child, .9f)) == near, "disabled target skipped");
        int presses = 0;
        near.onClick.fn += () => presses++;
        foreach (var v in new[]
        {
            0f,
            .75f,
            .69f,
            .74f,
            .4f,
            .76f,
            0f
        }

        )
            Tick(p, v);
        Check(presses == 2, "trigger hysteresis");
        var image = Obj<Image>();
        image.color = Color.white;
        near.ConfigureGraphic(image, new Color(.3f, 0, 0));
        near.OnPointerEnter(L);
        near.OnPointerExit(R);
        Check(image.color.r == .3f, "remaining hand highlighted");
        near.OnPointerExit(L);
        Check(image.color.r == 1f, "last hand clears highlight");
        var hold = Obj<RadioHoldTarget>();
        Init(hold);
        Find(Hit(hold));
        int fired = 0;
        hold.onHold.fn += () => fired++;
        Time.time = 0;
        Tick(p, 1);
        Time.time = 1;
        Tick(left, 1);
        Time.time = 2;
        Tick(left, 0);
        Time.time = 3;
        Tick(p, 1);
        Tick(p, 0);
        Check(fired == 1, "two hands do not reset hold timer");
        Tick(p, 1);
        Tick(p, 0, 0, false);
        Check(hold.transform.localPosition.sqrMagnitude == 0, "cancel restores key");
        Time.time = 10;
        Tick(p, 1);
        Time.time = 20;
        Tick(p, 1);
        Tick(p, 0);
        Check(fired == 1, "reconnect waits for release");
        var ui = new FridayUI(null, null, null);
        int clicks = 0;
        var b = ui.Button(null, "btn", default, new Vector2(100, 100), () => clicks++);
        Find(Hit(b));
        Tick(p, 1);
        Tick(p, 0, 0, false);
        Tick(p, 0);
        Check(clicks == 0, "tracking loss avoids false button click");
        Tick(p, 1);
        Tick(p, 0);
        Check(clicks == 1, "drag capture released after tracking loss");
        var grab = Obj<GrabbableObject>();
        grab.transform.position = new Vector3(0, 0, 1.3f);
        var phone = grab.gameObject.AddComponent<RadioPhone>();
        var body = grab.gameObject.AddComponent<Rigidbody>();
        Init(grab);
        Check(Find(Hit(grab)) == phone, "phone click handler independent of order");
        phone.StartRinging();
        Tick(p, 1);
        Tick(p, 0);
        Check(!phone.IsRinging, "trigger answers phone");
        Tick(p, 0, 1);
        Check(body.isKinematic && grab.transform.position.sqrMagnitude < .011f, "grip brings phone to hand");
        Tick(p, 0, 0);
        Check(!body.isKinematic, "release restores rigidbody");
        Tick(p, 0, 1);
        Init(p, "OnDisable");
        Check(!body.isKinematic && grab.transform.position.z == 1.3f, "controller disabled returns prop home");
    }

    public static void Main()
    {
        Radio();
        Scroll();
        PointerTests();
    }
}
