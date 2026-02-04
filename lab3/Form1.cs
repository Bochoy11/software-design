using System;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }

            
            public virtual string GetInfo()
            {
                return $"[Book] {Title} by {Author}";
            }
        }

       

        public class Magazine : Book
        {
            public int IssueNumber { get; set; }

            public override string GetInfo()
            {
                return $"[Magazine] {Title} - Issue #{IssueNumber}";
            }
        }

        
        public class Ebook : Book
        {
            public string FileFormat { get; set; } 

            public override string GetInfo()
            {
                return $"[Ebook] {Title} by {Author} ({FileFormat})";
            }
        }

      
        public class Textbook : Book
        {
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"[Textbook] {Title} - Subject: {Subject}";
            }
        }

        
        public class AudioBook : Book
        {
            public double Duration { get; set; } 
            public string Narrator { get; set; }

            public override string GetInfo()
            {
                return $"[AudioBook] {Title} - Narrated by {Narrator} ({Duration} hrs)";
            }
        }

        private void DisplayBooks(Book[] books)
        {
           
            listBox1.Items.Clear();

            foreach (Book b in books)
            {
                
                listBox1.Items.Add(b.GetInfo());
            }
        }

        
        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            
            Book[] library = new Book[]
            {
                new Book
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald"
                },
                new Magazine
                {
                    Title = "Tech Weekly",
                    Author = "Jane Doe",
                    IssueNumber = 45
                },
                new Ebook
                {
                    Title = "Learn C# in a Day",
                    Author = "Sir Jay-Al",
                    FileFormat = "PDF"
                },
                new Textbook
                {
                    Title = "Pasara Mi Sir",
                    Author = "Choy2",
                    Subject = "C#"
                },
                new AudioBook
                {
                    Title = "Buhay Ay Di Karera",
                    Author = "Bini",
                    Narrator = "Choyax",
                    Duration = 19.5
                },
                new Book
                {
                    Title = "Justine Nabunturan",
                    Author = "Dawg"
                },
            };

            
            DisplayBooks(library);
        }
    }
}