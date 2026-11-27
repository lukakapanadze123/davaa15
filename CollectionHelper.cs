using System;
using System.Collections.Generic;
using System.Text;


//this  - extention method

//IList<T>  - მასივისთვისაც და ლისტისთვისაც
namespace dava15
{
    internal static class CollectionHelper
    {
        //PrintReverse<T>
        public static void PrintReverse<T>(this IList<T> arr)
        {
            for (int i = arr.Count - 1; i >= 0; i--)
            {
                Console.WriteLine(arr[i]);
            }
        }


        //GetFirstElement<T>
        public static T GetFirstElement<T>(this IList<T> arr)
        {
            //return arr[0];
            foreach (var item in arr)
            {
                return item;
            }

            return default;
        }


        //GetLastElement<T>
        public static T GetLastElement<T>(this IList<T> arr)
        {
            //return arr[arr.Count-1];
            T temp = default;

            foreach (var item in arr)
            {
                temp = item;
            }

            return temp;
        }


        //ContainsElement<T>
        public static bool ContainsElement<T>(this IList<T> arr, T el)
        {

            foreach (var item in arr)
            {
                if (item.Equals(el))
                {
                    return true;
                }
            }


            return false;
        }


        //CountElements<T>
        public static int CountElements<T>(this IList<T> arr)
        {
            int count = 0;
            foreach (var item in arr)
            {
                count++;
            }

            return count;
        }


        //FindIndex<T>
        public static int FindIndex<T>(this IList<T> arr, T el)
        {
            for (int i = 0; i < arr.Count; i++)
            {
                if (arr[i].Equals(el))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}