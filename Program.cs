string name;
string age;
string sex;
string benchPR;

Console.WriteLine("what is your name?");
name=Console.ReadLine();
Console.WriteLine("what is your age?");
age=Console.ReadLine();
Console.WriteLine("what is your sex?");
sex=Console.ReadLine();
Console.WriteLine("what is your bench press?");
benchPR = Console.ReadLine();

Console.WriteLine("Hello " + name + ", you are " + age + ", haha you have sex with " + sex + "s , " + benchPR + " is a decent bench pr");