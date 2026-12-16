using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace TextBox
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
      
        }

        private void actionButton_Click(object sender, RoutedEventArgs e)
        {
            string input = inputField.Text;
            //tbHello.Text = input;

            //float letterCount = 0;
            //foreach (char ch in input)
            //{
            //    if (char.IsLetter(ch))
            //    {
            //        letterCount++;
            //    }
            //}
            //cobain ngecount digit juga
            int letterCount = 0;
            foreach (char ch in input)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    letterCount++;
                }
            }

            int wordCount = 0;
            String[] words = input.Split(' ');
            wordCount = words.Length;

            int sentenceCount = 0;
            String[] sentences = input.Split('.', '!', '?');
            sentenceCount = sentences.Length-1;
            float wordPerSentence = (float)wordCount / sentenceCount;
            float letterPerWord = (float)letterCount / wordCount;
            float ari = ARI(wordPerSentence, letterPerWord);

            tbCounter.Text = " ARI: "+ari.ToString("F2");
            tbWordCounter.Text = "Word Count: " + wordCount.ToString();
        }
        
        private float ARI(float wordPerSentence, float letterPerWord)
        {
            float ari = 4.71f * letterPerWord + 0.5f * wordPerSentence - 21.43f;
            return ari;
        }

    }
}