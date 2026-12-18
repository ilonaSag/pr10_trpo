using System;
using System.Collections.Generic;
using System.Text;

namespace pr10.Models
{
    public abstract class Question : ICloneable
    {
        public string Text { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";

        public abstract object Clone();

        public override string ToString() => Text;
    }
}
