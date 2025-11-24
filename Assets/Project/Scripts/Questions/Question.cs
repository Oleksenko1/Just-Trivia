using System.Collections.Generic;

[System.Serializable]
public class Question
{
    public string questionContent;
    public int difficulty; // From 1 to 5
    public string correctAnswer;
    public List<string> wrongAnswers;
}
