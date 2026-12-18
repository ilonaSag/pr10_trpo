using System;
using System.Collections.Generic;
using System.Text;

namespace pr10.Models
{
    public class TextQuestion : Question
    {
        public override object Clone()
        {
            return new TextQuestion
            {
                Text = this.Text,
                CorrectAnswer = this.CorrectAnswer
            };
        }
    }
}
