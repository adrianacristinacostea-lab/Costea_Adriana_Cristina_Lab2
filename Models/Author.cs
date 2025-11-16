using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Costea_Adriana_Cristina_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public ICollection<Book>? Books { get; set; }
        public string FullName
    {
        get
        {
            return FirstName + " " + LastName;
        }
    }


    }
}
