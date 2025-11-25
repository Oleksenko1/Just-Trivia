public class AnswersManager
{
    private UIAnswers uIAnswers;
    private Question currentQuestion;
    public AnswersManager(UIAnswers uIAnswers)
    {
        this.uIAnswers = uIAnswers;

        EventBus.Subscribe<NextQuestion_event>(OnNextQuestion);
    }
    private void OnNextQuestion(NextQuestion_event e)
    {
        if (e.question == null) return;

        currentQuestion = e.question;
        uIAnswers.UpdateButtons(e.question);
    }
    public void OnAnswerPressed(AnswerButton answerButton)
    {
        uIAnswers.SelectButton(answerButton.id);
    }
    public void RevealAnswer(AnswerButton answerButton)
    {
        bool isCorrectAnswer = currentQuestion.correctAnswer == answerButton.text.text;

        if (isCorrectAnswer)
        {
            CorrectAnswer_event correctAnswer_Event = new() { answerButton = answerButton };
            EventBus.Publish(correctAnswer_Event);
        }
        else
        {
            // TODO: Make game over when choosing wrong answer
            WrongAnswer_event wrongAnswer_Event = new() { wrongButton = answerButton, correctAnswer = currentQuestion.correctAnswer };
            EventBus.Publish(wrongAnswer_Event);
        }
    }
}