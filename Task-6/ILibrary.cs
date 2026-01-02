using System;
using System.Data.Common;

namespace Task_6;

public interface ILibrary
{
    public void AddBook()
    {
        
    }

    public void DisplayBook()
    {
        
    }

    public void UpdateBook()
    {
        
    }

    public void DeleteBook()
    {
        
    }

    public void SearchByTitle()
    {
        foreach (var item in Book)
        {
            if (Title==Book.Title)
            {
                Console.WriteLine(Id + "  "Title + "  " + Author)
            }
        }
    }

    public void SearchByAuthor()
    {
        foreach (var item in Book)
        {
            if (Author==Book.Author)
            {
                Console.WriteLine(Id + "  "Title + "  " + Author)
            }
        }
    }
}
