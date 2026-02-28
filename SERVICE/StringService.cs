using System;

namespace StringProcessingApp.Services
{
    public class StringService
    {
        private string _currentText = "";
        private string _originalText = "";

        public void SetText(string text)
        {
            _currentText = text;
            _originalText = text;
        }

        public string GetText()
        {
            return _currentText;
        }

        public string ConvertToUpper()
        {
            _currentText = _currentText.ToUpper();
            return _currentText;
        }

        public string ConvertToLower()
        {
            _currentText = _currentText.ToLower();
            return _currentText;
        }

        public int CountCharacters()
        {
            return _currentText.Length;
        }

        public bool ContainsWord(string word)
        {
            return _currentText.Contains(word);
        }

        public string ReplaceWord(string oldWord, string newWord)
        {
            _currentText = _currentText.Replace(oldWord, newWord);
            return _currentText;
        }

        public string ExtractSubstring(int startIndex, int length)
        {
            if (startIndex >= 0 && startIndex + length <= _currentText.Length)
            {
                return _currentText.Substring(startIndex, length);
            }
            else
            {
                return "Invalid substring range.";
            }
        }

        public string TrimSpaces()
        {
            _currentText = _currentText.Trim();
            return _currentText;
        }

        public void ResetText()
        {
            _currentText = _originalText;
        }
    }
}
