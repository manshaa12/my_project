using System;
using System.Xml.Linq;

namespace ConsoleApp4
{
    class BinarySearchTree
    {
        public Node Root;

        public void Insert(int data)
        {
            Root = InsertRec(Root, data);
        }

        private Node InsertRec(Node root, int data)
        {
            if (root == null)
                return new Node(data);

            if (data < root.Data)
                root.Left = InsertRec(root.Left, data);
            else if (data > root.Data)
                root.Right = InsertRec(root.Right, data);

            return root;
        }

        public bool Search(int data)
        {
            return SearchRec(Root, data);
        }

        private bool SearchRec(Node root, int data)
        {
            if(root == null)
                return false;

            if (root.Data == data)
                return true;

            if (data < root.Data)
                return SearchRec(root.Left, data);

            return SearchRec(root.Right, data);
        }

        // In-order Traversal (Left → Root → Right)
        public void InOrder(Node root)
        {
            if (root != null)
            {
                InOrder(root.Left);
                Console.Write(root.Data + " ");
                InOrder(root.Right);
            }
        }

        // Pre-order Traversal (Root → Left → Right)
        public void PreOrder(Node root)
        {
            if (root != null)
            {
                Console.Write(root.Data + " ");
                PreOrder(root.Left);
                PreOrder(root.Right);
            }
        }

        // Post-order Traversal (Left → Right → Root)
        public void PostOrder(Node root)
        {
            if (root != null)
            {
                PostOrder(root.Left);
                PostOrder(root.Right);
                Console.Write(root.Data + " ");
            }
        }
        public void Delete(int data)
        {
            Root = DeleteRec(Root, data);
        }

        private Node DeleteRec(Node root, int data)
        {
            if (root == null)
                return root;

            if (data < root.Data)
                root.Left = DeleteRec(root.Left, data);
            else if (data > root.Data)
                root.Right = DeleteRec(root.Right, data);
            else
            {
                if (root.Left == null)
                    return root.Right;
                if (root.Right == null)
                    return root.Left;

                root.Data = MinValue(root.Right);
                root.Right = DeleteRec(root.Right, root.Data);
            }
            return root;
        }
        private int MinValue(Node root)
        {
            int min = root.Data;
            while (root.Left != null)
            {
                min = root.Left.Data;
                root = root.Left;
            }
            return min;
        }
    }
}