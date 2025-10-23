namespace search
{
    // class هو من النوع reference type لما بعمل كوبي ل object from class  ل  another object  ف هو بيشاور ع نفس المكان ف الميموري 
    // بيخزن ف heap memory بستخدم فيه inheritance بستخدمه لما object يكون complex ,كبير 

    //struct من النوع value type لما بعمل كوبي ل object from class  ل  another object مش بيرتبط ب نسخه الاصل و مش بيتغير 
    //بيخزن ف  stack memory  مفهوش inheritance

    //record هو زي ال class بس الفرق انه immutability يعني  ال object مينفعش اغير من  قيمته بعد ما يتعمل 




    class Human
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
    struct HumanSt
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

     record HumanR
    {
        public string Name { get; init; }      //علشان كده اسنخدمت init بما انه immutability
        public int Age { get; init; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
             Human name1 = new Human { Name = "sam", Age = 23 };
            Human name2 = name1;
            name2.Name = "so";
            Console.WriteLine($" class name :{name1.Name}");    // هتتغير لانها reference type


            HumanSt name3 = new HumanSt { Name = "maro", Age = 23 };
            HumanSt name4 = name3;      // عمل copy
            name4.Name = "mo";
            Console.WriteLine($" struct name3 :{name3.Name}");   //  لا تتغير 
            Console.WriteLine($"Struct name4: {name4.Name}");


            HumanR name5 = new HumanR { Name = "mohamed", Age = 23 };
            HumanR name6 = name5 with { Name = "aly" };
            
            Console.WriteLine($" record name5 :{name5.Name}");     // لا تتغير علشان init 
            Console.WriteLine($"Record name6: {name6.Name}");
        }
    }
}
