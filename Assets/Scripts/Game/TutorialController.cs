using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TutorialController : MonoBehaviour
{
    public TMP_Text textLabel;
    public TypingEffect typingEffect;
    public Image portrait;
    public Sprite[] emotionSprites;
    public string nextScene;

    public enum Emotion { Happy, Surprised, Worried, Thinking, Determined }

    public class Line
    {
        public string text;
        public Emotion emotion;

        public Line(string text, Emotion emotion)
        {
            this.text = text;
            this.emotion = emotion;
        }
    }

    public class Step
    {
        public Line[] lines;

        public Step(Line[] lines)
        {
            this.lines = lines;
        }
    }

    public List<Step> steps = new List<Step>();
    public int stepIndex = 0;
    public int lineIndex = 0;

    public void Start()
    {
        Time.timeScale = 1f;
        BuildSteps();
        RunCurrentStep();
    }

    public void BuildSteps()
    {
        steps.Add(new Step(new Line[]
        {
            new Line("welcome to paradise! sun, sand, a totally free private island. aren't you glad you trusted me?", Emotion.Happy),
            new Line("...okay, small confession. it's not a vacation.", Emotion.Happy),
            new Line("i lied. there's no spa, no buffet, and the ferry isn't coming back until the job is done.", Emotion.Happy),
            new Line("this island is infested with curses. nasty ones. that's why i brought you here.", Emotion.Determined),
            new Line("hey, don't look at me like that! i said it was a 'working vacation'. okay, i didn't say that, but i was thinking it.", Emotion.Worried),
            new Line("oh, you want to leave? the ferry is already gone. so, uh, surprise!", Emotion.Surprised),
            new Line("relax, i'm not leaving you empty-handed. here's a blaster. use WASD to move, aim with your mouse, and click to shoot.", Emotion.Happy),
            new Line("the curses drop healing hearts and speed crystals when they go down. walk over them to heal or run faster for a few seconds.", Emotion.Thinking),
            new Line("watch your health though. if it hits zero, the curses win, and i'd have to explain that to your family.", Emotion.Worried),
            new Line("wipe out every last curse and the island is safe. i might even throw in a snack.", Emotion.Determined),
            new Line("now go, my totally willing assistant! i'll be cheering from way over here, where it's safe.", Emotion.Happy)
        }));
    }

    public void RunCurrentStep()
    {
        lineIndex = 0;
        ShowLine();
    }

    public void ShowLine()
    {
        Line line = steps[stepIndex].lines[lineIndex];

        int spriteNumber = (int)line.emotion;
        if (spriteNumber < emotionSprites.Length)
        {
            portrait.sprite = emotionSprites[spriteNumber];
        }

        typingEffect.StopAllCoroutines();
        typingEffect.Run(line.text, textLabel);
    }

    public void OnContinuePressed()
    {
        Step step = steps[stepIndex];

        lineIndex++;
        if (lineIndex < step.lines.Length)
        {
            ShowLine();
            return;
        }

        if (stepIndex >= steps.Count - 1)
        {
            FindAnyObjectByType<SceneController>().changeScenes(nextScene);
            return;
        }

        stepIndex++;
        RunCurrentStep();
    }
}