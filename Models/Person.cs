using CustomValidator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExecutableProject.Models
{

    //1.Executable proyektinde Person clasi yaradirsiz{
    //username, password, name, surname, age, Birthday
    //} propertileri olacaq.
    public class Person
    {
        string Username { get; set; }
        string Password { get; set; }
        string Name { get; set; }
        string Surname { get; set; }
        int Age { get; set; }
        DateTime Birthday { get; set; }

        public Person(Validator validator)
        {
            Username = validator.Username_V;
            Password = validator.Password_V;
            Name = validator.Name_V;
            Age = validator.Age_V;
            Birthday = validator.Birthday_V;
            Surname = validator.Surname_V;
        }
        public void PersonInfo()
        {
            Console.WriteLine($"Username: {Username}, Password: {Password}, Name: {Name}, Surname: {Surname}, Age: {Age}, Brithday: {Birthday}");
        }
    }
}
