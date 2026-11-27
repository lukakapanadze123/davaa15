namespace dava15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            namespace dava15
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                int[] arr = [12, 2, 350];
                List<string> list = ["John", "James", "Jane"];

                //PrintReverse
                CollectionHelper.PrintReverse(arr);                       /// 350 2 12
                list.PrintReverse();                                      /// Jane James John

                //GetFirstElement
                Console.WriteLine(arr.GetFirstElement());                 /// 12
                Console.WriteLine(list.GetFirstElement());                /// John

                //GetLastElement
                Console.WriteLine(arr.GetLastElement());                  /// 350
                Console.WriteLine(list.GetLastElement());                 /// Jane

                //ContainsElement
                Console.WriteLine(arr.ContainsElement(2));                /// true
                Console.WriteLine(list.ContainsElement("Bob"));           /// false

                //CountElements
                Console.WriteLine(arr.CountElements());                   /// 3
                Console.WriteLine(list.CountElements());                  /// 3

                //FindIndex
                Console.WriteLine(arr.FindIndex(350));                    /// 2
                Console.WriteLine(list.FindIndex("Bob"));                 /// -1
            }
        }
    }











}
    }
}
