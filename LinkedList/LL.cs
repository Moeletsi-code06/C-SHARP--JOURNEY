using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace LinkedList
{
    public class LL
    {
        //Declare Headnode as a object of the node class;
        LNodes HeadNode;

        public void Insert(Object data)
        {
            LNodes newNode = new LNodes(data);
            
            if(HeadNode == null)
            {
                HeadNode = newNode;
                return;
            }
            LNodes currentNode;
            currentNode = HeadNode;

            while (currentNode != null)
            {
                currentNode = currentNode.NextN;
            }
            currentNode.NextN = newNode;
        }

        public void SearchNode(Object data)
        {
            LNodes currentNode = HeadNode;

            while (currentNode != null && !(currentNode.Equals(data)))
            {
                currentNode = currentNode.NextN;
            }

            if (currentNode == null)
            {
                WriteLine("Node not found");
            }
            WriteLine($"Node Found: {currentNode.DNode}");
        }


        public void DeleteNode(Object data)
        {
            LNodes currentNode = HeadNode;

            if(HeadNode == null)
            {
                return;
            }

            if(HeadNode.DNode == data)
            {
                HeadNode = HeadNode.NextN;
                return;
            }

            while(currentNode != null && !(currentNode.Equals(data)))
            {
                currentNode = currentNode.NextN;
            }

            while(currentNode.NextN != null)
            {
                currentNode.NextN = currentNode.NextN.NextN;
            }
        }


        //Node class
        public class LNodes
        {
            //Declare datanode to store data in the node 
            public Object DNode;
            public LNodes NextN;

            public LNodes(Object dnode)
            {
                DNode = dnode;
                NextN = null;
            }
        }
    }
}
