using System;

namespace BuildYourTrain.Core.DataStructures
{
    public class DoublyLinkedList<T>
    {
        DLNode<T> head = null;
        DLNode<T> tail = null;
        int count = 0;

        public DLNode<T> Head { get { return head; } }
        public DLNode<T> Tail { get { return tail; } }
        public int Count { get { return count; } }

        public DLNode<T> AddFirst(T value)
        {
            DLNode<T> newNode = new DLNode<T>();
            newNode.value = value;

            LinkAfter(newNode, null);
            return newNode;
        }

        public DLNode<T> AddLast(T value)
        {
            DLNode<T> newNode = new DLNode<T>();
            newNode.value = value;

            LinkAfter(newNode, tail);
            return newNode;
        }

        public DLNode<T> InsertAfter(DLNode<T> node, T value)
        {
            DLNode<T> newNode = new DLNode<T>();
            newNode.value = value;

            LinkAfter(newNode, node);
            return newNode;
        }

        public T RemoveLast()
        {
            if (tail == null) throw new Exception("List is empty");

            DLNode<T> currentTail = tail;
            Remove(currentTail);
            return currentTail.value;
        }

        public void Remove(DLNode<T> node)
        {
            if (node.prev != null)
                node.prev.next = node.next;
            else
                head = node.next;

            if (node.next != null)
                node.next.prev = node.prev;
            else
                tail = node.prev;

            node.prev = null;
            node.next = null;
            count--;
        }

        public void MoveAfter(DLNode<T> node, DLNode<T> targetNode)
        {
            if (node == targetNode) return;

            Remove(node);
            LinkAfter(node, targetNode);
        }

        public DoublyLinkedList<T> SplitAfter(DLNode<T> node)
        {
            DoublyLinkedList<T> detached = new DoublyLinkedList<T>();
            if (node == tail) return detached;

            detached.head = node.next;
            detached.tail = tail;
            for (DLNode<T> current = detached.head; current != null; current = current.next) detached.count++;

            detached.head.prev = null;
            node.next = null;
            tail = node;
            count -= detached.count;

            return detached;
        }

        public void Concat(DoublyLinkedList<T> other)
        {
            if (other.head == null) return;

            if (tail != null)
            {
                tail.next = other.head;
                other.head.prev = tail;
            }
            else
                head = other.head;

            tail = other.tail;
            count += other.count;
            other.Clear();
        }

        public void Reverse()
        {
            for (DLNode<T> current = head; current != null; current = current.prev)
            {
                DLNode<T> next = current.next;
                current.next = current.prev;
                current.prev = next;
            }

            DLNode<T> oldHead = head;
            head = tail;
            tail = oldHead;
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }

        private void LinkAfter(DLNode<T> node, DLNode<T> previous)
        {
            node.prev = previous;
            node.next = previous != null ? previous.next : head;

            if (previous != null)
                previous.next = node;
            else
                head = node;

            if (node.next != null)
                node.next.prev = node;
            else
                tail = node;

            count++;
        }
    }
}
