using System;
using static System.Console;

public class Tree<T>
{
   
        public Tree<T> Root { get; set; }

        public T Data { get; set; }
        public List<Tree<T>> Children { get; set; } = [];

        public Tree<T> Parent { get; set; }
       public int GetHeight()
       {
            int height = 1;
            Tree<T> current = this;
            while(current.Parent != null)
            {
                height++;
                current = current.Parent;
            }
            return height;
       }


    static void Main()
    {
        Tree<int> tree = new() { Root = new() { Data = 100 } };
        tree.Root.Children = [
            new() { Data = 50, Parent = tree.Root },
            new() { Data = 1, Parent = tree.Root }
        ];

        tree.Root.Children[2].Children = [new() { Data = 30, Parent = tree.Root.Children[2] }];



    }


}
