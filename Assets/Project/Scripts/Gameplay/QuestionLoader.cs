using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using System.Linq;

public class QuestionLoader
{
    private List<Question> questionsLoaded = new List<Question>();
    private Dictionary<int, List<Question>> questionsGrouped = new Dictionary<int, List<Question>>(); // Lists with questions grouped by difficulty
    private Dictionary<int, List<Question>> questionsLeft = new Dictionary<int, List<Question>>();
    public async UniTask LoadQuestionsAsync()
    {
        questionsLoaded = await QuestionStorage.LoadAsync();

        InitializeQuestionsLeft();
    }
    private void InitializeQuestionsLeft()
    {
        foreach (Question question in questionsLoaded)
        {
            int difficulty = question.difficulty;

            if (questionsGrouped.ContainsKey(difficulty))
            {
                questionsGrouped[difficulty].Add(question);
            }
            else
            {
                questionsGrouped.Add(difficulty, new List<Question>());
                questionsGrouped[difficulty].Add(question);
            }
        }

        questionsLeft.Clear();
        foreach (var kvp in questionsGrouped)
        {
            questionsLeft[kvp.Key] = new List<Question>(kvp.Value);
        }

        Debug.Log($"Initialization of questions is ready. Questions loaded: {questionsLoaded.Count}/{questionsGrouped.Count}");
    }
    /// <summary>
    /// Returns question that wasn't asked before. If there is no questions left - returns random one
    /// </summary>
    /// <param name="difficulty"></param>
    /// <returns></returns>
    public Question GetNextQuestion(int difficulty)
    {
        if (difficulty > questionsGrouped.Count) difficulty = questionsGrouped.Count;

        if (!questionsLeft.ContainsKey(difficulty) || questionsLeft[difficulty].Count == 0)
        {
            return GetRandomQuestion(difficulty);
        }

        var list = questionsLeft[difficulty];

        int randomIndex = Random.Range(0, list.Count);
        var question = list[randomIndex];

        questionsLeft[difficulty].RemoveAt(randomIndex);

        return question;
    }
    /// <summary>
    /// Returns random question from given difficulty
    /// </summary>
    /// <param name="difficulty"></param>
    /// <returns></returns>
    public Question GetRandomQuestion(int difficulty)
    {
        var list = questionsGrouped[difficulty];
        int rndIndex = Random.Range(0, list.Count);
        var question = list[rndIndex];

        return question;
    }
}