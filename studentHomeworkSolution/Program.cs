using System; //importing namespace that includes all classes we're gonna be using that includes console


namespace studentHomeworkSolution 
{//start of namespace
    internal class Program
    {//start of class program
        static void Main(string[] args)
        {//main method/entry point

            //instantiating 
            Student studentObj = new Student();
            Console.WriteLine("Please Enter Your Name. ");
            studentObj.Name = Console.ReadLine();

            Console.WriteLine("Please Eneter Your Age. ");
            studentObj.Age = Convert.ToInt32(Console.ReadLine()); // or studentObj.Age = int.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter Your Student Number. ");
            studentObj.Stnumber = Console.ReadLine();

            //$ tells us to expect variables. Its allowed to concuctinate and show them so "" + name.
            //try /n after every variable or property to make them show line by line
            //Console.WriteLine$"Student info \n name: {studentObj.Name} \n Age: {studentObj.Age} \n  Student Number: { studentObj.Stnumber}; 
            Console.WriteLine($" Student name: " + studentObj.Name);
            Console.WriteLine("Age: " + studentObj.Age);
            Console.WriteLine("Your Student Number is: " + studentObj.Stnumber);
        }
    }//end of class program

    public class Student
    { //start of student class
        //these methods are non static so you have to create objects in the main class to access them
        private string name;//access modifier
        private int age;
        private string stnumber;

       /* public void setName(string name) 
        {
            this.name = name;
        }

        public string getName()
        {
            return this.name;
       this way still needs you to be able to change and access the values outside the class student
        }*/

        //a combination of a variable and a method so now we can update and access the values outside the student class. These are called Properties
        public string Name
        {
            set {  name = value; }
            get { return name; }
        }

        public int Age
        {//stter with an 
            set
            {
                if (value >= 0)
                {

                    age = value;
                }
                else
                {
                    Console.WriteLine("Enter a positive age!");
                }
            }
                    get { return age; }
        }

        public string Stnumber
        {
            set { stnumber = value; }
            get { return stnumber; }
        }
       

    }//end of student class
}//end of namespace
