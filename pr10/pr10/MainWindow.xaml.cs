using Microsoft.Win32;
using pr10.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Question> Questions { get; set; } = new();

        private readonly QuestionFactory _choiceFactory = new ChoiceQuestionFactory();
        private readonly QuestionFactory _textFactory = new TextQuestionFactory();

        Question _selectedQuestion;
        void SelectedQuestion(Question q)
        {
            _selectedQuestion = q;

            if (_selectedQuestion != null)
            {
                QuestionText.Text = _selectedQuestion.Text;
                CorrectAnswer.Text = _selectedQuestion.CorrectAnswer;

                if (_selectedQuestion is ChoiceQuestion cq)
                {
                    PanelOptions.Visibility = Visibility.Visible;
                    RefreshOptions(cq);
                }
                else
                {
                    PanelOptions.Visibility = Visibility.Collapsed;
                    Options.ItemsSource = null;
                }
            }
            else
            {
                QuestionText.Text = "";
                CorrectAnswer.Text = "";
                Options.ItemsSource = null;
                PanelOptions.Visibility = Visibility.Collapsed;
            }
        }

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;
            QuestionsList.ItemsSource = Questions;
        }

        private void RefreshOptions(ChoiceQuestion cq)
        {
            Options.ItemsSource = null;
            Options.ItemsSource = cq.Options;
        }

        private void BtnAddChoice_Click(object sender, RoutedEventArgs e)
        {
            Question q = _choiceFactory.CreateQuestion();
            Questions.Add(q);
            SelectedQuestion(q);
        }

        private void BtnAddText_Click(object sender, RoutedEventArgs e)
        {
            Question q = _textFactory.CreateQuestion();
            Questions.Add(q);
            SelectedQuestion(q);
        }

        private void QuestionsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedQuestion(QuestionsList.SelectedItem as Question);
        }

        private void QuestionText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedQuestion != null)
                _selectedQuestion.Text = QuestionText.Text;
        }

        private void CorrectAnswer_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedQuestion != null)
                _selectedQuestion.CorrectAnswer = CorrectAnswer.Text;
        }

        private void Options_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_selectedQuestion is ChoiceQuestion cq &&
                Options.SelectedItem is string sel)
            {
                cq.CorrectAnswer = sel;
                CorrectAnswer.Text = sel;
            }
        }

        private void BtnAddOption_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedQuestion is not ChoiceQuestion cq)
            {
                MessageBox.Show("Выберите вопрос с выбором ответа", "Ошибка");
                return;
            }

            string val = NewOption.Text.Trim();
            if (string.IsNullOrEmpty(val))
            {
                MessageBox.Show("Введите текст варианта", "Ошибка");
                return;
            }
            if (cq.Options.Contains(val))
            {
                MessageBox.Show("Такой вариант уже есть", "Ошибка");
                return;
            }

            cq.Options.Add(val);
            RefreshOptions(cq);
            NewOption.Clear();
        }

        private void BtnRemoveOption_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedQuestion is not ChoiceQuestion cq) return;
            if (Options.SelectedItem is not string sel) return;

            cq.Options.Remove(sel);
            if (cq.CorrectAnswer == sel) cq.CorrectAnswer = "";
            RefreshOptions(cq);
        }

        private void BtnDuplicate_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedQuestion == null)
            {
                MessageBox.Show("Выберите вопрос для дублирования", "Ошибка");
                return;
            }

            Question copy = (Question)_selectedQuestion.Clone();
            copy.Text = _selectedQuestion.Text + " (копия)";

            Questions.Add(copy);
            _selectedQuestion = copy;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedQuestion == null)
            {
                MessageBox.Show("Выберите вопрос для удаления", "Ошибка");
                return;
            }

            Questions.Remove(_selectedQuestion);
            _selectedQuestion = null;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            foreach (var q in Questions)
            {
                if (string.IsNullOrWhiteSpace(q.Text))
                {
                    MessageBox.Show("Есть вопрос с пустым текстом", "Ошибка");
                    return;
                }
                if (q is ChoiceQuestion cq && cq.Options.Count < 2)
                {
                    MessageBox.Show($"Вопрос «{q.Text}» должен иметь минимум 2 варианта ответа", "Ошибка");
                    return;
                }
            }

            var dialog = new SaveFileDialog
            {
                Filter = "JSON (*.json)|*.json",
                FileName = "test.json"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                var listForJson = new List<Dictionary<string, object>>();

                foreach (var q in Questions)
                {
                    var item = new Dictionary<string, object>();
                    item["Text"] = q.Text;
                    item["CorrectAnswer"] = q.CorrectAnswer;

                    if (q is ChoiceQuestion cq)
                    {
                        item["Type"] = "choice";
                        item["Options"] = cq.Options;
                    }
                    else
                    {
                        item["Type"] = "text";
                    }

                    listForJson.Add(item);
                }

                var testForJson = new Dictionary<string, object>();
                testForJson["Title"] = TestTitle.Text;
                testForJson["Questions"] = listForJson;

                var opts = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(testForJson, opts);
                File.WriteAllText(dialog.FileName, json);

                MessageBox.Show("Тест сохранён", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON (*.json)|*.json"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                string title = "Без названия";
                if (root.TryGetProperty("Title", out JsonElement titleEl))
                {
                    title = titleEl.GetString();
                    if (title == null) title = "Без названия";
                }

                var loaded = new List<Question>();

                JsonElement qs;
                if (root.TryGetProperty("Questions", out qs))
                {
                    if (qs.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement qEl in qs.EnumerateArray())
                        {
                            string type = "";
                            JsonElement t;
                            if (qEl.TryGetProperty("Type", out t))
                            {
                                type = t.GetString();
                                if (type == null) type = "";
                            }

                            string text = "";
                            JsonElement tx;
                            if (qEl.TryGetProperty("Text", out tx))
                            {
                                text = tx.GetString();
                                if (text == null) text = "";
                            }

                            string correct = "";
                            JsonElement ca;
                            if (qEl.TryGetProperty("CorrectAnswer", out ca))
                            {
                                correct = ca.GetString();
                                if (correct == null) correct = "";
                            }

                            if (type == "choice")
                            {
                                var options = new List<string>();

                                JsonElement oEl;
                                if (qEl.TryGetProperty("Options", out oEl))
                                {
                                    if (oEl.ValueKind == JsonValueKind.Array)
                                    {
                                        foreach (JsonElement opt in oEl.EnumerateArray())
                                        {
                                            string s = opt.GetString();
                                            if (s == null) s = "";
                                            options.Add(s);
                                        }
                                    }
                                }

                                ChoiceQuestion cq = new ChoiceQuestion();
                                cq.Text = text;
                                cq.CorrectAnswer = correct;
                                cq.Options = options;
                                loaded.Add(cq);
                            }
                            else if (type == "text")
                            {
                                TextQuestion tq = new TextQuestion();
                                tq.Text = text;
                                tq.CorrectAnswer = correct;
                                loaded.Add(tq);
                            }
                        }
                    }
                }

                Questions.Clear();
                foreach (Question q in loaded)
                {
                    Questions.Add(q);
                }

                TestTitle.Text = title;
                _selectedQuestion = null;

                MessageBox.Show("Тест загружен", "Успех");
            }
            catch (JsonException ex)
            {
                MessageBox.Show("Файл не является корректным JSON: " + ex.Message, "Ошибка");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
            }
        }
    }
}