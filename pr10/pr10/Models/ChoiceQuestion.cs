using System;
using System.Collections.Generic;
using System.Text;

namespace pr10.Models
{
    public class ChoiceQuestion : Question
    {
        public List<string> Options { get; set; } = new();

        public override object Clone()
        {
            return new ChoiceQuestion
            {
                Text = this.Text,
                CorrectAnswer = this.CorrectAnswer,
                Options = this.Options.ToList()
            };
        }
    }
}
