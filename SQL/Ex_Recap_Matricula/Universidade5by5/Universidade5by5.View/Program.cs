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
        Console.WriteLine("---------------------------------------------------------------------------------------------------");
    }
}
Console.WriteLine();
#endregion


#region Pegando_um_estudante_por_RA
Console.WriteLine("Buscando um estudante por RA:\n");
Student? studentByRA = studentRepository.GetStudentsByRA(22345);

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
var RAToDelete = 1276543;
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
var RAToUpdate = 12345678;
var updated = studentRepository.UpdateStudentByRA(RAToUpdate, "John Trei", "12345678912");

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
var DisciplineUpdated = disciplineRepository.UpdateDisciplineBySigla(SIGLAToUpdate, "Mathematics", "Intro to Math", 80);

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

RegistrationRepository registrationRepository = new RegistrationRepository();

#region Criando_uma_matricula
var r1 = new Registration(2023, 1, 12345678);
var r2 = new Registration(2023, 1, 1276543);
registrationRepository.InsertRegistration(r1);
registrationRepository.InsertRegistration(r2);
#endregion


#region Pegando_todos_as_matrículas
Console.WriteLine("Lista das matrículas:\n");

var registrations = registrationRepository.GetAllRegistrations();
foreach (var registration in registrations)
{
    Console.WriteLine($"ID: {registration.ID} | Year: {registration.Year} | Semester: {registration.Semester} | Status: {registration.Status} | Student ID: {registration.FK_Student}");
    Console.WriteLine("-----------------------------------------------------------------------------------------------");
}
Console.WriteLine();
#endregion


#region Pegando_matrículas_por_RA
Console.WriteLine("Buscando matrículas por RA do aluno:\n");
var registrationsByRA = registrationRepository.GetRegistrationsByRAStudent(12345678);

foreach (var registration in registrationsByRA)
{
    Console.WriteLine($"ID: {registration.ID} | Year: {registration.Year} | Semester: {registration.Semester} | Status: {registration.Status} | Student ID: {registration.FK_Student}");
    Console.WriteLine("-----------------------------------------------------------------------------------------------");
}
Console.WriteLine();
#endregion


#region Deletando_uma_matrícula_por_ID
var registrationIdToDelete = 11;
var RegistrationDeleted = registrationRepository.DeleteRegistrationById(registrationIdToDelete);

if (RegistrationDeleted == 0)
{
    Console.WriteLine("Registration not found.");
}
else
{
    Console.WriteLine($"Registration with ID {registrationIdToDelete} deleted successfully.");
}
#endregion


#region Atualizando_uma_matrícula_por_ID
Console.WriteLine("Atualizando uma matrícula por ID:\n");
var registrationIdToUpdate = 8;
var RegistrationUpdated = registrationRepository.UpdateRegistrationById(registrationIdToUpdate, 2023, 2);

if (RegistrationUpdated == 0)
{
    Console.WriteLine("Registration not found.");
}
else
{
    Console.WriteLine($"Registration with ID {registrationIdToUpdate} updated successfully.");
}
Console.WriteLine();
#endregion



CourseEnrollmentRepository courseEnrollmentRepository = new CourseEnrollmentRepository();

#region Criando_uma_disciplinaMatricula
var dm1 = new CourseEnrollment(0, null, null, null, null, "EN", 2);
var dm2 = new CourseEnrollment(0, null, null, null, null, "HT", 8);
courseEnrollmentRepository.InsertCourseEnrollment(dm1);
courseEnrollmentRepository.InsertCourseEnrollment(dm2);
#endregion


#region Pegando_todos_as_disciplinasMatriculas
Console.WriteLine("Lista das disciplinas matriculadas:\n");

var courseEnrollments = courseEnrollmentRepository.GetAllCourseEnrollments();
foreach (var courseEnrollment in courseEnrollments)
{
    Console.WriteLine($"ID: {courseEnrollment.ID} | Absences: {courseEnrollment.Absences} | Score1: {courseEnrollment.Score1} | Score2: {courseEnrollment.Score2} | Sub: {courseEnrollment.Sub} | Final Average: {courseEnrollment.Final_average} | Situation: {courseEnrollment.Situation} | Discipline: {courseEnrollment.FK_Discipline} | Registration: {courseEnrollment.FK_Registration} | Situation_Registration: {courseEnrollment.Situation_Registration}");
    Console.WriteLine("---------------------------------------------------------------------------------------------------------------------------------------------------");
}
Console.WriteLine();
#endregion


#region Pegando_disciplinaMatricula_por_disciplinas_e_matricula
Console.WriteLine("Buscando disciplinaMatricula por disciplina e matrícula:\n");
var courseEnrollmentsByDisciplineAndRegistration = courseEnrollmentRepository.GetCourseEnrollmentsByDisciplineAndRegistration("EN", 2);

if (courseEnrollmentsByDisciplineAndRegistration != null)
{
    Console.WriteLine($"ID: {courseEnrollmentsByDisciplineAndRegistration.ID} | Absences: {courseEnrollmentsByDisciplineAndRegistration.Absences} | Score1: {courseEnrollmentsByDisciplineAndRegistration.Score1} | Score2: {courseEnrollmentsByDisciplineAndRegistration.Score2} | Sub: {courseEnrollmentsByDisciplineAndRegistration.Sub} | Final Average: {courseEnrollmentsByDisciplineAndRegistration.Final_average} | Discipline: {courseEnrollmentsByDisciplineAndRegistration.FK_Discipline} | Registration: {courseEnrollmentsByDisciplineAndRegistration.FK_Registration} | Situation_Registration: {courseEnrollmentsByDisciplineAndRegistration.Situation_Registration}");

}
else
{
    Console.WriteLine("Discipline registration not found.");
}
Console.WriteLine();

Console.WriteLine();
#endregion


#region Deletando_uma_disciplinaMatricula_por_disciplinas_e_matricula
var disciplineEnrollment = "EN";
var registrationEnrollment = 2;
var disciplineRegistrationDeleted = courseEnrollmentRepository.DeleteCourseEnrollmentByDisciplineAndRegistration(disciplineEnrollment, registrationEnrollment);

if (disciplineRegistrationDeleted == 0)
{
    Console.WriteLine("Discipline registration not found.");
}
else
{
    Console.WriteLine($"Discipline registration with Discipline {disciplineEnrollment} and Registration {registrationEnrollment} deleted successfully.");
}
#endregion


#region Atualizando_uma_disciplinaMatricula_por_disciplinas_e_matricula
Console.WriteLine("Atualizando uma disciplina matriculada por disciplina e matrícula:\n");
var disciplineToUpdate = "HT";
var registrationToUpdate = 8;
var courseEnrollmentUpdated = courseEnrollmentRepository.UpdateCourseEnrollmentByDisciplineAndRegistration(5, 8.0f, 7.5f, 9.0f, 8.2f, disciplineToUpdate, registrationToUpdate);

if (courseEnrollmentUpdated == 0)
{
    Console.WriteLine("Discipline registration not found.");
}
else
{
    Console.WriteLine($"Discipline registration with Discipline {disciplineToUpdate} and Registration {registrationToUpdate} updated successfully.");
}
Console.WriteLine();
#endregion
