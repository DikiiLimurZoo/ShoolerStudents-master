using SchoolerStudents.Models;
using System;

User user = new User();

List<Students> students = new List<Students>();
List<Teacher> teachers = new List<Teacher>();
List<User> users = new List<User>();

static void main()
{

}

static void InicialTestData(List<Students> students)
{
    Students s1 = new Students("Артур", "Набиуллин", "Евгеньевич", DateTime.Parse("23.06.2010"), true);

    Students s2 = new Students("Рената", "Мухутдинова", "Ришатовна", DateTime.Parse("21.04.2010"), false);

    students.Add(s1);
    students.Add(s2);
}

static void InitialTeachers(List<Teacher> teachers)
{
    List<string> academs_01 = new List<string>() { "Физика", "Информатика" };
    List<string> academs_02 = new List<string>() { "Алгебра", "Геометрия" };
    Teacher t1 = new Teacher("Лариса", "Ароновна", "Никонова", academs_01);
    Teacher t2 = new Teacher("Камиль", "Марсович", "Галиев", academs_02);

    teachers.Add(t1);
    teachers.Add(t2);
}

static void InitialUsers(List<User> users)
{
    User u1 = new User("1111", "1111", true);
    User u2 = new User("7777", "7777", false);
    User u3 = new User("4444", "4444", false);
    users.Add(u1);
    users.Add(u2);
    users.Add(u3);
}