using System.Xml.Linq;
using Bookstore.Models;

namespace Bookstore.Utilities
{
    public static class XmlHelper
    {
        public static XDocument GenerateBooksXml(IEnumerable<Book> books)
        {
            XDocument doc = new XDocument(
                new XElement("Books",
                    books.Select(b => new XElement("Book",
                        new XElement("ID", b.BookId),
                        new XElement("Title", b.Title),
                        new XElement("Price", b.Price),
                        new XElement("Genre", b.Genre?.Name ?? "Unknown"),
                        new XElement("Authors",
                            b.Authors.Select(a => new XElement("Author",
                                $"{a.FirstName} {a.LastName}"
                            ))
                        )
                    ))
                )
            );

            return doc;
        }
    }
}