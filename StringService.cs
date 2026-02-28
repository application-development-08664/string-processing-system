namespace StringProcessingApp.Services
{
    public class StringService
    {
        private string originalText = "";
        private string currentText = "";

        public void EnterText(string text)
        {
            originalText = text;
            currentText = text;
        }

        public string GetText()
        {
            return currentText;
        }

        public void MakeUpper()
        {
            currentText = currentText.ToUpper();
        }

        public void MakeLower()
        {
            currentText = currentText.ToLower();
        }

        public int GetLength()
        {
            return currentText.Length;
        }

        public bool CheckContains(string word)
        {
            return currentText.Contains(word);
        }

        public void ReplaceWord(string oldWord, string newWord)
        {
            currentText = currentText.Replace(oldWord, newWord);
        }

        public void GetSubstring(int start, int length)
        {
            currentText = currentText.Substring(start, length);
        }

        public void TrimText()
        {
            currentText = currentText.Trim();
        }

        public void Reset()
        {
            currentText = originalText;
        }
    }
}