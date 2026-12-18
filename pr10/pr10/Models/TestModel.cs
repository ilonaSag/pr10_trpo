using System;
using System.Collections.Generic;
using System.Text;

namespace pr10.Models
{
    public class TestModel
    {
        public string Title { get; set; } = "Мой тест";
        public List<Question> Questions { get; set; } = new();
    }
}
