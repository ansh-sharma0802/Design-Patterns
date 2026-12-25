using System.Drawing;
using System.Xml.Linq;

namespace Structural
{
    interface IFileSystemItem
    {
        int GetSize();
        void PrintStructure(string indent);
        void Delete();
    }

    class File : IFileSystemItem
    {
        private readonly string _name;
        private readonly int _size;

        public File(string name, int size)
        {
            _name = name;
            _size = size;
        }

        public void Delete()
        {
            Console.WriteLine($"Deleting File: {_name}");
        }

        public int GetSize() => _size;

        public void PrintStructure(string indent)
        {
            Console.WriteLine($"{indent}- {_name} ({_size} KB)");
        }
    }

    class Folder : IFileSystemItem
    {
        private readonly string _name;
        private readonly List<IFileSystemItem> _children = [];

        public Folder(string name)
        {
            _name = name;
        }

        public void AddItem(IFileSystemItem item)
            => _children.Add(item);

        public void RemoveItem(IFileSystemItem item)
            => _children.Remove(item);

        public void Delete()
        {
            foreach (IFileSystemItem item in _children)
            {
                item.Delete();
            }
            Console.WriteLine($"Deleting folder: {_name}");
        }

        public int GetSize()
        {
            int total = 0;

            foreach (IFileSystemItem item in _children)
            {
                total += item.GetSize();
            }

            return total;
        }

        public void PrintStructure(string indent)
        {
            Console.WriteLine($"{indent}+ {_name}/");

            foreach (IFileSystemItem item in _children)
            {
                item.PrintStructure(indent);
            }
        }
    }

    //class Composite
    //{
    //    public static void Main()
    //    {
    //        IFileSystemItem file1 = new File("readme.txt", 5);
    //        IFileSystemItem file2 = new File("photo.jpg", 1500);
    //        IFileSystemItem file3 = new File("data.csv", 300);

    //        Folder documents = new Folder("Documents");
    //        documents.AddItem(file1);
    //        documents.AddItem(file3);

    //        Folder pictures = new Folder("Pictures");
    //        pictures.AddItem(file2);

    //        Folder home = new Folder("Home");
    //        home.AddItem(documents);
    //        home.AddItem(pictures);

    //        Console.WriteLine("---- File Structure ----");
    //        home.PrintStructure("");

    //        Console.WriteLine("\nTotal Size: " + home.GetSize() + " KB");

    //        Console.WriteLine("\n---- Deleting All ----");
    //        home.Delete();
    //    }
    //}
}
