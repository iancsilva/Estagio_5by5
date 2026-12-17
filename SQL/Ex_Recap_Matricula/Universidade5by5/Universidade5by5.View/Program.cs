using Universidade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


StudentRepository studentRepository = new StudentRepository();

#region Criando_um_estudante_com_múltiplos_telefones
var s = new Student(22345, "Marie Doe", "12345678911");
s.AddPhone(new Phone("16999888777", "Celular"));
s.AddPhone(new Phone("16555678777", "Fixo"));
s.AddPhone(new Phone("16123123123", "Trabalho"));

studentRepository.InsertStudent(s);
#endregion


#region Pegando_todos_os_estudantes
Console.WriteLine("Lista dos estudantes:\n");

var students = studentRepository.GetAllStudents();
foreach (var student in students)
{
    Console.WriteLine($"RA: {student.RA} | Name: {student.Name} | CPF: {student.CPF}");
    Console.WriteLine("---------------------------------------------------------------------------");
}
Console.WriteLine();
#endregion


#region Pegando_todos_os_estudantes_com_seus_telefones
Console.WriteLine("Lista dos estudantes com seus telefones:\n");
var studentsWithPhones = studentRepository.GetAllStudentsWithPhones();
foreach (var student in studentsWithPhones)
{
    foreach (var phone in student.Phones)
    {
        Console.WriteLine($"RA: {student.RA} | Name: {student.Name} | CPF: {student.CPF} | Phone: {phone.Number} | Type: {phone.Type}");
        Console.WriteLine("----------------------------------------------------------------------------------------------------------------------------------------------");
    }
}
Console.WriteLine();
#endregion


#region Pegando_um_estudante_por_RA
Console.WriteLine("Buscando um estudante por RA:\n");
Student? studentByRA = studentRepository.GetStudentsByRA(2345);

if (studentByRA != null)
{
    Console.WriteLine($"RA: {studentByRA.RA} | Name: {studentByRA.Name} | CPF: {studentByRA.CPF}");
}
else
{
    Console.WriteLine("Student not found.");
}
Console.WriteLine();
#endregion


#region Deletando_um_estudante_por_RA
var RAToDelete = 22345;
var deleted = studentRepository.DeleteStudentByRA(RAToDelete);

if (deleted == 0)
{
    Console.WriteLine("Student not found.");
}
else
{
    Console.WriteLine($"Student with RA {RAToDelete} deleted successfully.");
}
#endregion


#region Atualizando_um_estudante_por_RA
Console.WriteLine("Atualizando um estudante por RA:\n");
var RAToUpdate = 12345;
var updated = studentRepository.UpdateStudentByRA(RAToUpdate, 22346, "John Trei", "12345678912");

if (updated == 0)
{
    Console.WriteLine("Student not found.");
}
else
{
    Console.WriteLine($"Student with RA {RAToUpdate} updated successfully.");
}
Console.WriteLine();
#endregion

DisciplineRepository disciplineRepository = new DisciplineRepository();

#region Criando_uma_disciplina
var d1 = new Discipline("MT", "Mathematics", "Intro to Math", 60);
var d2 = new Discipline("ET", "Etic", "Intro to etic", 40);
var d3 = new Discipline("ENG", "Engineering", "Intro to Engineering", 80);
var d4 = new Discipline("HT", "History", "Intro to History", 40);
disciplineRepository.InsertDiscipline(d1);
disciplineRepository.InsertDiscipline(d2);
disciplineRepository.InsertDiscipline(d3);
disciplineRepository.InsertDiscipline(d4);
#endregion


#region Pegando_todos_as_disciplinas
Console.WriteLine("Lista das disciplinas:\n");

var disciplines = disciplineRepository.GetAllDisciplines();
foreach (var discipline in disciplines)
{
    Console.WriteLine($"Sigla: {discipline.SIGLA} | Name: {discipline.NOME} | syllabus: {discipline.EMENTA} | workload: {discipline.CARGA_HORARIA}");
    Console.WriteLine("---------------------------------------------------------------------------");
}
Console.WriteLine();
#endregion


#region Pegando_uma_disciplina_por_SIGLA
Console.WriteLine("Buscando uma disciplina por SIGLA:\n");
Discipline? disciplineBySIGLA = disciplineRepository.GetDisciplineBySigla("MT");

if (disciplineBySIGLA != null)
{
    Console.WriteLine($"Sigla: {disciplineBySIGLA.SIGLA} | Name: {disciplineBySIGLA.NOME} | syllabus: {disciplineBySIGLA.EMENTA} | workload: {disciplineBySIGLA.CARGA_HORARIA}");
}
else
{
    Console.WriteLine("Discipline not found.");
}
Console.WriteLine();
#endregion


#region Deletando_uma_disciplina_por_SIGLA
var SIGLAToDelete = "ET";
var DisciplineDeleted = disciplineRepository.DeleteDisciplineBySigla(SIGLAToDelete);

if (DisciplineDeleted == 0)
{
    Console.WriteLine("Discipline not found.");
}
else
{
    Console.WriteLine($"Discipline with SIGLA {SIGLAToDelete} deleted successfully.");
}
#endregion


#region Atualizando_uma_disciplina_por_SIGLA
Console.WriteLine("Atualizando uma disciplina por SIGLA:\n");
var SIGLAToUpdate = "MT";
var DisciplineUpdated = disciplineRepository.UpdateDisciplineBySigla(SIGLAToUpdate, "MM", "Mathematics", "Intro to Math", 80);

if (DisciplineUpdated == 0)
{
    Console.WriteLine("Discipline not found.");
}
else
{
    Console.WriteLine($"Discipline with SIGLA {SIGLAToUpdate} updated successfully.");
}
Console.WriteLine();
#endregion
