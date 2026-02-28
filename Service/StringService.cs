using System;

public class StringService
{
	public void CheckNullOrEmpty(String text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("Enter a text first");
            Console.WriteLine();
            Console.WriteLine();
        }
    }
    
    public void ConvertUppercase(String text)
	{
		if (string.IsNullOrEmpty(text))
		{
            CheckNullOrEmpty(text);
        }
		else
		{
			Console.WriteLine(text.ToUpper());
            Console.WriteLine();
            Console.WriteLine();
        }

	}
	public void ConvertLowercase(String text)
	{
        if (string.IsNullOrEmpty(text))
        {
            CheckNullOrEmpty(text);
        }
        else
        {
            Console.WriteLine(text.ToLower());
            Console.WriteLine();
            Console.WriteLine();
        }
    }
    public int CountCharacters(String text)
    {
        return text.Length;
    }
    public bool Contains(String text, String searchWord)
    {
        if(string.IsNullOrEmpty(text) || string.IsNullOrEmpty(searchWord))
        {
            return false;
        }
        return text.Contains(searchWord);
    }
    public string ReplaceWord(string currentText, string oldWord, string newWord)
    {
        if (string.IsNullOrEmpty(currentText))
        {
           return "";
        }
        return currentText.Replace(oldWord, newWord);
    }

    public string Substring(string input, int startIndex, int length)
    {
        if (string.IsNullOrEmpty(input)) return "";

        return input.Substring(startIndex, length);
    }

    public string Trim(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";

        return input.Trim();
    }

    public String Reset(string originalText)
    {
        return originalText;
    }
}
