using Universidade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


var s = new Student(22345, "Marie Doe", "12345678911");
s.AddPhone(new Phone("16999888777", "Celular"));
s.AddPhone(new Phone("16555678777", "Fixo"));
s.AddPhone(new Phone("16123123123", "Trabalho"));

StudentRepository studentRepository = new StudentRepository();

studentRepository.InsertStudent(s);
