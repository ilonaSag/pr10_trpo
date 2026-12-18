using System;
using System.Collections.Generic;
using System.Text;

namespace pr10.Models
{
    public abstract class QuestionFactory
    {
        public abstract Question CreateQuestion();
    }

    public class ChoiceQuestionFactory : QuestionFactory
    {
        public override Question CreateQuestion()
        {
            return new ChoiceQuestion
            {
                Text = "Новый вопрос с выбором ответа",
                Options = new() { "Вариант 1", "Вариант 2" },
                CorrectAnswer = "Вариант 1"
            };
        }
    }

    public class TextQuestionFactory : QuestionFactory
    {
        public override Question CreateQuestion()
        {
            return new TextQuestion
            {
                Text = "Новый вопрос с вводом текста",
                CorrectAnswer = ""
            };
        }
    }
}
