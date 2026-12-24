using System;
using System.Collections.Generic;
using System.Text;

namespace Binary_Search_Tree
{
    public class BST
    {
        
    }

    public class BS_Node
    {
        public Object Ndata { get; set; }
        public BS_Node Left_child { get; set; }
        public BS_Node Right_child { get; set; }

        public BS_Node(Object Ndata)
        {
            this.Ndata = Ndata;
            Left_child = null;
            Right_child = null;
        }

    }
}
