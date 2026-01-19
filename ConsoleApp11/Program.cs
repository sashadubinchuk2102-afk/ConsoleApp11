namespace ConsoleApp11
{
    //1
/*    class PhoneBook
    {
        Dictionary<string, string> Friends;

        public PhoneBook()
        {
            Friends = new Dictionary<string, string>();
        }

        public void Add(string phone, string name)
        {
            Friends.Add(phone, name);
        }

        public void Find(string phone)
        {
            Console.WriteLine(Friends[phone]);
        }

        public void Remove(string phone)
        {
            Friends.Remove(phone);
        }

        public void Show()
        {
            foreach (var item in Friends)
            {
                Console.WriteLine(item.Key + " - " + item.Value);
            }
        }
    }*/

    //2
/*    class TextStatistic
    {
        Dictionary<string, int> Words;

        public TextStatistic()
        {
            Words = new Dictionary<string, int>();
        }

        public void Analyze(string text)
        {
            string[] arr = text.Split(' ', ',', '.', '-');

            foreach (string w in arr)
            {
                if (w != "")
                {
                    if (Words.ContainsKey(w))
                    {
                        Words[w]++;
                    }
                    else
                    {
                        Words.Add(w, 1);
                    }
                }
            }
        }

        public void Show()
        {
            foreach (var item in Words)
            {
                Console.WriteLine(item.Key + " - " + item.Value);
            }
        }
    }*/

    internal class Program
    {
        static void Main(string[] args)
        {
            //1
/*            PhoneBook pb = new PhoneBook();

            pb.Add("+380 67 123 45 67", "Sasha");
            pb.Add("+380 50 234 56 78", "Dima");
            pb.Add("+380 93 345 67 89", "Artem");
            pb.Add("+380 66 456 78 90", "Denys");
            pb.Add("+380 98 567 89 01", "Viktor");

            Console.WriteLine("----ALL");
            pb.Show();

            Console.WriteLine("----FIND");
            pb.Find("+380 67 123 45 67");
            pb.Find("+380 98 567 89 01");


            Console.WriteLine("----REMOVE");
            pb.Remove("+380 93 345 67 89");

            Console.WriteLine("----ALL AFTER REMOVE");
            pb.Show();*/

/*            //2
            string text =
            "Ось будинок, який збудував Джек. " +
            "А це пшениця, яка у темній коморі зберігається у будинку, який збудував Джек. " +
            "А це веселий птах-синиця, який часто краде пшеницю, яка в темній коморі " +
            "зберігається у будинку, який збудував Джек.";

            TextStatistic ts = new TextStatistic();

            ts.Analyze(text);

            ts.Show();*/
        }
    }
}
