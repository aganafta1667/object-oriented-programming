using System;

namespace Solution.Bookstore
{
    public class DigitalLibrary
    {
        public static void ProvideAccess (IDigitalAccessible buku)
        {
            Console.WriteLine(buku.AccessDigitalCopy());
        }
    }
}