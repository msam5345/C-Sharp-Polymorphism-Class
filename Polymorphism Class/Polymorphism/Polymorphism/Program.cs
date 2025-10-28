//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//---------------Polymorphism Class--------------

//Animal animal1 = new Dog();
//animal1.MakeSound();
//Animal animal2 = new Cat();
//animal2.MakeSound();
//class Animal
//{
//    public virtual void MakeSound()
//    {
//        Console.WriteLine("Animal makes a sound");
//    }
//}
//class Dog : Animal
//{
//    public override void MakeSound()
//    {
//            Console.WriteLine("Dog barks");
//    }
//}
//class Cat : Animal
//{
//    public override void MakeSound()
//    {
//        Console.WriteLine("Cat Meows");
//    }
//}

                            //--------------xxxxxxxxxx________________

                        //----------------Exception class-----------

Console.WriteLine("Enter a number:");
string input = Console.ReadLine();
try
{
    int number = Convert.ToInt32(input);
    Console.WriteLine($"You entered: {number}");
}
catch (FormatException ex)
{
    Console.WriteLine("Input was not in a correct number. Please enter a valid number.");
}
catch (OverflowException ex)
{
    Console.WriteLine("The number entered is too long or too small");
}
catch (Exception ex)
{
    Console.WriteLine($"An unexcepted erroe occurred: {ex.Message}");
}
finally
{
    Console.WriteLine("Thank you for using the application");
}
//-------------------------XXXXXXXXXXXXXXX--------------------------
//--------------------------Encapsulation Class---------------------

Person person1 = new("Sameer", 25);
person1.DisplayInfo();
class Person
{
    private string name;
    private int age;
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {name},Age: {age}");
    }
}
                             //-----------------------XXXXXXXXXXXXX----------------