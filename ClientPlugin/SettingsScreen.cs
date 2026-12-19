using System;
using System.Text;
using Sandbox;
using Sandbox.Graphics;
using Sandbox.Graphics.GUI;
using VRage.Utils;
using VRageMath;

namespace ProtogenShipScreens;

/// <summary>
/// The window behind Pulsar's Config button. The plugin has no settings (each LCD's script is picked on the LCD), so it
/// holds the help, whether the plugin is at work, and the Discord button.
/// </summary>
internal sealed class SettingsScreen : MyGuiScreenBase
{
    private const float W = 0.7f, H = 0.8f, MinBack = 0.96f;
    private static readonly Vector4 Tint = new Vector4(0.02f, 0.03f, 0.05f, 0.82f);
    private static readonly Vector4 Gold = new Vector4(1f, 0.75f, 0.35f, 1);
    private static SettingsScreen open;

    private static readonly (string Heading, string Text)[] Topics =
    {
        ("USING IT",
            "- On any LCD, cockpit screen or programmable block screen, set Content to Script and pick a script whose name starts with Protogen.\n" +
            "- The screen shows the ship it is on, and anything joined to it by rotors and pistons.\n" +
            "- Most of the dense consoles also come split into single panels. Put several on neighbouring LCDs to rebuild a console at a size you can read.\n" +
            "- The screens only show things: nothing on them can be clicked, and nothing is switched, aimed or sent."),

        ("WITH VIRTUAL DISPLAYS",
            "You don't need this plugin if you use Protogen Systems - Virtual Displays: it has every one of these scripts. With both loaded this one does nothing, and your LCDs keep their screens."),

        ("WHAT OTHERS SEE",
            "- The screens are drawn on your PC. Players without the plugin see them blank.\n" +
            "- A player without the plugin who can use the screen sets it back to no script for everyone by coming near it. Pick the script again, or keep to screens only you can use.\n" +
            "- Anyone with the plugin who can use the LCD sees the whole ship's readings. Each player's comms screen shows their own chat, faction and private messages included."),

        ("IF SOMETHING'S WRONG",
            "- No ship picture: those come from Protogen Systems Damage Control, a plugin of its own. The rest of the screen works without it.\n" +
            "- A screen went blank: a player without the plugin was near it (see above). Pick its script again.\n" +
            "- A screen is hard to read: use a larger LCD, or the console's single panels."),

        ("BUGS, QUESTIONS AND REQUESTS",
            "- Join the Protogen Systems Discord with the Discord button below, or at discord.gg/7385kKGj8T.\n" +
            "- For a bug, say what you were doing and what happened. A screenshot or your game log helps; check the log for personal details before you post it."),
    };

    public static void Open()
    {
        if (open != null) return;
        try
        {
            open = new SettingsScreen();
            open.Closed += (s, unloading) => open = null;
            MyGuiSandbox.AddScreen(open);
        }
        catch (Exception e) { open = null; Plugin.Log.Write("can't open the help window: " + e.Message); }
    }

    private SettingsScreen() : base(new Vector2(0.5f, 0.5f), MyGuiConstants.SCREEN_BACKGROUND_COLOR, new Vector2(W, H), false, null,
        Math.Max(MinBack, MySandboxGame.Config.UIBkOpacity), Math.Max(MinBack, MySandboxGame.Config.UIOpacity))
    {
        EnabledBackgroundFade = true;
        CloseButtonEnabled = true;
        RecreateControls(true);
    }

    public override string GetFriendlyName() => "ProtogenShipScreensHelp";

    public override void RecreateControls(bool constructor)
    {
        base.RecreateControls(constructor);
        var caption = AddCaption("Protogen Systems - Ship Screens: Help");
        float top = caption.Position.Y + caption.Size.Y / 2 + 0.03f, bottom = H / 2 - 0.025f;
        bool idle = Plugin.VirtualDisplaysLoaded;
        Controls.Add(new MyGuiControlLabel(new Vector2(-W / 2 + 0.03f, top), textScale: 0.75f, originAlign: MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_CENTER,
            text: idle ? "Virtual Displays is loaded and has these screens already: this plugin is doing nothing." : "Working: the scripts are in every LCD's list.")
            { ColorMask = idle ? Gold : new Vector4(0.6f, 1f, 0.7f, 1) });
        top += 0.03f;

        var at = new Vector2(-W / 2 + 0.03f, top);
        var size = new Vector2(W - 0.06f, bottom - 0.075f - top);
        var pad = new Vector2(0.01f, 0.01f);
        Controls.Add(new MyGuiControlPanel(at - pad, size + 2 * pad, Tint, MyGuiConstants.BLANK_TEXTURE, originAlign: MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_TOP));
        var box = new MyGuiControlMultilineText(at, size, textScale: 0.75f,
            textAlign: MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_TOP, drawScrollbarV: true, drawScrollbarH: false,
            textBoxAlign: MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_TOP);
        box.OriginAlign = MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_TOP;
        bool first = true;
        foreach (var (title, text) in Topics)
        {
            if (!first) box.AppendLine();
            first = false;
            box.AppendText(title, "White", 0.8f, Gold);
            box.AppendLine();
            foreach (var line in text.Split('\n'))
            {
                box.AppendText(line, "Blue", 0.72f, new Vector4(0.9f, 0.9f, 0.9f, 1));
                box.AppendLine();
            }
        }
        Controls.Add(box);

        Controls.Add(new MyGuiControlButton(new Vector2(-0.1f, bottom), text: new StringBuilder("Discord"), toolTip: DiscordLink.Tip,
            originAlign: MyGuiDrawAlignEnum.HORISONTAL_CENTER_AND_VERTICAL_BOTTOM, onButtonClick: b => DiscordLink.Open()));
        Controls.Add(new MyGuiControlButton(new Vector2(0.1f, bottom), text: new StringBuilder("Close"),
            originAlign: MyGuiDrawAlignEnum.HORISONTAL_CENTER_AND_VERTICAL_BOTTOM, onButtonClick: b => CloseScreen()));
    }
}
