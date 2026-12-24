using System;
using static System.Console;
using System.Collections.Generic;
using System.Text;

namespace LinkedList
{
    public class LL_imp
    {
        public Lnode HeadNode;          //variable to store the first variable, starts empty before the node class is called to initialise it.
        public Lnode TailNode;
        public void AppendToLink(Object ndata)
        {
            Lnode newNode = new Lnode(ndata);     //

            if (HeadNode == null)
            {
                HeadNode = newNode;   //Assigns the value of the newNode to the head node effectively making it 
                TailNode = newNode;
                return;
            }

            Lnode currentNode = HeadNode;
            while (currentNode.NextNode != null)
            {
                currentNode = currentNode.NextNode;
            }
            currentNode.NextNode = newNode;
        }

        public void PrintList()
        {
            Lnode currentNode = HeadNode;

            
            while (currentNode != null)
            {
                ConsoleKey key = ReadKey(true).Key;
                Write(currentNode.NodeData);
                if (key == ConsoleKey.RightArrow)
                {
                    Write(" -> ");
                    currentNode = currentNode.NextNode;
                }
                
            }
                    WriteLine("Null");        
        }

        public void DeleteNode(Object ndata)
        {
            if (HeadNode == null)
            {
                return;
            }
            if (HeadNode.NodeData == ndata)
            {
                HeadNode = HeadNode.NextNode;
                return;
            }

            Lnode currentNode = HeadNode;  //sets the current node as the first node in the list
            while (currentNode.NextNode != null && !(currentNode.NextNode.NodeData.Equals(ndata)))   //loops whule the next node is not null and the current node is not equal to the search data
            { 
                currentNode = currentNode.NextNode;            //currentNode moves the current node to the next node through each iteration
            }

            if (currentNode.NextNode != null)
            {
                currentNode.NextNode = currentNode.NextNode.NextNode;
            }

        }

        public void SearchNode(Object ndata)
        {
            Lnode currentNode = HeadNode;

            // Find the node itself (no need to look one ahead anymore)
            while (currentNode != null && !Equals(currentNode.NodeData, ndata))
            {
                currentNode = currentNode.NextNode;
            }

            if (currentNode == null)
            {
                WriteLine("Node not found");
                return;
            } // not found

            WriteLine("Found node: " + currentNode.NodeData);
        }


        public class Lnode
        {
            public Object NodeData;
            public Lnode NextNode;
            public Lnode PrevNode;

            public Lnode(Object nodeData)
            {
                NodeData = nodeData;                  ///data of current node
                NextNode = null;                      //brand new nod does not have a next variable.
                
            }
        }
    }
}

