using System.Text.Json;

namespace Dictionaries
{
    public class MyDictionary
    {
        public string Name { get; set; }
        public Dictionary<string, List<string>> Words { get; set; }
        public MyDictionary(string name)
        {
            Name = name;
            Words = new Dictionary<string, List<string>>();
        }

        public void addWord(string word, string translation)
        {
            if (!Words.ContainsKey(word))
            {
                Words[word] = new List<string>();
            }
            Words[word].Add(translation);
            Console.WriteLine("translation added");
        }

        public void replaceWord(string oldWord, string newWord)
        {
            if (Words.ContainsKey(oldWord))
            {
                Words[newWord] = Words[oldWord];
                Words.Remove(oldWord);
                Console.WriteLine("The word was replaced");
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }

        public void replaceTranslation(string word, string oldTranslation, string newTranslation)
        {
            if (Words.ContainsKey(word))
            {
                List<string> translations = Words[word];
                int index = translations.IndexOf(oldTranslation);

                if(index != -1)
                {
                    translations[index] = newTranslation;
                    Console.WriteLine("The translation was replaced");
                }
                else
                {
                    Console.WriteLine("The translation was not found");
                }
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }


        public void deleteWord(string word)
        {
            if (Words.ContainsKey(word))
            {
                Words.Remove(word);
                Console.WriteLine("The word and all its translations were deleted");
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }

        public void deleteTranslation(string word, string translation)
        {
            if (Words.ContainsKey(word))
            {
                List<string> translations = Words[word];
                if (!translations.Contains(translation))
                {
                    Console.WriteLine("Translation was not found");
                    return;
                }
                if(translations.Count == 1)
                {
                    Console.WriteLine("forbidden to delete last translation in the word");
                    return;
                }
                translations.Remove(translation);
                Console.WriteLine("Translation was successfully deleted");
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }

        public void findTranslation(string word)
        {
            if (Words.ContainsKey(word))
            {
                Console.WriteLine($"All translations to word: {word}");
                foreach(string translations in Words[word])
                {
                    Console.WriteLine(translations + "  ");
                }
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }

        public void saveToFile()
        {
            string fileName = Name + ".json";
            string json = JsonSerializer.Serialize(this);
            File.WriteAllText(fileName, json);
            Console.WriteLine($"Dictionary was saved in the file with name: {fileName}");
        }

        public static MyDictionary loadFromFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("File does not exist");
                return null;
            }

            string json = File.ReadAllText(fileName);
            MyDictionary d = JsonSerializer.Deserialize<MyDictionary>(json);
            Console.WriteLine("The dictionary was loaded from file");
            return d;
        }

        public void exportWord(string word)
        {
            if (Words.ContainsKey(word))
            {
                string fileName = word + "_translation.txt";
                using(StreamWriter sw = new StreamWriter(fileName))
                {
                    sw.WriteLine($"Word: {word}");
                    sw.WriteLine("Translations: ");
                    foreach(var translation in Words[word])
                    {
                        sw.WriteLine(translation);
                    }
                }
                Console.WriteLine($"Word and its translations were saved in the file with name: {fileName}");
            }
            else
            {
                Console.WriteLine("The word was not found");
            }
        }
    }
    public class Program
    {
        static MyDictionary currentDictionary = null;
        static List<MyDictionary> dictionaries = new List<MyDictionary>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== MAIN MENU ===");
                Console.WriteLine("1 - Create dictionary");
                Console.WriteLine("2 - Select dictionary");
                Console.WriteLine("3 - Load dictionary from file");
                Console.WriteLine("4 - Exit");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter dictionary name: ");
                        string name = Console.ReadLine();

                        MyDictionary dict = new MyDictionary(name);
                        dictionaries.Add(dict);

                        Console.WriteLine("Dictionary created.");
                        break;

                    case 2:
                        SelectDictionaryMenu();
                        break;

                    case 3:
                        Console.Write("Enter file name: ");
                        string fileName = Console.ReadLine();

                        var loaded = MyDictionary.loadFromFile(fileName);
                        if (loaded != null)
                            dictionaries.Add(loaded);
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        static void SelectDictionaryMenu()
        {
            if (dictionaries.Count == 0)
            {
                Console.WriteLine("No dictionaries available.");
                return;
            }

            Console.WriteLine("Select dictionary:");

            for (int i = 0; i < dictionaries.Count; i++)
            {
                Console.WriteLine($"{i} - {dictionaries[i].Name}");
            }

            int index = int.Parse(Console.ReadLine());

            if (index < 0 || index >= dictionaries.Count)
            {
                Console.WriteLine("Invalid index");
                return;
            }

            currentDictionary = dictionaries[index];

            while (true)
            {
                Console.WriteLine($"\n=== DICTIONARY: {currentDictionary.Name} ===");
                Console.WriteLine("1 - Add word");
                Console.WriteLine("2 - Replace word");
                Console.WriteLine("3 - Replace translation");
                Console.WriteLine("4 - Delete word");
                Console.WriteLine("5 - Delete translation");
                Console.WriteLine("6 - Find translation");
                Console.WriteLine("7 - Save dictionary");
                Console.WriteLine("8 - Export word");
                Console.WriteLine("9 - Back to main menu");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Word: ");
                        string word = Console.ReadLine();

                        Console.Write("Translation: ");
                        string translation = Console.ReadLine();

                        currentDictionary.addWord(word, translation);
                        break;

                    case 2:
                        Console.Write("Old word: ");
                        string oldWord = Console.ReadLine();

                        Console.Write("New word: ");
                        string newWord = Console.ReadLine();

                        currentDictionary.replaceWord(oldWord, newWord);
                        break;

                    case 3:
                        Console.Write("Word: ");
                        string w = Console.ReadLine();

                        Console.Write("Old translation: ");
                        string oldT = Console.ReadLine();

                        Console.Write("New translation: ");
                        string newT = Console.ReadLine();

                        currentDictionary.replaceTranslation(w, oldT, newT);
                        break;

                    case 4:
                        Console.Write("Word: ");
                        currentDictionary.deleteWord(Console.ReadLine());
                        break;

                    case 5:
                        Console.Write("Word: ");
                        string ww = Console.ReadLine();

                        Console.Write("Translation: ");
                        string tt = Console.ReadLine();

                        currentDictionary.deleteTranslation(ww, tt);
                        break;

                    case 6:
                        Console.Write("Word: ");
                        currentDictionary.findTranslation(Console.ReadLine());
                        break;

                    case 7:
                        currentDictionary.saveToFile();
                        break;

                    case 8:
                        Console.Write("Word: ");
                        currentDictionary.exportWord(Console.ReadLine());
                        break;

                    case 9:
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}