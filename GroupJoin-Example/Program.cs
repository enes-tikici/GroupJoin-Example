

using GroupJoin_Example;

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Enes", ClassId = 1 },
    new Student { Id = 2, Name = "Hamza", ClassId = 1 },
    new Student { Id = 3, Name = "Esra", ClassId = 2 },
    new Student { Id = 4, Name = "Zehra", ClassId = 3 }
};

List<Classes> classes = new List<Classes>
{
    new Classes { ClassId = 1, ClassName = "Matematik" },
    new Classes { ClassId = 2, ClassName = "Türkçe" },
    new Classes { ClassId = 3, ClassName = "Kimya" }
};

var groupStudents= students.GroupJoin(classes,
    student => student.ClassId,
    classItem => classItem.ClassId,
    (student, classItems) => new
    {
        StudentName = student,
        Classes = classItems
    });

foreach (var student in groupStudents)
{
    Console.WriteLine($"İsimler {student.StudentName}");
    foreach(var clas in student.Classes) 
    {
        Console.WriteLine($"Ders Adı {clas.ClassName}");
    }
}