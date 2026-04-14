namespace class_0414_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.
            //建立物件
            Student s = new Student();

            //使用物件的方法
            Console.WriteLine(s.GetName());

            //2.
            //建立打電話物件
            Caller c1 = new Caller();

            //丟s進去給Caller的方法
            c1.CallGetName(s);

            //3.
            //Caller方法在不用建立實例名稱狀況下 直接給匿名實例
            c1.CallGetName(new Student());

        }
    }
}
